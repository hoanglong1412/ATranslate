# ATranslate

A Windows tray app that translates text with a hotkey.

| Hotkey | Action |
|---|---|
| Alt+D | Translate the text selected in any app |
| Alt+S | Drag a screen region, read it with OCR and translate it |
| Alt+Q | Turn the app on or off |

Alt+S cannot capture an open menu, because Alt closes it. Choose a Ctrl+Shift hotkey in settings if you need that.

You can also type into the popup and press Translate. Hotkeys can be changed in settings. The default direction is English to Vietnamese.

## Run

Needs Windows 10 (2004 or later), the .NET 8 SDK and, for Alt+S, the English language pack.

```powershell
dotnet run --project src/ATranslate.Presentation
```

Selected, typed and recognized text is sent to Google Translate through an unofficial endpoint that can stop working at any time.
