using System;
using System.Windows.Forms;
partial class Lab{
 partial class ClickMeter{
 public void motion(){
 int events=0;paints=0;
 double start=now;
 while(now-start<3500){
 while(events<82&&now-start>=events*43){packet(events%2==0?1:2,0,now);events++;}
 Application.DoEvents();System.Threading.Thread.Sleep(1);}
 Console.WriteLine("frames {0}, avg FPS {1:F1}, transitions {2}",paints,paints*1000/(now-start),events);
 if(events!=82||paints<1||keys[0].down+keys[0].up!=events)throw new Exception("dropped");
 start=now;while(now-start<880){Application.DoEvents();System.Threading.Thread.Sleep(1);}
 if(frames!=null)throw new Exception("idle");
 Console.WriteLine("PASS");
 }}
 class MotionTest{[STAThread] public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){f.Show();f.nav[6].PerformClick();{var d=f.meter;Application.DoEvents();d.motion();f.nav[0].PerformClick();}f.Close();}}}}
