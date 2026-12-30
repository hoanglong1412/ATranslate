# Building and testing

Commands are in `CLAUDE.md`. CI (`on-push.yml`) checks format and build only. **It runs no tests**, so run them yourself.

## Test levels

| Project | Covers | Needs |
|---|---|---|
| `ATranslate.UnitTests` | Domain, Application, view models with fakes (`Fakes.cs`, `Popup` builds a whole popup view model) | Windows |
| `ATranslate.IntegrationTests` | Engine parsing, settings file, clipboard, OCR, icons | Windows; OCR tests skip without the English recognizer |
| `ATranslate.E2ETests` | The real exe driven by FlaUI, against `StubServer` | A Windows desktop that nobody is using |

In E2E tests, wait with `AppSession.Until` or `WaitFor`. They do not catch exceptions, so a condition that reads a file must check that it exists.

## On Linux

Only building and a partial manual run work.

- Build with `-p:EnableWindowsTargeting=true`. The Ubuntu SDK lacks `Microsoft.NET.Sdk.WindowsDesktop`; use Microsoft's SDK.
- `global.json` asks for SDK 8.0.301 or later. An older compiler can fail on C# that CI accepts.
- `scripts/` need Windows PowerShell 5.1, so hooks do not run. Check formatting and the build by hand.

### Trying the app under Wine

```sh
dotnet publish src/ATranslate.Presentation -c Release -r win-x64 --self-contained true \
  -p:EnableWindowsTargeting=true -o <out>
Xvfb :77 -screen 0 1280x800x24 &
env -i HOME="$HOME" PATH=/usr/bin:/bin DISPLAY=:77 WINEPREFIX=<prefix> wine <out>/ATranslate.exe --data-dir 'Z:\path\to\data'
```

- The clean environment (`env -i`) matters: on Ubuntu 24.04 with Wine 9.0, an inherited environment made Wine abort with `free(): invalid pointer`.
- Drive it with `xdotool`; take pictures with ImageMagick `import -window root`.
- To avoid real Google calls, put an `engines.json` with a local `url` in the data folder. The answer is `["text"]`, or `[["text","en"]]` when `sl=auto`.
- Wine has no Windows OCR. Region selection works, then reports that the text could not be read. Looks and hotkeys also need a check on real Windows.
