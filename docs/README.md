# ATranslate documentation

[Tiếng Việt](README.vn.md)

Everything a developer needs to understand and change ATranslate. These pages are the single source of truth for how the app must behave, how it is built and why. To learn how to *use* the app, read the [user guide](../README.md).

## Read in this order

| Step | Page | You will know |
|---|---|---|
| 1 | [Overview](overview.md) | What the app does, its limits and its vocabulary |
| 2 | [Getting started](getting-started.md) | How to build, run and debug it |
| 3 | [Architecture](architecture.md) | How the code is split and which file owns what |
| 4 | [Flows](flows.md) | What happens, step by step, when the user acts |
| 5 | [Development](development.md) | How to make a change and get it through the checks |

Read the rest when you need it.

## Find a page

| I want to... | Page |
|---|---|
| Know what the popup must do | [features/popup.md](features/popup.md) |
| Know how hotkeys and the on/off state work | [features/hotkeys.md](features/hotkeys.md) |
| Know how text is taken from another app | [features/selection.md](features/selection.md) |
| Know how text is read from the screen | [features/screen-ocr.md](features/screen-ocr.md) |
| Know how text is translated, and how that fails | [features/translation.md](features/translation.md) |
| Know what the settings screen does and what is saved | [features/settings.md](features/settings.md) |
| Edit `engines.json` or `settings.json` | [Configuration](configuration.md) |
| Add an engine, hotkey, setting, error, icon or colour | [Development: recipes](development.md#recipes) |
| Understand a failed commit or CI run | [Development: checks](development.md#checks) |
| Write or run tests | [Testing](testing.md) |
| Know why something was built this way | [Decisions](decisions.md) |

## Rules for these pages

- **One fact, one place.** Other pages link to it instead of repeating it.
- **`features/` describes the intended behaviour.** If the code differs, one of them is wrong: fix it in the same commit.
- **Change the docs with the code**, in the same commit.
- **English and Vietnamese go together.** `page.md` is the original and `page.vn.md` its translation. If they differ, the English page is right.
- **Diagrams are Mermaid**, so that they can be reviewed as text. Pictures are only for the user interface, live in `images/` and never hold a fact that the text does not.
- Refer to files and classes by name, not by line number.
