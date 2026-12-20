# GIDEON-SYSTEM | Playwright .NET 10 Test Automation Framework

An independently written reference implementation of a layered, BDD-driven browser automation framework. No employer/client source code or data is used.

> Initial portfolio scaffold. The project has been statically reviewed but has not yet been compiled or executed in the authoring environment. Run the verification commands below before publishing it or claiming a passing test suite.

## Stack

- .NET 10 / C# 14
- Playwright for .NET (Chromium)
- Reqnroll + NUnit
- Autofac scenario-level dependency injection
- GitHub Actions, TRX, screenshots and Playwright traces

## Architecture

![Reference architecture](docs/reference-architecture.png)

    Gherkin features / NUnit runner
        → Reqnroll bindings + scenario hooks
        → Page objects
        → Browser session & configuration
        → Local demonstration application

Dependency direction: the E2E test project references the reusable core. The core does not reference Reqnroll or NUnit. The Reqnroll scenario container owns each browser session. Feature-level parallelism runs with two workers; scenarios have separate browser contexts and browser processes in this starter. Browser sharing and further reusable components can be added after validating this baseline.

## Repository structure

- `src/Gideon.Automation.Core` — configuration, browser lifecycle and diagnostic paths
- `tests/Gideon.Automation.E2E` — BDD features, page objects, reusable component, hooks, bindings, DI configuration
- `tests/Gideon.Automation.E2E/Demo/index.html` — deterministic task board; no external website
- `.github/workflows/e2e.yml` — Linux CI with result and artifact collection
- `Directory.Packages.props` — centralized, pinned package versions

## First run (Windows PowerShell)

Install .NET 10 SDK and PowerShell 7, then execute from the repository root:

```powershell
dotnet --version
dotnet restore Gideon.Automation.slnx
dotnet build Gideon.Automation.slnx -c Release --no-restore
pwsh -File ./tests/Gideon.Automation.E2E/bin/Release/net10.0/playwright.ps1 install chromium
$env:GIDEON_ARTIFACTS_DIR = (Join-Path $PWD 'artifacts')
dotnet test Gideon.Automation.slnx -c Release --no-build --logger "trx;LogFileName=e2e.trx" --results-directory ./artifacts/test-results
```

On Linux, add `--with-deps` to the Playwright install command. For a visible browser set `GIDEON_HEADLESS=false`. By default Chromium runs headless. If no artifact directory is configured, failure diagnostics are written beneath the test output directory.

## Demonstration scope

Three scenarios: create a task, reject an empty task, and complete a task. The local task board is intentionally small and self-contained. The starter uses semantic locators, web-first assertions, no hard sleeps, and independent test state.

Failure hooks attempt to capture a screenshot and Playwright trace before closing the browser. Results are emitted as TRX. CI uploads the results and diagnostic files even if the tests fail.

## Before publication

1. Run restore, build and all three scenarios on a clean .NET 10 machine.
2. Temporarily introduce and revert a failing assertion to verify screenshot/trace artifacts.
3. Review the CI run in GitHub Actions after pushing to a private or public repository.
4. Choose a license with the repository owner. No open-source license is granted by this starter.
5. Confirm the README reflects the results and current implementation before sharing on Upwork.
