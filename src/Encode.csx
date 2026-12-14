if(iter<0){var ms=new MemoryStream();b.Save(ms,System.Drawing.Imaging.ImageFormat.Bmp);ms.Position=0;
var bmp=BitmapFrame.Create(ms,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
palette=new BitmapPalette(bmp,255);continue;}var raw=b.LockBits(new Rectangle(0,0,1132,288),System.Drawing.Imaging.ImageLockMode.ReadOnly,System.Drawing.Imaging.PixelFormat.Format24bppRgb);
byte[] current=new byte[1132*288*3];System.Runtime.InteropServices.Marshal.Copy(raw.Scan0,current,0,current.Length);b.UnlockBits(raw);
var pix=new byte[1132*288];int lo=1132,hi=0,top=288,bot=0;
for(int h=0;h<pix.Length;h++){int n=h*3;
int blue=current[n],green=current[n+1],red=current[n+2];pix[h]=255;
if(f>0&&Math.Abs(blue-prev[n])+Math.Abs(green-prev[n+1])+Math.Abs(red-prev[n+2])<16)continue;
int key=(red>>2)*4096+(green>>2)*64+(blue>>2);
if(map[key]==255){int best=int.MaxValue;for(int m=0;m<palette.Colors.Count;m++){var col=palette.Colors[m];int dr=red-col.R,dg=green-col.G,db=blue-col.B;int score=dr*dr*2+dg*dg*3+db*db;if(score<best){best=score;map[key]=(byte)m;}}}
prev[n]=current[n];prev[n+1]=current[n+1];prev[n+2]=current[n+2];
if(f>0&&prior[h]==map[key])continue;
prior[h]=pix[h]=map[key];int px=h%1132,py=h/1132;lo=Math.Min(lo,px);hi=Math.Max(hi,px);top=Math.Min(top,py);bot=Math.Max(bot,py);}
if(hi<lo){lo=hi=top=bot=0;} int cropWidth=hi-lo+1,hh=bot-top+1;
var cropped=new byte[cropWidth*hh];for(int j=0;j<hh;j++)Array.Copy(pix,(j+top)*1132+lo,cropped,j*cropWidth,cropWidth);
var enc=new GifBitmapEncoder();
var colors=new System.Collections.Generic.List<System.Windows.Media.Color>(palette.Colors);
while(colors.Count<256)colors.Add(System.Windows.Media.Colors.Black);
enc.Frames.Add(BitmapFrame.Create(BitmapSource.Create(cropWidth,hh,96,96,System.Windows.Media.PixelFormats.Indexed8,new BitmapPalette(colors),cropped,cropWidth)));

var dst=new MemoryStream();enc.Save(dst);byte[] d=dst.ToArray();
int size=3*(2<<(d[10]&7)),p=13+((d[10]&128)==0?0:size);
if(f==0){file.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));file.Write(d,6,4);file.Write(new byte[]{112,0,0,33,255,11});file.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));file.Write(new byte[]{3,1,0,0,0});}
while(d[p]==33){p+=2;while(d[p]!=0)p+=1+d[p];p++;}
if(d[p]!=44)throw new Exception("bad frame");
file.Write(new byte[]{33,249,4,5,6,0,255,0});file.Write((byte)44);file.Write((ushort)lo);file.Write((ushort)top);file.Write(d,p+5,4);if((d[p+9]&128)!=0)file.Write(d[p+9]);else{file.Write((byte)(128|(d[10]&7)));file.Write(d,13,size);}file.Write(d,p+10,d.Length-p-11);
