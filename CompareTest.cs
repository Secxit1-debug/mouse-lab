using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
partial class Lab{class CompareTest{
[STAThread]public static void Main(){Application.EnableVisualStyles();using(Lab f=new Lab()){
 f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();
 foreach(int hz in new[]{1000,2000,4000,8000,132}){
 f.hz.Text=(hz==132?1000:hz).ToString();f.toggle();f.start=f.now-8000;
 for(int i=0;i<8*hz;i++)f.move(f.start+i*1000.0/hz,8,0);
 f.bgCount=1000;f.bgFirst=f.start;f.bgLast=f.start+7992;
 for(int i=0;i<1000;i++)f.bucket(f.back,f.start+i*8);
 f.finish(true);Console.WriteLine(f.headline+" "+f.comparison()+" "+f.result);
 if(!f.sharedOK||Math.Abs(1000/f.mean-hz)>.01||hz>=1000&&!f.backgroundLimited||hz==132&&!f.mismatch)throw new Exception();
 if(hz==1000)using(Bitmap bm=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bm,new Rectangle(Point.Empty,bm.Size));bm.Save("Compare.png");}
 }f.Close();}}}}
