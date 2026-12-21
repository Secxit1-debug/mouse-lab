using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
partial class Lab{
 partial class GPU{
 [DllImport("opengl32.dll")]static extern void glReadBuffer(int buffer);
 public Bitmap pixels(Plot p){
 IntPtr d=GetDC(p.Handle);if(!wglMakeCurrent(d,ctx))throw new Exception();
 Bitmap bm=new Bitmap(p.Width,p.Height,PixelFormat.Format32bppRgb);
 var bits=bm.LockBits(new Rectangle(0,0,p.Width,p.Height),ImageLockMode.WriteOnly,bm.PixelFormat);
 glReadBuffer(0x0404);glReadPixels(0,0,p.Width,p.Height,0x80E1,0x1401,bits.Scan0);bm.UnlockBits(bits);
 wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);ReleaseDC(p.Handle,d);bm.RotateFlip(RotateFlipType.RotateNoneFlipY);return bm;}
 }
 partial class Quad{
 public void verifyDraw(){
 tick=3000;mark();foreach(Plot p in panels)p.Update();
 using(Bitmap frame=new Bitmap(Width,Height)){
 DrawToBitmap(frame,new Rectangle(Point.Empty,Size));
 using(Graphics g=Graphics.FromImage(frame))foreach(Plot p in panels){if(p.soft)continue;using(Bitmap b=p.engine.pixels(p)){
 int n=0;for(int x=0;x<b.Width;x++)for(int y=0;y<b.Height;y++){var c=b.GetPixel(x,y);if(c.G>200&&c.B>170&&c.R<140)n++;}
 Console.WriteLine("teal pixels "+n);g.DrawImageUnscaled(b,new Point(p.Left+PointToScreen(Point.Empty).X-Left,p.Top+PointToScreen(Point.Empty).Y-Top));}}
 frame.Save("Quad.png");using(Bitmap small=new Bitmap(frame,740,470))small.Save("small5.png");}
 }}
}

