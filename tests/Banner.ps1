$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/../scripts/Validate.ps1"
Add-Type -AssemblyName System.Drawing
$im = [Drawing.Image]::FromFile("$PSScriptRoot/../assets/banner.gif")
try {
    $time = [Drawing.Imaging.FrameDimension]::Time
    if ($im.Width -ne 1132 -or $im.Height -ne 288) { throw "Unexpected dimensions" }
    if ($im.GetFrameCount($time) -ne 45*$names.Count) { throw "Incorrect frame count" }
    $delay = $im.GetPropertyItem(20736).Value
    for ($i=0; $i -lt $delay.Length; $i+=4) {
        if ([BitConverter]::ToInt32($delay,$i) -ne 6) { throw "Incorrect frame delay" }
    }
    if ([BitConverter]::ToUInt16($im.GetPropertyItem(20737).Value,0) -ne 0) { throw "Loop disabled" }
    [void]$im.SelectActiveFrame($time,($im.GetFrameCount($time)-1))
    Write-Output "Verified $($names.Count) titles, $($im.GetFrameCount($time)) frames, 60 ms per frame."
} finally { $im.Dispose() }
