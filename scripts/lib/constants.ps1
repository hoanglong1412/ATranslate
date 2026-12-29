# Constants shared by the scripts under scripts/. Dot-source this file:
#     . "$PSScriptRoot\..\lib\constants.ps1"
# Keep the .ps1 files ASCII: Windows PowerShell 5.1 reads BOM-less files as ANSI.

# Exit codes of the check scripts and the pipeline runner.
enum ExitCode {
    Ok = 0             # Success.
    BuildError = 1     # The build failed with at least one error.
    BuildWarning = 2   # The build succeeded but reported warnings.
    SetupError = 3     # The check could not run (for example, dotnet is missing).
    FormatError = 4    # The code does not match .editorconfig.
    PipelineError = 5  # The pipeline config is missing or invalid.
    TestError = 6      # At least one test failed.
}

# Exit codes defined by Claude Code hooks.
enum HookExitCode {
    Allow = 0  # Let Claude stop.
    Block = 2  # Keep Claude working and show it stderr.
}

# Values of "on_failure" in a pipeline config. Retry is written "retry,<count>".
enum FailurePolicy {
    Stop      # If the step fails, do not run the steps below it.
    Continue  # If the step fails, still run the steps below it.
    Skip      # Do not run the step at all.
    Retry     # Run the step again up to <count> times, then behave like Stop.
}

# Values of "settings.export_report" in a pipeline config.
# Each is written as in $ReportPolicyNames below.
enum ReportPolicy {
    Yes          # Write a report for every run.
    No           # Never write a report.
    FailureOnly  # Write a report only when the pipeline fails.
}
$ReportPolicyNames = @{
    'yes'          = [ReportPolicy]::Yes
    'no'           = [ReportPolicy]::No
    'failure_only' = [ReportPolicy]::FailureOnly
}
