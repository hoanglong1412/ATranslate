# Run the integration tests.
#
# Usage: powershell -NoProfile -File scripts/checks/test.integration.ps1

. "$PSScriptRoot\..\lib\constants.ps1"
Set-Location "$PSScriptRoot\..\.."

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Output 'test: dotnet was not found on PATH.'
    exit [int] [ExitCode]::SetupError
}

dotnet test tests/ATranslate.IntegrationTests/ATranslate.IntegrationTests.csproj --logger "trx;LogFileName=integration.trx" --results-directory TestResults
if ($LASTEXITCODE -ne 0) {  # 0: every test passed.
    Write-Output 'test: integration tests failed.'
    exit [int] [ExitCode]::TestError
}

exit [int] [ExitCode]::Ok
