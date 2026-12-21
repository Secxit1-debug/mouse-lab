using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
partial class Lab{
 class Check{
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();
 using(Lab f=new Lab()){
 f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();if(!f.ok)throw new Exception();
 foreach(int i in new[]{0,1,3,6,10,11}){
 f.mode.SelectedIndex=i;if(f.guide.GetToolTip(f.helpIcon).Length<20||f.helpIcon.Right>442||f.guide.ToolTipTitle!=f.modes[i])throw new Exception();
 if(i<10){f.hz.SelectedIndex=6;f.toggle();
 if(i==0)for(int j=0;j<16001;j++)f.move(f.start+j*.125,1,0);
 else if(i==6){f.keys(100,1,0);f.keys(120,2,0);f.keys(135,1,0);f.keys(160,1024,120);f.keys(180,1024,-120);}
 else if(i==3)f.start-=10000;
 
 else if(i>=7)f.keys(f.now,1,0);
 else for(int j=0;j<3150;j++)f.move(f.start+j*(i==5?.2:1),1,0);
 f.finish(true);Console.WriteLine(i+" "+f.status+" "+f.result);
 if(f.status!="已保存"||i==0&&f.score!=100||i==6&&(f.quick[0]!=1||f.rev!=1))throw new Exception();
 }
 using(Bitmap b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,f.Bounds.Size==b.Size?new Rectangle(Point.Empty,b.Size):f.Bounds);using(Bitmap a=new Bitmap(b,1180,710))a.Save("page"+i+".png");}
 }
 Console.WriteLine(f.history.Items.Count);f.Close();}}}}

