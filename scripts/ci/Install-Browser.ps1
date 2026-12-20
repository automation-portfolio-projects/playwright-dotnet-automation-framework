[CmdletBinding()]
param([switch] $WithDependencies)

$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$testOutput = Join-Path $repoRoot 'tests/nunit/Gideon.Automation.ClientSide.NUnit.Tests/bin/Release/net10.0'
$script = Join-Path $testOutput 'playwright.ps1'
$assembly = Join-Path $testOutput 'Microsoft.Playwright.dll'

if (-not (Test-Path -LiteralPath $assembly -PathType Leaf)) {
    throw "Playwright assembly not found in the test output. Build the solution in Release configuration first."
}

if (-not (Test-Path -LiteralPath $script -PathType Leaf)) {
    $platformScript = Join-Path $repoRoot 'src/Platform/Gideon.Automation.Playwright.Platform/bin/Release/net10.0/playwright.ps1'
    if (-not (Test-Path -LiteralPath $platformScript -PathType Leaf)) {
        throw "The Playwright installation script was not generated."
    }
    Copy-Item -LiteralPath $platformScript -Destination $script
}

$installArguments = @('install')
if ($WithDependencies) { $installArguments += '--with-deps' }
$installArguments += 'chromium'

# Invoke in this PowerShell session so non-terminating installer errors become failures.
& $script @installArguments
if ($LASTEXITCODE -ne 0) { throw "Playwright installation failed with exit code $LASTEXITCODE." }
