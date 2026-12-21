using System;
using System.IO;
using System.Windows.Forms;
partial class Lab{class Replay52{
[STAThread]public static void Main(){
 using(Lab f=new Lab()){
 f.Show();Application.DoEvents();f.clear();f.rate=1000;f.m=0;f.start=0;
 using(var r=new BinaryReader(Console.OpenStandardInput()))for(int i=0;i<7734;i++)f.move(r.ReadDouble(),r.ReadInt32(),r.ReadInt32());
 f.summarize();Console.WriteLine(f.sharedOK+" "+f.result);
 if(!f.sharedOK||Math.Round(1000/f.mean,1)!=999.9||Math.Round(f.p99,3)!=2.183)throw new Exception();
 f.Close();}}}}
