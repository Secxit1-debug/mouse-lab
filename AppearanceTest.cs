using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
partial class Lab{
 partial class Browser{
 public void deletionTest(){
 search.Text="Demo";Application.DoEvents();
 list.Items[0].Selected=list.Items[1].Selected=true;Application.DoEvents();
 WindowsTest.shot(this,"HistoryLight");
 if(!eraseButton.Enabled||selected().Length!=2)throw new Exception("selection");
 removeSelection(p=>false);if(db.rows().Count!=3)throw new Exception("cancel");
 var stale=selected();stale[1]=(string[])stale[1].Clone();stale[1][1]="other";
 try{db.erase(stale);throw new Exception("stale accepted");}catch(InvalidOperationException){}
 if(db.rows().Count!=3)throw new Exception("rollback");
 removeSelection(p=>p.Contains("2 条"));
 if(db.rows().Single()[3]!="Keep"||list.Items.Count!=0)throw new Exception("multi");
 search.Text="";list.Items[0].Selected=true;removeSelection(p=>true);
 if(db.rows().Count!=0||eraseButton.Enabled)throw new Exception("single");
 }}
 class AppearanceTest{
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();using(var f=new Lab()){
 f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();
 f.themeSwitch.PerformClick();Application.DoEvents();
 if(!Skin.Light)throw new Exception("theme");
 WindowsTest.shot(f,"HomeLight");
 foreach(int i in new[]{1,6,3,10,11,12,0}){f.nav[i].PerformClick();Application.DoEvents();WindowsTest.shot(f,"Light"+i);}
 Directory.CreateDirectory(f.dir);File.WriteAllText(Path.Combine(f.dir,"20261220-120000-000.txt"),"test one");
 File.WriteAllText(Path.Combine(f.dir,"20261220-120001-000.txt"),"test two");
 f.nav[11].PerformClick();f.history.SetSelected(0,true);
 f.eraseReports(s=>false);if(f.reportFiles.Count!=2)throw new Exception("text cancel");
 f.eraseReports(s=>true);if(f.reportFiles.Count!=1||f.history.Items[0].ToString()!="test one")throw new Exception("text delete");
 f.nav[0].PerformClick();f.changeTheme(true,true);
 if(File.ReadAllText(f.themeFile)!="light")throw new Exception("settings");
 using(var v=new Vault(f.dir)){
 foreach(string key in new[]{"Keep","Demo A","Demo B"})v.save(new[]{"2026-12-20 17:00","回报率与稳定性",key,"A","1000","1.2","未见断段","测试记录"},new byte[]{1,2,3});
 using(var b=new Browser(v)){b.Show(f);Application.DoEvents();b.deletionTest();b.Close();}}
 using(var w=new XY(f,null)){w.Show(f);Application.DoEvents();WindowsTest.shot(w,"XYLight");w.Close();}
 using(var w=new Pro(f)){w.Show(f);Application.DoEvents();WindowsTest.shot(w,"ProLight");w.Close();}
 f.changeTheme(false,false);WindowsTest.shot(f,"HomeAgain");f.Close();}
 Console.WriteLine("PASS");}}}
