# Constants shared by the scripts under scripts/.
# Load from the repository root with: . scripts/lib/constants.sh || exit

# Exit codes of the check scripts and the pipeline runner.
readonly EXIT_OK=0              # Success.
readonly EXIT_BUILD_ERROR=1     # The build failed with at least one error.
readonly EXIT_BUILD_WARNING=2   # The build succeeded but reported warnings.
readonly EXIT_SETUP_ERROR=3     # The check could not run (no repo root or no dotnet).
readonly EXIT_FORMAT_ERROR=4    # The code does not match .editorconfig.
readonly EXIT_PIPELINE_ERROR=5  # The pipeline definition is empty or invalid.

# Exit codes defined by Claude Code hooks.
readonly HOOK_EXIT_ALLOW=0      # Let Claude stop.
readonly HOOK_EXIT_BLOCK=2      # Keep Claude working and show it stderr.

# Values allowed in the on_failure column of a pipeline.
readonly ON_FAILURE_STOP=stop
readonly ON_FAILURE_CONTINUE=continue
