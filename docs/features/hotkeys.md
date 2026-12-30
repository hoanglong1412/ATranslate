# Hotkeys and the active state

[Tiếng Việt](hotkeys.vn.md) · [All pages](../README.md)

Three global hotkeys work while another app has the focus. The active state decides whether ATranslate listens to them.

## Default hotkeys

| Hotkey | Action | `HotkeyAction` |
|---|---|---|
| Alt+Q | Turn the app on or off | `ToggleActive` |
| Alt+D | [Translate the selection](selection.md) | `TranslateSelection` |
| Alt+S | [Translate a screen region](screen-ocr.md) | `SelectRegion` |

The user can change them in the [settings](settings.md).

## Rules

- When ATranslate takes a hotkey, the other app does not receive it.
- A hotkey must contain Ctrl, Alt or Win, and one key that is not a modifier. F8 or Shift+D is refused.
- Holding the keys down fires once.

### Active and inactive

- The app is active at every start. The state is not saved.
- The toggle hotkey and the switch in the title bar work in both states.
- While inactive, only the toggle stays registered. The other two are released, so other apps can use them.
- Turning the app off cancels a region selection. A translation that is already running still finishes and shows its result.

### Settings

- While the settings screen is open, the translation hotkeys do nothing.
- While a hotkey field waits for keys, all hotkeys are released so that the field can receive them.

[Flows](../flows.md#active-and-inactive) shows these states in a diagram.

### A hotkey that cannot be registered

- This happens when another app already holds it. It can occur at startup, when the app is turned on and after a change in the settings.
- A tray notification names the hotkey. The app keeps the chosen key, and the other hotkeys work.
- Registration is tried again when the app is turned on or a hotkey is changed.

## Easy to get wrong

- Windows closes an open menu when Alt goes down, before the hotkey arrives. So Alt+S cannot capture a menu; Ctrl+Shift+S can.
- `HotkeyModifiers` has the values of the Win32 `MOD_*` flags, and `Hotkey.Key` is a Win32 virtual-key code. Do not renumber them.
- `RegisterHotKey` belongs to the thread that calls it. Use `GlobalHotkeyService` on the UI thread.

## Code and tests

| Code | Tests |
|---|---|
| `Hotkey`, `DefaultHotkeys` in `Hotkeys.cs` | `HotkeyTests` |
| `HotkeyController` | `HotkeyTests`, `SettingsViewModelTests` |
| `GlobalHotkeyService` | `StateTests` |
