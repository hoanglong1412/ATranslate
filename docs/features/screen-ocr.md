# Translate a screen region

[Tiếng Việt](screen-ocr.vn.md) · [All pages](../README.md)

Alt+S, or the region button, freezes the screens. The user drags a rectangle, and the text inside is recognized and translated.

![Dragging a rectangle over text on the screen](../images/region.gif)

## Rules

### Selecting

- All screens are dimmed and show the picture from the moment the key was pressed. Later changes on the screen do not matter.
- The popup is hidden meanwhile and never appears in the picture.
- The rectangle can lie on any screen or across several, with any display scaling. Exactly the text inside is read.
- Pressing Alt+S again while selecting changes nothing.

### Cancelling

- Esc, a right click, a click without dragging (less than 4 pixels in either direction) and turning the app off all cancel.
- Cancelling shows no error, and the popup is as it was before.

### Reading

- The recognized text replaces the input and is translated at once. Lines are ordered from top to bottom.
- The **English** recognizer (`en-US`) is always used, whatever source language is chosen. The chosen source language is still used for the translation.
- On an error, both boxes keep their content.

### Privacy

- The picture stays in memory. It is never written to disk or sent; only the recognized text goes to the engine.

## Picture size

Small text is read badly. A picture whose longer side is below 1200 pixels is enlarged 3 times. A picture larger than Windows OCR accepts is scaled down.

## Errors

| Message | `AppError` | When |
|---|---|---|
| Install the English language pack in Windows to read text from the screen. | `OcrRecognizerMissing` | Windows has no `en-US` recognizer |
| No text was recognized. | `NoTextRecognized` | The region holds no readable text |
| The screen could not be captured. | `ScreenCaptureFailed` | Windows refused the capture |
| Windows could not read the text in the picture. | `TextRecognitionFailed` | OCR itself failed |

None offers **Try again**.

## Easy to get wrong

- With the default Alt+S an open menu closes before the picture is taken; see [Hotkeys](hotkeys.md#easy-to-get-wrong).
- The popup is excluded from capture *before* it is hidden, or its fading picture could be captured.
- Mouse and selection are in physical pixels. Convert to WPF units only to draw, with `ScreenMapping.ToScreenUnits`.
- An overlay is placed twice when it opens, because showing it on a screen with other scaling can resize it.

## Code and tests

| Code | Tests |
|---|---|
| `TranslateRegionUseCase` | `PopupViewModelTests` |
| `ScreenRegionReader`, `RegionOverlayWindow` | `RegionTests`, `ControlTests` |
| `PixelRect`, `ScreenMapping` | `GeometryTests` |
| `WindowsOcr` | `OcrTests` |
