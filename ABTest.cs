using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class Lab{
 class ABTest{
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();
 using(Lab f=new Lab()){
 f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();f.mode.SelectedIndex=12;
 f.toggle();f.finish(true);if(f.trials.Count!=0)throw new Exception();
 for(int j=0;j<6;j++){
 f.toggle();f.start=f.now-8000;
 for(int i=0;i<=8000;i++)f.move(f.start+i+(i%2)*(j<3?.3:.05),1,0);
 f.finish(true);Console.WriteLine(f.status+" "+f.trials.Count+" "+f.conclusion());
 if(f.trials.Count!=j+1)throw new Exception();
 if(j==2){f.trials.Clear();f.restoreFirm();if(f.trials.Count!=3)throw new Exception();}}
 if(!f.conclusion().StartsWith("B"))throw new Exception();
 using(Bitmap b=new Bitmap(1180,680)){f.DrawToBitmap(b,new Rectangle(0,0,1180,680));using(Bitmap small=new Bitmap(b,826,476))small.Save("ab.png");}
 f.trials[4][2]=1.4;if(!f.conclusion().Contains("重叠"))throw new Exception();
 f.trials[3][5]=f.trials[4][5]=500;if(!f.conclusion().Contains("手速"))throw new Exception();
 f.trials.RemoveAt(5);f.trials.RemoveAt(4);f.trials.RemoveAt(3);f.firmControls();f.hz.SelectedIndex=4;f.toggle();f.start=f.now-8000;
 for(int i=0;i<8000;i++)f.move(f.start+i,1,0);f.finish(true);Console.WriteLine(f.notice);if(f.trials.Count!=3)throw new Exception();
 f.mode.SelectedIndex=0;if(!f.run.Enabled)throw new Exception();f.Close();}}}}
