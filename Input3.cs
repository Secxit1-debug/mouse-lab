using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.IO;
partial class Lab:StudioWindow{
 [StructLayout(LayoutKind.Sequential)] struct Device{public ushort page,usage;public uint flags;public IntPtr hwnd;}
 [DllImport("user32.dll",SetLastError=true)]static extern bool RegisterRawInputDevices(Device[] d,uint n,uint size);
 [DllImport("user32.dll")]static extern uint GetRawInputData(IntPtr h,uint cmd,IntPtr p,ref uint size,uint header);
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 IntPtr buf=Marshal.AllocHGlobal(128);
 const int N=262144;
 double[] times=new double[N],dt=new double[N];
 int[] xs=new int[N],ys=new int[N];
 int pos,count;
 double last=-1,px,py;
 Queue<PointF> trail=new Queue<PointF>();
 bool pause=true,ok;
 IntPtr mouse;
 Color mint{get{return Skin.get(Color.FromArgb(111,237,213));}}
 Color muted{get{return Skin.get(Color.FromArgb(161,171,190));}}
 Color blue{get{return Skin.get(Color.FromArgb(160,181,255));}}
 protected override void OnShown(EventArgs e){base.OnShown(e);launch();}
 protected override void WndProc(ref Message m){
 if(m.Msg==0x84&&captionHit(m.LParam)){m.Result=(IntPtr)2;return;}
 if(m.Msg==signal){drain();return;}if(m.Msg==255&&m.WParam==IntPtr.Zero){
 double now=(Stopwatch.GetTimestamp()-origin)*1000.0/Stopwatch.Frequency;
 uint len=128,h=(uint)(8+2*IntPtr.Size);
 uint got=GetRawInputData(m.LParam,0x10000003,buf,ref len,h);
 if(!pause&&(got==uint.MaxValue||got<h+24))readErrors++;if(got!=uint.MaxValue && got>=h+24 && Marshal.ReadInt32(buf)==0){
 IntPtr p=IntPtr.Add(buf,(int)h),id=Marshal.ReadIntPtr(buf,8);
 if((Marshal.ReadInt16(p)&1)==0){
 int f=Marshal.ReadInt16(p,4),x=Marshal.ReadInt32(p,12),y=Marshal.ReadInt32(p,16);
 if((pause||mouse==IntPtr.Zero||id==mouse)&&(x!=0||y!=0))observe(id,now,x,y);
 if(this.m==6&&meter!=null&&(pause||mouse==IntPtr.Zero||mouse==id))meter.raw(now,p,f,x,y);
 if(pause){base.WndProc(ref m);return;}
 if(mouse==IntPtr.Zero)mouse=id;if(mouse!=id){base.WndProc(ref m);return;}
 if(f!=0)keys(now,f,Marshal.ReadInt16(p,6));
 if(x!=0||y!=0)move(now,x,y);
 }}}
 base.WndProc(ref m);}
 void save(){
 using(SaveFileDialog dlg=new SaveFileDialog{Filter="CSV|*.csv",FileName="Mouse-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".csv"}){
 last=-1;if(dlg.ShowDialog()!=DialogResult.OK)return;
 try{using(StreamWriter w=new StreamWriter(dlg.FileName)){w.WriteLine("time_ms,interval_ms,dx,dy");for(int j=count;j>0;j--){int i=(pos+N-j)%N;w.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture,"{0:F5},{1},{2},{3}",times[i],j==count?"":(dt[i]<0?times[i]-times[(i+N-1)%N]:dt[i]).ToString("F5",System.Globalization.CultureInfo.InvariantCulture),xs[i],ys[i]));}}}catch(Exception ex){MessageBox.Show(ex.Message);}}}
 Graphics g;
 void label(string s,float x,float y,float size,Color c){using(Font font=new Font("Microsoft YaHei UI",size,GraphicsUnit.Pixel))using(Brush b=new SolidBrush(c))g.DrawString(s,font,b,x,y);}
 void panel(int x,int y,int w,int h){using(Brush b=new SolidBrush(Skin.get(Color.FromArgb(21,32,49))))g.FillRectangle(b,x,y,w,h);}
 [STAThread]static void Main(string[] args){if(args.Length==4&&args[0]=="--collector"){capture(args);return;}SetProcessDPIAware();Application.EnableVisualStyles();Application.Run(new Lab());}
}

