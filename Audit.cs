using System;
using System.Windows.Forms;
partial class Lab{
 partial class Pro{
 public void auditFit(){
 a=(IntPtr)1;b=(IntPtr)2;an="A";bn="B";toggle();
 for(int i=0;i<1000;i++){packet(a,begin+i,10,0,0,0);packet(b,begin+i,(i>=400&&i<500)?13:10,0,0,0);}
 finish();if(msg.Contains("DPI"))throw new Exception();Console.WriteLine(msg+" "+fitNote);
 }}
 class Audit{
 [STAThread]public static void Main(){using(Lab f=new Lab()){
 f.clear();f.rate=1000;f.nominal=800;f.dist=10;
 for(int i=0;i<=7500;i++)f.move(i+(i>=3500?500:0),1,0);
 f.summarize();f.interpret();if(f.breaks100!=1||f.peakGap!=501||f.result.Contains("100.0 / 100"))throw new Exception();Console.WriteLine(f.headline+" "+f.result+" max="+f.peakGap);
 using(Pro p=new Pro(f)){p.auditFit();}
 }}}
}
