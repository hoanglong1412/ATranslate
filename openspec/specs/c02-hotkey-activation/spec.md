# c02-hotkey-activation Specification

## Purpose

Defines the global hotkeys and the active and inactive states of the app.

## Requirements

### Requirement: Global hotkeys

The app SHALL provide three global hotkeys that work while another app has focus.

#### Scenario: Default hotkeys
- **WHEN** the user has not changed any hotkey
- **THEN** Alt+Q toggles the state, Alt+D translates the selection and Alt+S selects a screen region

#### Scenario: Used from another app
- **WHEN** the app is active and the user presses a hotkey inside another app
- **THEN** ATranslate performs that action
- **AND** the other app does not receive the key combination

### Requirement: Active state at startup

The app SHALL start in the active state every time.

#### Scenario: Restart after deactivating
- **WHEN** the user makes the app inactive, exits and starts it again
- **THEN** the app is active

### Requirement: Toggle active state

The toggle hotkey SHALL switch the app between active and inactive, and work in both states.

#### Scenario: Deactivate
- **WHEN** the app is active and the user presses the toggle hotkey
- **THEN** the app becomes inactive

#### Scenario: Activate
- **WHEN** the app is inactive and the user presses the toggle hotkey
- **THEN** the app becomes active

#### Scenario: Deactivate during a translation
- **WHEN** a translation is running and the user makes the app inactive
- **THEN** the running translation still finishes and shows its result

### Requirement: Inactive state releases hotkeys

While inactive, the app SHALL release the translation hotkeys so that other apps can use them.

#### Scenario: Key goes to the other app
- **WHEN** the app is inactive and the user presses Alt+D in a browser
- **THEN** the browser handles the key and ATranslate does nothing

#### Scenario: Keys are taken back
- **WHEN** the app becomes active again
- **THEN** both translation hotkeys work again

### Requirement: Modifier is required

Every hotkey MUST include Ctrl, Alt or Win.

#### Scenario: Single key is refused
- **WHEN** the user tries to set a hotkey without Ctrl, Alt or Win, such as F8 or Shift+D
- **THEN** the hotkey is not accepted and the previous one stays

### Requirement: Hotkey that cannot be registered

When a hotkey cannot be registered, the app SHALL keep the chosen key and tell the user which one failed.

#### Scenario: Key held by another app
- **WHEN** another app already holds a chosen hotkey
- **THEN** a tray notification names the key that could not be registered
- **AND** the app keeps that key and the other hotkeys still work

#### Scenario: Failure at startup or activation
- **WHEN** a hotkey cannot be registered while the app starts or becomes active
- **THEN** the app continues to run and shows the same notification
