# Run the end-to-end tests.
#
# Usage: powershell -NoProfile -File scripts/checks/test.e2e.ps1 [-Live]
# Note: it drives the keyboard, mouse and clipboard. Do not use the computer while it runs.

param(
    # Also call the real Google Translate.
    [switch] $Live
)

. "$PSScriptRoot\..\lib\constants.ps1"
Set-Location "$PSScriptRoot\..\.."

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Output 'test: dotnet was not found on PATH.'
    exit [int] [ExitCode]::SetupError
}

# The tests read this to decide whether to run the live smoke test.
$env:ATRANSLATE_LIVE = if ($Live) { '1' } else { '' }

dotnet test tests/ATranslate.E2ETests/ATranslate.E2ETests.csproj --logger "trx;LogFileName=e2e.trx" --results-directory TestResults
if ($LASTEXITCODE -ne 0) {  # 0: every test passed.
    Write-Output 'test: end-to-end tests failed.'
    exit [int] [ExitCode]::TestError
}

exit [int] [ExitCode]::Ok
