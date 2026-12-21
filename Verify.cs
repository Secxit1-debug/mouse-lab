using System;
using System.IO;
using System.Windows.Forms;
partial class Lab{
 class VerifyLab:Lab{protected override void OnDeactivate(EventArgs e){} protected override void WndProc(ref Message msg){if(msg.Msg==255){DefWndProc(ref msg);return;}base.WndProc(ref msg);}} class Verify{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(Lab f=new VerifyLab()){
 f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();f.mode.SelectedIndex=1;
 foreach(int n in new[]{3100,3300,3200}){
 f.toggle();double t=f.now;
 while(f.now-t<570)Application.DoEvents();if(f.pause)throw new Exception();
 f.move(f.now,100,0);f.move(f.now,n-100,0);
 while(!f.pause&&f.now-f.last<1100)Application.DoEvents();
 Console.WriteLine(f.headline+" "+(f.now-f.last)+" "+f.explain);
 if(!f.pause||f.now-f.last<500)throw new Exception();}
 if(!f.headline.Contains("812.8")||!f.explain.Contains("1.60"))throw new Exception();
 f.Close();}}}}


