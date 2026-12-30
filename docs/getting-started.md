# Getting started

[Tiếng Việt](getting-started.vn.md) · [All pages](README.md)

## What you need

- Windows 10 version 2004 (build 19041) or later. Running and testing need Windows; [building also works on Linux](#build-on-linux).
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), 8.0.301 or a later 8.0 version. `global.json` refuses .NET 9 and later.
- Git, and Windows PowerShell 5.1, which ships with Windows.
- Visual Studio 2022, Rider or VS Code. Any editor works.
- For Alt+S, the English OCR recognizer. Install it in PowerShell as administrator:

```powershell
Add-WindowsCapability -Online -Name 'Language.OCR~~~en-US~0.0.1.0'
```

## First run

From the repository root:

```powershell
dotnet build
dotnet run --project src/ATranslate.Presentation -- --data-dir C:\temp\atranslate-dev
```

1. The popup opens at the bottom-right of the main screen, and an "A" appears in the tray.
2. Type `Good morning` and press **Translate**. The Vietnamese text appears below.
3. Select text in a browser and press Alt+D.
4. Press Alt+S and drag over some English text.
5. To exit, right-click the tray icon and choose **Exit**. The × button only hides the popup.

`--data-dir` keeps your development settings away from your real ones, and lets a development build run beside an installed one. Without it, the app uses `%APPDATA%\ATranslate`. Two running copies still compete for the same hotkeys.

The first build also turns on the Git hook that checks each commit. See [Checks](development.md#checks).

## Debug

- Set `ATranslate.Presentation` as the startup project and press F5. Put `--data-dir <folder>` in the debug arguments.
- The program starts in `App.OnStartup` (`App.xaml.cs`). There is no `StartupUri` and no `Main` in the source.
- Good first breakpoints: `PopupViewModel.TranslateAsync` for any translation, and `HotkeyController.OnPressed` for a hotkey.
- When a breakpoint stops Alt+D, the debugger takes the focus and `SelectionReader` then looks at the wrong window. Break after `ReadAsync` returns.
- To see errors without Google, point the app at a local server; see [Configuration](configuration.md#example-use-a-local-server).

The built program is `src/ATranslate.Presentation/bin/Debug/net8.0-windows10.0.19041.0/ATranslate.exe`.

## Build on Linux

```sh
dotnet build -p:EnableWindowsTargeting=true
```

Use Microsoft's SDK: the one from Ubuntu has no WPF. The Git hook needs `powershell.exe`, so it cannot run; check the format yourself with `dotnet format --verify-no-changes`. You can try the app in a limited way [under Wine](testing.md#try-the-app-under-wine).

## Common problems

| Problem | Cause and solution |
|---|---|
| The build says `ATranslate.exe` is in use | The app is still running in the tray. Exit it from the tray menu |
| Starting the app only shows the old popup | One copy per data folder is allowed. Exit the first one, or use another `--data-dir` |
| `dotnet` finds no compatible SDK | Install a .NET 8 SDK, 8.0.301 or later |
| Scripts are blocked by the execution policy | `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned` |
| A notification says a hotkey could not be registered | Another program, perhaps another ATranslate, holds it |
| Alt+S asks for the English language pack | Install the recognizer as shown above |
| "Google refused the request" | Too many requests. Wait, or use a local server |
| The build works, but a commit or CI fails on a warning | `dotnet build` accepts warnings, the [checks](development.md#checks) do not |
