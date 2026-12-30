# Testing

[Tiếng Việt](testing.vn.md) · [All pages](README.md)

**CI runs no tests.** Run them yourself before you push. All of them need Windows.

## Levels

| Project | Covers | Needs | Run it |
|---|---|---|---|
| `ATranslate.UnitTests` | Rules, coordinator, view models, with fakes | Windows | After every change |
| `ATranslate.IntegrationTests` | Google answers, files, clipboard, OCR, icons | Windows; OCR tests are skipped without the English recognizer | After a change in Infrastructure, icons or `Composition.cs` |
| `ATranslate.E2ETests` | The real program, driven by FlaUI | A desktop nobody is using | After a change in windows, hotkeys, selection or regions |

Choose the lowest level that can fail for your bug.

## Run

```powershell
powershell -NoProfile -File scripts/checks/test.unit.ps1
powershell -NoProfile -File scripts/checks/test.integration.ps1
powershell -NoProfile -File scripts/checks/test.e2e.ps1
powershell -NoProfile -File scripts/checks/test.e2e.ps1 -Live   # also calls the real Google
```

> [!WARNING]
> End-to-end tests take over the keyboard, mouse and clipboard. Do not touch the computer while they run.

One test, or one class:

```powershell
dotnet test --filter "FullyQualifiedName~SwapWithoutATranslationKeepsTheInput"
dotnet test tests/ATranslate.UnitTests --filter "FullyQualifiedName~HotkeyTests"
```

| Environment variable | Effect |
|---|---|
| `ATRANSLATE_LIVE=1` | Also run the tests that call Google. `-Live` sets it for the end-to-end script |
| `ATRANSLATE_SHOTS=<folder>` | Where tests write their pictures |

Results are written to `TestResults/` as `.trx` files.

## Write a unit test

`Fakes.cs` has a fake for each port. Its `Popup` class builds a complete popup view model with them:

```csharp
[Fact]
public async Task SwapWithoutATranslationKeepsTheInput()
{
    var popup = new Popup();
    popup.ViewModel.InputText = "typed";

    await popup.ViewModel.SwapCommand.ExecuteAsync(null);

    Assert.Equal("typed", popup.ViewModel.InputText);
    Assert.Equal("vi", popup.ViewModel.SourceLanguage);
}
```

| To simulate | Use |
|---|---|
| An engine error | `popup.Engine.Reply = _ => TranslationOutcome.Failure(AppError.Refused)` |
| A slow engine | `popup.Engine.Reply = null`, later `popup.Engine.Requests[0].Answer.SetResult(...)` |
| A pressed hotkey | `popup.Keys.Press(HotkeyAction.TranslateSelection)` |
| A hotkey held by another app | `popup.Keys.Held.Add(hotkey)` |
| Selected text or a failure | `popup.Selection.Result = TextCapture.Failed(...)` |

Name a test after the behaviour, as a sentence without spaces.

## Write an integration test

- Test an engine with a stub `HttpMessageHandler`, as `GoogleEngineTests` does. Do not call the network.
- Run code that needs windows or the clipboard inside `Support.OnUiThread`.

## Write an end-to-end test

- `AppSession` starts the program with its own data folder. `StubServer` stands in for Google: it answers `vi:` plus the text, or refuses or delays.
- Find controls by `AutomationProperties.AutomationId`. The ids of the popup are in [Popup](features/popup.md#parts).
- Wait with `AppSession.Until` or `WaitFor`, never with a fixed time. They do not catch exceptions, so a condition that reads a file must first check that it exists.

## Try the app under Wine

On Linux you can look at the app in a limited way:

```sh
dotnet publish src/ATranslate.Presentation -c Release -r win-x64 --self-contained true \
  -p:EnableWindowsTargeting=true -o <out>
Xvfb :77 -screen 0 1280x800x24 &
env -i HOME="$HOME" PATH=/usr/bin:/bin DISPLAY=:77 WINEPREFIX=<prefix> \
  wine <out>/ATranslate.exe --data-dir 'Z:\path\to\data'
```

- `env -i` matters: with Wine 9.0 on Ubuntu 24.04, an inherited environment made Wine crash.
- Drive the app with `xdotool`, and take pictures with `import -window root` from ImageMagick.
- Use a [local server](configuration.md#example-use-a-local-server) instead of Google.
- Wine has no Windows OCR. A region can be selected, but reading it reports an error.
- Always check appearance and hotkeys on real Windows too.

## Not verified

These have not been checked on a real Windows desktop. Remove a line once you have checked it.

- The message for an app that runs as administrator.
- A second screen, and screens with different scaling.
- Alt+D in Word, VS Code, Chrome and Windows Terminal.
- The tray menu and notifications.
- Whether an Alt hotkey ever opens the menu bar of the focused app. This was seen under Wine only.
