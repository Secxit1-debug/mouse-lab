using System;
using System.Windows.Forms;
partial class Lab{
 class TimelineTest{
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();
 foreach(int scale in new[]{1,8})using(var f=new VerifyLab()){
 f.Show();Application.DoEvents();f.hz.Text=(1000*scale).ToString();f.toggle();int i=0;
 try{
 while(f.elapsed<7000&&!f.pause){
 double until=f.elapsed*scale;while(i+1<=until){i++;if(i<=2000*scale||i>2600*scale)f.move(f.start+(double)i/scale,1,1);}
 Application.DoEvents();System.Threading.Thread.Sleep(1);}
 Console.WriteLine("duration={0:F0} frames={1} avg={2:F1} samples={3}",f.elapsed,f.chartTotal,1000*f.chartTotal/f.elapsed,f.count);
 if(f.pause||f.rolling(2000)!=1000*scale||f.rolling(2125)!=500*scale||f.rolling(2400)!=0||f.rolling(2850)!=1000*scale||f.count!=i-600*scale)throw new Exception("rolling");
 WindowsTest.shot(f,"Live"+scale);f.speedButton.PerformClick();if(f.windowMs!=32||f.rolling(2016)!=500*scale||f.rolling(2032)!=0||f.rolling(2632)!=1000*scale)throw new Exception("32ms");f.speedButton.PerformClick();if(f.windowMs!=250)throw new Exception("250ms");f.graphSwitch.PerformClick();Application.DoEvents();f.graphSwitch.PerformClick();
 }finally{f.finish(false);}
 if(f.chartClock!=null)throw new Exception("clock");
 f.Close();}}}}

