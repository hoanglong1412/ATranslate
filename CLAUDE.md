# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project state

ATranslate is a WPF tray app that translates text: typed, selected in another app (Alt+D) or read from a screen region with OCR (Alt+S). The specs are in `openspec/specs/`. The design of the first change is in `openspec/changes/archive/2026-12-30-add-hotkey-translate/`; `decisions.md` there lists what was decided during implementation.

`llmwiki/README.md` indexes notes on how the code works, where to change it and how to test it. Read the page that fits the task, and update it when your change makes it wrong.

## Layout

- `ATranslate.sln` is at the repository root. Dependencies point inwards and a unit test checks them:
  - `src/ATranslate.Domain` (`net8.0`): languages, hotkeys, settings, errors, screen geometry.
  - `src/ATranslate.Application` (`net8.0`): use cases, `HotkeyController`, `TranslationCoordinator` and the ports.
  - `src/ATranslate.Infrastructure`: Google engine, OCR, global hotkeys, selection and clipboard, `settings.json`.
  - `src/ATranslate.Presentation`: the WPF app (`ATranslate.exe`, root namespace `ATranslate`). `Composition.cs` wires everything.
- Tests are in `tests/`: `ATranslate.UnitTests`, `ATranslate.IntegrationTests`, `ATranslate.E2ETests`.
- Inside `namespace ATranslate...`, `Application` means the `ATranslate.Application` namespace; write `System.Windows.Application` for the WPF type.

## Tech stack

- .NET 8; the Windows projects target `net8.0-windows10.0.19041.0` (needed for Windows OCR).
- CommunityToolkit.Mvvm and Microsoft.Extensions.DependencyInjection. Tests use xUnit and FlaUI.
- `Nullable` and `ImplicitUsings` are enabled.
- The app starts in `App.OnStartup` (there is no `StartupUri`). UI strings live in `Resources/Strings.resx`.

## Commands

Run these from the repository root:

```sh
dotnet build                                        # Debug build
dotnet run --project src/ATranslate.Presentation    # build and launch
dotnet build -c Release
```

The exe is `src/ATranslate.Presentation/bin/Debug/net8.0-windows10.0.19041.0/ATranslate.exe`. `--data-dir <folder>` replaces `%APPDATA%\ATranslate`.

On Linux, set `EnableWindowsTargeting=true` to build (use Microsoft's SDK; the Ubuntu one has no WPF). Running and testing need Windows.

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

```sh
powershell -NoProfile -File scripts/checks/test.unit.ps1
powershell -NoProfile -File scripts/checks/test.integration.ps1
powershell -NoProfile -File scripts/checks/test.e2e.ps1          # takes over keyboard, mouse and clipboard
powershell -NoProfile -File scripts/checks/test.e2e.ps1 -Live    # also calls real Google Translate
```

One test: `dotnet test --filter "FullyQualifiedName~TestName"`. CI does not run the tests.
