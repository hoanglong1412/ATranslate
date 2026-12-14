#!/bin/sh
# Run a list of check scripts, in order, and print a summary.
#
# The pipeline is read from stdin, one step per line:
#
#     <on_failure>  <script>
#
#     on_failure = stop      if this step fails, skip all steps below it
#     on_failure = continue  if this step fails, still run the steps below it
#
# Blank lines and lines starting with # are ignored. The pipeline fails when
# any step fails, whatever its on_failure value is.

# Exit codes are declared in scripts/lib/constants.sh. When a step fails, the exit
# code of the first failed step is returned (see that script for its meaning).

cd "$(dirname "$0")/../.." || exit
. scripts/lib/constants.sh || exit

steps=$(grep -Ev '^[[:space:]]*(#|$)')
if [ -z "$steps" ]; then
    echo "pipeline: no steps to run." >&2
    exit "$EXIT_PIPELINE_ERROR"
fi

# Validate every step first, so a typo cannot silently skip a check.
while read -r on_failure script; do
    case "$on_failure" in
        "$ON_FAILURE_STOP" | "$ON_FAILURE_CONTINUE") ;;
        *)
            echo "pipeline: unknown on_failure value '$on_failure'." >&2
            exit "$EXIT_PIPELINE_ERROR"
            ;;
    esac
    if [ ! -f "$script" ]; then
        echo "pipeline: script not found: '$script'." >&2
        exit "$EXIT_PIPELINE_ERROR"
    fi
done <<EOF
$steps
EOF

result=$EXIT_OK
stopped=
summary=

while read -r on_failure script; do
    if [ -n "$stopped" ]; then
        summary="$summary
  SKIP  $script"
        continue
    fi

    echo "pipeline: running $script (on failure: $on_failure)" >&2
    # </dev/null: keep the step from reading the rest of the step list.
    sh "$script" </dev/null
    step_code=$?

    if [ "$step_code" -eq "$EXIT_OK" ]; then
        summary="$summary
  PASS  $script"
        continue
    fi

    summary="$summary
  FAIL  $script (exit code $step_code)"
    [ "$result" -eq "$EXIT_OK" ] && result=$step_code
    [ "$on_failure" = "$ON_FAILURE_STOP" ] && stopped=yes
done <<EOF
$steps
EOF

echo "pipeline: summary$summary" >&2
exit "$result"
