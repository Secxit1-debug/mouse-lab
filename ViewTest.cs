using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
partial class Lab{
 partial class Sens{
 public void projectionTest(){
 Action<double,double> eq=(x,y)=>{if(double.IsNaN(x)||Math.Abs(x-y)>1e-6)throw new Exception(x+" != "+y);};
 var l=ViewSpec.initial(2);var r=ViewSpec.initial(2);r.w=r.sw=2560;r.h=r.sh=1440;
 eq(l.hf,106.260204708);eq(l.vf,73.739795292);eq(ratio(l,r,1,0),1);eq(ratio(l,r,1,100),1);eq(ratio(l,r,2,0),.75);
 r.kind=1;r.degrees=l.vf;eq(ratio(l,r,1,65),1);r.kind=0;r.degrees=l.hf;eq(ratio(l,r,1,0),1);
 r=ViewSpec.initial(2);r.w=1440;eq(ratio(l,r,1,0),.75);eq(ratio(l,r,0,0),1);
 eq(ratio(l,r,1,100),90/l.hf);r.scale=1;eq(ratio(l,r,1,0),1);eq(ratio(l,r,1,75),1);
 if(!double.IsNaN(ratio(l,r,1,76)))throw new Exception("black bar");
 r.scale=2;r.h=720;r.w=960;eq(r.active,960);eq(ratio(l,r,1,0),1.5);
 src.SelectedIndex=2;dst.SelectedIndex=2;input.Text="1";firstDpi.Text=lastDpi.Text="800";viewA=l;viewB=ViewSpec.initial(2);viewB.w=1440;match=1;point=0;update();eq(answer,.75);
 string[] fields=pack("A","B").Split('\t');swap();eq(answer,1);eq(gain,4.0/3);restore(fields.Take(13).ToArray());eq(match,0);eq(answer,1);
 restore(fields);eq(answer,.75);eq(turn,originalTurn/.75);
 mode(true);eq(answer,1);mode(false);eq(answer,.75);
 WindowsTest.shot(host,"FovResult");
 using(var timer=new Timer{Interval=300}){
 timer.Tick+=delegate{var w=Application.OpenForms.Cast<Form>().FirstOrDefault(ff=>ff.Text.Contains("视野与分辨率"));if(w==null)return;timer.Stop();
 WindowsTest.shot(w,"Fov");
 var apply=w.Controls.OfType<Button>().First(q=>q.Text=="应用设置");
 var combo=w.Controls.OfType<ComboBox>().Last();combo.SelectedIndex=1;
 var spot=w.Controls.OfType<TextBox>().First();spot.Text="90";if(apply.Enabled)throw new Exception("bar");
 spot.Text="50";if(!apply.Enabled)throw new Exception("apply");apply.PerformClick();};
 timer.Start();configure();}
 eq(gain,1);eq(point,50);eq(answer,1);Console.WriteLine("Projection, controls, reciprocal, profile compatibility PASS");}}
 class ViewTest{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){f.dir=System.IO.Path.Combine(System.IO.Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();f.mode.SelectedIndex=10;((Sens)f.calc).projectionTest();f.Close();}}}
}
