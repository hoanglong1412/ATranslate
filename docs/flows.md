# Flows

[Tiếng Việt](flows.vn.md) · [All pages](README.md)

What happens in the code when the user does something. The rules behind each flow are in `features/`.

## Startup

```mermaid
sequenceDiagram
    participant W as Windows
    participant App
    participant S as SingleInstance
    participant C as Composition
    participant H as HotkeyController
    participant P as PopupWindow
    W->>App: OnStartup(args)
    App->>S: is this the first copy for the data folder?
    alt another copy is running
        App->>S: AskFirstToShow
        Note over App: exits, the first copy shows its popup
    else first copy
        App->>C: Create(data folder)
        App->>App: apply the saved theme, create the tray icon
        App->>S: Listen for later copies
        App->>H: Start: register the hotkeys
        App->>P: Reveal
    end
```

If a hotkey cannot be registered, the tray shows a notification and startup goes on.

## Translate typed text

```mermaid
sequenceDiagram
    actor U as User
    participant VM as PopupViewModel
    participant TC as TranslationCoordinator
    participant EC as EngineCatalog
    participant E as GoogleTranslateEngine
    U->>VM: Translate or Ctrl+Enter
    Note over VM: an empty input stops here
    VM->>VM: clear the error, IsBusy = true
    VM->>TC: TranslateAsync(text, languages)
    TC->>TC: cancel the running request, check the length
    TC->>EC: Current
    EC-->>TC: engine
    TC->>E: TranslateAsync(text, languages, token)
    E-->>TC: translation or AppError
    TC-->>VM: outcome, or null if replaced
    VM-->>U: output text or red error box
```

`null` means a newer request took over. The older one must then change nothing, not even `IsBusy`.

## Alt+D: translate a selection

```mermaid
sequenceDiagram
    actor U as User
    participant G as GlobalHotkeyService
    participant H as HotkeyController
    participant VM as PopupViewModel
    participant UC as TranslateSelectionUseCase
    participant R as SelectionReader
    participant App
    U->>G: Alt+D in another app
    G->>H: Pressed(TranslateSelection)
    Note over H: ignored while settings is open
    H->>VM: TranslateSelectionRequested
    VM->>UC: ReadAsync
    UC->>R: ReadAsync
    alt focused app runs as administrator
        R-->>VM: SourceAppIsAdministrator
    else UI Automation knows the selection
        R-->>VM: text or NoSelectedText
    else
        R->>R: save clipboard, send Ctrl+Insert, read, restore
        R-->>VM: text or error
    end
    alt text
        VM->>VM: fill the input box
        VM->>App: ShowRequested
        VM->>VM: translate as typed text
    else error
        VM->>VM: show the error, keep both boxes
        VM->>App: ShowRequested
    end
```

The popup appears only after the selection is read. Showing it earlier would take the focus from the app that holds the selection.

## Alt+S: translate a region

```mermaid
sequenceDiagram
    actor U as User
    participant VM as PopupViewModel
    participant R as ScreenRegionReader
    participant O as RegionOverlayWindow (one per screen)
    participant OCR as WindowsOcr
    U->>VM: Alt+S or the region button
    VM->>R: ReadAsync, through TranslateRegionUseCase
    R->>R: hide the popup, capture all screens
    R->>O: open with the frozen picture
    U->>O: drag a rectangle
    alt Esc, right click, plain click or app turned off
        O-->>R: null
        R->>R: show the popup again if it was visible
        R-->>VM: Cancelled: nothing changes
    else rectangle
        O-->>R: area in physical pixels
        R->>OCR: the cropped picture
        OCR-->>VM: text or error
        Note over VM: continues as for Alt+D
    end
```

The picture is taken before the overlays open, so what the user sees is what will be read.

## Active and inactive

```mermaid
stateDiagram-v2
    [*] --> Active: start
    Active --> Inactive: Alt+Q or the switch
    Inactive --> Active: Alt+Q or the switch
    state Active {
        [*] --> Ready
        Ready --> SettingsOpen: open settings
        SettingsOpen --> Ready: close settings
        SettingsOpen --> WaitingForKeys: click a hotkey field
        WaitingForKeys --> SettingsOpen: keys pressed, Esc or focus lost
    }
```

| State | Registered hotkeys | Translation hotkeys |
|---|---|---|
| Ready | All three | Work |
| Settings open | All three | Received and ignored |
| Waiting for keys | None | Go to the hotkey field |
| Inactive | Only the toggle | Go to other apps |

Settings can also be opened while the app is inactive; then only the toggle is registered.

## Two requests at once

```mermaid
sequenceDiagram
    participant VM as PopupViewModel
    participant TC as TranslationCoordinator
    participant E as Engine
    VM->>TC: request A
    TC->>E: A
    VM->>TC: request B
    TC--xE: cancel A
    TC->>E: B
    TC-->>VM: A = null, ignored
    E-->>TC: answer B
    TC-->>VM: B, shown
```

A capture that ends without text is not a request, so it leaves a running translation alone.
