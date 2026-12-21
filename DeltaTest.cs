using System;
using System.Windows.Forms;
using System.Linq;
partial class Lab{
 partial class Sens{
 public void testDelta(){
 Action<double,double> eq=(x,y)=>{if(Math.Abs(x-y)>1e-7||double.IsNaN(x))throw new Exception(x+" != "+y);};
 src.SelectedIndex=1;dst.SelectedIndex=0;firstDpi.Text=lastDpi.Text="800";input.Text="0.12";update();eq(answer,.84);
 viewB.degrees=80;viewB.w=viewB.sw=2560;viewB.h=viewB.sh=1440;update();eq(answer,.96246109);
 match=1;update();eq(answer,.64239464);match=0;update();WindowsTest.shot(host,"Delta57");
 string[] cfg=pack("A","B").Split('\t');restore(cfg.Take(19).ToArray());eq(rightYaw,.022);restore(cfg);
 using(var timer=new Timer{Interval=300}){timer.Tick+=delegate{
 var w=Application.OpenForms.Cast<Form>().FirstOrDefault(ff=>ff.Text.EndsWith("三角洲行动"));if(w==null)return;
 timer.Stop();WindowsTest.shot(w,"Source57");w.Controls.OfType<ComboBox>().First().SelectedIndex=4;
 var entries=w.Controls.OfType<TextBox>().ToArray();entries[3].Text="1";entries[5].Text="30";
 w.Controls.OfType<Button>().First(t=>t.Text=="应用系数").PerformClick();};timer.Start();deltaSetup(true);}
 eq(rightYaw,.009525);swap();eq(leftYaw,.009525);Console.WriteLine("Delta PASS");}}
 class DeltaTest{[STAThread]public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){f.dir=System.IO.Path.Combine(System.IO.Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();f.mode.SelectedIndex=10;((Sens)f.calc).testDelta();f.Close();}}}
}
