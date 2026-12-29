# Pitfalls

- Inside `namespace ATranslate...`, `Application` is the project namespace. Write `System.Windows.Application` for WPF.
- The Presentation project removes the implicit `System.Drawing` and `System.Windows.Forms` usings, because their names clash with WPF. Use the `Forms.` and `Drawing.` prefixes.
- Warnings fail the checks. `.editorconfig` asks for braces, file-scoped namespaces and no unused usings. `.cs` and `.xaml` files are UTF-8 with BOM and CRLF; `.githooks/*` and `*.sh` stay LF.
- No bare numeric codes: declare a named constant with a comment.
- `.ps1` files target PowerShell 5.1 and stay ASCII. Read `scripts/CLAUDE.md` first.
- A running `ATranslate.exe` locks the build output.
- `GlobalHotkeyService`, `SelectionReader` and the clipboard must be used on the UI thread.
- Selected, typed and recognized text is private. It goes only to the chosen engine; screen pictures stay in memory. Do not log or store either.
- `scripts/ci-report.ps1` is not called by any workflow now.
- `openspec/changes/archive/.../decisions.md` describes a glass style that the flat panel design has since replaced.
