# Stop the app started from this repository, so that the build can overwrite its files.
# An app installed or copied elsewhere is left running.
#
# Usage: powershell -NoProfile -File scripts/checks/stop-app.ps1

. "$PSScriptRoot\..\lib\constants.ps1"
$root = (Resolve-Path "$PSScriptRoot\..\..").Path.TrimEnd('\') + '\'

# Path is empty for a process this user may not inspect (for example an elevated one).
# Such a process is left alone; the build then reports the locked files.
$running = Get-Process -Name ATranslate -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -and $_.Path.StartsWith($root, [StringComparison]::OrdinalIgnoreCase) }

foreach ($process in $running) {
    Write-Output "stop-app: stopping $($process.Path) (PID $($process.Id))."
    try {
        Stop-Process -InputObject $process -Force -ErrorAction Stop
        $process.WaitForExit()
    } catch {
        Write-Output "stop-app: could not stop the app: $_"
        exit [int] [ExitCode]::SetupError
    }
}

exit [int] [ExitCode]::Ok
