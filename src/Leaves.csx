Color[] autumn={Color.FromArgb(192,45,15),Color.FromArgb(227,75,16),Color.FromArgb(120,20,11),Color.FromArgb(193,40,14),Color.FromArgb(92,14,8)};
for(int j=0;j<34;j++){
double scale=j<20?.13+random.NextDouble()*.20:j<31?.35+random.NextDouble()*.18:.66+random.NextDouble()*.27;
double u=(random.NextDouble()+t*(j%3==0?2:1))%1,angle=2*Math.PI*u;
double x=random.Next(-245,490)+u*(310+144*scale)+47*S(angle*2+j)+12*C(angle*4+j),y=-36+361*u+13*C(angle*3+j);
var state=g.Save();
g.TranslateTransform((float)x,(float)y);g.RotateTransform((float)(j*42+angle*57+55*C(angle*3+j)));g.ScaleTransform((float)(scale*(.13+.87*Math.Abs(S(angle*3+j)))),(float)scale);
using(var br=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(-14,-18,28,29),autumn[j%5],Color.FromArgb(81,11,6),64f))g.FillPath(br,leaf);
using(var pn=new Pen(Color.FromArgb(135,251,103,34),.8f)){g.DrawLine(pn,0,-14,0,10);g.DrawLine(pn,0,2,-8,-4);g.DrawLine(pn,0,2,7,-7);}
g.Restore(state);}
