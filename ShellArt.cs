using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
[assembly: AssemblyProduct("XMouse")]
[assembly: AssemblyTitle("XMouse")]
[assembly: AssemblyVersion("1.0.0.0")]
partial class Lab{
 static readonly Lazy<Bitmap> shellImage=new Lazy<Bitmap>(buildShell);
 static void renderMouse(Graphics g,float x,float y,float scale){
 var st=g.Save();g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.DrawImage(shellImage.Value,x-68*scale,y-109*scale,136*scale,218*scale);g.Restore(st);}
 static Bitmap buildShell(){
 var image=new Bitmap(544,872,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
 using(var g=Graphics.FromImage(image))using(var body=new GraphicsPath()){
 g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(4,4);g.TranslateTransform(68,109);
 body.AddBezier(0,-98,17,-98,48,-89,50,-75);
 body.AddBezier(50,-75,51,-39,45,-18,51,31);
 body.AddBezier(51,31,58,81,32,98,0,98);
 body.AddBezier(0,98,-32,98,-58,81,-51,31);
 body.AddBezier(-51,31,-45,-18,-51,-39,-50,-75);
 body.AddBezier(-50,-75,-48,-89,-17,-98,0,-98);body.CloseFigure();
 using(var outer=new Pen(Color.FromArgb(224,232,239),1.15f))
 using(var seam=new Pen(Color.FromArgb(177,195,211),.88f))
 using(var fine=new Pen(Color.FromArgb(116,143,166),.6f))
 using(var accent=new Pen(Color.FromArgb(136,230,220),.95f))
 using(var dark=new SolidBrush(Color.FromArgb(17,22,29))){
 g.FillPath(dark,body);g.DrawPath(outer,body);
 // Reflected button and palm-panel seams.
 for(int side=-1;side<=1;side+=2){
 var save=g.Save();g.ScaleTransform(side,1);
 using(var key=new GraphicsPath()){
 key.AddBezier(2,-94,19,-94,42,-85,46,-74);
 key.AddBezier(46,-74,47,-58,45,-29,44,-17);
 key.AddBezier(44,-17,43,-10,24,-7,2,-7);
 key.AddLine(2,-7,2,-22);key.AddLine(2,-22,11,-31);
 key.AddLine(11,-31,11,-79);key.AddLine(11,-79,2,-87);key.CloseFigure();
 g.DrawPath(seam,key);}
 g.DrawBezier(fine,44,-16,43,4,47,27,47,47);
 g.DrawBezier(fine,47,47,46,80,23,94,0,94);
 g.DrawBezier(seam,48,-12,36,0,5,-4,0,-4);
 g.DrawBezier(fine,48,18,44,22,43,42,45,55);
 g.DrawLine(fine,0,-87,0,-97);
 g.Restore(save);}
 using(var slot=roundBox(-8,-79,16,46,7))g.DrawPath(seam,slot);
 using(var wheel=roundBox(-5.8f,-74,11.6f,36,4))g.DrawPath(accent,wheel);
 for(int y=-70;y<=-42;y+=3)g.DrawLine(fine,-5.5f,y,5.5f,y);
 using(var dpiKey=roundBox(-4,-28,8,13,3))g.DrawPath(seam,dpiKey);
 g.DrawLine(accent,-2,-22,2,-22);
 for(int j=0;j<2;j++)using(var sideKey=roundBox(-52-j,-11+j*20,5,17,2)){
 g.FillPath(dark,sideKey);g.DrawPath(seam,sideKey);}
 for(int i=0;i<3;i++)g.DrawLine(accent,-7+i*5,64,-3+i*5,56-i*2);
 }
 }return image;}
}
