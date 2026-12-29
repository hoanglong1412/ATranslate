# c03-selection-capture Specification

## Purpose

Defines how the app gets the text selected in another app when the user asks to translate it.

## Requirements

### Requirement: Translate the selected text

The translate-selection hotkey SHALL take the text selected in the focused app and translate it.

#### Scenario: Text is selected
- **WHEN** the app is active, the user selects text in another app and presses Alt+D
- **THEN** that text replaces the content of the input box
- **AND** it is translated without any other action from the user

#### Scenario: Several lines
- **WHEN** the selected text has several lines or paragraphs
- **THEN** the input box keeps the line breaks

#### Scenario: Hotkey was changed
- **WHEN** the user has set another translate-selection hotkey and presses it
- **THEN** the selected text is translated the same way

### Requirement: Source app is not disturbed

Getting the selection MUST NOT change the content of the source app or stop what is running in it.

#### Scenario: Document stays unchanged
- **WHEN** the user translates a selection in an editor
- **THEN** the document is not changed

#### Scenario: Terminal with a running program
- **WHEN** the user presses Alt+D in a terminal where a program is running
- **THEN** the program keeps running, with or without a selection

### Requirement: Clipboard is preserved

The clipboard content the user had before MUST be the same after the selection is taken.

#### Scenario: Copied text survives
- **WHEN** the user copies something, then selects other text and presses Alt+D
- **THEN** pasting afterwards gives what the user copied

#### Scenario: Copied image or file survives
- **WHEN** the clipboard holds an image or files and the user presses Alt+D
- **THEN** the image or files can still be pasted afterwards

### Requirement: Selection cannot be obtained

When no text can be obtained, the app SHALL show an error and translate nothing.

#### Scenario: Nothing is selected
- **WHEN** the user presses Alt+D with no text selected
- **THEN** the error box says that no selected text was found
- **AND** the input and output boxes keep their previous content

#### Scenario: App runs as administrator
- **WHEN** the focused app runs as administrator, ATranslate does not, and the user presses Alt+D
- **THEN** the error box says that the app runs as administrator
- **AND** asks the user to exit ATranslate and start it again as administrator
- **AND** the app keeps running

#### Scenario: Running as administrator
- **WHEN** ATranslate runs as administrator and the user presses Alt+D in an administrator app
- **THEN** the selection is translated as for any other app

#### Scenario: App does not allow it
- **WHEN** the focused app does not let its selection be read for another reason
- **THEN** the error box says that the selected text could not be read
- **AND** the app keeps running
