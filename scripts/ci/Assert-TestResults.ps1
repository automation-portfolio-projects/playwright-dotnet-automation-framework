[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string] $ReportPath
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $ReportPath -PathType Leaf)) {
    throw "Missing TRX test report: $ReportPath"
}

[xml] $report = Get-Content -LiteralPath $ReportPath -Raw
$counters = $report.SelectSingleNode("//*[local-name()='ResultSummary']/*[local-name()='Counters']")
if (-not $counters) {
    throw "TRX report does not contain test counters."
}

$total = [int] $counters.GetAttribute('total')
$executed = [int] $counters.GetAttribute('executed')
$passed = [int] $counters.GetAttribute('passed')
$failed = [int] $counters.GetAttribute('failed')

if ($total -le 0 -or $executed -le 0) {
    throw "Quality gate failed: no tests executed."
}

if ($passed -ne $total -or $executed -ne $total -or $failed -ne 0) {
    throw "Quality gate failed: total=$total, executed=$executed, passed=$passed, failed=$failed. Skipped, inconclusive and failed tests are not accepted."
}

Write-Host "Quality gate passed: $passed/$total tests."
