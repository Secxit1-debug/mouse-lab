using System;
using System.Drawing;
using System.Threading;
using System.Runtime.InteropServices;
partial class Lab{
 [StructLayout(LayoutKind.Sequential)]struct PlotRect{public int l,t,r,b;}
 [DllImport("user32.dll")]static extern bool InvalidateRect(IntPtr hwnd,ref PlotRect rect,bool erase);
 [DllImport("winmm.dll")]static extern uint timeBeginPeriod(uint ms);
 [DllImport("winmm.dll")]static extern uint timeEndPeriod(uint ms);
 Thread chartClock;volatile bool chartStop;
 int chartFrames,chartTotal;double chartStamp,chartFps;
 void startChart(){
 stopChart();chartStop=false;chartFrames=chartTotal=0;chartStamp=now;chartFps=0;
 IntPtr hwnd=Handle;
 chartClock=new Thread(new ThreadStart(delegate{
 bool fine=timeBeginPeriod(1)==0;
 try{
 var rect=new PlotRect{l=207,t=169,r=1153,b=526};
 double due=now;
 while(!chartStop){
 double t=now;
 if(t<due){Thread.Sleep(Math.Max(1,Math.Min(8,(int)(due-t))));continue;}
 InvalidateRect(hwnd,ref rect,false);
 due+=1000.0/144;if(due<t)due=t+1000.0/144;
 }}finally{if(fine)timeEndPeriod(1);}
 })){IsBackground=true};chartClock.Start();}
 void stopChart(){chartStop=true;if(chartClock!=null){chartClock.Join();chartClock=null;}}
 void notePaint(){
 chartTotal++;chartFrames++;double t=now;
 if(t-chartStamp>=500){chartFps=chartFrames*1000.0/(t-chartStamp);chartStamp=t;chartFrames=0;}}
 // Absolute event times in the existing circular buffer. Use (t-250, t].
 int through(double t){
 int l=0,h=count,baseIndex=pos-count+N;
 while(l<h){int i=(l+h)/2;if(times[(baseIndex+i)%N]<=t)l=i+1;else h=i;}
 return l;}
 double rolling(double ms){
 double width=Math.Min(windowMs,ms);
 if(width<=0)return 0;
 return (through(start+ms)-(ms<=windowMs?0:through(start+ms-windowMs)))*1000.0/width;}
 void curve(double ms,double top){
 int n=(int)Math.Ceiling(ms/8);if(n==0)return;
 var points=new PointF[n+1];
 for(int i=0;i<=n;i++){
 double t=Math.Min(ms,i*8);
 double hz=rolling(Math.Max(Math.Min(ms,8),t));

 points[i]=new PointF(102+(float)(506*t/8000),466-(float)(192*Math.Min(top,hz)/top));}
 var tip=points[n];
 using(var path=new System.Drawing.Drawing2D.GraphicsPath())
 using(var area=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,274,1,193),Color.FromArgb(83,mint),Color.FromArgb(3,mint),90f))
 using(var pen=new Pen(mint,2f)){
 path.AddLines(points);path.AddLine(tip.X,466,102,466);path.CloseFigure();g.FillPath(area,path);
 drawMarks();pen.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;g.DrawLines(pen,points);}
 if(!pause){
 using(var pen=new Pen(Color.FromArgb(100,mint)))g.DrawLine(pen,tip.X,274,tip.X,466);
 using(var glow=new SolidBrush(Color.FromArgb(65,mint)))g.FillEllipse(glow,tip.X-8,tip.Y-8,16,16);
 g.FillEllipse(Brushes.Turquoise,tip.X-4,tip.Y-4,8,8);
 }}
}
