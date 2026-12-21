using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
partial class Lab{
 struct Edge{
 public Color c;public float x,y,u,v;
 public Edge(Color col,float a,float b,float d,float e){c=col;x=a;y=b;u=d;v=e;}
 }
 partial class GPU{
 [DllImport("gdi32.dll")]static extern bool SwapBuffers(IntPtr d);
 [DllImport(gl)]static extern void glClearColor(float r,float g,float b,float a);
 [DllImport(gl)]static extern void glNewList(uint n,int mode);
 [DllImport(gl)]static extern void glEndList();
 [DllImport(gl)]static extern void glCallList(uint i);
 [DllImport(gl)]static extern void glLoadIdentity();
 [DllImport(gl)]static extern void glFlush();
 public bool direct(Plot p,List<Edge> items,List<Edge> overlay,bool changed){
 if(ctx==IntPtr.Zero)return false;
 IntPtr h=p.Handle,d=GetDC(h);
 try{if(!p.format){
 byte[] spec=new byte[40];spec[0]=40;spec[2]=1;spec[4]=37;spec[9]=32;
 int f=ChoosePixelFormat(d,spec);if(f==0||!SetPixelFormat(d,f,spec))return false;p.format=true;}
 if(!wglMakeCurrent(d,ctx))return false;
 glViewport(0,0,p.Width,p.Height);glLoadIdentity();glOrtho(0,p.Width,p.Height,0,-1,1);
 Color bg=Look.card;glClearColor(bg.R/255f,bg.G/255f,bg.B/255f,1);glClear(0x4000);
 if(changed){glNewList(1,0x1300);emit(items);glEndList();}
 glCallList(1);emit(overlay);glFlush();return glGetError()==0&&SwapBuffers(d);
 }finally{wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);ReleaseDC(h,d);}}
 void emit(List<Edge> strokes){glBegin(1);foreach(Edge e in strokes){glColor3ub(e.c.R,e.c.G,e.c.B);glVertex2f(e.x+.5f,e.y+.5f);glVertex2f(e.u+.5f,e.v+.5f);}glEnd();}
 }
 class Plot:Control{
 public bool format,dirty=true,soft;public GPU engine;int softFrames;
 public List<Edge> lines=new List<Edge>(),cursor=new List<Edge>();
 public Plot(){SetStyle(ControlStyles.Opaque|ControlStyles.UserPaint|ControlStyles.Selectable,true);TabStop=true;Cursor=Cursors.Cross;engine=new GPU();}
 protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ClassStyle|=32;return cp;}}
 protected override void Dispose(bool d){if(d&&engine!=null)engine.Dispose();base.Dispose(d);}
 protected override void OnPaint(PaintEventArgs e){
 if(!soft&&engine.direct(this,lines,cursor,dirty)){dirty=false;softFrames=0;return;}
 soft=true;if(++softFrames>=120){soft=false;softFrames=0;}
 e.Graphics.Clear(Skin.get(Color.FromArgb(21,31,47)));using(Pen p=new Pen(Skin.get(Color.White))){
 foreach(var set in new[]{lines,cursor})foreach(var q in set){p.Color=q.c;e.Graphics.DrawLine(p,q.x,q.y,q.u,q.v);}}}
 }
}
