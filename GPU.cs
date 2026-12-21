using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
partial class Lab{
 partial class GPU:NativeWindow,IDisposable{
 const string gl="opengl32.dll";
 [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr h);
 [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr h,IntPtr d);
 [DllImport("gdi32.dll")]static extern int ChoosePixelFormat(IntPtr dc,byte[] p);
 [DllImport("gdi32.dll")]static extern bool SetPixelFormat(IntPtr dc,int f,byte[] p);
 [DllImport(gl)]static extern IntPtr wglCreateContext(IntPtr d);
 [DllImport(gl)]static extern bool wglMakeCurrent(IntPtr d,IntPtr c);
 [DllImport(gl)]static extern bool wglDeleteContext(IntPtr c);
 [DllImport(gl)]static extern IntPtr glGetString(int t);
 [DllImport(gl)]static extern void glViewport(int x,int y,int w,int h);
 [DllImport(gl)]static extern void glOrtho(double l,double r,double b,double t,double n,double f);
 [DllImport(gl)]static extern void glClear(int m);
 [DllImport(gl)]static extern void glBegin(int mode);
 [DllImport(gl)]static extern void glEnd();
 [DllImport(gl)]static extern void glLineWidth(float w);
 [DllImport(gl)]static extern void glColor3ub(byte r,byte g,byte b);
 [DllImport(gl)]static extern void glVertex2f(float x,float y);
 [DllImport(gl)]static extern void glReadPixels(int x,int y,int w,int h,int format,int type,IntPtr data);
 [DllImport(gl)]static extern int glGetError();
 IntPtr dc,ctx;public string renderer="CPU";const int W=1040,H=625;
 public GPU(){
 try{CreateHandle(new CreateParams{ClassStyle=32,Style=unchecked((int)0x80000000),Width=W,Height=H});
 dc=GetDC(Handle);byte[] p=new byte[40];p[0]=40;p[2]=1;p[4]=37;p[9]=32;
 int format=ChoosePixelFormat(dc,p);if(format==0||!SetPixelFormat(dc,format,p))throw new Exception();
 ctx=wglCreateContext(dc);if(ctx==IntPtr.Zero||!wglMakeCurrent(dc,ctx))throw new Exception();
 string s=Marshal.PtrToStringAnsi(glGetString(0x1F01));
 if(string.IsNullOrEmpty(s)||s.Contains("GDI Generic")||s.Contains("llvmpipe")||s.Contains("SwiftShader"))throw new Exception();
 glViewport(0,0,W,H);glOrtho(0,W,0,H,-1,1);renderer=s;wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);
 }catch{Dispose();}}
 bool enabled,open;
 public void begin(){enabled=ctx!=IntPtr.Zero&&wglMakeCurrent(dc,ctx);if(enabled)glClear(0x4000);}
 public void color(Pen p){if(!enabled)return;if(open)glEnd();glLineWidth(p.Width);glBegin(1);open=true;glColor3ub(p.Color.R,p.Color.G,p.Color.B);}
 public void line(Graphics g,Pen p,int x,int y,int u,int v){if(enabled){glVertex2f(x+.5f,y+.5f);glVertex2f(u+.5f,v+.5f);}else g.DrawLine(p,x,y,u,v);}
 public void finish(Graphics g){
 if(!enabled)return;
 try{if(open)glEnd();open=false;
 using(Bitmap b=new Bitmap(W,H,PixelFormat.Format32bppRgb)){
 var rect=new Rectangle(0,0,W,H);var bits=b.LockBits(rect,ImageLockMode.WriteOnly,b.PixelFormat);
 try{glReadPixels(0,0,W,H,0x80E1,0x1401,bits.Scan0);}finally{b.UnlockBits(bits);}
 if(glGetError()!=0)throw new InvalidOperationException();
 using(var ia=new ImageAttributes()){ia.SetColorKey(Color.Black,Color.Black);g.DrawImage(b,rect,0,0,W,H,GraphicsUnit.Pixel,ia);}}
 }finally{wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);}}
 public void Dispose(){if(ctx!=IntPtr.Zero){wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);wglDeleteContext(ctx);ctx=IntPtr.Zero;}if(dc!=IntPtr.Zero){ReleaseDC(Handle,dc);dc=IntPtr.Zero;}if(Handle!=IntPtr.Zero)DestroyHandle();renderer="CPU";enabled=false;}
 }}

