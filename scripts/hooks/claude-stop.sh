#!/bin/sh
# Claude Code Stop hook: before Claude finishes a turn, check its uncommitted
# source changes.

# Exit codes are declared in scripts/lib/constants.sh.
cd "$(dirname "$0")/../.." || exit
. scripts/lib/constants.sh || exit

# Claude Code sends the hook input as JSON on stdin. stop_hook_active is true
# when Claude is already continuing because of this hook, so stop there to
# avoid an endless loop. The Git pre-commit hook still guards the commit.
grep -q '"stop_hook_active": *true' && exit "$HOOK_EXIT_ALLOW"

# Skip the checks when nothing that affects them has changed.
changes=$(git status --porcelain -- src tests '*.props' '*.sln' .editorconfig)
[ -n "$changes" ] || exit "$HOOK_EXIT_ALLOW"

# Steps run from top to bottom. "stop" skips the steps below on failure,
# "continue" runs them anyway. See scripts/lib/run-pipeline.sh.
# The values come from scripts/lib/constants.sh.
# Format uses "continue" so Claude sees format and build problems at once.
sh scripts/lib/run-pipeline.sh <<PIPELINE || exit "$HOOK_EXIT_BLOCK"
# on_failure  script
$ON_FAILURE_CONTINUE  scripts/checks/format.sh
$ON_FAILURE_STOP      scripts/checks/build.sh
PIPELINE

exit "$HOOK_EXIT_ALLOW"
