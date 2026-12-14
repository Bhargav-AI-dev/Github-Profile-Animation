$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Validate.ps1"
Add-Type -AssemblyName System.Drawing
$assets = "$PSScriptRoot/../assets"
$banner = [Drawing.Image]::FromFile("$assets/banner.gif")
$rows = [int][Math]::Ceiling($names.Count / 3)
$sheet = [Drawing.Bitmap]::new(1038,96*$rows)
$g = [Drawing.Graphics]::FromImage($sheet)
try {
    $g.Clear([Drawing.Color]::FromArgb(13,17,23))
    for ($i=0; $i -lt $names.Count; $i++) {
        [void]$banner.SelectActiveFrame([Drawing.Imaging.FrameDimension]::Time,45*$i)
        $rect = [Drawing.Rectangle]::new((4+346*[math]::Floor($i/$rows)),(4+96*($i%$rows)),338,88)
        $g.DrawImage($banner,$rect,787,33,338,88,[Drawing.GraphicsUnit]::Pixel)
    }
    $sheet.Save("$assets/index.png",[Drawing.Imaging.ImageFormat]::Png)
} finally {
    $g.Dispose()
    $sheet.Dispose()
    $banner.Dispose()
}
