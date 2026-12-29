# c04-screen-ocr Specification

## Purpose

Defines how the user selects a region of the screen and how the app reads the text in it for translation.

## Requirements

### Requirement: Select a screen region

The screen-region hotkey SHALL let the user drag a rectangle anywhere on any screen.

#### Scenario: Start selecting
- **WHEN** the app is active and the user presses Alt+S
- **THEN** the screens are dimmed and the user can drag a rectangle
- **AND** the popup is hidden while the user selects

#### Scenario: Frozen picture
- **WHEN** the screen content changes or a menu would close after Alt+S is pressed
- **THEN** the user still selects from the picture as it was at the key press

#### Scenario: Any screen and scaling
- **WHEN** the user drags over a secondary screen or a screen with display scaling
- **THEN** the text that is read is exactly the text inside the rectangle

#### Scenario: Hotkey pressed again
- **WHEN** the user presses Alt+S while already selecting
- **THEN** the selection continues and no second overlay appears

### Requirement: Cancel the selection

The user SHALL be able to leave the selection without translating anything.

#### Scenario: Esc or right click
- **WHEN** the user presses Esc or right-clicks while selecting
- **THEN** the screens return to normal
- **AND** the popup is as it was before

#### Scenario: Click without dragging
- **WHEN** the user clicks without dragging a rectangle
- **THEN** the selection is cancelled with no error

#### Scenario: App deactivated while selecting
- **WHEN** the user makes the app inactive while selecting
- **THEN** the selection is cancelled

### Requirement: Read and translate the region

The app SHALL recognize the text in the selected region and translate it with the chosen languages.

#### Scenario: Region with English text
- **WHEN** the user drags over an image containing English text and releases the mouse
- **THEN** the popup shows the recognized text in the input box
- **AND** the text is translated without any other action from the user

#### Scenario: Several lines
- **WHEN** the region contains several lines of text
- **THEN** the input box shows them as separate lines, from top to bottom

### Requirement: English recognizer

The app SHALL recognize text with the English recognizer, whatever source language is chosen.

#### Scenario: Another source language is chosen
- **WHEN** the source language is not English and the user selects a region
- **THEN** the characters are still read with the English recognizer
- **AND** the text is translated with the chosen source language

#### Scenario: Recognizer is missing
- **WHEN** Windows has no English recognizer installed
- **THEN** the error box says to install the English language pack
- **AND** the app keeps running

### Requirement: No text found

When no text is recognized, the app SHALL show an error and translate nothing.

#### Scenario: Picture without text
- **WHEN** the selected region contains no readable text
- **THEN** the error box says that no text was recognized
- **AND** the input and output boxes keep their previous content

### Requirement: Reading failure

When the screen cannot be captured or the picture cannot be read, the app SHALL say so and keep running.

#### Scenario: Capture or recognition fails
- **WHEN** Windows fails to capture the screen or to recognize the picture
- **THEN** the error box says which of the two failed
- **AND** the input and output boxes keep their previous content

### Requirement: Screen picture stays private

The captured picture MUST NOT be saved or sent anywhere; only the recognized text is sent for translation.

#### Scenario: After a capture
- **WHEN** a region has been read
- **THEN** no picture file is left on the computer
- **AND** only the recognized text is sent to the translation engine
