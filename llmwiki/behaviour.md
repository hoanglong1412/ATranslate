# Behaviour that is easy to get wrong

The full requirements are in `openspec/specs/`. These are intended, so do not "fix" them without being asked.

## Popup

- Swap is disabled while the source is auto-detect, while translating and while inactive. It moves the translation into the input and translates it; with an empty output it swaps the languages only.
- `TypeAheadKeys` takes letters before typing tools such as UniKey while a language list has the focus; without it Telex turns "ger" into "gẻ". The lists need `TextSearch.TextPath`, because they use an item template.
- The error box sits above the translation. It stays while the user edits the input and clears when the next translation starts.
- **Try again** appears for translation errors except `TextTooLong`. Capture errors (selection, screen, OCR) have none.
- A translation error clears the output box.
- Pressing Translate on an empty input does nothing. Emptying the input clears the output and the error, and cancels the running translation.
- Ctrl+Enter in the input box does what the Translate button does; Enter alone adds a line.
- Closing hides to the tray; only the tray menu exits.
- The popup position is saved only after the user moves it. Pin and the active state are not saved.

## Active state and hotkeys

- Inactive: only Alt+Q stays registered; Translate, region and Try again are disabled, and a region selection is cancelled.
- While settings is open, the translation hotkeys do nothing. While a field waits for keys, all hotkeys are released.
- A hotkey needs Ctrl, Alt or Win.
- Alt+S cannot capture an open menu: Windows closes it when Alt goes down.

## Translation

- A new request replaces the running one; the older answer is ignored.
- Only a request that obtained text replaces it. A failed Alt+D or a cancelled Alt+S leaves it running.
- HTTP 429, 403 or an HTML page mean `Refused`. An unusable engine url means `ServiceUnreachable`.
- The Google endpoint is unofficial and can stop working.

## Selection and clipboard

- Ctrl+C is never sent, because it stops programs in a terminal. Ctrl+Insert is used.
- If UI Automation reports an empty selection, that is trusted and Ctrl+Insert is not tried.
- The clipboard is restored as memory formats; GDI-only formats are lost.
