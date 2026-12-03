[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string]$PlanPath,

    # Создать репозиторий на GitHub, если его ещё нет.
    [switch]$CreateRepository,

    # Отправить текущую ветку после создания репозитория.
    [switch]$Push,

    # Показать план действий, ничего не меняя.
    [switch]$DryRun
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

if (-not $PlanPath)
{
    $PlanPath = Join-Path $PSScriptRoot '..\.github\planning\plan.json'
}

function Write-Step
{
    param([string]$Message)
    Write-Host "==> $Message" -ForegroundColor Cyan
}

function Invoke-Gh
{
    param(
        [Parameter(Mandatory = $true)]
        [string[]]$Arguments
    )

    # PowerShell 5.1 превращает вывод gh в stderr (например, прогресс git push)
    # в ErrorRecord; временно отключаем Stop, чтобы не падать на штатном выводе.
    $previousPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    $output = ((& gh @Arguments 2>&1 | ForEach-Object { "$_" }) -join "`n")
    $exitCode = $LASTEXITCODE
    $ErrorActionPreference = $previousPreference

    if ($exitCode -ne 0)
    {
        throw "Команда 'gh $($Arguments -join ' ')' завершилась с кодом $exitCode`n$output"
    }

    return $output.Trim()
}

$planText = [System.IO.File]::ReadAllText((Resolve-Path -LiteralPath $PlanPath), [System.Text.Encoding]::UTF8)
$plan = $planText | ConvertFrom-Json

$owner = $plan.repository.owner
$name = $plan.repository.name
$fullName = "$owner/$name"

Write-Step "План: $fullName, вех $($plan.milestones.Count), меток $($plan.labels.Count)"

if ($DryRun)
{
    Write-Host "Режим -DryRun: изменения не вносятся." -ForegroundColor Yellow
}
else
{
    Invoke-Gh -Arguments @('auth', 'status') | Out-Null
}

# --- Репозиторий ---------------------------------------------------------
$repositoryExists = $false
try
{
    Invoke-Gh -Arguments @('repo', 'view', $fullName, '--json', 'name') | Out-Null
    $repositoryExists = $true
}
catch
{
    $repositoryExists = $false
}

if (-not $repositoryExists)
{
    if (-not $CreateRepository)
    {
        if (-not $DryRun)
        {
            throw "Репозиторий $fullName не найден. Запустите скрипт с -CreateRepository."
        }

        Write-Host "Репозиторий $fullName не найден; будет создан с -CreateRepository." -ForegroundColor Yellow
    }
    else
    {
        $visibility = if ($plan.repository.visibility -eq 'public') { '--public' } else { '--private' }
        $createArguments = @(
            'repo', 'create', $fullName,
            $visibility,
            '--description', $plan.repository.description,
            '--source', (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path,
            '--remote', 'origin'
        )

        if ($Push)
        {
            $createArguments += '--push'
        }

        Write-Step "Создание репозитория $fullName"
        if (-not $DryRun)
        {
            Invoke-Gh -Arguments $createArguments | Out-Null
        }
    }
}
else
{
    Write-Step "Репозиторий $fullName уже существует"
}

foreach ($topic in $plan.repository.topics)
{
    Write-Step "Топик $topic"
    if (-not $DryRun)
    {
        Invoke-Gh -Arguments @('repo', 'edit', $fullName, '--add-topic', $topic) | Out-Null
    }
}

# --- Метки ---------------------------------------------------------------
foreach ($label in $plan.labels)
{
    Write-Step "Метка $($label.name)"
    if (-not $DryRun)
    {
        Invoke-Gh -Arguments @(
            'label', 'create', $label.name,
            '--color', $label.color,
            '--description', $label.description,
            '--force'
        ) | Out-Null
    }
}

# --- Вехи ----------------------------------------------------------------
$existingMilestones = @{}
if (-not $DryRun)
{
    $milestoneJson = Invoke-Gh -Arguments @(
        'api', "repos/$fullName/milestones?state=all&per_page=100"
    )
    if ($milestoneJson)
    {
        foreach ($milestone in ($milestoneJson | ConvertFrom-Json))
        {
            $existingMilestones[$milestone.title] = $milestone.number
        }
    }
}

foreach ($milestone in $plan.milestones)
{
    if ($existingMilestones.ContainsKey($milestone.title))
    {
        Write-Step "Веха уже есть: $($milestone.title)"
        continue
    }

    Write-Step "Создание вехи $($milestone.title)"
    if (-not $DryRun)
    {
        Invoke-Gh -Arguments @(
            'api', "repos/$fullName/milestones",
            '-f', "title=$($milestone.title)",
            '-f', "description=$($milestone.description)"
        ) | Out-Null
    }
}

# --- Задачи --------------------------------------------------------------
$existingIssues = @{}
if (-not $DryRun)
{
    $issueJson = Invoke-Gh -Arguments @(
        'issue', 'list', '--repo', $fullName,
        '--state', 'all', '--limit', '500',
        '--json', 'title'
    )
    if ($issueJson)
    {
        foreach ($issue in ($issueJson | ConvertFrom-Json))
        {
            $existingIssues[$issue.title] = $true
        }
    }
}

$created = 0
$skipped = 0

foreach ($milestone in $plan.milestones)
{
    foreach ($issue in $milestone.issues)
    {
        if ($existingIssues.ContainsKey($issue.title))
        {
            $skipped++
            continue
        }

        $body = ($issue.body -join "`n")
        $temporaryFile = [System.IO.Path]::GetTempFileName()

        try
        {
            [System.IO.File]::WriteAllText($temporaryFile, $body, (New-Object System.Text.UTF8Encoding($false)))

            $issueArguments = @(
                'issue', 'create',
                '--repo', $fullName,
                '--title', $issue.title,
                '--body-file', $temporaryFile,
                '--milestone', $milestone.title
            )

            foreach ($label in $issue.labels)
            {
                $issueArguments += @('--label', $label)
            }

            Write-Step "Задача $($issue.title)"
            if (-not $DryRun)
            {
                Invoke-Gh -Arguments $issueArguments | Out-Null
            }

            $created++
        }
        finally
        {
            Remove-Item -LiteralPath $temporaryFile -Force -ErrorAction SilentlyContinue
        }
    }
}

Write-Host ""
Write-Host ("Создано задач: $created, пропущено существующих: $skipped") -ForegroundColor Green
