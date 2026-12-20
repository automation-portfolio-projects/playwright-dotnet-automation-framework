# GIDEON-SYSTEM | Playwright .NET Test Automation Framework

An independent, layered browser automation reference implementation using .NET 10, C# 14, Playwright (Chromium), Reqnroll, NUnit and Autofac. The repository contains a self-contained demonstration application and optional external search examples.

## Architecture

![Reference architecture](docs/reference-architecture.png)

- **Tests** — Reqnroll feature files, bindings, assertions and test-run configuration; references Domain contracts, test data and Bootstrap.
- **Domain** — business-specific interactions and workflows, including task board and search.
- **Model** — interfaces, DTOs and configuration contracts; no business implementation.
- **Platform** — reusable Playwright browser/context/page lifecycle, configuration and common utilities.
- **Bootstrap** — dependency composition root; **TestsData** — test data helpers.

Package versions are centralized in `Directory.Packages.props`. The solution is `Gideon.Automation.slnx`.

## Local execution (PowerShell 7)

From the repository root:

```powershell
dotnet restore Gideon.Automation.slnx
dotnet build Gideon.Automation.slnx -c Release --no-restore
pwsh -File ./src/Platform/Gideon.Automation.Playwright.Platform/bin/Release/net10.0/playwright.ps1 install chromium
./scripts/ci/Run-Tests.ps1 -Category All
./scripts/ci/Run-Tests.ps1 -Category Smoke
./scripts/ci/Run-Tests.ps1 -Category Regression
./scripts/ci/Run-Tests.ps1 -Category E2E
```

The default local browser remains headed and maximized. Set `$env:TESTRUN_ISHEADLESS = 'true'` to run headless. On Linux, install Chromium with `--with-deps`.

The CI runner selects `TESTRUN_AUTOMATIONRUNTYPE=Pipeline`, sets `TESTRUN_ISHEADLESS=true`, uses a configured viewport, and installs Chromium and its system dependencies explicitly.

## Test categorization

| Tag | Purpose |
| --- | --- |
| `@Smoke` | Critical functionality |
| `@Regression` | Functional regression coverage |
| `@E2E` | End-to-end workflows |
| `@External` | Optional external website examples; excluded from CI |

A scenario can have multiple categories; tags on a feature apply to its scenarios. The local task board has three independent scenarios: create a task, reject an empty task, and complete a task. One is tagged Smoke; all three are Regression and E2E. The original Google CAPTCHA examples are preserved with the External tag because their outcome depends on an external service.

To run external examples intentionally:

```powershell
dotnet test Gideon.Automation.slnx --filter "TestCategory=External"
```

## GitFlow

- `develop` — default branch for active development.
- `main` — release branch only.
- `feature/<name>` — branch from develop for a specific feature; PR back into develop.
- Release PRs target main from develop. Do not commit directly to develop or main.

## Continuous integration

- **PR validation** runs on PRs targeting develop or main and on pushes to those branches. All CI-eligible tests are required.
- **Manual test execution** offers All, Smoke, Regression and E2E through GitHub Actions. It does not substitute for the PR quality gate. The workflow becomes available for manual dispatch once present on the default branch.
- **Reusable test runner** restores, builds, installs Chromium, runs the selected tests, validates the TRX report and uploads diagnostics.
- A failing build/test command, missing or empty report, failed, skipped or inconclusive test fails the gate. The runner also checks synthetic passing and failing TRX cases before executing browser tests.

See [CI/CD and branch protection](docs/ci-cd.md) for setup and validation.

## Publishing

Review package licenses, repository visibility, source ownership and current CI results before sharing this portfolio. No production application or employer data is used by the local fixture.
