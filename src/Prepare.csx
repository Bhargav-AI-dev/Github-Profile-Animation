var leaf=new System.Drawing.Drawing2D.GraphicsPath();
leaf.AddPolygon(new Point[]{new Point(0,3),new Point(-6,6),new Point(-5,3),new Point(-10,2),new Point(-7,0),new Point(-13,-6),new Point(-5,-4),new Point(-8,-12),new Point(-2,-7),new Point(0,-17),new Point(3,-7),new Point(9,-12),new Point(6,-3),new Point(13,-6),new Point(8,0),new Point(10,2),new Point(5,3),new Point(6,6)});
var mist=new Bitmap(550,90);
for(int y=0;y<90;y++)for(int x=0;x<550;x++){
double v=Math.Sin(x*.048+y*.11)+.65*Math.Cos(x*.109-y*.29)+.35*Math.Cos(x*.19+y*.53);
double m=Math.Pow(Math.Sin(Math.PI*x/550),2)*Math.Pow(Math.Sin(Math.PI*y/90),2);
mist.SetPixel(x,y,Color.FromArgb((int)(m*(31+13*v)),255,209,181));}
