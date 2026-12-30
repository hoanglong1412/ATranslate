# Translate the selected text

[Tiếng Việt](selection.vn.md) · [All pages](../README.md)

Alt+D takes the text selected in the focused app and translates it, without disturbing that app.

![Selecting text in an editor and translating it with the hotkey](../images/selection.gif)

## Rules

- The selected text replaces the input and is translated at once with the chosen languages. Line breaks are kept.
- The document in the other app does not change, and a program running in a terminal keeps running.
- The clipboard holds the same content afterwards: text, pictures and copied files.
- If no text can be obtained, an error is shown, nothing is translated and both boxes keep their content.
- Pressing Alt+D again while the first one is still reading does nothing.

## How the text is read

`SelectionReader` tries in this order:

1. **Check for administrator rights.** If the focused app has them and ATranslate does not, Windows blocks everything below. Report it and stop. A process that cannot even be inspected counts as administrator.
2. **UI Automation.** Ask the focused control for its selection, for at most 2 seconds. This touches neither the keyboard nor the clipboard.
3. **Ctrl+Insert**, only if the control does not support step 2 or does not answer:
   1. Wait up to 1 second until the user releases the hotkey, then release the modifiers by force. Otherwise the app would receive Alt+Ctrl+Insert.
   2. Save the clipboard.
   3. Send Ctrl+Insert and wait up to 600 ms for the clipboard to change.
   4. Read the text and restore the clipboard.

## Errors

| Message | `AppError` | When |
|---|---|---|
| No selected text was found. | `NoSelectedText` | Nothing is selected, or nothing was copied |
| That app runs as administrator. Exit ATranslate and start it again as administrator. | `SourceAppIsAdministrator` | Step 1 |
| The selected text could not be read. | `SelectionUnreadable` | The clipboard is locked, or the app does not cooperate |

None offers **Try again**: select the text and press the hotkey again.

## Easy to get wrong

- **Never send Ctrl+C.** In a terminal it stops the running program.
- **An empty answer from UI Automation is trusted.** Do not fall back to Ctrl+Insert then: some editors copy the whole line when nothing is selected. The price is that an app that wrongly reports an empty selection cannot be read.
- The clipboard is restored as blocks of memory. Formats held only as GDI handles, such as a bare metafile, are lost.
- With Windows clipboard history (Win+V) on, text read through step 3 also appears there.
- Do not show the popup before reading: it would take the focus.

## Code and tests

| Code | Tests |
|---|---|
| `TranslateSelectionUseCase` | `PopupViewModelTests` |
| `SelectionReader`, `ElevationDetector` | `SelectionTests` |
| `ClipboardSnapshot` | `ClipboardTests`, `SelectionTests` |
