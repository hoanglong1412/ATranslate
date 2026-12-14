#!/bin/sh
# Claude Code Stop hook: before Claude finishes a turn, make sure its
# uncommitted source changes still build cleanly.

# Exit codes defined by Claude Code hooks.
readonly HOOK_EXIT_ALLOW=0  # Let Claude stop.
readonly HOOK_EXIT_BLOCK=2  # Keep Claude working and show it stderr.

# Claude Code sends the hook input as JSON on stdin. stop_hook_active is true
# when Claude is already continuing because of this hook, so stop there to
# avoid an endless loop. The Git pre-commit hook still guards the commit.
grep -q '"stop_hook_active": *true' && exit "$HOOK_EXIT_ALLOW"

cd "$(dirname "$0")/.." || exit "$HOOK_EXIT_ALLOW"

# Skip the build when nothing that affects it has changed.
changes=$(git status --porcelain -- src tests '*.props' '*.sln' .editorconfig)
[ -n "$changes" ] || exit "$HOOK_EXIT_ALLOW"

sh scripts/check-build.sh || exit "$HOOK_EXIT_BLOCK"
exit "$HOOK_EXIT_ALLOW"
