using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Collections.Generic;
partial class Lab{
 partial class XY{
 // ID2D1Factory and ID2D1DCRenderTarget. Use a hardware target only.
 sealed class Canvas:IDisposable{
 [StructLayout(LayoutKind.Sequential)]struct Props{public int type,format,alpha;public float x,y;public int usage,level;}
 [StructLayout(LayoutKind.Sequential)]struct RGBA{public float r,g,b,a;}
 [DllImport("d2d1.dll")]static extern int D2D1CreateFactory(int type,ref Guid id,IntPtr opt,out IntPtr factory);
 delegate int Create(IntPtr f,ref Props p,out IntPtr t);
 delegate int Bind(IntPtr t,IntPtr dc,ref Rectangle rect);
 delegate int Brush(IntPtr t,ref RGBA c,IntPtr p,out IntPtr b);
 delegate void Begin(IntPtr t);
 delegate int End(IntPtr t,IntPtr a,IntPtr b);
 delegate void Line(IntPtr t,PointF a,PointF b,IntPtr brush,float width,IntPtr style);
 delegate void Mode(IntPtr t,int mode);
 static T call<T>(IntPtr obj,int slot)where T:class{return Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj),slot*IntPtr.Size),typeof(T)) as T;}
 IntPtr f,t,dc;Graphics g;Line draw;bool failed;
 Dictionary<int,IntPtr> colors=new Dictionary<int,IntPtr>();
 public bool enabled{get{return t!=IntPtr.Zero;}}
 public bool begin(Graphics graphics,Rectangle area){
 if(failed)return false;
 try{
 if(!enabled){
 var id=new Guid("06152247-6f50-465a-9245-118bfd3b6007");
 Marshal.ThrowExceptionForHR(D2D1CreateFactory(0,ref id,IntPtr.Zero,out f));
 var props=new Props{type=2,format=87,alpha=3,x=96,y=96};
 Marshal.ThrowExceptionForHR(call<Create>(f,16)(f,ref props,out t));
 draw=call<Line>(t,15);call<Mode>(t,32)(t,1);
 }
 g=graphics;dc=g.GetHdc();
 Marshal.ThrowExceptionForHR(call<Bind>(t,57)(t,dc,ref area));
 call<Begin>(t,48)(t);return true;
 }catch{Dispose();return false;}}
 public void line(Pen p,float x,float y,float u,float v){
 int key=p.Color.ToArgb();IntPtr b;
 if(!colors.TryGetValue(key,out b)){
 Color c=p.Color;var rgb=new RGBA{r=c.R/255f,g=c.G/255f,b=c.B/255f,a=c.A/255f};
 Marshal.ThrowExceptionForHR(call<Brush>(t,8)(t,ref rgb,IntPtr.Zero,out b));colors.Add(key,b);}
 draw(t,new PointF(x+.5f,y+.5f),new PointF(u+.5f,v+.5f),b,p.Width,IntPtr.Zero);}
 public bool end(){
 int hr=call<End>(t,49)(t,IntPtr.Zero,IntPtr.Zero);release();
 if(hr<0)Dispose();return hr>=0;}
 void release(){if(dc!=IntPtr.Zero){g.ReleaseHdc(dc);dc=IntPtr.Zero;}}
 public void Dispose(){failed=true;release();foreach(var b in colors.Values)Marshal.Release(b);colors.Clear();if(t!=IntPtr.Zero)Marshal.Release(t);if(f!=IntPtr.Zero)Marshal.Release(f);t=f=IntPtr.Zero;}
 }
 }
}
