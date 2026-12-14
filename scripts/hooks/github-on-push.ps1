# GitHub Actions push hook, called by .github/workflows/on-push.yml.
# A non-zero exit code fails the job.

& "$PSScriptRoot\..\lib\pipeline-runner.ps1" -Config 'scripts/pipeline/github-on-push.json'
exit $LASTEXITCODE
