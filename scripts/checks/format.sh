#!/bin/sh
# Check that the code matches .editorconfig, without editing any file.
#
# Usage: sh scripts/checks/format.sh
# Fix differences with: dotnet format ATranslate.sln

# Exit codes are declared in scripts/lib/constants.sh.

# Run from the repository root, wherever the script was called from.
cd "$(dirname "$0")/../.." || exit
. scripts/lib/constants.sh || exit

if ! command -v dotnet >/dev/null 2>&1; then
    echo "check-format: dotnet was not found on PATH." >&2
    exit "$EXIT_SETUP_ERROR"
fi

# >&2: send the report to stderr so Claude Code can read it.
if ! dotnet format ATranslate.sln --verify-no-changes >&2; then
    echo "check-format: failed. Fix with: dotnet format ATranslate.sln" >&2
    exit "$EXIT_FORMAT_ERROR"
fi

exit "$EXIT_OK"
