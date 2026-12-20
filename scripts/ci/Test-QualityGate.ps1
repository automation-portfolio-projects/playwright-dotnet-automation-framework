[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$directory = Join-Path ([System.IO.Path]::GetTempPath()) ("gideon-gate-" + [guid]::NewGuid())
New-Item -ItemType Directory -Path $directory | Out-Null
$validator = Join-Path $PSScriptRoot 'Assert-TestResults.ps1'

try {
    $cases = @(
        @{ Name = 'passing'; Total = 2; Executed = 2; Passed = 2; Failed = 0; Accept = $true },
        @{ Name = 'failing'; Total = 2; Executed = 2; Passed = 1; Failed = 1; Accept = $false },
        @{ Name = 'empty'; Total = 0; Executed = 0; Passed = 0; Failed = 0; Accept = $false },
        @{ Name = 'skipped'; Total = 2; Executed = 1; Passed = 1; Failed = 0; Accept = $false },
        @{ Name = 'inconclusive'; Total = 2; Executed = 2; Passed = 1; Failed = 0; Accept = $false }
    )

    foreach ($case in $cases) {
        $path = Join-Path $directory "$($case.Name).trx"
        "<TestRun><ResultSummary><Counters total='$($case.Total)' executed='$($case.Executed)' passed='$($case.Passed)' failed='$($case.Failed)' /></ResultSummary></TestRun>" |
            Set-Content -LiteralPath $path -Encoding utf8

        $accepted = $true
        try { & $validator -ReportPath $path }
        catch { $accepted = $false }

        if ($accepted -ne $case.Accept) {
            throw "Unexpected quality gate result for $($case.Name)."
        }
        Write-Host "Verified quality gate case: $($case.Name)"
    }
} finally {
    Remove-Item -LiteralPath $directory -Recurse -Force
}
