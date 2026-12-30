# LLM wiki

Notes for AI agents working on ATranslate. `CLAUDE.md` holds the rules and commands; this folder says how the code works and where to change it.

| Page | Read it when |
|---|---|
| [architecture.md](architecture.md) | You need to find which file owns something |
| [behaviour.md](behaviour.md) | You change what the app does, or need to know if something is intended |
| [recipes.md](recipes.md) | You add an engine, hotkey, error, setting, icon, string or theme colour |
| [testing.md](testing.md) | You build, test or try the app, on Windows or Linux |
| [pitfalls.md](pitfalls.md) | Before you finish a change |

## Sources of truth

1. The code.
2. `docs/`: the single source of truth for behaviour and design. Where these notes differ from it, `docs/` is right.
3. `openspec/`: specs, and in `changes/archive/` the proposal, design and `decisions.md` of past changes. History, so parts are outdated.

Keep these pages in step with the code: a change that makes a line here wrong fixes that line in the same commit.
