# GitHub Actions only: turn test results and screenshots into annotations, which can be read through
# the REST API without downloading artifacts.
#
# Usage: powershell -NoProfile -File scripts/ci-report.ps1 -Results
#        powershell -NoProfile -File scripts/ci-report.ps1 -Pictures a,b

param(
    [switch] $Results,
    [string] $Pictures
)

. "$PSScriptRoot\lib\constants.ps1"
Set-Location "$PSScriptRoot\.."

# Workflow commands are one line: encode the characters they reserve.
function Protect([string] $Text) {
    return $Text.Replace('%', '%25').Replace("`r", '%0D').Replace("`n", '%0A')
}

if ($Results) {
    foreach ($file in Get-ChildItem TestResults -Filter *.trx -ErrorAction SilentlyContinue) {
        [xml] $trx = Get-Content -Raw -Encoding UTF8 $file.FullName
        $all = @($trx.TestRun.Results.UnitTestResult)
        $failed = @($all | Where-Object { $_.outcome -eq 'Failed' })
        $passed = @($all | Where-Object { $_.outcome -eq 'Passed' })
        $skipped = @($all | Where-Object { $_.outcome -ne 'Passed' -and $_.outcome -ne 'Failed' })
        $summary = "passed $($passed.Count), failed $($failed.Count), skipped $($skipped.Count)"
        if ($skipped) { $summary += "`nskipped: " + (($skipped | ForEach-Object { $_.testName }) -join '; ') }
        Write-Output "::notice title=tests $($file.BaseName)::$(Protect $summary)"
        if ($failed) {
            $detail = ($failed | ForEach-Object {
                    $message = "$($_.Output.ErrorInfo.Message)`n$($_.Output.ErrorInfo.StackTrace)"
                    "### $($_.testName)`n" + $message.Substring(0, [Math]::Min(900, $message.Length))
                }) -join "`n"
            Write-Output "::error title=failures $($file.BaseName)::$(Protect $detail)"
        }
    }
}

if ($Pictures) {
    Add-Type -AssemblyName System.Drawing
    $codec = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
    $options = New-Object System.Drawing.Imaging.EncoderParameters 1
    $options.Param[0] = New-Object System.Drawing.Imaging.EncoderParameter ([System.Drawing.Imaging.Encoder]::Quality), ([long] 55)
    foreach ($name in $Pictures.Split(',')) {
        $path = Join-Path $env:ATRANSLATE_SHOTS "$name.png"
        if (-not (Test-Path $path)) { continue }
        $image = [System.Drawing.Image]::FromFile($path)
        $stream = New-Object System.IO.MemoryStream
        $image.Save($stream, $codec, $options)
        $image.Dispose()
        Write-Output "::notice title=picture $name::$([Convert]::ToBase64String($stream.ToArray()))"
    }
}

exit [int] [ExitCode]::Ok
