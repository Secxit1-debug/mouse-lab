using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
partial class Lab{
 partial class Pro{
 public void CaptureDemo(Recording rec){
 change(0);WindowsTest.shot(this,"Match");
 change(1);WindowsTest.shot(this,"Angle");
 change(2);a=(IntPtr)42;an=rec.title;toggle();begin=now-8024;
 foreach(double t in rec.time)packet(a,begin+t,2,1,0,0);
 finish();WindowsTest.shot(this,"Timing");
 change(3);WindowsTest.shot(this,"Keys");
 }}
 class WindowsTest{
 public static void shot(Form w,string file){
 w.Refresh();Application.DoEvents();using(Bitmap b=new Bitmap(w.Width,w.Height)){
 w.DrawToBitmap(b,new Rectangle(Point.Empty,w.Size));b.Save(file+".png");using(Bitmap small=new Bitmap(b,b.Width*2/3,b.Height*2/3))small.Save(file+"-sm.png");}}
 [STAThread]public static void Main(){Application.EnableVisualStyles();
 using(var f=new Lab())using(var v=new Vault(f.dir)){
 var rows=v.rows().Where(x=>x[2]==f.modes[0]).Take(2).ToArray();
 if(rows.Length<2)return;
 var a=v.read(rows[0]);var b=v.read(rows[1]);
 using(var p=new Pro(f)){p.Show();Application.DoEvents();p.CaptureDemo(a);p.Close();}
 using(var w=new Browser(v)){w.Show();shot(w,"Library");w.Close();}
 using(var w=new Review(a,b)){w.Show();shot(w,"CompareUI");w.Close();}
 using(var w=new Quad(new[]{a})){w.Show();Application.DoEvents();w.verifyDraw();w.Close();}
 using(var w=Look.report("完整数据",f.modes[0],rows[0][8])){w.Show();shot(w,"Details");w.Close();}
 }}}
}
