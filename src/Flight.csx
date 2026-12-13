Action<double,double,double,double,double,double,double,int> bird=(x,y,scale,yaw,bank,beat,power,alpha)=>{
double u=.14+power*(.88*S(beat)+.11*S(2*beat)),v=.04+power*1.07*S(beat-.69);
var save=g.Save();g.TranslateTransform((float)x,(float)(y+.042*scale*power*S(beat-.8)));g.ScaleTransform((float)scale,(float)scale);
Func<double,double,double,PointF> proj=(l,w,z)=>{double ww=w*C(bank)-z*S(bank),zz=z*C(bank)+w*S(bank);
return new PointF((float)(l*C(yaw)+ww*S(yaw)),(float)(-zz+.16*(w*C(yaw)-l*S(yaw))));};
Color ink=Color.FromArgb(alpha,27,18,25);
using(var br=new SolidBrush(ink)){
for(int side=-1;side<=1;side+=2){
Func<double,double,PointF> wing=(span,l)=>{double root=Math.Min(.45,span),tip=Math.Max(0,span-.45);
return proj(l,side*(root*C(u)+tip*C(v)),root*S(u)+tip*S(v));};
g.FillPolygon(br,new PointF[]{wing(.015,.18),wing(.32,.20),wing(.53,.16),wing(.75,.06),wing(.96,-.13),wing(1,-.22),wing(.79,-.15),wing(.67,-.14),wing(.47,-.19),wing(.19,-.15),wing(.01,-.17)});
for(int k=0;k<5;k++){double span=.56+.079*k;
g.FillPolygon(br,new PointF[]{wing(span,.01),wing(span+.08,-.035),wing(span+.13,-.30+.016*k),wing(span+.02,-.19)});}
g.FillPolygon(br,new PointF[]{proj(-.16,0,0),proj(-.49,side*.146,.018),proj(-.62,side*.18,.046),proj(-.41,0,0)});}
g.FillPolygon(br,new PointF[]{proj(.54,0,.049),proj(.41,0,.076),proj(.35,0,.12),proj(.28,0,.105),proj(.18,0,.075),proj(-.27,0,.05),proj(-.44,0,0),proj(-.17,0,-.068),proj(.09,0,-.10),proj(.24,0,-.064),proj(.37,0,.009)});
}
g.Restore(save);};
Func<double,double> easeSky=x=>{double q=Math.Min(1,Math.Max(0,(x-726)/96));return q*q*(3-2*q);};for(int j=0;j<11;j++){
double u=(t+.16-j*.019-.023*S(j*2)+1)%1;
double x=562+696*u+9*S(10*u+j),y=149-68*(1-Math.Exp(-10*u))-49*u+(19*S(6*u+.63*j)+8*C(13*u+j))*(1-Math.Exp(-22*u));
double beat=u*(178+7*S(j*6.3+1.2*j))+j;
y+=easeSky(x+39)*(20+10*S(13*u+j*.85)+6*C(j*4)-y);bird(x,y,7+2*S(j*4)-3*u,.97+.35*S(u*6+j*.34),.28*S(u*11+j),beat,.15+.8*(.5+.5*S(21*u+j)),(int)(228*Math.Min(1,50*u)));}
for(int j=0;j<3;j++){
double u=(t+.255-j*.089+1)%1;
if(u>.81)continue;
double x=1210-1090*u-620*u*u,y=66+j*31+49*S(7*u+j*.7)-36*S(11*u)+29*u;
double beat=u*(155+j*8)+j*2;
double power=.09+.89*Math.Pow(.5+.5*C(31*u+1.6*j),.7);
y+=easeSky(x)*(136+j*15+6*S(12*u+j)-y);bird(x,y,(13+26*u)*(1-j*.19),2.32+.41*C(9*u+j),.48*S(13*u+.4*j),beat,power,250);}
