# Popup, themes and tray

[Tiếng Việt](popup.vn.md) · [All pages](../README.md)

The popup is the main window. It shows the source text, the translation and every control. The tray icon keeps the app reachable while the popup is hidden.

## Parts

![The popup with numbered parts](../images/popup-parts.png)

| No. | Part | Does | Automation id |
|---|---|---|---|
| 1 | Title bar | Drag it to move the popup | |
| 2 | Active switch and state | Turns the app on or off, like Alt+Q | `ActiveSwitch`, `StateText` |
| 3 | Pin | Keeps the popup above other windows | `PinButton` |
| 4 | Theme | Switches between dark and light | `ThemeButton` |
| 5 | Settings | Opens the [settings screen](settings.md) | `SettingsButton` |
| 6 | Close | Hides the popup to the tray | `CloseButton` |
| 7 | Input box | Text to translate | `InputBox` |
| 8 | Copy source | Copies the input | `CopySourceButton` |
| 9 | Source language | Any language, or auto-detect | `SourceCombo` |
| 10 | Swap | Exchanges the languages | `SwapButton` |
| 11 | Target language | Any language | `TargetCombo` |
| 12 | Region | Starts [region selection](screen-ocr.md), like Alt+S | `RegionButton` |
| 13 | Translate | Translates the input; shows a spinner while busy | `TranslateButton` |
| 14 | Output box | The translation; it can be edited | `OutputBox` |
| 15 | Copy translation | Copies the output | `CopyTranslationButton` |

The error box (`ErrorText`, `RetryButton`) appears above the output box:

![An error with the Try again button](../images/error.png)

## Rules

### Showing, hiding and position

- The popup opens at startup with empty boxes. Each empty box shows a placeholder.
- It opens where the user last left it, or else at the bottom-right of the primary screen without covering the taskbar. The mouse position never matters.
- The position is saved only after the user moves the popup, or resizes it by its top or left edge.
- If the saved position can no longer be reached, for example because a screen was removed, the default position is used.
- The popup opens at 480 × 440 and cannot be smaller than 440 × 360. These are the sizes of the visible panel; the window is 32 units larger because of its shadow.
- Close hides the popup. The app and its hotkeys keep running. Only **Exit** in the tray menu ends the app.
- A translation started by a hotkey brings the popup in front of other windows, with its result or error.

### Text boxes

- Both boxes can be edited, selected, copied and scrolled.
- Ctrl+Enter in the input box does the same as **Translate** and adds no line. Enter alone adds a line.
- Translating an empty input does nothing and shows no error. Text of only spaces counts as empty.
- Emptying the input clears the output and the error, and drops the running translation.
- A copy button is disabled while its box is empty. After a click it shows **Copied**, or **Copy failed**, for 1.5 seconds.

### Swap

- It exchanges the two languages. If there is a translation, that moves to the input box and is translated at once.
- With an empty output only the languages change, so typed text is not lost.
- It is disabled when the source is auto-detect, while translating and while the app is inactive.

### Progress and errors

- While translating, a spinner turns on the Translate button and the old translation is dimmed. No "Translating..." text is shown.
- An error appears in the red box and stays while the user edits the input. It goes when the next translation starts or the input is emptied.
- **Try again** translates the current input again. It appears only when that can help: for translation errors except a too long text. Errors of a selection or region have no such button.

### Pin, theme and state

- Pin lasts until the app exits. It is off at every start.
- The dark theme is the default. A switch takes effect at once, also for the settings screen, and is saved.
- The title bar and the tray icon show a change of the active state at once. While inactive, Translate, Region, Swap and Try again are disabled.

![The light theme](../images/light.png)

### Tray

- The icon is coloured while active and grey while inactive. There is one pair for a dark and one for a light taskbar, and it follows Windows when that changes.
- Double-click or **Show** brings the popup to the front. **Exit** ends the app, removes the icon and releases the hotkeys.

### One copy

- Only one copy runs per data folder. Starting a second one shows the popup of the first and creates no second tray icon.

## Easy to get wrong

- **Typing in a language list with UniKey.** Vietnamese typing tools would turn "ger" into "gẻ". While a list has the focus, `TypeAheadKeys` takes the letters first. It installs a keyboard hook only for that time and only handles keys meant for ATranslate.
- The lists need `TextSearch.TextPath`, because they use an item template. Without it, typing finds nothing.
- `Reveal` uses `SetCurrentValue` for `Topmost`. A normal assignment would remove the binding to the pin.
- While dragging, the window is made not resizable, or Windows would snap or maximize it.

## Code and tests

| Code | Tests |
|---|---|
| `PopupViewModel`, `HeaderButton`, `PopupWindow`, `CopyButton` | `PopupViewModelTests`, `ControlTests`, `TranslationTests` |
| `PopupPlacement` in `Screens.cs` | `GeometryTests`, `StateTests` |
| `TrayIcon`, `SingleInstance`, `ThemeService`, `TypeAheadKeys` | `StateTests` (second start); `ArchitectureTests` (theme keys). The tray and the typing hook have no automated test |
