[CmdletBinding()]
param(
    [ValidateSet('All', 'Smoke', 'Regression', 'E2E')]
    [string] $Category = 'All',

    [string] $ResultsDirectory = 'artifacts/test-results'
)

$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$project = Join-Path $repoRoot 'tests/nunit/Gideon.Automation.ClientSide.NUnit.Tests/Gideon.Automation.ClientSide.NUnit.Tests.csproj'
$ResultsDirectory = [System.IO.Path]::GetFullPath($ResultsDirectory, $repoRoot)
New-Item -ItemType Directory -Path $ResultsDirectory -Force | Out-Null

# All means every CI-eligible scenario; unstable external-site examples
# remain available separately outside the required quality gate.
$filter = if ($Category -eq 'All') {
    'TestCategory!=External'
} else {
    "(TestCategory=$Category)&(TestCategory!=External)"
}

$reportPath = Join-Path $ResultsDirectory 'e2e.trx'
if (Test-Path -LiteralPath $reportPath) {
    Remove-Item -LiteralPath $reportPath
}

Write-Host "Executing category: $Category (filter: $filter)"
& dotnet test $project --configuration Release --no-build --no-restore --filter $filter --logger 'trx;LogFileName=e2e.trx' --results-directory $ResultsDirectory
$testExitCode = $LASTEXITCODE
if ($testExitCode -ne 0) {
    throw "dotnet test failed with exit code $testExitCode."
}

& (Join-Path $PSScriptRoot 'Assert-TestResults.ps1') -ReportPath $reportPath
