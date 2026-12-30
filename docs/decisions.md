# Decisions

[Tiếng Việt](decisions.vn.md) · [All pages](README.md)

Why ATranslate is built the way it is. Each entry gives the choice, the rejected alternative and the price. Read the entry before you undo a choice, and update it if you do.

## Structure

### Four projects instead of folders

- **Choice:** Domain, Application, Infrastructure and Presentation are separate projects.
- **Rejected:** one project with folders. Nothing would stop a view model from calling Windows directly.
- **Price:** a small change can touch several projects.

### A toolkit for MVVM, a container for wiring

- **Choice:** CommunityToolkit.Mvvm generates properties and commands; Microsoft.Extensions.DependencyInjection creates the objects.
- **Rejected:** writing `INotifyPropertyChanged` by hand, and creating services inside view models, which would make them untestable.

### Use cases only obtain text

- **Choice:** the use cases return text; the view model then calls `TranslationCoordinator`.
- **Reason:** the input box can be filled before the translation arrives.

## Translation

### The unofficial Google endpoint

- **Choice:** the endpoint of the Chrome dictionary extension, so that users need no key or account.
- **Price:** it can refuse or disappear. So `url` and `client` are configuration, and engines are replaceable.

### POST instead of GET

- **Reason:** a long text would make the address too long.

### Engines are listed in a file and matched to registered classes

- **Choice:** `class_handle` is looked up among the factories in `Composition.cs`.
- **Rejected:** creating whatever type the file names, which would let a configuration file run any code. Also rejected: an `enum`, which needs a code change to rename or enable an engine.

### A new request cancels the old one

- **Rejected:** a queue. The user only cares about the latest text.

### The language list is built in

- **Rejected:** downloading it at startup, which fails offline.
- **Price:** new Google languages need an update of `languages.json`. The list is from 2026-12-29.

## Hotkeys and tray

### `RegisterHotKey` instead of a keyboard hook

- **Rejected:** a hook for the hotkeys. It sees every key and can alarm antivirus tools.
- **Exception:** `TypeAheadKeys` does use a hook, but only while a language list has the focus. There is no other way to get a letter before UniKey does.

### Alt+S stays the default

- **Choice:** Alt+S, although it cannot capture an open menu. Ctrl+Shift+S could.
- **Reason:** it matches Alt+Q and Alt+D, and the user can change it.

### WinForms `NotifyIcon` for the tray

- **Rejected:** a third-party package for one icon.

### One copy per data folder

- **Reason:** tests and development builds can run beside a real copy.

## Reading text

### Ctrl+Insert instead of Ctrl+C

- **Reason:** Ctrl+C stops the running program in a terminal.

### UI Automation first

- **Reason:** it touches neither the keyboard nor the clipboard, so the clipboard rarely has to be restored.
- **Price:** its answer is trusted, even when an app wrongly reports an empty selection.

### Windows OCR instead of Tesseract

- **Reason:** it is part of Windows. Tesseract adds native files and size.
- **Price:** the user may have to install the recognizer, and only English is used now.

### Capture first, then show the overlay

- **Reason:** the user selects from exactly the picture that will be read.

## Settings and appearance

### JSON files instead of the registry

- **Reason:** easy to read, edit, copy and replace in tests.

### An opaque panel without blur

- **Rejected:** a translucent panel, which lets the text behind it show through. Windows 10 cannot blur behind rounded corners.

### Header buttons come from a list

- **Reason:** pin, theme and settings are entries in `PopupViewModel`. A new button needs no new XAML.

## Tests and checks

### CI runs no tests

- **Choice:** CI checks the format and builds. Tests are run by hand.
- **Price:** a broken test is found only when someone runs it. See [Testing](testing.md).

### End-to-end tests use a local server

- **Rejected:** testing against the real Google, which can refuse requests or change its wording. A few live tests run on request.
- **Rejected:** WinAppDriver, which needs a separate server and is no longer actively developed. FlaUI is used.
