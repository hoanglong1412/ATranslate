# Settings

[Tiếng Việt](settings.vn.md) · [All pages](../README.md)

The settings screen chooses the engine and the hotkeys. This page also lists what the app remembers.

![The settings screen](../images/settings.png)

## Rules

### The screen

- It has two sections: engine and hotkeys. There is no Save button; every change takes effect and is saved at once.
- While it is open, the popup cannot be used and no translation can be started.
- It uses the theme of the popup.

### Engine

- Every entry of `engines.json` is listed. Entries that cannot be used are disabled and marked **Not available yet**.
- Only Google Translate can be selected now. GPT, Local AI and Gemini are placeholders.
- If the saved engine is unknown or disabled, the first usable one is used.

### Changing a hotkey

- Click a field, then press the new combination. It is in effect at once.
- Current hotkeys are taken as input meanwhile and run no action.
- Esc alone, or leaving the window, keeps the previous hotkey.
- A combination without Ctrl, Alt or Win is refused: "A hotkey must include Ctrl, Alt or Win."
- A combination used by another ATranslate action is refused, and the message names that action.
- After a refusal the field stops waiting. Click it again to retry.
- A translation hotkey changed while the app is inactive works once it is active.
- **Restore default hotkeys** brings back all three [defaults](hotkeys.md#default-hotkeys) at once.

### What is remembered

| Kept after a restart | Not kept |
|---|---|
| Engine, hotkeys, languages, theme, popup position | Pin, active state, popup size, text in the boxes |

- If the file is missing, damaged or of another version, the app starts with the defaults.
- If a change cannot be written, the app keeps using it but does not tell the user. It is lost at exit.

[Configuration](../configuration.md#settingsjson) describes the file.

## Easy to get wrong

- With Alt held down, WPF reports `Key.System` and puts the real key in `SystemKey`.
- `SettingsWindow` stops waiting for keys when it loses the focus or closes. Without that, the hotkeys would stay released.
- Change settings only through `SettingsSession.Update`, which also saves them.

## Code and tests

| Code | Tests |
|---|---|
| `SettingsViewModel`, `SettingsWindow` | `SettingsViewModelTests`, `SettingsTests` |
| `SettingsSession`, `JsonSettingsStore` | `SettingsStoreTests`, `StateTests` |
| `EngineCatalog` | `CatalogTests` |
