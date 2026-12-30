# Architecture

[Tiếng Việt](architecture.vn.md) · [All pages](README.md)

ATranslate follows Clean Architecture: the rules of the app do not know about Windows, WPF or Google. The compiler enforces it, because each layer is a project.

## Projects

```mermaid
flowchart TD
    P["<b>Presentation</b><br/>WPF windows, view models, tray<br/>builds ATranslate.exe"]
    I["<b>Infrastructure</b><br/>Google, OCR, hotkeys,<br/>clipboard, files"]
    A["<b>Application</b><br/>use cases and ports"]
    D["<b>Domain</b><br/>plain data and rules"]
    P --> A
    P --> D
    P -->|"only to wire things up"| I
    I --> A
    I --> D
    A --> D
```

An arrow means "refers to". `ArchitectureTests` fails if a project gets another reference.

| Project | Target | Put here |
|---|---|---|
| `ATranslate.Domain` | `net8.0` | Data and rules that need nothing else: hotkeys, languages, settings, errors, screen geometry |
| `ATranslate.Application` | `net8.0` | What the app does, and the interfaces (ports) it needs for that |
| `ATranslate.Infrastructure` | Windows | Everything that talks to Windows, the network or the disk |
| `ATranslate.Presentation` | Windows | Everything the user sees |

`net8.0` has no Windows API, so Domain and Application cannot use one by accident. That also lets unit tests replace every port with a fake.

## Ports

All are in `Application/Ports.cs`.

| Port | Implemented by | Does |
|---|---|---|
| `ITranslationEngine` | `GoogleTranslateEngine` | Translates one text |
| `ITranslationEngineSource` | `EngineCatalog` | Gives the engine in use |
| `ITranslationEngineList` | `EngineCatalog` | Lists the engines for the settings screen |
| `ISelectionReader` | `SelectionReader` | Reads the text selected in the focused app |
| `IScreenTextReader` | `ScreenRegionReader` | Lets the user pick a region and reads it |
| `IOcrEngine` | `WindowsOcr` | Reads the text in a picture |
| `ISettingsStore` | `JsonSettingsStore` | Loads and saves the settings |
| `IHotkeyService` | `GlobalHotkeyService` | Registers global hotkeys |

`ScreenRegionReader` is in Presentation, not Infrastructure, because it opens windows. `IElevationDetector` is internal to the way Infrastructure reads a selection, so it is defined there.

## Where things are

Paths are under `src/`.

### Domain

| File | Holds |
|---|---|
| `Errors.cs` | `AppError`, `TextCapture`, `TranslationOutcome` |
| `Hotkeys.cs` | `Hotkey`, `HotkeyAction`, `DefaultHotkeys` |
| `Languages.cs` | `Language`, `LanguagePair` |
| `Settings.cs` | `AppSettings`, `AppTheme` |
| `Screens.cs` | `PixelRect`, scaling for the overlays, popup placement |

### Application

| File | Holds |
|---|---|
| `HotkeyController.cs` | The active state, and which hotkeys are registered |
| `TranslationCoordinator.cs` | One translation at a time, the timeout and the length limit |
| `UseCases.cs` | Get text from a selection or a region. They do not translate |
| `SettingsSession.cs` | The settings in memory; each change is saved at once |

### Infrastructure

| File | Holds |
|---|---|
| `Engines/EngineCatalog.cs` | Reads `engines.json` and creates the chosen engine |
| `Engines/GoogleTranslateEngine.cs` | The HTTP request and reading its answer |
| `Engines/LanguageCatalog.cs`, `languages.json` | The language list, built into the program |
| `Ocr/WindowsOcr.cs` | Windows OCR |
| `Windows/SelectionReader.cs` | UI Automation, then Ctrl+Insert |
| `Windows/ClipboardSnapshot.cs` | Saves and restores the clipboard |
| `Windows/ElevationDetector.cs` | Finds out whether the focused app runs as administrator |
| `Windows/GlobalHotkeyService.cs` | Win32 `RegisterHotKey` |
| `JsonSettingsStore.cs` | `settings.json` |

### Presentation

| File | Holds |
|---|---|
| `App.xaml.cs` | Startup, exit, and the links between tray, popup and settings |
| `Composition.cs` | All dependency injection |
| `ViewModels/` | State and commands of the popup and the settings screen |
| `Views/` | Windows: layout, position, dragging, key capture |
| `Services/ScreenRegionReader.cs` | Screen capture and the overlays |
| `Services/TrayIcon.cs` | Tray icon, its menu and notifications |
| `Services/TypeAheadKeys.cs` | Keeps UniKey away from the language lists |
| `Services/SingleInstance.cs` | One running copy per data folder |
| `Services/ThemeService.cs`, `Themes/` | The two themes and the control styles |
| `Services/Strings.cs`, `Resources/Strings.resx` | Every text the user sees |
| `Resources/Icons.xaml`, `Resources/AppIcons/` | Line icons; program and tray icons |
| `Config/engines.json` | The engine list, copied beside the program |

## How the parts are connected

- **`Composition.cs` is the only place that links a port to its class.** To replace an implementation, change that line.
- Nearly everything is a singleton. `SettingsWindow` and `SettingsViewModel` are transient: each opening gets new ones.
- **MVVM:** a view binds to its view model. A view model never refers to a view; it raises an event such as `ShowRequested`, and `App` shows the window.
- **Errors are values.** Code that can fail in an expected way returns an `AppError` inside a `TextCapture` or `TranslationOutcome`. Exceptions are caught where they arise, in Infrastructure or `ScreenRegionReader`. Only cancellation throws.

## Threads

- `GlobalHotkeyService`, `SelectionReader`, the clipboard and all windows belong to the UI thread.
- UI Automation calls run on a background thread, because they block while the other app answers.
- `SingleInstance` calls back on a pool thread, so `App` returns to the UI thread through the `Dispatcher`.
- There are no locks: `HotkeyController`, `TranslationCoordinator` and the view models are used from the UI thread only.

## Coordinates

Screen positions are in **physical pixels** of the whole desktop and can be negative on a screen left of or above the main one. WPF uses units of 1/96 inch. Convert only at the edge, with `ScreenMapping`.
