#!/bin/sh
# Build the solution in Debug and Release and fail on any error or warning.
#
# Usage: sh scripts/checks/build.sh
# Note: it builds the files on disk, including changes that are not staged.

# Exit codes are declared in scripts/lib/constants.sh.

# Run from the repository root, wherever the script was called from.
cd "$(dirname "$0")/../.." || exit
. scripts/lib/constants.sh || exit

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

exit "$EXIT_OK"
