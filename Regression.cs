using System;
partial class Lab{
 class Regression{
 [STAThread]public static void Main(){
 using(Lab f=new Lab()){
 f.seen=true;
 foreach(int rate in new[]{132,125,132,125,986,1000}){
 int dx=rate==125?1:rate==132?2:6;
 f.restartSample();
 for(int i=0;i<=rate*2;i++)f.observe(IntPtr.Zero,1000.0*i/rate,dx,0);
 Console.WriteLine(f.liveStatus());
 if(f.stable!=(rate<900?0:1000))throw new Exception();
 }
 f.expireSample(2301);if(f.stable!=0||f.observed!=0)throw new Exception();
 f.restartSample();for(int j=0;j<280;j++)f.observe(IntPtr.Zero,j*1000.0/132,22,0);
 Console.WriteLine(f.liveStatus());if(f.stable!=0)throw new Exception();
 f.restartSample();for(int j=0;j<250;j++)f.observe(IntPtr.Zero,j*8,20,0);
 Console.WriteLine(f.liveStatus());if(f.stable!=125)throw new Exception();
 Console.WriteLine("PASS");}}}}
