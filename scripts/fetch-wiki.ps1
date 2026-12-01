[CmdletBinding()]
param(
    # Одна страница или список страниц через запятую.
    [Parameter(Mandatory = $true)]
    [string]$Page,

    # Каталог для выгрузки (по умолчанию research-raw/ в корне репозитория).
    [string]$OutputDir
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot

if (-not $OutputDir)
{
    $OutputDir = Join-Path $repoRoot 'research-raw'
}

New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null

$userAgent = 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0 Safari/537.36'
$apiBase = 'https://trove.fandom.com/api.php?action=parse&prop=wikitext&format=json&formatversion=2&page='

foreach ($pageName in ($Page -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ }))
{
    $encoded = [Uri]::EscapeDataString($pageName.Replace(' ', '_'))
    $url = $apiBase + $encoded

    $json = & curl.exe -s -A $userAgent --max-time 60 $url
    if ($LASTEXITCODE -ne 0)
    {
        Write-Warning "curl завершился с кодом $LASTEXITCODE для '$pageName'"
        continue
    }

    try
    {
        $parsed = $json | ConvertFrom-Json
        $text = $parsed.parse.wikitext
    }
    catch
    {
        Write-Warning "Не удалось разобрать ответ для '$pageName': $($json.Substring(0, [Math]::Min(200, $json.Length)))"
        continue
    }

    $fileName = ($pageName -replace '[\\/:*?"<>|]', '_') + '.wiki.txt'
    $target = Join-Path $OutputDir $fileName
    [System.IO.File]::WriteAllText($target, $text, (New-Object System.Text.UTF8Encoding($false)))
    Write-Host ("{0} ({1} символов) -> {2}" -f $pageName, $text.Length, $fileName)
}

Write-Host ''
Write-Host 'Внимание: выгруженный wikitext защищён CC BY-SA. Каталог research-raw/ в репозиторий не коммитится; в документацию попадают только собственные выжимки.' -ForegroundColor Yellow
