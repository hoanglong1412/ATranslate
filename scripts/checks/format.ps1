# Check that the code matches .editorconfig, without editing any file.
#
# Usage: powershell -NoProfile -File scripts/checks/format.ps1
# Fix differences with: dotnet format ATranslate.sln

. "$PSScriptRoot\..\lib\constants.ps1"
Set-Location "$PSScriptRoot\..\.."

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Output 'format: dotnet was not found on PATH.'
    exit [int] [ExitCode]::SetupError
}

# --verify-no-changes reports format differences without editing any file.
dotnet format ATranslate.sln --verify-no-changes
if ($LASTEXITCODE -ne 0) {  # 0: dotnet reports success.
    Write-Output 'format: failed. Fix with: dotnet format ATranslate.sln'
    exit [int] [ExitCode]::FormatError
}

exit [int] [ExitCode]::Ok
