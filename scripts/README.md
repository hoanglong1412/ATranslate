# Check and test scripts

Written for Windows PowerShell 5.1, which ships with Windows.

| Path | Purpose |
|---|---|
| `checks/` | One script per check or test level |
| `hooks/` | Entry point of each hook |
| `lib/` | Shared constants and the pipeline runner |
| `pipeline/` | One JSON config per pipeline |
| `report/` | Pipeline reports. Only `.gitkeep` is committed |

- Hooks, pipeline config, exit codes and changing a script: [docs/development.md](../docs/development.md#checks)
- Running the tests: [docs/testing.md](../docs/testing.md)
