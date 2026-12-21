using System;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;
partial class Lab{
 class TransportTest{
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();using(Lab f=new Lab()){
 f.Show();Application.DoEvents();if(!f.external)throw new Exception();
 f.ring.Write(16,1);f.worker.WaitForExit(2000);
 for(int i=0;i<50&&f.external;i++){Thread.Sleep(20);Application.DoEvents();}
 Console.WriteLine(f.Text+" "+f.ok);if(f.external||!f.ok)throw new Exception();f.Close();}
 Console.WriteLine("PASS");}}}
