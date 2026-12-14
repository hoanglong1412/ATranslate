# Build the solution in Debug and Release and fail on any error or warning.
#
# Usage: powershell -NoProfile -File scripts/checks/build.ps1
# Note: it builds the files on disk, including changes that are not staged.

. "$PSScriptRoot\..\lib\constants.ps1"
Set-Location "$PSScriptRoot\..\.."

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Output 'build: dotnet was not found on PATH.'
    exit [int] [ExitCode]::SetupError
}

# obj/ is ignored by Git, so the warning logs are never committed.
New-Item -ItemType Directory -Force -Path obj | Out-Null

foreach ($configuration in 'Debug', 'Release') {
    Write-Output "build: building $configuration..."
    $warningLog = "obj/check-build-$configuration.log"
    if (Test-Path $warningLog) { Remove-Item $warningLog }

    # --no-incremental: recompile everything, otherwise an up-to-date project
    #                   is skipped and its warnings are not reported again.
    # -flp:             write only the warnings to a log file. This does not
    #                   depend on the language of the console output.
    dotnet build ATranslate.sln -c $configuration --no-incremental "-flp:warningsonly;logfile=$warningLog"
    if ($LASTEXITCODE -ne 0) {  # 0: dotnet reports success.
        Write-Output "build: $configuration build has errors."
        exit [int] [ExitCode]::BuildError
    }

    # A non-empty log means the build reported at least one warning.
    if (-not (Test-Path $warningLog)) {
        Write-Output "build: warning log was not written: $warningLog"
        exit [int] [ExitCode]::SetupError
    }
    if (Get-Content $warningLog) {
        Write-Output "build: $configuration build has warnings:"
        Get-Content $warningLog
        exit [int] [ExitCode]::BuildWarning
    }
}

exit [int] [ExitCode]::Ok
