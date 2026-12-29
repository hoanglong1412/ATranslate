# Proposal

## Why

- Reading foreign text today means copying it, opening a browser and pasting into a translation page.
- Text inside an image cannot be copied.
- ATranslate (still an empty WPF shell) needs to translate on-screen text with one hotkey.

## What Changes

**Startup and state**

1. The app has a system tray icon.
2. Opening the app shows the translation popup with empty input and output boxes.
3. Only one instance runs; starting it again shows the existing popup.
4. **Alt+Q** toggles the active state; the app starts active.
5. While inactive, the other hotkeys are released and the Translate button is disabled.
6. The tray icon and the popup title bar show the state.

**Translation**

7. **Alt+D** translates the text selected in any app.
8. **Alt+S** lets the user drag a screen region, reads it with OCR and translates it.
9. OCR uses only the English recognizer for now.
10. OCR text is translated with the chosen languages, the same as Alt+D.
11. A new translation request replaces the one still running.
12. Translation uses Google Translate through an endpoint that needs no API key.
13. Any language Google supports can be chosen; the source can be auto-detected.
14. The default is English to Vietnamese.

**Popup**

15. The popup is a separate window with editable input and output boxes.
16. It has language selection, a Translate button, a progress bar and a red error box.
17. It has pin-on-top, theme and settings buttons.
18. It opens bottom-right of the primary screen, not at the mouse; a moved position is kept.
19. The close button hides the popup to the tray; the tray menu has Show and Exit.
20. The popup and settings screen have dark and light themes in a glass style.

**Settings**

21. There are two sections: translation engine and hotkeys.
22. Only Google Translate works; GPT, Local AI and Gemini are listed but disabled.
23. A hotkey must include Ctrl, Alt or Win.
24. If a hotkey cannot be registered, the app keeps it and reports the failure.
25. A button restores the default hotkeys.
26. Engine, hotkeys, language pair and theme are saved; pin and active states are not.

### Out of Scope

- Working GPT, Local AI and Gemini engines.
- OCR recognizers other than English.
- The paid Google Cloud API and any API key storage.
- Translation history, speech and dictionary features.
- An installer, auto-update and start with Windows.
- Platforms other than Windows.

### Open Questions

None.

## Capabilities

### New Capabilities

- `c01-ui`: The translation popup, its controls, themes, tray icon and single instance.
- `c02-hotkey-activation`: Global hotkeys and the active state.
- `c03-selection-capture`: Obtaining the text selected in another app.
- `c04-screen-ocr`: Selecting a screen region and recognizing its text.
- `c05-translation`: Translating text with the chosen languages and engine.
- `c06-settings`: Choosing the engine and hotkeys, and saving choices.

### Modified Capabilities

None. `openspec/specs/` has no capabilities yet.

## Impact

- **Source layout:** separate projects per layer and end-to-end tests in code; see `design.md`.
- **Code:** app logic is added to `src/ATranslate.Presentation/`; `MainWindow` stops being the startup window.
- **Tests:** test projects are added under `tests/` and to `ATranslate.sln`.
- **Platform:** needs English Windows OCR; the development machine has it.
- **Build:** the target framework and the output path in `CLAUDE.md` change.
- **Privacy:** selected, typed or recognized text is sent to Google.
- **Risk:** the endpoint is unofficial and can be limited, changed or withdrawn.
- **Other apps:** while active, ATranslate takes Alt+Q, Alt+D and Alt+S.
