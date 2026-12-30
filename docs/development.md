# Development

[Tiếng Việt](development.vn.md) · [All pages](README.md)

## Make a change

1. Create a branch.
2. Read the page in `features/` for the behaviour you change. For new or different behaviour, change that page first: it is what a reviewer compares the code with.
3. Change the code. The [recipes](#recipes) list every place to touch for common changes.
4. Add or change a test. See [Testing](testing.md).
5. Update the docs that are no longer right, in English and Vietnamese. Record a choice that others may question in [Decisions](decisions.md).
6. Run the tests yourself, because [CI does not](testing.md).
7. Commit. The hook checks the format and builds. The message starts with a type, as in `feat: add a clear button`; the types in use are `feat` and `chore`.
8. Push, and look at the result of the `on-push` workflow.

## Code style

`.editorconfig` holds the rules, and the build checks them. `dotnet format` fixes most differences.

- File-scoped namespaces, braces everywhere, no unused `using`.
- Private fields are `_camelCase`; constants, types and members are `PascalCase`; interfaces start with `I`.
- `.cs` and `.xaml` files are UTF-8 with BOM and CRLF. `.githooks/*` and `*.sh` use LF.
- Write comments in English.
- **No bare numeric codes.** Declare a named constant and comment what it means, for example `private const int HotkeyMessage = 0x0312;  // WM_HOTKEY`.
- Every text the user sees is in `Strings.resx`.

## Checks

The same steps run at three moments:

| Moment | Started by | Pipeline in `scripts/pipeline/` | Steps |
|---|---|---|---|
| Each commit | `.githooks/pre-commit` | `git-pre-commit.json` | format, stop-app, build |
| Each push, on GitHub | `.github/workflows/on-push.yml` | `github-on-push.json` | format, build |
| Claude Code ends a turn with changed source files | `.claude/settings.json` | `claude-stop.json` | format, stop-app, build |

- **format** compares the code with `.editorconfig` and changes nothing.
- **stop-app** closes an ATranslate that was started from this repository, because a running program locks the files the build writes. Other copies are left alone.
- **build** builds Debug and Release. A warning fails it.

The first build enables the Git hook. To do it by hand: `git config core.hooksPath .githooks`.

Run the checks without committing:

```powershell
powershell -NoProfile -File scripts/lib/pipeline-runner.ps1 -Config scripts/pipeline/git-pre-commit.json
```

### When a check fails

The runner returns the exit code of the first failed step. The codes are defined in `scripts/lib/constants.ps1`.

| Code | Name | Meaning | What to do |
|---|---|---|---|
| 0 | `Ok` | Success | |
| 1 | `BuildError` | The build has errors | Fix them |
| 2 | `BuildWarning` | The build has warnings | Fix them; do not suppress them |
| 3 | `SetupError` | A check could not run | Is `dotnet` on the PATH? |
| 4 | `FormatError` | The format is wrong | `dotnet format` |
| 5 | `PipelineError` | The pipeline file is missing or invalid | Check the JSON |
| 6 | `TestError` | A test failed; only from the test scripts | Fix it |

The Claude Code hook turns any failure into 2, which makes Claude keep working.

A failed run writes a report to `scripts/report/`. On GitHub it is the `pipeline-report` artifact of the run. Reports are not committed; delete old ones by hand.

### Pipeline files

```jsonc
// Whole-line comments are allowed.
{
  "name": "git-pre-commit",
  "settings": { "export_report": "failure_only" },
  "steps": [
    { "id": "format", "script": "scripts/checks/format.ps1", "on_failure": "stop" },
    { "id": "build", "script": "scripts/checks/build.ps1", "on_failure": "retry,2" }
  ]
}
```

| Field | Values |
|---|---|
| `name` | Letters, digits, `-` and `_`. Used in the report's file name |
| `export_report` | `failure_only` (default), `yes` or `no` |
| `id` | Unique within the file |
| `script` | A `.ps1` file, relative to the repository root |
| `on_failure` | `stop`: do not run later steps. `continue`: run them anyway. `skip`: do not run this step. `retry,<count>`: try again, then act like `stop` |

A pipeline fails when any step that ran failed, even one with `continue`.

### Change a script

- Target Windows PowerShell 5.1: no `&&`, `||`, `?:` or `??`. Keep `.ps1` files ASCII, because 5.1 reads a file without BOM as ANSI.
- Test `$LASTEXITCODE` after each native command, and end with an explicit `exit`.
- To add a check: write `scripts/checks/<name>.ps1`, add an exit code if it needs one, add a step to the pipelines, and add the file to `ATranslate.sln`.
- The scripts have no tests. Run the pipeline on clean code and on a badly formatted `.cs` file.
- `scripts/ci-report.ps1` publishes test results on GitHub, but no workflow calls it now.

## Recipes

### Add a translation engine

Example: enable the GPT entry that is already in `engines.json`.

1. Create the class in `Infrastructure/Engines/`:

```csharp
namespace ATranslate.Infrastructure.Engines;

public sealed class GptEngine(HttpClient http, string url) : ITranslationEngine
{
    public const string ClassHandle = nameof(GptEngine);

    public const string UrlOption = "url";

    public async Task<TranslationOutcome> TranslateAsync(
        string text, LanguagePair languages, CancellationToken cancellationToken)
    {
        // Send the request with cancellationToken.
        // Return TranslationOutcome.Success(...) or TranslationOutcome.Failure(AppError...).
        // Let only OperationCanceledException escape.
    }
}
```

2. Register it in the dictionary in `Composition.cs`:

```csharp
[GptEngine.ClassHandle] = definition => new GptEngine(
    provider.GetRequiredService<HttpClient>(),
    definition.Options.GetValueOrDefault(GptEngine.UrlOption, "")),
```

3. In `Config/engines.json`, set `"enabled": true` and add the `options`.
4. Test it with a stub `HttpMessageHandler`, as `GoogleEngineTests` does. `CatalogTests` expects only Google to be enabled; change that too.
5. Check the things that assume Google: the source language `auto`, the language codes, and the message of `ErrorRefused`, which names Google.
6. Update [Translation](features/translation.md), [Settings](features/settings.md) and [Overview](overview.md).

The app has no safe place for an API key yet. `engines.json` is committed, so never put a key in it; decide on storage first.

The timeout, the length limit and the replacing of old requests come from the coordinator. Do not repeat them.

### Add a hotkey action

1. Add a value to `HotkeyAction` and its default to `DefaultHotkeys`.
2. In `AppSettings`, add a property and extend `HotkeyFor` and `WithHotkey`.
3. In `HotkeyController`, add an event and extend `OnPressed`: now every action other than the first two selects a region.
4. Handle the event in `PopupViewModel`.
5. Name it in `Strings.ActionName` and `Strings.resx`.

The settings screen lists actions from the enum. Some tests expect exactly three hotkeys.

### Add a saved setting

1. Add a property with a default to `AppSettings`.
2. If an edited file can make it unusable, add a fallback to `JsonSettingsStore.Repair`.
3. Describe it in [Configuration](configuration.md#settingsjson).

Raise `CurrentVersion` only for an incompatible format: users then lose their saved choices.

### Add an error

1. Add a value to `AppError`.
2. Add `Error<Name>` to `Strings.resx`.
3. Decide in `PopupViewModel.TranslateAsync` whether **Try again** helps. Errors of a capture never offer it.
4. Add it to the error table of its feature page.

### Add a text

Add it to `Strings.resx`. Use `{s:Str Key}` in XAML and `Strings.Get("Key")` in C#.

### Add an icon

Add a geometry to `Resources/Icons.xaml`, and raise the count that `IconTests` expects.

### Add a theme colour

Add the same key to `Dark.xaml` and `Light.xaml`; a unit test compares them. Use it with `DynamicResource`, or a theme switch will not reach it.

### Add a control

Give it an `AutomationProperties.AutomationId`, so that end-to-end tests can find it. A button in the title bar is an entry in `PopupViewModel.HeaderButtons` instead.

## Pitfalls

- Inside `namespace ATranslate...`, `Application` means the project. Write `System.Windows.Application` for the WPF class.
- Presentation removes the automatic `using` of `System.Drawing` and `System.Windows.Forms`, because their names clash with WPF. Use the `Drawing.` and `Forms.` aliases.
- Hotkeys, selection and clipboard belong to the [UI thread](architecture.md#threads).
- Do not log or save the user's text or pictures; see [Privacy](overview.md#privacy).

Each feature page has its own list under "Easy to get wrong".
