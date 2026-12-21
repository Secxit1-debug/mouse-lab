using System;
using System.Windows.Forms;
using System.IO;
partial class Lab{
 partial class Sens{
 partial class ScopeWindow{
 public void apexCheck(){
 Action<double,double> eq=(x,y)=>{if(double.IsNaN(x)||Math.Abs(x-y)>.00001)throw new Exception(x+" vs "+y);};
 Func<int,double> val=i=>double.Parse(cell(i,7),inv);
 if(!apex||grid.Rows.Count!=7||coefficient.Visible||!sight.Visible)throw new Exception("apex controls");
 for(int i=0;i<7;i++)eq(val(i),1);
 var v=ViewSpec.initial(3);v.w=1440;v.degrees=70;eq(apexFov(v,1,false),60);eq(apexFov(v,1,true),55);eq(apexFov(v,6,false),13.3125);v.degrees=110;eq(v.hf,108.5);
 WindowsTest.shot(this,"ApexCenter");method.SelectedIndex=2;eq(val(1),view.tangent/Math.Tan(apexFov(view,2,false)*Math.PI/360));
 method.SelectedIndex=1;reference.SelectedIndex=1;grid.Rows[0].Cells[3].Value="1.2";eq(val(0),1.2);
 WindowsTest.shot(this,"Apex");
 grid.Rows[0].Cells[4].Value="20";grid.Rows[0].Cells[2].Value="62";sight.SelectedIndex=1;
 if(cell(0,4)!=""||cell(0,2)!="")throw new Exception("iron");
 reference.SelectedIndex=0;method.SelectedIndex=2;
 grid.Rows[2].Cells[4].Value="15";grid.Rows[2].Cells[5].Value="30";eq(val(2),180/hip);
 side.SelectedIndex=0;if(apex||!coefficient.Visible||grid.Rows.Count!=18)throw new Exception("return");
 side.SelectedIndex=1;eq(val(2),180/hip);if(sight.SelectedIndex!=1)throw new Exception("save");}
 }
 public void apexRun(){
 src.SelectedIndex=1;dst.SelectedIndex=3;firstDpi.Text=lastDpi.Text="800";input.Text="0.12";viewB.degrees=110;update();
 if(Math.Abs(answer-.381818181818)>.000001)throw new Exception("yaw");
 using(var w=new ScopeWindow(this)){w.Show();Application.DoEvents();w.apexCheck();w.Close();}
 var fields=pack("A","B").Split('\t');restore(fields);
 using(var w=new ScopeWindow(this)){if((string)w.grid.Rows[2].Cells[4].Value!="15")throw new Exception("restore");}
 Console.WriteLine("Apex PASS");}}
 class ApexTest{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();f.mode.SelectedIndex=10;((Sens)f.calc).apexRun();f.Close();}}}
}
