using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
partial class Lab{
 class CalmTest{
 static void shot(Lab f,string file){
 f.Refresh();using(Bitmap b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,b.Size));b.Save(file+".png");using(Bitmap s=new Bitmap(b,716,425))s.Save(file+"-small.png");}}
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();using(Lab f=new Lab()){
 f.Show();Application.DoEvents();shot(f,"Home");
 for(int i=0;i<f.groups.Length;i++)foreach(int j in f.sections[i]){
 f.groups[i].PerformClick();if(!f.nav[j].Visible)throw new Exception("nav");
 f.nav[j].PerformClick();if(f.m!=j)throw new Exception("page");if(f.settings.Visible&&!f.expanded)f.settings.PerformClick();
 if(j==1)shot(f,"Dpi");if(j==12)shot(f,"Firmware");
 if(f.settings.Visible)f.settings.PerformClick();
 foreach(Control c in f.Controls)foreach(Control d in f.Controls)if(c!=d&&c.Visible&&d.Visible&&c.Bounds.IntersectsWith(d.Bounds))Console.WriteLine(j+" "+c.Text+" overlaps "+d.Text);
 }
 f.Close();Console.WriteLine("PASS");}}}}
