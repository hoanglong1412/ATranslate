# Design

## Context

- The app is an empty WPF template on .NET 8. There are no tests yet.
- The build must pass format checks and have no warnings in Debug and Release.
- Development machine: Windows 10 build 19045, with the English OCR recognizer installed.
- See `proposal.md` for motivation and `specs/` for required behavior.

### Spike result: Google endpoint (2026-12-29)

| Request | Result |
|---|---|
| `client=gtx`, POST and GET | 429, "automated queries" page |
| `client=dict-chrome-ex`, GET | 200 |
| `client=dict-chrome-ex`, POST, auto-detect, two lines | 200, line break kept |
| `client=dict-chrome-ex`, POST, 4,995 characters | 200 |

The endpoint is usable with `client=dict-chrome-ex`. It is unofficial and can stop working at any time.

## Goals / Non-Goals

**Goals:**
- MVVM and Clean Architecture, with boundaries the compiler enforces.
- Add an engine, header button, theme or UI language without changing existing behavior code.
- Unit, integration and end-to-end tests.

**Non-Goals:**
- A plugin system that loads engine DLLs at run time.
- A second UI language or a third theme in this change.

## Decisions

### 1. Four projects

```
src/
├── ATranslate.Domain/           languages, hotkeys, settings, errors
├── ATranslate.Application/      use cases and ports (interfaces)
├── ATranslate.Infrastructure/   engines, OCR, hotkeys, clipboard, JSON files
└── ATranslate.Presentation/     WPF app, builds ATranslate.exe
    ├── Views/
    ├── ViewModels/
    ├── Themes/
    ├── Resources/               UI strings and icons
    └── Config/engines.json
tests/
├── ATranslate.UnitTests/
├── ATranslate.IntegrationTests/
└── ATranslate.E2ETests/
```

```
Presentation ──> Application ──> Domain
     │                ▲
     └──> Infrastructure      (the app uses it only to wire things up)
```

- Domain and Application target `net8.0`, so they cannot use Windows or WPF.
- The other projects target `net8.0-windows10.0.19041.0` for Windows OCR. The output path changes.
- Rejected: one project with folders. Nothing would stop a view model calling Windows directly.

### 2. MVVM and wiring

- CommunityToolkit.Mvvm for observable properties and commands. Rejected: hand-written `INotifyPropertyChanged`.
- Microsoft.Extensions.DependencyInjection, wired in `App.OnStartup`. Rejected: creating services inside view models.
- Views hold only window behavior. View models never reference a view.

### 3. Translation engines

- One port, `ITranslationEngine`: text and language pair in, translation or a typed error out.
- `engines.json` ships with the app and lists each engine:

| Field | Meaning |
|---|---|
| `id` | Stable key saved in settings |
| `name` | Label in settings |
| `icon` | Icon file |
| `class_handle` | Name of the engine class that handles it |
| `enabled` | `false` shows the entry disabled |
| `options` | Values for that class, such as `url` and `client` |

- `class_handle` matches only classes registered at startup. An unknown name shows the entry disabled.
- Rejected: creating any type named in the file, which would let a config file run arbitrary code.
- Rejected: an `enum` of engines, which needs code changes to rename or enable one.
- A new engine needs one class, one registration line and one JSON entry.

### 4. Google engine

- POST with the text in the body, `client` taken from `options`. Rejected: GET, long text makes the URL too long.
- A 429 or an HTML answer becomes the "refused" error. No automatic retry.
- The language list is a JSON file inside the app. Rejected: downloading it at startup, which fails offline.
- One translation coordinator cancels the previous request and ignores late answers. Rejected: a queue.

### 5. JSON configuration

| File | Location | Written by |
|---|---|---|
| `engines.json` | next to the exe | developer |
| `settings.json` | `%APPDATA%\ATranslate\` | app |

- `settings.json` holds engine id, hotkeys, languages, theme, popup position and a format version.
- It is written to a temporary file, then swapped in, so a crash cannot leave half a file.
- A `--data-dir` argument moves both files' lookup, so tests never touch real settings.
- Rejected: the registry and .NET user settings, which are harder to read and edit by hand.

### 6. UI that is easy to extend

- **Buttons:** header buttons come from a list in the view model: icon, tooltip key, command. Rejected: fixed XAML buttons.
- **Themes:** each theme is one resource dictionary with the same keys. Views use `DynamicResource`. A test compares the keys.
- **Languages:** every UI string lives in `.resx` and is read through one localization service. English only for now.
- **Glass:** rounded, nearly opaque tint (94%) with light drawn inside the window and a shadow; no blur. Windows 10 cannot blur behind rounded corners, and the owner (on Windows 10) chose the corners. Rejected: blur behind a square window; Windows 11 backdrop, unavailable here.

### 7. Hotkeys, tray and single instance

- `RegisterHotKey` on a hidden window. Rejected: a keyboard hook, which sees every key and alarms antivirus tools.
- While a settings field waits for a key, hotkeys are unregistered, so the field can receive them.
- While settings is otherwise open, translation hotkeys stay registered and are ignored.
- Tray icon: WinForms `NotifyIcon`. Rejected: a third-party tray package.
- Single instance: a named mutex, plus a named event that asks the first instance to show itself.

### 8. Reading the selection

1. If the focused app runs as administrator and ATranslate does not, report it and stop.
2. Ask UI Automation for the selected text. This touches neither keyboard nor clipboard.
3. If unsupported: save the clipboard, send Ctrl+Insert, read, then restore the clipboard.

- Rejected: Ctrl+C, which interrupts the running program in a terminal.

### 9. Screen region and OCR

- Capture all screens first, then show the overlay, so menus stay in the picture.
- The popup is excluded from capture while it is being hidden. Rejected: waiting for it to disappear first.
- One overlay per monitor, per-monitor DPI aware, all sharing one selection in physical pixels.
- Windows OCR with the English recognizer. Rejected: Tesseract, which adds native files and size.
- The picture stays in memory only.

### 10. Tests

| Level | Covers | Tools | Runs |
|---|---|---|---|
| Unit | Domain, use cases, view models with fakes | xUnit | test script |
| Integration | JSON files, engine catalog, Google engine with a stub HTTP handler, OCR on sample images | xUnit | test script |
| E2E | the built app on txt, md, html and image samples | xUnit, FlaUI | test script |

- Scripts in `scripts/checks/`, run on demand and following `scripts/CLAUDE.md`:

| Script | Runs |
|---|---|
| `test.unit.ps1` | unit tests |
| `test.integration.ps1` | integration tests |
| `test.e2e.ps1` | E2E; with `-Live` also the live smoke test |

- Hook pipelines and `on-push.yml` run only format and build; `test.yml` runs all tests on every push.
- E2E points the Google engine `url` at a local stub server through `--data-dir`, so results are stable.
- One live smoke test calls real Google. It and E2E run only when their script asks for them.
- Rejected: all E2E against real Google, which can refuse requests or reword translations.
- Rejected: WinAppDriver, which needs a separate server and is no longer actively developed.
- The OCR test is skipped with a message on a machine without the English recognizer.

### 11. Sequence of one translation

Solid arrows are calls. Dashed arrows are returns and data binding.

```
User          IHotkey          Popup            Popup       TranslateSelection      ISelection         ITranslation       Google
              Service         Window          ViewModel           UseCase             Reader              Engine
  |              |               |                |                  |                   |                   |               |
  | 1. Alt+D     |               |                |                  |                   |                   |               |
  |------------->|               |                |                  |                   |                   |               |
  |              | 2. HotkeyPressed               |                  |                   |                   |               |
  |              |------------------------------->|                  |                   |                   |               |
  |              |               |                | 3. ExecuteAsync  |                   |                   |               |
  |              |               |                |----------------->|                   |                   |               |
  |              |               |                |                  | 4. ReadAsync      |                   |               |
  |              |               |                |                  |------------------>|                   |               |
  |              |               |                |                  | 5. text or error  |                   |               |
  |              |               |                |                  |< - - - - - - - - -|                   |               |
.. alt: no text ................................................................................................................
  |              |               |                |                  |                   |                   |               |
  |              |               |                | 6. error         |                   |                   |               |
  |              |               |                |< - - - - - - - - |                   |                   |               |
  |              |               | 7. red box     |                  |                   |                   |               |
  |              |               |< - - - - - - - |                  |                   |                   |               |
.. else: text found ............................................................................................................
  |              |               |                |                  |                   |                   |               |
  |              |               |                | 8. selected text |                   |                   |               |
  |              |               |                |< - - - - - - - - |                   |                   |               |
  |              |               | 9. input, busy |                  |                   |                   |               |
  |              |               |< - - - - - - - |                  |                   |                   |               |
  |              |               |                |                  | 10. TranslateAsync|                   |               |
  |              |               |                |                  |-------------------------------------->|               |
  |              |               |                |                  |                   |                   | 11. POST      |
  |              |               |                |                  |                   |                   |-------------->|
  |              |               |                |                  |                   |                   | 12. response  |
  |              |               |                |                  |                   |                   |< - - - - - - -|
  |              |               |                |                  | 13. text or error |                   |               |
  |              |               |                |                  |< - - - - - - - - - - - - - - - - - - -|               |
  |              |               |                | 14. result       |                   |                   |               |
  |              |               |                |< - - - - - - - - |                   |                   |               |
  |              |               | 15. output     |                  |                   |                   |               |
  |              |               |< - - - - - - - |                  |                   |                   |               |
.. end .........................................................................................................................
  |              |               |                |                  |                   |                   |               |
```

- The popup is shown at step 7 or step 9. The view model never calls the view.
- **Alt+S:** steps 4-5 become: capture the screens, user drags a region, OCR returns the text.
- **Translate button:** starts at step 3 with the text in the input box.
- **As built:** the use case returns after step 8; the view model then calls `TranslationCoordinator`, which does steps 10-14.
- **New request before step 13:** the older one is cancelled and its answer ignored.
- **No answer within 10 seconds:** step 13 returns a timeout error, shown in the red box.

## Risks / Trade-offs

| Risk | Mitigation | Check |
|---|---|---|
| Google blocks `dict-chrome-ex` too | `client` and `url` are config values; engines are replaceable | live smoke test |
| Some apps support neither UI Automation nor Ctrl+Insert | error box; add a per-app rule later | spike: Notepad, Edge, Chrome, Word, Terminal, VS Code |
| Clipboard restore loses special formats | UI Automation first, so restore is rarely needed | spike with text, image and files |
| Alt+D may not arrive over an administrator window | verify before building the message | spike |
| Text behind the window shows through the glass | tint of 94% | look at both themes over a busy background |
| Wrong region on mixed-DPI screens | physical pixels everywhere | unit test with simulated screen layouts |
| Small text is read badly | enlarge the region before OCR | sample images |
| Picture larger than 10,000 px | scale it down | unit test |

Each spike runs at the start of the slice that needs it. Its result is recorded here before that slice is built.

### Spike results (2026-12-29)

No Windows 10 desktop was available. The spikes ran on a GitHub `windows-latest` runner and under Wine.

| Spike | Result | Not verified |
|---|---|---|
| 3.2 Blur | Not tried on Windows 10: the owner chose rounded corners without blur, so the blur code was removed | Readability over a busy background on a real desktop |
| 5.1 Selection | Notepad (txt, md), Edge (html) and a WinForms editor pass; a window without a text pattern passes through Ctrl+Insert | Word, VS Code, Chrome, Windows Terminal |
| 6.1 Clipboard | Text, image and file list survive a memory-format backup and restore | GDI-handle-only formats (for example a bare metafile) are lost |
| 6.1 Administrator | The runner has no UAC split, so no non-elevated app can meet an elevated one | The administrator message on a real desktop |
| 7.1 Freeze | Screens are captured before the overlay opens; the popup is excluded and hidden first | A real open menu under Alt+S |

## Migration Plan

- The project `src/ATranslate` is renamed to `src/ATranslate.Presentation`.
- `MainWindow` and `StartupUri` are replaced by the popup and `App.OnStartup`.
- `CLAUDE.md` gets the new layout, output path and test commands.
- `scripts/README.md` describes the test scripts.
- Rollback: revert the branch. No user data exists yet.
