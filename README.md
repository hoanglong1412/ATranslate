# ATranslate

A Windows tray app that translates text you type, text you select in another app, or text on your screen.

[Tiếng Việt](README.vn.md) · [Developer documentation](docs/README.md)

![The popup with a translation](docs/images/popup.png)

## Contents

- [Install and run](#install-and-run)
- [Hotkeys](#hotkeys)
- [Translate typed text](#translate-typed-text)
- [Translate selected text](#translate-selected-text)
- [Translate text on the screen](#translate-text-on-the-screen)
- [The popup](#the-popup)
- [Tray icon](#tray-icon)
- [Settings](#settings)
- [Troubleshooting](#troubleshooting)
- [Privacy](#privacy)

## Install and run

You need:

- Windows 10 (version 2004) or later
- the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- for screen translation, the English OCR recognizer

```powershell
dotnet run --project src/ATranslate.Presentation
```

If screen translation says that the recognizer is missing, add the English language pack in Windows settings, or run this in PowerShell as administrator:

```powershell
Add-WindowsCapability -Online -Name 'Language.OCR~~~en-US~0.0.1.0'
```

## Hotkeys

| Hotkey | Action |
|---|---|
| Alt+D | Translate the text selected in any app |
| Alt+S | Drag a screen region and translate the text in it |
| Alt+Q | Turn the app on or off |

The default direction is English to Vietnamese.

## Translate typed text

1. Type or paste into the top box.
2. Pick the source and target languages.
3. Press **Translate** or Ctrl+Enter. The translation appears in the bottom box.

The swap button (⇄) exchanges the two languages, moves the translation into the input box and translates it at once. It is disabled while the source is **Auto-detect**, while translating and while the app is inactive.

![Typing, translating and swapping the languages](docs/images/translate.gif)

## Translate selected text

1. Select text in another app.
2. Press **Alt+D**.

The popup comes to the front with the text and its translation.

![Selecting text in an editor and translating it with the hotkey](docs/images/selection.gif)

Your clipboard is put back if the app has to use it. Text in an app that runs as administrator cannot be read.

## Translate text on the screen

1. Press **Alt+S**, or the region button next to the target language.
2. The screen freezes and dims. Drag over the text.
3. Release the mouse button. The text is read and translated.

Press **Esc** or right-click to cancel.

![Dragging a rectangle over text on the screen](docs/images/region.gif)

- Only English text (Latin letters) is recognized.
- Alt+S cannot capture an open menu, because Alt closes it. Choose a Ctrl+Shift hotkey in settings if you need that.

## The popup

| Control | What it does |
|---|---|
| Active switch | Turns the app on or off, like Alt+Q |
| Pin | Keeps the popup above other windows until you exit |
| Sun or moon | Switches between the dark and light themes |
| Sliders | Opens the settings |
| × | Hides the popup to the tray; the app keeps running |
| Copy buttons | Copy the text of that box |

Drag the title bar to move the popup; it opens at the same place next time. Drag an edge to resize it.

![The light theme](docs/images/light.png)

While the app is off, only Alt+Q works and the Translate and region buttons are disabled.

## Tray icon

The icon is the ATranslate "A": coloured while the app is on and grey while it is off, with a variant for a dark and for a light taskbar. Double-click it to show the popup. Right-click it for **Show** and **Exit**. Starting the app again also shows the popup.

## Settings

![The settings screen](docs/images/settings.png)

- **Translation engine:** only Google Translate works for now.
- **Hotkeys:** click a field, then press the new combination. It needs Ctrl, Alt or Win. Press Esc to cancel.
- **Restore default hotkeys** brings back Alt+Q, Alt+D and Alt+S.

Settings are kept in `%APPDATA%\ATranslate\settings.json`. To use another folder, start the app with `--data-dir <folder>`.

## Troubleshooting

Errors appear in a red box above the translation. **Try again** translates the input once more.

![An error with the Try again button](docs/images/error.png)

| Message or problem | What to do |
|---|---|
| Google refused the request | Wait a while, then try again |
| The translation service cannot be reached, or the request timed out | Check your internet connection; a request is given 10 seconds |
| The text is too long | Translate at most 5000 characters at a time |
| No selected text was found | Select the text again before pressing Alt+D |
| A hotkey does nothing, and a notification names it | Another app holds it; choose another in settings |
| A hotkey does nothing | Check that the app is on and the settings screen is closed |

## Privacy

Selected, typed and recognized text is sent to Google Translate through an unofficial endpoint that can stop working at any time. Screen pictures stay in memory and are not sent or saved.
