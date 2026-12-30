# scripts/CLAUDE.md

Guidance for working on the scripts in this folder. `README.md` here describes the
layout, `docs/development.md` the pipeline config and the exit codes.

## Rules

- Target Windows PowerShell 5.1. Do not use PowerShell 7 syntax (`&&`, `||`, `?:`, `??`).
- Keep `.ps1` files ASCII: 5.1 reads BOM-less files as ANSI.
- Declare exit codes and policies in `lib/constants.ps1`, each with a comment. Use no bare numeric codes.
- A check script ends with an explicit `exit`, and tests `$LASTEXITCODE` after each native command: a failing `dotnet` does not stop a PowerShell script.
- A check script writes normal output; the runner forwards it to stderr for Claude Code.
- `.githooks/pre-commit` stays a small `sh` file (Git runs hooks with `sh`) that only calls `hooks/git-pre-commit.ps1`.
- Commit only `report/.gitkeep`, never the reports.

## Adding a check

1. Write `checks/<name>.ps1`; add an exit code to `lib/constants.ps1` if it needs one.
2. Add a step to each config in `pipeline/` that should run it.
3. Update `docs/development.md` and its Vietnamese copy, and the Solution Items in `ATranslate.sln`.

## Testing a change

There are no automated tests. Run both pipelines on clean code, then on a temporary
badly formatted `.cs` file, and delete that file afterwards:

```powershell
powershell -NoProfile -File scripts/lib/pipeline-runner.ps1 -Config scripts/pipeline/git-pre-commit.json
```
