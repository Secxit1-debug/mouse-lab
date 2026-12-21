using System;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.IO.MemoryMappedFiles;
using System.Threading;
partial class Lab{
 const int signal=0x8512,capacity=32768,bytes=payload+16*N;
 MemoryMappedFile map;MemoryMappedViewAccessor ring;Process worker;
 long origin=Stopwatch.GetTimestamp();int consumed;bool external,closing;
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 [DllImport("user32.dll")]static extern bool PostMessage(IntPtr h,int m,IntPtr w,IntPtr l);
 class Sink:Form{
 MemoryMappedViewAccessor r;int pid,seq;IntPtr target,mem=Marshal.AllocHGlobal(65536);
 System.Windows.Forms.Timer life=new System.Windows.Forms.Timer{Interval=250};
 public Sink(MemoryMappedViewAccessor r,int pid,IntPtr target){
 this.r=r;this.pid=pid;this.target=target;
 life.Tick+=delegate{uint owner;GetWindowThreadProcessId(target,out owner);if(owner!=pid||r.ReadInt32(16)!=0){life.Stop();Application.ExitThread();}};life.Start();}
 public bool register(){bool good=RegisterRawInputDevices(new Device[]{new Device{page=1,usage=2,flags=256,hwnd=Handle}},1,(uint)Marshal.SizeOf(typeof(Device)));r.Write(32,Handle.ToInt64());r.Write(8,good?1:-1);return good;}
 protected override void Dispose(bool d){if(d){life.Dispose();if(mem!=IntPtr.Zero){Marshal.FreeHGlobal(mem);mem=IntPtr.Zero;}}base.Dispose(d);}
 void record(IntPtr data,long tick,int h){
 if(Marshal.ReadInt32(data)!=0)return;
 IntPtr p=IntPtr.Add(data,h);
 if((Marshal.ReadInt16(p)&1)!=0)return;
 int read=r.ReadInt32(4);
 if(unchecked((uint)(seq-read))>=capacity){r.Write(12,1);}
 else{
 int off=64+(seq&(capacity-1))*40;
 r.Write(off+32,seq);r.Write(off,tick);r.Write(off+8,Marshal.ReadIntPtr(data,8).ToInt64());
 r.Write(off+16,Marshal.ReadInt32(p,12));r.Write(off+20,Marshal.ReadInt32(p,16));
 r.Write(off+24,(int)Marshal.ReadInt16(p,4));r.Write(off+28,(int)Marshal.ReadInt16(p,6));
 Thread.MemoryBarrier();r.Write(0,++seq);
 

 }}
 bool buffered=true;
 void batch(uint h){
 if(!buffered||IntPtr.Size!=8)return;
 for(int pass=0;pass<4;pass++){
 uint size=65536;
 uint n=GetRawInputBuffer(mem,ref size,h);
 if(n==0)return;
 if(n==uint.MaxValue){buffered=false;r.Write(48,-1);return;}
 r.Write(40,r.ReadInt32(40)+(int)n);
 int offset=0;
 long tick=Stopwatch.GetTimestamp();
 for(uint i=0;i<n;i++){
 if(offset>65536-h){r.Write(20,r.ReadInt32(20)+1);return;}
 IntPtr data=IntPtr.Add(mem,offset);
 int bytes=Marshal.ReadInt32(data,4);
 if(bytes<h||bytes>65536-offset){r.Write(20,r.ReadInt32(20)+1);return;}
 if(bytes>=h+24)record(data,tick,(int)h);
 offset+=(bytes+7)&~7;
 }
 }}
 protected override void WndProc(ref Message m){
 if(m.Msg==signal&&r!=null){analyze(r);return;}
 if(m.Msg==255&&r!=null&&r.ReadInt32(24)==1){
 long tick=Stopwatch.GetTimestamp();uint owner;GetWindowThreadProcessId(GetForegroundWindow(),out owner);
 if(owner==pid){
 uint n=128,h=(uint)(8+2*IntPtr.Size);
 uint got=GetRawInputData(m.LParam,0x10000003,mem,ref n,h);
 if(got==uint.MaxValue||got<h+24)r.Write(20,r.ReadInt32(20)+1);
 else record(mem,tick,(int)h);
 batch(h);
 }}
 base.WndProc(ref m);}
 }
 static void capture(string[] a){
 try{using(var file=MemoryMappedFile.OpenExisting(a[1]))using(var view=file.CreateViewAccessor())using(var sink=new Sink(view,int.Parse(a[2]),new IntPtr(long.Parse(a[3])))){if(sink.register())Application.Run();}}catch(Exception){}}
 void launch(){
 try{
 string key="MouseLab_"+Guid.NewGuid().ToString("N");
 map=MemoryMappedFile.CreateNew(key,bytes);ring=map.CreateViewAccessor();
 worker=Process.Start(new ProcessStartInfo(typeof(Lab).Assembly.EntryPoint.DeclaringType==typeof(Lab)?Application.ExecutablePath:System.IO.Path.Combine(Application.StartupPath,"XMouse.exe"),"--collector "+key+" "+Process.GetCurrentProcess().Id+" "+Handle.ToInt64()){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden});
 for(int i=0;i<150&&ring.ReadInt32(8)==0&&!worker.HasExited;i++)Thread.Sleep(10);
 external=ring.ReadInt32(8)==1&&!worker.HasExited;
 }catch(Exception){external=false;}
 ok=RegisterRawInputDevices(new Device[]{new Device{page=1,usage=2,flags=0,hwnd=Handle}},1,(uint)Marshal.SizeOf(typeof(Device)));
 if(external){
 Text+="   /   前台直采";
 worker.Exited+=delegate{try{if(!closing)BeginInvoke((Action)fallback);}catch(InvalidOperationException){}};worker.EnableRaisingEvents=true;
 }else fallback();
 FormClosed+=delegate{closing=true;if(ring!=null){ring.Write(16,1);ring.Dispose();map.Dispose();}if(worker!=null)worker.Dispose();};}
 int batchStart,bgCount;double bgFirst,bgLast;
 string comparison(){if(!external||bgLast-bgFirst<.8*(last-first)||bgCount<20||bgLast-bgFirst<1000||ring.ReadInt32(20)!=errorStart)return "前台直采 · 无有效后台对照";
 return string.Format("前台 {0:F1} Hz   /   后台独立对照 {1:F0} Hz",mean>0?1000/mean:0,(bgCount-1)*1000/(bgLast-bgFirst));}
 void fallback(){if(closing)return;external=false;if(ring!=null)ring.Write(16,1);Text="XMouse 1.0   /   前台直采";Invalidate();}
 void drain(){
 if(!external||closing)return;
 if(ring.ReadInt32(12)!=0){fallback();return;}
 int until=ring.ReadInt32(0);Thread.MemoryBarrier();
 while(consumed!=until){
 int o=64+(consumed&(capacity-1))*40;if(ring.ReadInt32(o+32)!=consumed){fallback();return;}consumed++;
 double t=(ring.ReadInt64(o)-origin)*1000.0/Stopwatch.Frequency;
 IntPtr id=new IntPtr(ring.ReadInt64(o+8));int x=ring.ReadInt32(o+16),y=ring.ReadInt32(o+20),f=ring.ReadInt32(o+24),v=ring.ReadInt32(o+28);
 if(!pause&&m==0&&t>=start&&mouse!=IntPtr.Zero&&id==mouse&&(x!=0||y!=0)){
 bucket(back,t);if(bgCount++==0)bgFirst=t;bgLast=t;}
 }
 Thread.MemoryBarrier();ring.Write(4,consumed);}
}


