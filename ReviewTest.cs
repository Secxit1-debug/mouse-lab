using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
partial class Lab{
 class ReviewTest{
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();using(Lab f=new Lab()){
 f.Show();Application.DoEvents();
 for(int n=0;n<2;n++){f.clear();f.nominal=800;f.rate=8000;
 for(int i=0;i<64000;i++)f.move(i*.125+(i>=32000?3+n:0),1,i%50==0?1:0);f.remember();}
 if(f.current.series[0][32000]!=4.125)throw new Exception();
 string path=Path.GetTempFileName();File.WriteAllText(path,"time_ms,interval_ms,dx,dy\n100,,1,0\n110,10,1,1");
 if(Recording.read(path).duration!=10)throw new Exception();
 using(Review w=new Review(f.current,f.previous)){w.Show();Application.DoEvents();
 foreach(Control c in w.Controls)if(c.Top==126){((Button)c).PerformClick();w.Refresh();}
 ((Button)w.Controls[4]).PerformClick();w.zoom(545,120);w.Refresh();Console.WriteLine(w.Text+" "+f.Text);
 using(Bitmap b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));b.Save("Review.png");using(Bitmap a=new Bitmap(b,630,390))a.Save("small.png");}w.Close();}
 f.Close();Console.WriteLine("PASS");}}}}

