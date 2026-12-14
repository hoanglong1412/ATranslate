# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project state

ATranslate is a freshly scaffolded WPF desktop app (Visual Studio "WPF Application" template) with no application logic yet: `MainWindow.xaml` is an empty `Grid`, `App.xaml` has no resources, and there is no test project. The README at the repo root is empty.

## Layout

- `ATranslate.sln` is at the repository root; the app project is in `src/ATranslate/`.
- Windows and user controls go in `src/ATranslate/Views/` (namespace `ATranslate.Views`). Add `ViewModels/`, `Models/` and `Services/` beside it when there is code to put in them.
- Test projects go in `tests/`, outside the app project folder, so the SDK's default file globbing does not compile them into the app.

## Tech stack

- .NET 8, `net8.0-windows`, `UseWPF` (Windows-only; building and running need the Windows Desktop runtime/SDK).
- `Nullable` and `ImplicitUsings` are enabled.
- Root namespace `ATranslate`; `App.xaml` starts the app through `StartupUri="Views/MainWindow.xaml"` (there is no `Main` or `OnStartup` override).

## Commands

Run these from the repository root:

```sh
dotnet build                          # Debug build -> src/ATranslate/bin/Debug/net8.0-windows/ATranslate.exe
dotnet run --project src/ATranslate   # build and launch the window
dotnet build -c Release
```

Code style is defined in `.editorconfig` and checked during build (`Directory.Build.props`). Run `dotnet format` to fix it, or `dotnet format --verify-no-changes` to check only.

Write comments in all files in English. `CLAUDE.local.md` is a personal file and is exempt.

## Build checks

- `.githooks/pre-commit` (every commit) and `.claude/settings.json` (before Claude Code ends a turn with uncommitted source changes) run PowerShell 5.1 pipelines that check the format, then build Debug and Release with no errors or warnings.
- `.github/workflows/on-push.yml` runs the same checks on every push. `global.json` pins the .NET 8 SDK.
- The first build sets `core.hooksPath`; to enable it without building, run `git config core.hooksPath .githooks`.
- See `scripts/README.md` for the layout, the pipeline config and the exit codes, and `scripts/CLAUDE.md` before changing the scripts.

## Exit codes and other magic numbers

In all code and scripts, do not use bare numeric codes such as `1` or `2`. Declare them as named constants and comment what each one means. Where a named constant is not possible, comment the number where it is used. Constants shared by the scripts live in `scripts/lib/constants.ps1`.

## Tests

No tests are configured yet. If you add a test project, add it to `ATranslate.sln` and run it with `dotnet test` (one test: `dotnet test --filter "FullyQualifiedName~TestName"`).
