# Check scripts

Format and build checks that run before a Git commit, before Claude Code ends a turn, and on every
push to GitHub, and test scripts that run on demand.
Written for Windows PowerShell 5.1, which ships with Windows.

## Layout

| Path | Purpose |
|---|---|
| `checks/` | One script per check |
| `hooks/` | Entry point of each hook |
| `lib/` | Shared constants and the pipeline runner |
| `pipeline/` | One JSON config per pipeline |
| `report/` | Pipeline reports. Only `.gitkeep` is committed |

## Hooks

| Hook | Called from | Config |
|---|---|---|
| `hooks/git-pre-commit.ps1` | `.githooks/pre-commit` | `pipeline/git-pre-commit.json` |
| `hooks/claude-stop.ps1` | `.claude/settings.json` | `pipeline/claude-stop.json` |
| `hooks/github-on-push.ps1` | `.github/workflows/on-push.yml` | `pipeline/github-on-push.json` |

The GitHub workflow uploads any report as the `pipeline-report` artifact of the run. `global.json`
at the repository root keeps GitHub and local machines on the .NET 8 SDK.

The first build of the solution sets `core.hooksPath`. To enable the Git hook without building:

```powershell
git config core.hooksPath .githooks
```

If PowerShell refuses to run the scripts because of the execution policy:

```powershell
Set-ExecutionPolicy -Scope CurrentUser RemoteSigned
```

## Stopping the running app

The `git-pre-commit` and `claude-stop` pipelines run `checks/stop-app.ps1` before the build. It stops
`ATranslate.exe` when it was started from this repository, because a running app locks the files the
build writes. The app is not restarted. An app running elsewhere, or as administrator, is left alone.

## Test scripts

Not part of any hook pipeline; run them on demand. `.github/workflows/test.yml` runs them on every push.

| Script | Runs |
|---|---|
| `checks/test.unit.ps1` | Unit tests |
| `checks/test.integration.ps1` | Integration tests |
| `checks/test.e2e.ps1` | End-to-end tests against the built app. They take over keyboard, mouse and clipboard. `-Live` also calls Google Translate |
| `ci-report.ps1` | GitHub Actions only: publishes test results and screenshots as annotations |

## Run a pipeline by hand

```powershell
powershell -NoProfile -File scripts/lib/pipeline-runner.ps1 -Config scripts/pipeline/git-pre-commit.json
```

## Pipeline config

JSON is used because Windows PowerShell 5.1 reads it without extra modules.

```jsonc
// Lines starting with // are comments.
{
  "name": "git-pre-commit",
  "settings": { "export_report": "failure_only" },
  "steps": [
    { "id": "format", "script": "scripts/checks/format.ps1", "on_failure": "stop" },
    { "id": "build", "script": "scripts/checks/build.ps1", "on_failure": "retry,2" }
  ]
}
```

- `name`: letters, digits, `-` and `_`. Used in the summary and the report file name.
- `settings.export_report`: `failure_only` (default) writes a report only when the pipeline fails; `yes` writes one for every run; `no` never writes one.
- `steps`: run from top to bottom.
- `id`: unique within the pipeline.
- `script`: a `.ps1` file, relative to the repository root.
- `on_failure`: one of the values below.

| `on_failure` | Meaning |
|---|---|
| `stop` | If the step fails, do not run the steps below it |
| `continue` | If the step fails, still run the steps below it |
| `skip` | Do not run the step at all |
| `retry,<count>` | Run a failed step again up to `<count>` times. If it still fails, behave like `stop` |

A pipeline fails when any step that ran has failed, including a `continue` step.

## Exit codes

Defined in `lib/constants.ps1`. The runner returns the code of the first failed step.

| Code | Name | Meaning |
|---|---|---|
| 0 | `Ok` | Success |
| 1 | `BuildError` | The build has errors |
| 2 | `BuildWarning` | The build has warnings |
| 3 | `SetupError` | A check could not run |
| 4 | `FormatError` | The code does not match `.editorconfig` |
| 5 | `PipelineError` | The pipeline config is missing or invalid |
| 6 | `TestError` | At least one test failed |

The Claude Code hook turns any failure into exit code 2, which makes Claude keep working.

## Report

A run that writes a report (see `export_report`) creates a new file, `report/pipeline-report_<name>_<yyyyMMdd-HHmmss-fff>.json`, in local
time. Old reports are kept; delete them by hand when you no longer need them. Step status is `passed`, `failed`,
`skipped` (policy `skip`) or `not_run` (an earlier step stopped the pipeline).
An invalid config writes no report.
