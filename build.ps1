<#
.SYNOPSIS
    Builds, tests and packages CalendarApp. Used both locally and in CI (GitHub Actions).

.EXAMPLE
    ./build.ps1                 # build + test
    ./build.ps1 -Target Package # build + test + publish + MSI
#>
[CmdletBinding()]
param(
    [ValidateSet('Build', 'Test', 'Package')]
    [string]$Target = 'Test',
    [string]$Configuration = 'Release',
    [string]$Version = '1.0.0'
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$Root       = $PSScriptRoot
$Solution   = Join-Path $Root 'Calendar.sln'
$Artifacts  = Join-Path $Root 'artifacts'
$PublishDir = Join-Path $Artifacts 'publish'
$TestDir    = Join-Path $Artifacts 'test-results'

function Invoke-Step([string]$Name, [scriptblock]$Action) {
    Write-Host "==> $Name" -ForegroundColor Cyan
    & $Action
    if ($LASTEXITCODE -ne 0) { throw "Step '$Name' failed (exit $LASTEXITCODE)." }
}

function Invoke-Build {
    Invoke-Step 'Restore' { dotnet restore $Solution }
    Invoke-Step 'Build'   { dotnet build $Solution -c $Configuration --no-restore -p:Version=$Version }
}

function Invoke-Test {
    Invoke-Step 'Test' {
        dotnet test $Solution -c $Configuration --no-build `
            --logger "junit;LogFilePath=$TestDir\{assembly}.junit.xml" `
            --collect "XPlat Code Coverage" --results-directory $TestDir
    }
}

function Invoke-Package {
    Invoke-Step 'Publish' {
        dotnet publish (Join-Path $Root 'src\Calendar.App\Calendar.App.csproj') `
            -c $Configuration -r win-x64 --self-contained true `
            -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:Version=$Version -o $PublishDir
    }
    Invoke-Step 'MSI' {
        dotnet build (Join-Path $Root 'installer\Calendar.Installer\Calendar.Installer.wixproj') `
            -c $Configuration -p:ProductVersion=$Version -p:PublishDir=$PublishDir `
            -o (Join-Path $Artifacts 'installer')
    }
    Write-Host "Installer: $(Join-Path $Artifacts 'installer\CalendarApp.msi')" -ForegroundColor Green
}

if (Test-Path $Artifacts) { Remove-Item $Artifacts -Recurse -Force }

Invoke-Build
if ($Target -in 'Test', 'Package') { Invoke-Test }
if ($Target -eq 'Package')         { Invoke-Package }
