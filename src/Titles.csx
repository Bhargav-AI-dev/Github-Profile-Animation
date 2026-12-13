int clock=(f+14)%frames,index=clock/45;
double tick=(clock%45)*75.0/45;
Func<double,double> ease=z=>{z=Math.Max(0,Math.Min(1,z));return z*z*(3-2*z);};
string title=titles[index];
g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
var center=new StringFormat(){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};
int mid=956;
using(var fp=new Font("Segoe UI",12,FontStyle.Bold,GraphicsUnit.Pixel))
using(var tag=new SolidBrush(Color.FromArgb(255,244,195))){
g.DrawString("R E P O   "+(index+1).ToString("00")+" / "+titles.Length,fp,tag,mid,53,center);
for(int side=-1;side<2;side+=2){
stroke(mid+side*53,53,mid+side*88,53,Color.FromArgb(184,255,206,132),1);
int x=mid+side*91;g.FillPolygon(tag,new Point[]{new Point(x-3,53),new Point(x,50),new Point(x+3,53),new Point(x,56)});}}
using(var family=new FontFamily("Georgia"))
using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
path.AddString(title,family,0,36,new PointF(0,0),StringFormat.GenericTypographic);
var bounds=path.GetBounds();float fontScale=Math.Min(1,295/bounds.Width);
using(var transform=new System.Drawing.Drawing2D.Matrix(fontScale,0,0,fontScale,mid-fontScale*(bounds.X+bounds.Width/2),90-fontScale*(bounds.Y+bounds.Height/2)+(float)(7*(1-ease(tick/14))-6*ease((tick-65)/10)))){
path.Transform(transform);}
var rect=path.GetBounds();
for(int l=0;l<2;l++){
var hold=g.Save();
if(l==0)g.TranslateTransform(0,1.7f);
using(var ink=new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(rect.X-2,0,rect.Width+4,140),Color.White,Color.White,0f)){
var ramp=new System.Drawing.Drawing2D.ColorBlend(31);
for(int j=0;j<=30;j++){double u=j/30.0,op=ease((tick-u*9)/7)*ease((75-tick-(1-u)*4)/6);
ramp.Positions[j]=j/30f;ramp.Colors[j]=l==0?Color.FromArgb((int)(165*op),77,16,11):Color.FromArgb((int)(255*op),255,243,210);}
ink.InterpolationColors=ramp;g.FillPath(ink,path);}
g.Restore(hold);}
for(int k=0;k<23;k++){double u=random.NextDouble(),z=(tick-9*u)/13;
if(z>0&&z<1){double x=rect.X+rect.Width*u+z*14,y=106-random.Next(15)-z*25;
box(x,y,1+k%2,1+k%2,Color.FromArgb((int)(205*S(Math.PI*z)),255,222,148));}}
}
center.Dispose();
