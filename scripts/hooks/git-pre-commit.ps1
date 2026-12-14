# Git pre-commit hook, called by .githooks/pre-commit.
# A non-zero exit code aborts the commit. Bypass once with: git commit --no-verify

& "$PSScriptRoot\..\lib\pipeline-runner.ps1" -Config 'scripts/pipeline/git-pre-commit.json'
exit $LASTEXITCODE
