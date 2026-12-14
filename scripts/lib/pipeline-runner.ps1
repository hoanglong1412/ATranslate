# Run the steps of a pipeline config in order and write a JSON report.
#
# Usage: powershell -NoProfile -File scripts/lib/pipeline-runner.ps1 -Config <file.json>
#
# The config format and the on_failure values are described in scripts/README.md.
# Progress goes to stderr, so that Claude Code can read it.
# Exit code: the code of the first failed step, or a value of [ExitCode].

param(
    [Parameter(Mandatory = $true)]
    [string] $Config
)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\constants.ps1"

$root = (Resolve-Path "$PSScriptRoot\..\..").Path
$reportDir = Join-Path $root 'scripts\report'

function Write-Log([string] $Message) {
    [Console]::Error.WriteLine($Message)
}

# Turn an on_failure string into a policy and a retry count.
function ConvertTo-Policy([string] $Value) {
    if ($Value -cmatch '^retry,\s*([1-9]\d*)$') {
        return @{ Policy = [FailurePolicy]::Retry; Retries = [int] $Matches[1] }
    }
    foreach ($policy in [FailurePolicy]::Stop, [FailurePolicy]::Continue, [FailurePolicy]::Skip) {
        if ($Value -ceq $policy.ToString().ToLowerInvariant()) {
            return @{ Policy = $policy; Retries = 0 }
        }
    }
    throw "unknown on_failure value '$Value' (use stop, continue, skip or retry,<count>)"
}

# Load and validate the whole config first, so a typo cannot silently skip a check.
function Read-Pipeline([string] $Path) {
    # Windows PowerShell 5.1 cannot parse comments, so drop the lines that start with //.
    $lines = Get-Content -Encoding UTF8 -Path $Path | Where-Object { $_ -notmatch '^\s*//' }
    $pipeline = $lines -join "`n" | ConvertFrom-Json
    foreach ($field in $pipeline.PSObject.Properties.Name) {
        if ($field -cnotin 'name', 'settings', 'steps') { throw "unknown field '$field'" }
    }
    if (-not $pipeline.name) { throw "'name' is missing" }
    # The name is part of the report file name.
    if ($pipeline.name -notmatch '^[A-Za-z0-9_-]+$') { throw "'name' may only contain letters, digits, '-' and '_'" }
    if (-not $pipeline.steps) { throw "'steps' is missing or empty" }

    $exportReport = [ReportPolicy]::FailureOnly  # Default when the setting is absent.
    if ($pipeline.settings) {
        foreach ($field in $pipeline.settings.PSObject.Properties.Name) {
            if ($field -cne 'export_report') { throw "unknown setting '$field'" }
        }
        $value = $pipeline.settings.export_report
        if ($value -cnotin $ReportPolicyNames.Keys) {
            throw "unknown export_report value '$value' (use yes, no or failure_only)"
        }
        $exportReport = $ReportPolicyNames[$value]
    }

    $ids = @{}
    $steps = foreach ($step in @($pipeline.steps)) {
        foreach ($field in $step.PSObject.Properties.Name) {
            if ($field -cnotin 'id', 'script', 'on_failure') { throw "unknown field '$field'" }
        }
        if (-not $step.id) { throw "a step has no 'id'" }
        if ($ids.ContainsKey($step.id)) { throw "duplicate step id '$($step.id)'" }
        $ids[$step.id] = $true

        if (-not $step.script) { throw "step '$($step.id)' has no 'script'" }
        $file = [IO.Path]::Combine($root, $step.script)
        if (-not (Test-Path -LiteralPath $file -PathType Leaf)) { throw "script not found: '$($step.script)'" }

        $policy = ConvertTo-Policy $step.on_failure
        [pscustomobject] @{
            Id        = $step.id
            Script    = $step.script
            File      = $file
            OnFailure = $step.on_failure
            Policy    = $policy.Policy
            Retries   = $policy.Retries
        }
    }
    return @{ Name = $pipeline.name; ExportReport = $exportReport; Steps = @($steps) }
}

# Run one step in its own PowerShell process and return its exit code.
function Invoke-Step([string] $File) {
    # Native stderr must not become a terminating error in Windows PowerShell 5.1.
    $ErrorActionPreference = 'Continue'
    & powershell.exe -NoProfile -File $File 2>&1 | ForEach-Object { Write-Log "$_" }
    return $LASTEXITCODE
}

try {
    $pipeline = Read-Pipeline ([IO.Path]::Combine($root, $Config))
    Set-Location $root

    $startedAt = Get-Date
    $result = [int] [ExitCode]::Ok
    $stopped = $false

    $records = foreach ($step in $pipeline.Steps) {
        $status = 'not_run'  # An earlier step stopped the pipeline.
        $code = $null
        $attempts = 0
        $watch = [Diagnostics.Stopwatch]::StartNew()

        if ($step.Policy -eq [FailurePolicy]::Skip) {
            $status = 'skipped'
        }
        elseif (-not $stopped) {
            do {
                $attempts++
                Write-Log "pipeline: running $($step.Id) (on failure: $($step.OnFailure), attempt $attempts)"
                $code = Invoke-Step $step.File
            } while ($code -ne [int] [ExitCode]::Ok -and $attempts -le $step.Retries)

            if ($code -eq [int] [ExitCode]::Ok) {
                $status = 'passed'
            }
            else {
                $status = 'failed'
                if ($result -eq [int] [ExitCode]::Ok) { $result = $code }
                if ($step.Policy -ne [FailurePolicy]::Continue) { $stopped = $true }
            }
        }

        [ordered] @{
            id          = $step.Id
            script      = $step.Script
            on_failure  = $step.OnFailure
            status      = $status
            exit_code   = $code
            attempts    = $attempts
            duration_ms = [int] $watch.ElapsedMilliseconds
        }
    }

    $failed = $result -ne [int] [ExitCode]::Ok
    $reportNote = 'not written (export_report)'
    if ($pipeline.ExportReport -eq [ReportPolicy]::Yes -or
        ($pipeline.ExportReport -eq [ReportPolicy]::FailureOnly -and $failed)) {
        $report = [ordered] @{
            name        = $pipeline.Name
            config      = $Config
            started_at  = $startedAt.ToString('o')
            duration_ms = [int] ((Get-Date) - $startedAt).TotalMilliseconds
            status      = if ($result -eq [int] [ExitCode]::Ok) { 'passed' } else { 'failed' }
            exit_code   = $result
            steps       = @($records)
        }
        # One file per run. The pipeline name and local time make it sort by age.
        $reportName = 'pipeline-report_{0}_{1}.json' -f $pipeline.Name, $startedAt.ToString('yyyyMMdd-HHmmss-fff')
        $reportPath = Join-Path $reportDir $reportName
        New-Item -ItemType Directory -Force -Path $reportDir | Out-Null
        ConvertTo-Json -InputObject $report -Depth 5 | Set-Content -LiteralPath $reportPath -Encoding UTF8
        $reportNote = "scripts/report/$reportName"
    }

    Write-Log "pipeline: summary of $($pipeline.Name), report: $reportNote"
    foreach ($record in $records) {
        $detail = if ($record.status -eq 'failed') { " (exit code $($record.exit_code))" } else { '' }
        Write-Log ('  {0,-8} {1}{2}' -f $record.status, $record.id, $detail)
    }
    exit $result
}
catch {
    Write-Log "pipeline: $Config : $($_.Exception.Message)"
    exit [int] [ExitCode]::PipelineError
}
