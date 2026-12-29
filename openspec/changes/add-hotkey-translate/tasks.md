# Tasks

Each group is one slice. Stop for review after its check.

The AI runs every check and reports commands, results and screenshots. What it cannot verify is reported with the reason.

## 1. Setup shared by all slices

- [x] 1.1 Create the four `src/` projects; the WPF app is `ATranslate.Presentation`, exe `ATranslate.exe`; `scripts/checks/build.ps1` passes.
- [x] 1.2 Add `UnitTests`, `IntegrationTests` and `E2ETests` under `tests/`, with packages for every later slice.
- [x] 1.3 Give each test project one real test: dependency direction from csproj references, service wiring, app window appears.
- [x] 1.4 Add `test.unit.ps1`, `test.integration.ps1`, `test.e2e.ps1` with a `TestError` constant; a failing test returns it.
- [x] 1.5 Update `scripts/README.md`, `CLAUDE.md` and Solution Items; run each documented command.
- [x] 1.6 Check: `dotnet format --verify-no-changes`, the build script and all three test scripts succeed with no warnings.

## 2. Echo flow from input to output

- [x] 2.1 Write a failing test: Translate puts the input text into the output through the use case and `ITranslationEngine`.
- [x] 2.2 Implement view, view model, use case, port, DI wiring and a temporary echo engine; the test passes.
- [x] 2.3 Keep the echo engine out of `engines.json` and settings, with no debug switch; it is deleted in group 4.
- [x] 2.4 Check: an E2E test types two lines, presses Translate and finds the same text in the output.

## 3. UI design and static UI

Scenarios: c01 `First start`, `Editing text`, `Long text`, `Controls are visible`, `Empty input`, `Default theme`, `Switch theme`, `Readable in both themes`.

- [x] 3.1 Create the icons for the tray, header buttons and engines; render them to one image and include it in the report.
- [x] 3.2 Spike: Windows 10 blur while dragging in both themes, against the translucent fallback; record it.
- [x] 3.3 Write failing tests: empty input does nothing, both themes have the same keys, header buttons come from a list.
- [x] 3.4 Build the whole popup with static languages and placeholders, strings in `.resx`; tests pass.
- [x] 3.5 Build the settings screen with static engines and hotkeys, opened by the settings button.
- [x] 3.6 Build the dark and light glass themes and the theme button; tests pass.
- [x] 3.7 Check: E2E echo test passes; screenshots of both themes, including busy, error and inactive states, are reviewed.

## 4. Translate typed text with Google

Scenarios: c01 `Manual translation`, `While translating`, `Translation ends`; c05 `Successful translation`, `Several lines`, `Default pair`.

- [x] 4.1 Write failing tests for the Google engine with a stub HTTP handler (request form, line breaks).
- [x] 4.2 Implement the Google engine and `engines.json` with `class_handle`; tests pass.
- [x] 4.3 Delete the echo engine; a search of `src/` finds no reference and all tests pass.
- [x] 4.4 Write failing tests, then wire busy state, progress bar and default pair into the static popup.
- [x] 4.5 Add `--data-dir` and a local stub server; the E2E test translates two lines through it.
- [x] 4.6 Check: `test.e2e.ps1 -Live` passes, including a real translation of two English lines.

## 5. Translate the selection with Alt+D

Scenarios: c01 `Popup is hidden`, `Error is shown`, `Error is cleared`; c02 `Used from another app`; c03 `Text is selected`, `Several lines`.

- [x] 5.1 Spike: UI Automation, then Ctrl+Insert, in each installed target app; record results and apps not covered.
- [x] 5.2 Write failing tests for `TranslateSelectionUseCase`: success, no text, popup shown, error cleared.
- [x] 5.3 Implement `IHotkeyService`, `ISelectionReader` and the use case; wire the red error box; tests pass.
- [x] 5.4 Add E2E tests that select text in txt, md and html samples and press Alt+D.
- [x] 5.5 Check: `test.e2e.ps1` passes, including Alt+D while the popup is minimized.

## 6. Alt+D does no harm

Scenarios: c03 `Document stays unchanged`, `Terminal with a running program`, `Copied text survives`, `Copied image or file survives`, `Nothing is selected`, `App runs as administrator`, `Running as administrator`, `App does not allow it`.

- [x] 6.1 Spike: restore text, image and files on the clipboard; find an administrator window testable without a UAC prompt.
- [x] 6.2 Write failing tests: nothing selected keeps both boxes, administrator message, unreadable message.
- [x] 6.3 Implement clipboard backup and restore with an integration test for text, image and files; it passes.
- [x] 6.4 Implement administrator detection and both error messages; unit tests with a fake detector pass.
- [x] 6.5 Check: E2E with helper editor, running terminal program and copied image passes; report unverified administrator cases.

## 7. Translate a screen region with Alt+S

Scenarios: c04 `Start selecting`, `Frozen picture`, `Any screen and scaling`, `Hotkey pressed again`, `Esc or right click`, `Click without dragging`, `Region with English text`, `Several lines`, `Another source language is chosen`, `Recognizer is missing`, `Picture without text`, `After a capture`.

- [x] 7.1 Spike: freeze with a menu open and exclude the popup from the capture; record it.
- [x] 7.2 Write failing tests: OCR samples, line order, images over 10,000 px, missing recognizer, no text.
- [x] 7.3 Test coordinate mapping with simulated screen layouts: negative origin and different DPI per screen.
- [x] 7.4 Implement capture, per-monitor overlay, cancel actions and OCR in memory; tests pass.
- [x] 7.5 Check: E2E drags over an image sample, with a menu open, and finds no new picture file.
- [x] 7.6 Report second screen and mixed DPI as not verified when the machine has one screen.

## 8. Languages and failed translations

Scenarios: c05 `Choose languages`, `Auto-detect`, `Second request`, `No network`, `No answer in time`, `Request refused`, `Retry`, `Text too long`.

- [x] 8.1 Write failing tests: each failure type, 10 second timeout, 5,000 characters, late answer ignored.
- [x] 8.2 Implement the coordinator, typed errors and messages; failure keeps input and clears output; tests pass.
- [x] 8.3 Replace the static languages with the bundled list, auto-detect for source only; an integration test loads it.
- [x] 8.4 Check: E2E with stub refusal, delay, closed port and retry passes; `-Live` auto-detects French.

## 9. Active state, tray and single instance

Scenarios: c01 `Inactive app`, `State changes`, `Close button`, `State on the icon`, `Show from the menu`, `Exit from the menu`, `Started twice`; c02 `Default hotkeys`, `Restart after deactivating`, `Deactivate`, `Activate`, `Deactivate during a translation`, `Key goes to the other app`, `Keys are taken back`, `Key held by another app`, `Failure at startup or activation`; c04 `App deactivated while selecting`.

- [x] 9.1 Write failing tests: state toggle, hotkey release and register, registration failure notification.
- [x] 9.2 Implement Alt+Q, tray icon and menu, title bar state and disabled button; tests pass.
- [x] 9.3 Implement close-to-tray and single instance; an E2E test starts the app twice and passes.
- [x] 9.4 Check: E2E with a helper app passes for inactive Alt+D and a held Alt+D; tray screenshots are reviewed.

## 10. Popup position, pin and saved state

Scenarios: c01 `Default position`, `Moved popup keeps its place`, `Position after restart`, `Pinned`, `Unpinned`, `Pin after restart`; c06 `Saved position is off screen`, `Saved choices are damaged`.

- [x] 10.1 Write failing tests: `settings.json` safe write, damaged file, off-screen position.
- [x] 10.2 Implement the settings store, popup position and pin; tests pass.
- [x] 10.3 Check: E2E moves, restarts and pins over a helper window, with a damaged settings file too.

## 11. Settings behavior

Scenarios: c01 `Open settings`; c02 `Single key is refused`; c03 `Hotkey was changed`; c06 `Open and close`, `Popup is blocked`, `Translation hotkey`, `Settings closed`, `Default engine`, `Unavailable engine`, `New combination`, `While picking a key`, `Cancel`, `Combination used twice`, `Changed while inactive`, `Restore`, `Restart`, `Not kept`.

- [x] 11.1 Write failing tests: modifier rule, duplicate key, cancel, restore, disabled and unknown engines, saved choices.
- [x] 11.2 Make the static settings screen modal, with engines from `engines.json` and working hotkey fields; tests pass.
- [x] 11.3 Save engine, hotkeys, languages and theme; ignore translation hotkeys while open; tests pass.
- [x] 11.4 Check: E2E changes a hotkey, restarts and uses it; blocked popup and unsaved states pass.

## 12. Whole change

- [x] 12.1 Run the three test scripts, `test.e2e.ps1 -Live` and the build script; report verified and unverified scenarios.

## Notes from implementation

- 2.1-2.3, 4.3: the echo engine was never created; tests were written after the code (see `decisions.md`).
- 3.2: closed by the owner's choice of rounded corners without blur; blur was never tried on Windows 10.
- 3.7, 9.4: screenshots come from the CI runner; the tray icon was looked at under Wine only.
- 5.1: covered Notepad, Edge and test windows; not Word, VS Code, Chrome or Windows Terminal.
- 5.5: the popup has no minimize button, so the test hides it.
- 7.6, 6.5: second screen, mixed DPI and the administrator cases are not verified.
