# c01-ui Specification

## Purpose

Defines what the user sees and operates: the translation popup, its controls, its themes, the tray icon and running a single instance.

## Requirements

### Requirement: Popup at startup

The app SHALL show the translation popup when it starts, with empty input and output boxes.

#### Scenario: First start
- **WHEN** the user starts the app
- **THEN** the popup opens with empty boxes, each showing placeholder text
- **AND** no other window opens

### Requirement: Popup position

The popup SHALL open where the user last left it, or at the bottom-right of the primary screen, never at the mouse cursor.

#### Scenario: Default position
- **WHEN** the popup opens and the user has never moved it
- **THEN** it is at the bottom-right of the primary screen, not covering the taskbar
- **AND** the mouse position does not affect it

#### Scenario: Moved popup keeps its place
- **WHEN** the user drags the popup, closes it and shows it again
- **THEN** it appears where the user left it

#### Scenario: Position after restart
- **WHEN** the user moves the popup, exits the app and starts it again
- **THEN** it appears where the user left it

### Requirement: Editable text boxes

The user SHALL be able to type, select, copy and edit text in both input and output boxes.

#### Scenario: Editing text
- **WHEN** the user types or pastes into either box, or changes text already there
- **THEN** the box shows the edited text

#### Scenario: Long text
- **WHEN** the text is longer than a box
- **THEN** the user can scroll to read all of it

### Requirement: Empty input clears the result

When the input box is emptied, the popup SHALL clear the output box and the error box, and ignore a translation that is still running.

#### Scenario: Input is erased
- **WHEN** the user deletes all the text in the input box
- **THEN** the output box and the error box are cleared

#### Scenario: Erased while translating
- **WHEN** the input box is emptied while a translation is in progress
- **THEN** the spinner stops and the late answer does not appear

### Requirement: Translation controls

The popup SHALL show source and target language selectors and a Translate button between the two boxes.

#### Scenario: Controls are visible
- **WHEN** the popup is shown
- **THEN** both language selectors and the Translate button are between input and output

#### Scenario: Manual translation
- **WHEN** the app is active, the input box has text and the user presses Translate
- **THEN** that text is translated and the result appears in the output box

#### Scenario: Translate with the keyboard
- **WHEN** the app is active, the input box has the focus and the user presses Ctrl+Enter
- **THEN** the text is translated as if the user had pressed Translate, and no line is added

#### Scenario: Empty input
- **WHEN** the input box is empty and the user presses Translate
- **THEN** nothing is translated and no error is shown

#### Scenario: Inactive app
- **WHEN** the app is inactive
- **THEN** the Translate button is disabled

### Requirement: Popup shows on hotkey translation

The popup SHALL come into view when a translation is started by a hotkey.

#### Scenario: Popup is hidden
- **WHEN** the popup is hidden and the user starts a translation with a hotkey
- **THEN** the popup is shown in front of other windows with the result or error

### Requirement: Progress indication

The popup SHALL show a spinner on the Translate button and dim the old translation while a translation is in progress.

#### Scenario: While translating
- **WHEN** a translation is in progress
- **THEN** the spinner turns, and no "Translating..." text is shown

#### Scenario: Translation ends
- **WHEN** the translation succeeds or fails
- **THEN** the spinner disappears

### Requirement: Error box

The popup SHALL show translation errors in a red box above the translation.

#### Scenario: Error is shown
- **WHEN** a translation fails, for example no text is recognized or the request times out
- **THEN** a red box above the translation says what went wrong

#### Scenario: Error is cleared
- **WHEN** a new translation starts
- **THEN** the previous error box disappears

#### Scenario: Try again
- **WHEN** the translation service fails and the user presses Try again
- **THEN** the text in the input box is translated again

#### Scenario: Nothing to try again
- **WHEN** the text is too long, or no text could be read from the selection or the screen
- **THEN** the error box has no Try again button

### Requirement: Popup controls

The popup SHALL have buttons to swap the languages, copy each box, turn the app on or off and select a screen region.

#### Scenario: Swap languages
- **WHEN** the source language is not auto-detect and the user presses the swap button
- **THEN** the source and target languages change places
- **AND** a translation in the output box moves to the input box and is translated at once

#### Scenario: Swap without a translation
- **WHEN** the output box is empty and the user presses the swap button
- **THEN** only the languages change places and the input text stays

#### Scenario: Nothing to swap
- **WHEN** the source language is auto-detect, a translation is in progress or the app is inactive
- **THEN** the swap button is disabled

#### Scenario: Copy
- **WHEN** the user presses the copy button of a box that has text
- **THEN** the text is on the clipboard and the button says so for a moment

#### Scenario: Empty box
- **WHEN** a box is empty
- **THEN** its copy button is disabled

#### Scenario: Active switch
- **WHEN** the user presses the switch in the title bar
- **THEN** the app changes between active and inactive

#### Scenario: Region button
- **WHEN** the app is active and the user presses the region button
- **THEN** the selection of a screen region starts, as with its hotkey

### Requirement: Popup size

The popup and the settings screen SHALL open at 480 x 440 and be resizable down to 440 x 360.

#### Scenario: Resize
- **WHEN** the user drags an edge or a corner
- **THEN** the window follows, but never below the minimum size

### Requirement: Active state in the title bar

The popup title bar SHALL show the active or inactive state next to the name "ATranslate".

#### Scenario: State changes
- **WHEN** the app switches between active and inactive
- **THEN** the title bar shows the new state immediately

### Requirement: Pin on top

The popup SHALL have a pin button that keeps it above other windows.

#### Scenario: Pinned
- **WHEN** the user turns pin on and then clicks another app
- **THEN** the popup stays above that app

#### Scenario: Unpinned
- **WHEN** the user turns pin off and then clicks another app
- **THEN** that app can cover the popup

#### Scenario: Pin after restart
- **WHEN** the user turns pin on, exits and starts the app again
- **THEN** pin is off

### Requirement: Settings button

The popup SHALL have an icon button that opens the settings screen.

#### Scenario: Open settings
- **WHEN** the user presses the settings button
- **THEN** the settings screen opens

### Requirement: Dark and light themes

The popup and the settings screen SHALL have a dark and a light theme, both in a flat panel style.

#### Scenario: Default theme
- **WHEN** the user starts the app for the first time
- **THEN** the dark theme is used

#### Scenario: Switch theme
- **WHEN** the user presses the theme button on the popup
- **THEN** the popup switches between dark and light immediately
- **AND** the settings screen opens in the same theme

#### Scenario: Readable in both themes
- **WHEN** either theme is used over a bright or a dark background
- **THEN** text, buttons and the error box stay readable

### Requirement: Close hides to the tray

Closing the popup SHALL hide it and leave the app running in the system tray.

#### Scenario: Close button
- **WHEN** the user presses the popup close button
- **THEN** the popup is hidden and the tray icon remains
- **AND** hotkeys keep working while the app is active

### Requirement: Tray icon

The app SHALL show a tray icon that indicates whether the app is active or inactive, drawn for a dark or a light taskbar.

#### Scenario: State on the icon
- **WHEN** the app switches between active and inactive
- **THEN** the tray icon changes to match the new state

#### Scenario: Taskbar theme
- **WHEN** Windows switches the taskbar between dark and light
- **THEN** the tray icon changes to the one drawn for that taskbar

#### Scenario: Show from the menu
- **WHEN** the user chooses Show in the tray menu
- **THEN** the popup appears in front of other windows

#### Scenario: Exit from the menu
- **WHEN** the user chooses Exit in the tray menu
- **THEN** the app closes, the tray icon disappears and other apps can use its hotkeys

### Requirement: Single instance

Only one instance of the app SHALL run at a time.

#### Scenario: Started twice
- **WHEN** the app is running and the user starts it again
- **THEN** the existing popup appears in front of other windows
- **AND** no second tray icon appears
