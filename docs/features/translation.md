# Translation

[Tiếng Việt](translation.vn.md) · [All pages](../README.md)

Every text, however it was obtained, is translated in the same way.

![Typing, translating and swapping the languages](../images/translate.gif)

## Rules

### Languages

- The user can choose any of the 249 languages in the bundled list. The list works offline.
- The default is English to Vietnamese.
- Only the source offers **Auto-detect**.
- A changed language is used from the next translation on, and is saved.
- A saved code that is not in the list is replaced by the default.

### Requests

- No API key, account or setup is needed.
- Line breaks are kept.
- At most **5000 characters** per translation. A longer text is not sent and stays in the input box. A line break counts as one character.
- The service gets **10 seconds** to answer.
- There is no automatic retry.

### The latest request wins

- A new translation replaces the running one, whether a button or a hotkey started it. An older answer never overwrites a newer one.
- Only a request that has text replaces the running one. A failed Alt+D or a cancelled Alt+S leaves it running.

### Failure

- The reason is shown, the input stays and the output is cleared.

## Errors

| Message | `AppError` | When | Try again |
|---|---|---|---|
| The translation service cannot be reached. | `ServiceUnreachable` | No network, an unusable `url`, or no usable engine | Yes |
| The request timed out. | `Timeout` | No answer in time | Yes |
| Google refused the request. Try again later. | `Refused` | HTTP 429 or 403, or an HTML page instead of data | Yes |
| The translation service sent an answer that could not be read. | `InvalidResponse` | Another error status, or an unknown format | Yes |
| The text is longer than the limit of 5000 characters. | `TextTooLong` | Checked before sending | No |

## The Google engine

`GoogleTranslateEngine` sends a POST to the `url` in `engines.json`:

```http
POST https://clients5.google.com/translate_a/t?client=dict-chrome-ex&sl=en&tl=vi
Content-Type: application/x-www-form-urlencoded

q=Good+morning
```

| `sl` | Answer |
|---|---|
| A language | `["Chào buổi sáng"]` |
| `auto` | `[["Chào buổi sáng","en"]]` |

The endpoint is unofficial. The value of `client` matters: on 2026-12-29 `gtx` was refused with 429, while `dict-chrome-ex` worked with 4,995 characters.

## Easy to get wrong

- `TranslateAsync` of the coordinator returns `null` for a replaced request. The caller must then change nothing.
- An engine must return its failures as `AppError`. An exception other than cancellation is not caught by the coordinator.
- The timeout belongs to the coordinator. `HttpClient.Timeout` is switched off on purpose.
- If a capture fails while a translation runs, its error stays above the translation that arrives afterwards.

## Code and tests

| Code | Tests |
|---|---|
| `TranslationCoordinator` | `CoordinatorTests`, `PopupViewModelTests` |
| `GoogleTranslateEngine` | `GoogleEngineTests` |
| `EngineCatalog`, `LanguageCatalog` | `CatalogTests` |
| The whole path | `TranslationTests` |

To add an engine, follow the [recipe](../development.md#add-a-translation-engine).
