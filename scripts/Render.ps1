$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Validate.ps1"
Add-Type -AssemblyName System.Drawing,PresentationCore,WindowsBase
function Read-Layer($name) {
    Get-Content -Raw "$PSScriptRoot/../src/$name.csx"
}
$source = @"
using System;
using System.Drawing;
using System.IO;
using System.Windows.Media.Imaging;
public class Sunset {
    public static void Render(string folder) {
        Directory.SetCurrentDirectory(folder);
        string[] titles = File.ReadAllLines("repositories.txt");
        int frames = 45 * titles.Length;
        using(var all = new Bitmap("assets/sunset.png"))
        using(var bg = new Bitmap(1132,288,System.Drawing.Imaging.PixelFormat.Format24bppRgb))
        using(var file = new BinaryWriter(File.Create("build/banner.gif"))) {
            using(var gr = Graphics.FromImage(bg)) {
                gr.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                gr.DrawImage(all,new Rectangle(0,0,1132,288),0,18,2172,580,GraphicsUnit.Pixel);
            }
            $(Read-Layer Prepare)
            byte[] prev=new byte[1132*288*3],prior=new byte[1132*288],map=new byte[262144];
            for(int q=0;q<map.Length;q++) map[q]=255;
            BitmapPalette palette=null;
            // Sample one complete title before encoding the first frame.
            for(int iter=-1;iter<frames;iter++) {
                int f=iter<0?80:iter;
                double t=(double)f/frames*Math.Max(1,Math.Round(frames/180.0));
                t-=Math.Floor(t);
                double a=t*2*Math.PI;
                using(var b=(Bitmap)bg.Clone()) {
                    using(var g=Graphics.FromImage(b)) {
                        $(Read-Layer Atmosphere)
                        $(Read-Layer Flight)
                        $(Read-Layer Leaves)
                        $(Read-Layer Titles)
                    }
                    if(f==0) b.Save("build/still.png",System.Drawing.Imaging.ImageFormat.Png);
                    $(Read-Layer Encode)
                }
            }
            file.Write((byte)59);
        }
    }
}
"@
Add-Type -ReferencedAssemblies System.Drawing,PresentationCore,WindowsBase,System.Xaml -TypeDefinition $source
$root = (Resolve-Path "$PSScriptRoot/..").Path
[void][IO.Directory]::CreateDirectory("$root/build")
$before = [Environment]::CurrentDirectory
try { [Sunset]::Render($root) } finally { [Environment]::CurrentDirectory = $before }
Copy-Item "$root/build/banner.gif","$root/build/still.png" "$root/assets" -Force
