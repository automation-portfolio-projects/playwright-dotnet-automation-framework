# CI/CD quality gates

## Workflow responsibilities

| Workflow | Trigger | Selection |
| --- | --- | --- |
| PR validation | Pull request to develop/main, push to develop/main | All CI-eligible tests |
| Manual test execution | Actions → Manual test execution → Run workflow | All, Smoke, Regression or E2E |
| Reusable test runner | Called by the other two workflows | Validated category |

PR validation uses the same build and test job regardless of category selections in manual workflows. The workflow reports a failed status if restore, Release build, Chromium installation, test execution or TRX validation fails.

## Activate mandatory branch protection

After a successful PR validation run, open repository Settings → Rules → Rulesets (or Branches on supported plans). For develop and main:

1. Require a pull request before merging.
2. Require status checks to pass.
3. Select the check produced by PR validation (the caller job is named "PR quality gate" and the called job "Build and test"). Do not select the manual run check. Use the exact check name shown on the PR.
4. Require branches to be up to date before merging.
5. Disallow force pushes and branch deletion.
6. Apply rules without a bypass where appropriate. For a solo portfolio, do not require an approval from another reviewer unless a reviewer is available.

GitHub organization-owned private repositories require a supported paid plan for mandatory branch protection. On a free private repository, CI results are visible but cannot themselves prevent merging. Do not change visibility without reviewing source ownership and obtaining the repository owner's approval.

## Verification

- Open a PR against develop and check the PR validation job completes successfully.
- Confirm the test-results-All artifact contains the TRX report and summary in job logs.
- Run the manual workflow for All, Smoke, Regression and E2E after merging the workflow to the default branch. Expected fixture counts: 3, 1, 3, 3 respectively.
- Verify the quality gate rejects an intentionally failing assertion in a temporary PR, then revert the failure. The synthetic TRX validator also exercises passing, failing, skipped, inconclusive and empty reports on every run.
- Once protection is active, confirm a failing required check prevents merging.

## Reporting

TRX results are uploaded even on failed test runs. Failure screenshots are written to artifacts/screenshots and attached to the NUnit result when possible. Artifacts are retained for 14 days. The headless browser has a fixed viewport; local headed execution retains the maximized window. The runner is pinned to Ubuntu 22.04 to preserve Chromium sandboxing; reassess this when the hosted image is retired or a newer image supports the required sandbox.

## Release boundary

Main remains release-only. CD/release publication is a separate subsequent workflow, once CI and the required checks are verified; no automatic deployment is configured.
