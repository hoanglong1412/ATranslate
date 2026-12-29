# c06-settings Specification

## Purpose

Defines the settings screen for the engine and hotkeys, and which user choices are kept after a restart.

## Requirements

### Requirement: Settings screen

The settings screen SHALL have two sections, engine and hotkeys, and block the popup while open.

#### Scenario: Open and close
- **WHEN** the user opens settings and then closes it
- **THEN** the popup and the hotkeys keep working

#### Scenario: Popup is blocked
- **WHEN** settings is open and the user clicks the popup
- **THEN** the popup does not respond and settings stays in front of it
- **AND** the popup can be used again after settings is closed

### Requirement: No translation while settings is open

The app MUST NOT start a translation while the settings screen is open.

#### Scenario: Translation hotkey
- **WHEN** settings is open and the user presses Alt+D or Alt+S
- **THEN** nothing is translated and no screen region can be selected

#### Scenario: Settings closed
- **WHEN** the user closes settings while the app is active
- **THEN** Alt+D and Alt+S translate again

### Requirement: Engine choice

The engine section SHALL list Google Translate, GPT, Local AI and Gemini, with only Google Translate selectable.

#### Scenario: Default engine
- **WHEN** the user opens settings for the first time
- **THEN** Google Translate is selected

#### Scenario: Unavailable engine
- **WHEN** the user clicks GPT, Local AI or Gemini
- **THEN** nothing changes, because they are disabled

### Requirement: Change a hotkey

The user SHALL be able to change each of the three hotkeys by pressing the new key combination.

#### Scenario: New combination
- **WHEN** the user picks a hotkey field and presses Ctrl+Shift+T
- **THEN** the field shows Ctrl+Shift+T and it is in effect at once, without saving or restarting

#### Scenario: While picking a key
- **WHEN** a hotkey field is waiting and the user presses a current hotkey
- **THEN** the combination is taken as input and no action runs

#### Scenario: Cancel
- **WHEN** a hotkey field is waiting and the user presses Esc
- **THEN** the previous hotkey stays

#### Scenario: Combination used twice
- **WHEN** the user presses a combination already used by another ATranslate action
- **THEN** it is not accepted and the screen says which action uses it

#### Scenario: Changed while inactive
- **WHEN** the app is inactive and the user changes a translation hotkey
- **THEN** the new key is saved and works once the app is active

### Requirement: Restore default hotkeys

The hotkey section SHALL have a button that restores Alt+Q, Alt+D and Alt+S.

#### Scenario: Restore
- **WHEN** the user has changed hotkeys and presses the restore button
- **THEN** all three fields show the defaults, which are in effect at once

### Requirement: Choices are kept

The app SHALL keep the engine, hotkeys, language pair, theme and popup position after a restart.

#### Scenario: Restart
- **WHEN** the user changes those choices, exits and starts the app again
- **THEN** the same choices are in use

#### Scenario: Not kept
- **WHEN** the user exits while pinned or inactive and starts the app again
- **THEN** pin is off and the app is active

#### Scenario: Saved position is off screen
- **WHEN** the saved popup position is on a screen that is no longer connected
- **THEN** the popup opens at the bottom-right of the primary screen

#### Scenario: Saved choices are damaged
- **WHEN** the saved choices cannot be read at startup
- **THEN** the app starts with the defaults and keeps running
