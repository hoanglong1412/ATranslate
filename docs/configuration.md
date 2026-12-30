# Configuration

[Tiếng Việt](configuration.vn.md) · [All pages](README.md)

ATranslate has two JSON files and one command line argument. It uses no registry keys or environment variables of its own.

| File | Written by | Where |
|---|---|---|
| `settings.json` | The app | The data folder |
| `engines.json` | Developers | Beside the program; a copy in the data folder replaces it |

## The data folder

`%APPDATA%\ATranslate` by default. `--data-dir <folder>` replaces it:

```powershell
ATranslate.exe --data-dir C:\temp\atranslate-dev
```

Each data folder has its own settings and its own single copy of the app. Tests use this to stay away from real settings.

## engines.json

The source is `src/ATranslate.Presentation/Config/engines.json`. It is read once, at startup.

| Field | Meaning |
|---|---|
| `id` | Stable key, saved in the settings. Do not change it later |
| `name` | Text on the settings screen |
| `icon` | Key of a drawing in `Resources/Icons.xaml` |
| `class_handle` | Name under which the engine class is registered in `Composition.cs` |
| `enabled` | `false` shows the entry disabled |
| `options` | Text values for the engine class |

Google uses the options `url` and `client`.

- An entry whose `class_handle` is not registered is disabled, even with `"enabled": true`. The file can never make the app create another class.
- If the file is missing or damaged, no engine can be used and every translation reports that the service cannot be reached.
- A copy in the data folder replaces the whole list; the two are not merged.
- Comments and trailing commas are allowed.

### Example: use a local server

Put this `engines.json` in the data folder and start the app again. The server must answer as described in [Translation](features/translation.md#the-google-engine).

```json
[
  {
    "id": "google",
    "name": "Local stub",
    "icon": "IconGoogle",
    "class_handle": "GoogleTranslateEngine",
    "enabled": true,
    "options": { "url": "http://localhost:5005/t", "client": "test" }
  }
]
```

## settings.json

The app writes the whole file after each change. Exit the app before you edit it.

```json
{
  "Version": 1,
  "EngineId": "google",
  "ToggleHotkey": { "Modifiers": "Alt", "Key": 81 },
  "SelectionHotkey": { "Modifiers": "Alt", "Key": 68 },
  "RegionHotkey": { "Modifiers": "Control, Shift", "Key": 83 },
  "SourceLanguage": "en",
  "TargetLanguage": "vi",
  "Theme": "Dark",
  "PopupPosition": { "X": 1400, "Y": 560 }
}
```

| Field | Values |
|---|---|
| `Version` | Format of the file, now 1 |
| `EngineId` | An `id` from `engines.json` |
| `...Hotkey` | `Modifiers`: `Alt`, `Control`, `Shift`, `Win`, separated by commas. `Key`: a Win32 virtual-key code |
| `SourceLanguage` | A code from `languages.json`, or `auto` |
| `TargetLanguage` | A code from `languages.json` |
| `Theme` | `Dark` or `Light` |
| `PopupPosition` | Top-left corner in physical pixels, or `null` for the default place |

### When the file is wrong

| Problem | Result |
|---|---|
| Missing, not valid JSON, or a value of the wrong type or an unknown name | All defaults |
| `Version` differs from the app's | All defaults |
| A field is missing, or a hotkey is not valid | Only that field gets its default |
| Unknown language or engine | A default or usable one is used |

The file is written to `settings.json.tmp` and then moved, so a crash cannot leave half a file.
