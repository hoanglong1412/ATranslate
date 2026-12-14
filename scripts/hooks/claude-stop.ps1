# Claude Code Stop hook: before Claude finishes a turn, check its uncommitted
# source changes. Registered in .claude/settings.json.

. "$PSScriptRoot\..\lib\constants.ps1"
Set-Location "$PSScriptRoot\..\.."

# Claude Code sends the hook input as JSON on stdin. stop_hook_active is true
# when Claude is already continuing because of this hook, so stop there to
# avoid an endless loop. The Git pre-commit hook still guards the commit.
$hookInput = [Console]::In.ReadToEnd()
if ($hookInput -match '"stop_hook_active"\s*:\s*true') {
    exit [int] [HookExitCode]::Allow
}

# Skip the checks when nothing that affects them has changed.
$changes = git status --porcelain -- src tests '*.props' '*.sln' .editorconfig
if (-not $changes) {
    exit [int] [HookExitCode]::Allow
}

& "$PSScriptRoot\..\lib\pipeline-runner.ps1" -Config 'scripts/pipeline/claude-stop.json'
if ($LASTEXITCODE -ne [int] [ExitCode]::Ok) {
    exit [int] [HookExitCode]::Block
}
exit [int] [HookExitCode]::Allow
