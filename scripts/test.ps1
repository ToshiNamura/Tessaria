[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Debug'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

Push-Location $root
try
{
    dotnet test -c $Configuration --nologo
    exit $LASTEXITCODE
}
finally
{
    Pop-Location
}
