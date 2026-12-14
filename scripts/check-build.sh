#!/bin/sh
# Build the solution in Debug and Release and fail on any error or warning.
# Shared by the Git pre-commit hook and the Claude Code Stop hook.
#
# Usage: sh scripts/check-build.sh
# Note: it builds the files on disk, including changes that are not staged.

# Exit codes returned to the caller.
readonly EXIT_OK=0             # Both configurations built with no warnings.
readonly EXIT_BUILD_ERROR=1    # The build failed with at least one error.
readonly EXIT_BUILD_WARNING=2  # The build succeeded but reported warnings.
readonly EXIT_SETUP_ERROR=3    # The check could not run (no repo root or no dotnet).

# Run from the repository root, wherever the script was called from.
cd "$(dirname "$0")/.." || exit "$EXIT_SETUP_ERROR"

if ! command -v dotnet >/dev/null 2>&1; then
    echo "check-build: dotnet was not found on PATH." >&2
    exit "$EXIT_SETUP_ERROR"
fi

# obj/ is ignored by Git, so the warning logs are never committed.
mkdir -p obj || exit "$EXIT_SETUP_ERROR"

for config in Debug Release; do
    echo "check-build: building $config..." >&2
    warning_log="obj/check-build-$config.log"
    rm -f "$warning_log"

    # --no-incremental: recompile everything, otherwise an up-to-date project
    #                   is skipped and its warnings are not reported again.
    # -flp:            write only the warnings to a log file. This does not
    #                   depend on the language of the console output.
    # >&2:              send build output to stderr so Claude Code can read it.
    if ! dotnet build ATranslate.sln -c "$config" --no-incremental \
        "-flp:warningsonly;logfile=$warning_log" >&2; then
        echo "check-build: $config build has errors." >&2
        exit "$EXIT_BUILD_ERROR"
    fi

    # A non-empty log means the build reported at least one warning.
    if [ -s "$warning_log" ]; then
        echo "check-build: $config build has warnings:" >&2
        cat "$warning_log" >&2
        exit "$EXIT_BUILD_WARNING"
    fi
done

echo "check-build: Debug and Release are clean." >&2
exit "$EXIT_OK"
