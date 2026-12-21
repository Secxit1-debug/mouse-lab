using System;
using System.Windows.Forms;
using System.Threading;
partial class Lab{
 partial class XY{
 partial class Reader{
 public void simulate(double origin,int i){lock(queue)queue.Enqueue(new Packet{id=new IntPtr(1),ms=origin+i*.125,x=i%91-45,y=i%53-26});}}
 public void cadence(int rate){rateBox.SelectedIndex=rate;
 if(!reader.ok)throw new Exception("input registration");
 toggle();device=new IntPtr(1);
 var feed=reader;int i=0;var watch=System.Diagnostics.Stopwatch.StartNew();
 var producer=new Thread(new ThreadStart(delegate{
 while(i<32000){while(i<32000&&i<watch.Elapsed.TotalMilliseconds*8)feed.simulate(start,i++);Thread.Sleep(1);}}));
 producer.Start();
 while(watch.ElapsedMilliseconds<4250){Application.DoEvents();Thread.Sleep(1);}
 producer.Join();finish();dirty=false;
 Console.WriteLine("Samples {0} FPS {1:F1} cost {2:F2} ms GPU {3}",active.Count,fps,cost,canvas.enabled);
 if(active.Count!=32000)throw new Exception("lost packets");
 for(int k=0;k<2;k++){sums[k].update(data.series[2+k],0,active.Count);var exact=stats(data.series[2+k].ToArray());for(int j=0;j<4;j++)if(Math.Abs(exact[j]-sums[k].q[j])>.00001)throw new Exception("stats");}
 }}
 class FlowTest{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){f.Show();Application.DoEvents();using(var w=new XY(f,null)){w.Show();Application.DoEvents();for(int i=0;i<4;i++)w.cadence(i);w.Close();}f.Close();}}}}

