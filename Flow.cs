using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
partial class Lab{
 partial class XY{
 struct Packet{public double ms;public int x,y;public IntPtr id;}
 sealed partial class Reader:NativeWindow,IDisposable{
 readonly XY owner;Thread worker;ManualResetEvent ready=new ManualResetEvent(false);
 IntPtr memory;public bool ok;public volatile bool recording;
 readonly Queue<Packet> queue=new Queue<Packet>();
 [DllImport("user32.dll")]static extern bool PostMessage(IntPtr w,int msg,IntPtr a,IntPtr b);
 public Reader(XY w){owner=w;worker=new Thread(loop){IsBackground=true};worker.Start();ready.WaitOne();}
 void loop(){
 try{memory=Marshal.AllocHGlobal(128);CreateHandle(new CreateParams{Parent=new IntPtr(-3)});
 ok=owner.route(Handle);ready.Set();if(ok)Application.Run();}
 finally{if(Handle!=IntPtr.Zero)DestroyHandle();Marshal.FreeHGlobal(memory);ready.Set();}}
 protected override void WndProc(ref Message m){
 if(m.Msg==0x8021){Application.ExitThread();return;}
 if(m.Msg==255&&recording&&m.WParam==IntPtr.Zero){
 double t=owner.host.now;uint n=128,h=(uint)(8+2*IntPtr.Size);
 uint got=GetRawInputData(m.LParam,0x10000003,memory,ref n,h);
 if(got!=uint.MaxValue&&got>=h+24&&Marshal.ReadInt32(memory)==0){
 IntPtr p=IntPtr.Add(memory,(int)h);int x=Marshal.ReadInt32(p,12),y=Marshal.ReadInt32(p,16);
 if((Marshal.ReadInt16(p)&1)==0&&(x!=0||y!=0))lock(queue)if(recording&&queue.Count<N)
 queue.Enqueue(new Packet{ms=t,x=x,y=y,id=Marshal.ReadIntPtr(memory,8)});}}
 base.WndProc(ref m);}
 public bool take(out Packet p){lock(queue){if(queue.Count>0){p=queue.Dequeue();return true;}p=new Packet();return false;}}
 public void Dispose(){recording=false;if(ok)PostMessage(Handle,0x8021,IntPtr.Zero,IntPtr.Zero);worker.Join();ready.Dispose();}
 }
 Reader reader;
 void collect(){
 Packet p;if(reader==null)return;
 while(reader.take(out p)){
 if(!live||p.ms<start)continue;
 if(device==IntPtr.Zero){device=p.id;string kind;data.title=Lab.identify(device,out kind);}
 if(device==p.id)push(p.ms-start,p.x,p.y);}}
 [DllImport("winmm.dll")]static extern uint timeBeginPeriod(uint ms);
 [DllImport("winmm.dll")]static extern uint timeEndPeriod(uint ms);
 Thread pulse;volatile bool halt;int pending;double next;bool precision;
 ComboBox rateBox=new ComboBox{Bounds=new Rectangle(211,14,110,30),DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=Look.raised,ForeColor=Skin.get(Color.White)};
 void initRate(){
 rateBox.Items.AddRange(new object[]{"60 FPS","120 FPS","144 FPS","240 FPS"});
 rateBox.SelectedIndex=1;Controls.Add(rateBox);}
 void clock(bool on){
 if(reader!=null)reader.recording=on;
 if(!on){halt=true;if(pulse!=null)pulse.Join();pulse=null;if(precision)timeEndPeriod(1);precision=false;return;}
 if(pulse!=null)return;
 precision=timeBeginPeriod(1)==0;next=sampleStart=host.now;frames=0;
 halt=false;fps=0;
 pulse=new Thread(new ThreadStart(delegate{
 while(!halt){
 double wait=Interlocked.CompareExchange(ref next,0,0)-host.now;
 if(wait>0||Interlocked.Exchange(ref pending,1)!=0){Thread.Sleep(Math.Max(1,Math.Min(10,(int)wait)));continue;}
 try{BeginInvoke((Action)tick);}catch(InvalidOperationException){Interlocked.Exchange(ref pending,0);return;}
 }
 })){IsBackground=true};pulse.Start();}
 void tick(){
 try{if(!live||paused||IsDisposed)return;
 double t=host.now;if(t<next)return;
 double step=1000.0/new[]{60,120,144,240}[rateBox.SelectedIndex];
 Interlocked.Exchange(ref next,next+step>t?next+step:t+step);
 int n=active.Count;collect();if(active.Count!=n)full();
 }finally{Interlocked.Exchange(ref pending,0);}}
 double sampleStart,cost,fps;int frames;
 sealed class Summary{
 public int start=-1,stop;public double max,mean,m2;SortedDictionary<int,int> bins=new SortedDictionary<int,int>();
 public double[] q=new double[4];
 public void update(List<double> a,int l,int r){
 if(l==start&&r==stop)return;
 if(l!=start||r<stop){start=stop=l;max=mean=m2=0;bins.Clear();}
 for(;stop<r;stop++){int v=(int)a[stop],count;bins.TryGetValue(v,out count);bins[v]=count+1;
 max=Math.Max(max,Math.Abs((double)v));double delta=v-mean;mean+=delta/(stop-l+1);m2+=delta*(v-mean);}
 int n=r-l;if(n==0)return;int i=0;double med=0;
 foreach(var b in bins){int end=i+b.Value;if(i<=(n-1)/2&&end>(n-1)/2)med+=b.Key*.5;if(i<=n/2&&end>n/2)med+=b.Key*.5;
 if(end>=Math.Ceiling(n*.95)){q[3]=b.Key;break;}i=end;}
 q[0]=mean;q[1]=Math.Sqrt(Math.Max(0,m2/n));q[2]=med;}
 }
 Summary[] sums={new Summary(),new Summary()};
 Canvas canvas=new Canvas();Bitmap cache;bool gpu;
 void stroke(Graphics g,Pen p,float x,float y,float u,float v){if(gpu)canvas.line(p,x,y,u,v);else g.DrawLine(p,x,y,u,v);}
 int lastStop=-1,mask;double lastLo,lastHi;
 void graph(Graphics g,int begin,int stop,double extent){
 int flags=session.Checked?64:0;for(int i=0;i<6;i++)if(layer[i].Checked)flags|=1<<i;
 if(cache==null||cache.Size!=ClientSize||lastStop!=stop||mask!=flags||lastLo!=lo||lastHi!=hi){
 if(cache==null||cache.Size!=ClientSize){if(cache!=null)cache.Dispose();cache=new Bitmap(ClientSize.Width,ClientSize.Height,System.Drawing.Imaging.PixelFormat.Format32bppRgb);}
 using(var cg=Graphics.FromImage(cache)){
 cg.Clear(Look.card);
 using(var p=new Pen(Look.edge))for(int j=0;j<=8;j++){
 int x=plot.Left+j*plot.Width/8,y=plot.Top+plot.Height/2+(int)((j-4)*plot.Height*.115);
 cg.DrawLine(j==4?Pens.SlateGray:p,plot.Left,y,plot.Right,y);cg.DrawLine(p,x,plot.Top,x,plot.Bottom);}
 gpu=canvas.begin(cg,ClientRectangle);
 bool retry=gpu;try{for(int k=0;k<2;k++)if(layer[k].Checked)trace(cg,k,begin,stop,extent);
 if(gpu)gpu=canvas.end();}
 catch(ExternalException){canvas.Dispose();gpu=false;}
 if(!gpu&&retry){for(int k=0;k<2;k++)if(layer[k].Checked)trace(cg,k,begin,stop,extent);}
 }
 mask=flags;lastStop=stop;lastLo=lo;lastHi=hi;}
 g.DrawImage(cache,plot,plot,GraphicsUnit.Pixel);}
 }
}


