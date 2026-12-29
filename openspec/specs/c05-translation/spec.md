# c05-translation Specification

## Purpose

Defines how text is translated between the languages the user chooses, and what happens when it fails.

## Requirements

### Requirement: Translate with Google Translate

The app SHALL translate text with Google Translate and need no API key, account or setup from the user.

#### Scenario: Successful translation
- **WHEN** a translation of "Good morning" from English to Vietnamese is requested
- **THEN** the Vietnamese translation appears in the output box

#### Scenario: Several lines
- **WHEN** the text has several lines or paragraphs
- **THEN** the translation keeps the line breaks

### Requirement: Language choice

The user SHALL be able to choose any language Google Translate supports as source and as target.

#### Scenario: Choose languages
- **WHEN** the user picks another source or target language
- **THEN** the next translation uses that pair

#### Scenario: Default pair
- **WHEN** the user has never chosen a language
- **THEN** the source is English and the target is Vietnamese

### Requirement: Automatic source detection

The source selector SHALL offer automatic language detection; the target selector MUST NOT.

#### Scenario: Auto-detect
- **WHEN** the source is set to auto-detect and French text is translated
- **THEN** the text is translated from French to the target language

### Requirement: Latest translation wins

A translation started while another is running SHALL replace it, whether started by hotkey or button.

#### Scenario: Second request
- **WHEN** a translation is running and the user starts another one
- **THEN** only the newer result or error is shown
- **AND** the older one never overwrites it, even if it arrives later

### Requirement: Translation failure

When a translation fails, the app SHALL show the reason, keep the input text and clear the output box.

#### Scenario: No network
- **WHEN** the computer has no network connection
- **THEN** the error box says that the translation service cannot be reached

#### Scenario: No answer in time
- **WHEN** the service gives no answer within 10 seconds
- **THEN** the error box says that the request timed out

#### Scenario: Request refused
- **WHEN** Google refuses the request, for example because of too many requests
- **THEN** the error box says that Google refused the request and to try again later

#### Scenario: Retry
- **WHEN** the user presses Translate again after a failure
- **THEN** the same input text is translated again

### Requirement: Text length limit

The app SHALL accept up to 5,000 characters per translation.

#### Scenario: Text too long
- **WHEN** the text to translate is longer than 5,000 characters
- **THEN** the error box states the limit and nothing is sent
- **AND** the whole text stays in the input box
