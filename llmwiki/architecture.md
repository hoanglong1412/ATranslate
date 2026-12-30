# Architecture

Dependencies point inwards: Presentation → Infrastructure → Application → Domain. `ArchitectureTests` compares each `.csproj` against this list.

## Where things are

Paths are under `src/`.

### ATranslate.Domain (`net8.0`, pure)

| File | Holds |
|---|---|
| `Errors.cs` | `AppError`, `TextCapture` (text, error or cancelled), `TranslationOutcome` |
| `Hotkeys.cs` | `Hotkey` (Win32 modifiers and virtual key), validity, display name, `DefaultHotkeys` |
| `Languages.cs` | `Language`, `LanguagePair`, codes `auto`, `en`, `vi` |
| `Settings.cs` | `AppSettings` (everything that survives a restart), `AppTheme` |
| `Screens.cs` | `PixelRect`, DPI mapping for overlays, popup placement |

### ATranslate.Application (`net8.0`)

| File | Holds |
|---|---|
| `Ports.cs` | Every interface that Infrastructure or Presentation implements |
| `HotkeyController.cs` | Active state and which hotkeys are registered |
| `TranslationCoordinator.cs` | One translation at a time, 10 s timeout, 5000 character limit |
| `UseCases.cs` | Get text from the selection or a screen region. They do not translate |
| `SettingsSession.cs` | Settings in memory; each change is saved at once |

### ATranslate.Infrastructure (Windows)

| File | Holds |
|---|---|
| `Engines/EngineCatalog.cs` | Reads `engines.json` and creates the selected engine |
| `Engines/GoogleTranslateEngine.cs` | HTTP call and answer parsing |
| `Engines/languages.json` | Bundled language list (embedded resource) |
| `Ocr/WindowsOcr.cs` | Windows OCR, `en-US` recognizer only |
| `Windows/SelectionReader.cs` | UI Automation first, then Ctrl+Insert with the clipboard restored |
| `Windows/GlobalHotkeyService.cs` | `RegisterHotKey` |
| `JsonSettingsStore.cs` | `settings.json`, written to a temporary file and moved |

### ATranslate.Presentation (WPF, `ATranslate.exe`, namespace `ATranslate`)

| File | Holds |
|---|---|
| `Composition.cs` | All dependency injection |
| `App.xaml.cs` | Startup, single instance, tray, popup and settings wiring |
| `ViewModels/PopupViewModel.cs` | Popup commands, busy and error state |
| `ViewModels/SettingsViewModel.cs` | Engine choice and hotkey capture |
| `Views/PopupWindow.xaml(.cs)` | Popup layout, position, dragging, hide to tray |
| `Views/SettingsWindow.xaml(.cs)` | Settings layout, key capture |
| `Views/RegionOverlayWindow.xaml(.cs)` | Drag rectangle over a frozen screen, one window per screen |
| `Views/CopyButton.cs` | Copy button used by both text boxes |
| `Services/ScreenRegionReader.cs` | Screen capture, overlays, OCR. It implements `IScreenTextReader` here because it needs windows |
| `Services/` (other) | Tray icon, theme, strings, converters, single instance, Win32 window calls |
| `Themes/Controls.xaml`, `Dark.xaml`, `Light.xaml` | Styles; one colour dictionary per theme |
| `Resources/Icons.xaml`, `Strings.resx` | Line icons and all UI text |
| `Resources/AppIcons/` | The exe icon and the tray icons, one per taskbar theme and state |
| `Config/engines.json` | Engine list, copied beside the exe |

## Flows

**Typed text:** `TranslateCommand` → `TranslationCoordinator` → `EngineCatalog.Current` → `OutputText` or `ErrorMessage`.

**Alt+D:** `GlobalHotkeyService` → `HotkeyController` → `PopupViewModel.TranslateSelectionAsync` → `TranslateSelectionUseCase` → `SelectionReader` → fill input, show popup, translate.

**Alt+S or the region button:** the same, through `TranslateRegionUseCase` → `ScreenRegionReader` → `WindowsOcr`.

## Data folder

`%APPDATA%\ATranslate`, or the folder given with `--data-dir`. It holds `settings.json` and, optionally, an `engines.json` that replaces the one beside the exe. Instances are counted per data folder.
