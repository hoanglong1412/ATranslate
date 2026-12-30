# Recipes

## Add a translation engine

1. Implement `ITranslationEngine` in `Infrastructure/Engines/`. Return typed errors; only cancellation may throw.
2. Register a factory under its `ClassHandle` in `Composition.cs`. Without one, the entry stays disabled.
3. Edit its entry in `Config/engines.json` (`enabled`, `options`). `gpt`, `local-ai` and `gemini` are already listed, disabled.
4. Test it with a stub `HttpMessageHandler`, as `GoogleEngineTests` does.

Do not create types from names in `engines.json`: matching only registered factories is deliberate.

## Add an error

1. Add a value to `AppError`.
2. Add `Error<Name>` to `Strings.resx`.
3. In `PopupViewModel`, decide whether it can be retried.

## Add a hotkey action

Touch `HotkeyAction`, `DefaultHotkeys`, `AppSettings` (property, `HotkeyFor`, `WithHotkey`), `HotkeyController.OnPressed`, `Strings.ActionName` and `Strings.resx`. The settings screen lists actions from the enum.

## Add a saved setting

Add a property with a default to `AppSettings` and, if a hand-edited file can make it unusable, a fallback in `JsonSettingsStore.Repair`. Change `CurrentVersion` only for an incompatible format: a file with another version is replaced by the defaults.

## Add UI text

Add it to `Strings.resx`. Use `{s:Str Key}` in XAML and `Strings.Get("Key")` in C#.

## Add an icon

Add a geometry to `Resources/Icons.xaml` and raise the count in `IconTests` (`PictureTests.cs`).

## Add a theme colour

Add the same key to both `Dark.xaml` and `Light.xaml`; a unit test compares them. Use `DynamicResource`, or a theme switch will not apply.

## Add a control the tests must reach

Give it an `AutomationProperties.AutomationId`. The end-to-end tests find elements by it.

## Plan a larger change

Use the OpenSpec workflow (`openspec/config.yaml`). Each change artifact also gets a Vietnamese copy under `openspec/changes.vn/`. After archiving, check that `openspec/specs/` matches the final delta: an edit made to a delta after the sync does not reach the main spec by itself.
