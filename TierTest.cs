using System;
partial class Lab{
 class TierTest{
 [STAThread]public static void Main(){
 using(Lab f=new Lab()){
 f.seen=true;
 double t=0;
 foreach(int target in f.tiers){
 t+=200;int n=target*2;
 for(int i=0;i<=n;i++){f.observe(IntPtr.Zero,t+1000.0*i/target,12,0);if(i<=target&&f.stable!=0)throw new Exception();}
 t+=2000;if(f.stable!=target)throw new Exception();Console.WriteLine(f.tierSummary());}
 f.infer(430);if(f.stable!=0)throw new Exception();
 foreach(int r in new[]{930,1070,930,1070})f.infer(r);
 if(f.stable!=0)throw new Exception();
 for(int i=0;i<3;i++)f.infer(7860);
 if(f.stable!=8000)throw new Exception();
 f.observe(IntPtr.Zero,t+200,12,0);if(f.stable!=0)throw new Exception();
 Console.WriteLine("PASS");}}}}
