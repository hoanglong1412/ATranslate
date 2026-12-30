# Overview

[Tiếng Việt](overview.vn.md) · [All pages](README.md)

ATranslate is a Windows tray app for people who read foreign text all day and do not want to leave the app they are in. One hotkey translates it, wherever it is.

![The popup with a translation](images/popup.png)

## Three ways to translate

| Source of the text | How | Details |
|---|---|---|
| Typed or pasted | Type in the popup, press **Translate** or Ctrl+Enter | [Translation](features/translation.md) |
| Selected in another app | Alt+D | [Selection](features/selection.md) |
| Visible on the screen, for example in a picture | Alt+S, then drag a rectangle | [Screen OCR](features/screen-ocr.md) |

All three end in the same popup and use the same translation engine.

## Technology

| Part | Choice |
|---|---|
| Platform | .NET 8, C#, Windows 10 version 2004 (build 19041) or later |
| User interface | WPF, with CommunityToolkit.Mvvm; WinForms only for the tray icon and the screen list |
| Wiring | Microsoft.Extensions.DependencyInjection |
| Reading text | UI Automation, the clipboard and Windows OCR |
| Translation | An unofficial Google Translate endpoint that needs no key |
| Tests | xUnit and FlaUI |

[Decisions](decisions.md) explains the choices.

## Out of scope for now

- Engines other than Google. GPT, Local AI and Gemini are listed in the settings but disabled.
- Reading text that is not in Latin letters from the screen.
- A user interface in another language than English.
- Plugins loaded while the app runs.

## Known limits

- The Google endpoint is unofficial. It can refuse requests or stop working at any time.
- With the default Alt+S, an open menu cannot be captured: Windows closes it when Alt goes down. A Ctrl+Shift hotkey avoids that.
- Text in an app that runs as administrator can be read only if ATranslate also runs as administrator.
- Some behaviour has never been checked on a real desktop; see [Testing: not verified](testing.md#not-verified).

## Privacy

- Typed, selected and recognized text is sent to the chosen engine and nowhere else.
- Screen pictures stay in memory. They are never saved or sent.
- Do not log or store any of these. The app has no log file.

## Vocabulary

| Term | Meaning |
|---|---|
| Popup | The main window, `PopupWindow` |
| Active / inactive | The on/off state of the app, switched with Alt+Q |
| Selection | Text marked in another app |
| Region | The rectangle the user drags on the screen |
| Overlay | The dimmed window that covers one screen while a region is chosen |
| Capture | Getting text from a selection or a region. Its result is a `TextCapture`: text, an error or cancelled |
| Engine | A translation service behind `ITranslationEngine` |
| Coordinator | `TranslationCoordinator`, which runs one translation at a time |
| Port | An interface in the Application project that another project implements |
| OCR | Recognizing text in a picture |
| Physical pixels | Real screen pixels, before Windows display scaling |
