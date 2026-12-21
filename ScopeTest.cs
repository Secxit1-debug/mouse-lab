using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.IO;
partial class Lab{
 partial class Sens{
 partial class ScopeWindow{
 public void check(){
 Action<double,double> eq=(x,y)=>{if(double.IsNaN(x)||Math.Abs(x-y)>.00001)throw new Exception(x+" vs "+y);};
 Func<int,double> value=i=>double.Parse(cell(i,7),inv);
 WindowsTest.shot(this,"Scopes");
 eq(value(0),1);eq(value(3),.5/mdv(.5625,.28125,1.33));
 coefficient.Text="0";eq(value(3),1);eq(value(15),1);
 method.SelectedIndex=2;eq(value(3),2);method.SelectedIndex=0;
 grid.Rows[3].Cells[4].Value="20";eq(value(3),40/hip);
 grid.Rows[3].Cells[5].Value="15";eq(value(3),240/hip);grid.Rows[3].Cells[5].Value="90";grid.Rows[3].Cells[3].Value="1.2";eq(value(3),48/hip);
 global.Text="2";eq(value(3),48/hip);eq(value(2),.5);
 grid.Rows[3].Cells[2].Value="90";eq(value(3),96/hip);
 reference.SelectedIndex=4;eq(value(3),1.2);
 grid.Rows[3].Cells[2].Value="181";if(all.Enabled||one.Enabled)throw new Exception("invalid FOV");
 grid.Rows[3].Cells[2].Value="60";eq(value(3),1.2);
 grid.Rows[3].Cells[0].Value="test";
 side.SelectedIndex=1;eq(current,1);side.SelectedIndex=0;eq(value(3),1.2);
 if(cell(3,0)!="test"||!store())throw new Exception("save");}
 }
 public void scopeCheck(){
 WindowsTest.shot(host,"AdsHome");
 using(var w=new ScopeWindow(this)){w.ShowDialogForCheck();}
 var cfg=pack("A","B").Split('\t');restore(cfg.Take(17).ToArray());if(scopes[0]!="")throw new Exception("legacy");
 restore(cfg);
 using(var w=new ScopeWindow(this)){if((string)w.grid.Rows[3].Cells[4].Value!="20")throw new Exception("restore");}
 firstDpi.Text="400";
 using(var w=new ScopeWindow(this)){if((string)w.grid.Rows[3].Cells[4].Value!="")throw new Exception("stale");}
 Console.WriteLine("Scope tests PASS");}
 partial class ScopeWindow{public void ShowDialogForCheck(){Show();Application.DoEvents();check();Close();}}
 }
 class ScopeTest{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();f.mode.SelectedIndex=10;((Sens)f.calc).scopeCheck();f.Close();}}
 }
}
