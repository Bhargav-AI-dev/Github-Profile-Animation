Func<double,double> S=Math.Sin,C=Math.Cos;
Random random=new Random(202);
Action<double,double,double,double,Color> box=(x,y,width,hue,color)=>{using(var br=new SolidBrush(color))g.FillRectangle(br,(int)x,(int)y,(int)width,(int)hue);};
Action<double,double,double,double,Color,float> stroke=(x,y,xx,yy,color,thick)=>{using(var pen=new Pen(color,thick))g.DrawLine(pen,(float)x,(float)y,(float)xx,(float)yy);};
Color warm=Color.FromArgb(255,178,58);
Action<double,double,int,Color,double> halo=(x,y,r,color,lum)=>{for(int j=1;j<=12;j++){int rad=r*j/12;
using(var glow=new SolidBrush(Color.FromArgb((int)Math.Min(255,lum*(13-j)),color)))g.FillEllipse(glow,(int)x-rad,(int)y-rad,2*rad,2*rad);}};
g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
g.DrawImageUnscaled(mist,608+(int)(59*S(a)),196+(int)(5*C(a)));
g.DrawImageUnscaled(mist,803+(int)(61*S(a+2)),157+(int)(4*S(a)));
halo(720,116,94,Color.FromArgb(255,154,67),.19+.13*S(a));
int[] lamps={172,211,334,241,536,208,645,218,385,184,414,184,455,184,390,136,401,93};
for(int j=0;j<lamps.Length;j+=2){
double intensity=1+.25*S(11*a+j)+.12*C(19*a+2*j)+.12*S(29*a+j*9);
halo(lamps[j],lamps[j+1],j<4?23:13,warm,intensity*(j<4?1.8:.9));}
