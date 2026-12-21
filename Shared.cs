using System;
using System.IO.MemoryMappedFiles;
using System.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;
partial class Lab{
 // Separate from the independent receiver ring. One complete foreground sample per request.
 const int snapshot=64+capacity*40, payload=snapshot+128;
 bool sharedOK;
 string recentDiagnostic="请先在「回报率与稳定性」完成一次测试。";
 static void analyze(MemoryMappedViewAccessor v){
 int ticket=v.ReadInt32(snapshot);Thread.MemoryBarrier();
 int size=v.ReadInt32(snapshot+8);
 if(size<2||size>N)return;
 double[] t=new double[size];
 v.ReadArray(payload,t,0,size);
 int[] x=new int[size],y=new int[size];
 v.ReadArray(payload+8*size,x,0,size);v.ReadArray(payload+12*size,y,0,size);
 double sum=0,squares=0,travel=0;
 int n=0;
 for(int i=0;i<size;i++){
 travel+=Math.Sqrt((double)x[i]*x[i]+(double)y[i]*y[i]);
 if(i==0)continue;
 double d=t[i]-t[i-1];if(d<0)return;
 if(d<=100){t[n++]=d;sum+=d;squares+=d*d;}
 }
 if(n==0)return;
 Array.Sort(t,0,n);
 double avg=sum/n;
 v.Write(snapshot+16,n);v.Write(snapshot+24,avg);
 v.Write(snapshot+32,Math.Sqrt(Math.Max(0,squares/n-avg*avg)));
 v.Write(snapshot+40,t[(int)Math.Ceiling(n*.95)-1]);
 v.Write(snapshot+48,t[(int)Math.Ceiling(n*.99)-1]);
 v.Write(snapshot+56,t[(int)Math.Ceiling(n*.999)-1]);
 v.Write(snapshot+64,travel);
 Thread.MemoryBarrier();v.Write(snapshot+4,ticket);
 }
 bool sharedStats(){
 if(!external||truncated||count<2||gaps.Count==0)return false;
 int ticket=ring.ReadInt32(snapshot)+1;
 ring.WriteArray(payload,times,0,count);
 ring.WriteArray(payload+8*count,xs,0,count);ring.WriteArray(payload+12*count,ys,0,count);
 ring.Write(snapshot+8,count);Thread.MemoryBarrier();ring.Write(snapshot,ticket);
 if(!PostMessage(new IntPtr(ring.ReadInt64(32)),signal,IntPtr.Zero,IntPtr.Zero)){fallback();return false;}
 Stopwatch limit=Stopwatch.StartNew();
 while(ring.ReadInt32(snapshot+4)!=ticket){
 if(limit.ElapsedMilliseconds>=250){fallback();return false;}Thread.Sleep(1);}
 Thread.MemoryBarrier();
 if(ring.ReadInt32(snapshot+16)!=gaps.Count||Math.Abs(ring.ReadDouble(snapshot+64)-path)>.001)return false;
 mean=ring.ReadDouble(snapshot+24);sd=ring.ReadDouble(snapshot+32);
 p95=ring.ReadDouble(snapshot+40);p99=ring.ReadDouble(snapshot+48);p999=ring.ReadDouble(snapshot+56);
 return true;
 }
 string analysisLabel(){return sharedOK?"前台直采 · 后台共享分析":"前台直采 · 本地分析";}
 [DllImport("user32.dll",SetLastError=true)]static extern uint GetRawInputBuffer(IntPtr data,ref uint size,uint header);
}
