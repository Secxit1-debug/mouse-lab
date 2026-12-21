using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
partial class Lab{
 partial class Sens{
 public void check(){
 Action<bool> test=z=>{if(!z)throw new Exception("sens check");};
 for(int i=0;i<10;i++)for(int j=0;j<10;j++){
 double s=i==4?40:1,x=i==9?.031:yaw[i],y=j==9?.016:yaw[j];
 double v=convert(i,j,800,s,1600,x,y);
 test(Math.Abs(convert(j,i,1600,v,800,y,x)-s)<1e-7);}
 test(valid&&Math.Abs(answer-.142857143)<1e-7);
 WindowsTest.shot(host,"Center");
 src.SelectedIndex=2;mode(true);input.Text="1";test(valid&&answer==.5&&Math.Abs(turn-51.9545)<.001);
 WindowsTest.shot(host,"DPI54");swap();test(answer==1);
 firstDpi.Text="0";test(!valid&&!copy.Enabled);firstDpi.Text="800";
 mode(false);src.SelectedIndex=4;input.Text="50";dst.SelectedIndex=2;lastDpi.Text="800";test(Math.Abs(turn-22.86)<.001);
 src.SelectedIndex=9;test(!valid);ca=.02;input.Text="1";update();test(valid);
 using(var v=new Vault(host.dir)){
 v.addProfile("测试",pack("鼠标甲","鼠标乙"));v.addProfile("第二套",pack("鼠标A","鼠标B"));
 test(v.profiles().Count==2);src.SelectedIndex=1;restore(v.profiles()[0][2].Split('\t'));test(a==9&&ca==.02&&deviceA=="鼠标A"&&valid);
 v.removeProfile(v.profiles()[0][0]);test(v.profiles().Count==1);
 v.save(new[]{"2026","直线与 DPI","鼠标 A / Demo / USB / 800 DPI","—","1000","—","未见断段","中位数  807.2 DPI\n实测 780 DPI"},null);}
 deviceA="";host.source="Demo";host.transport="USB";host.name.Text="鼠标 A";firstDpi.Text="800";autoMeasure();test(firstDpi.Text=="807.2");
 firstDpi.Text="912";autoMeasure();test(firstDpi.Text=="912");
 src.SelectedIndex=2;dst.SelectedIndex=1;firstDpi.Text="800";input.Text="1";lastDpi.Text="1600";update();
 using(var v=new Vault(host.dir))v.addProfile("比赛配置",pack("鼠标 A","鼠标 B"));
 using(var timer=new Timer{Interval=250}){
 timer.Tick+=delegate{var w=Form.ActiveForm;if(w==null||w==host||!w.Text.Contains("灵敏度档案"))w=Application.OpenForms.Cast<Form>().FirstOrDefault(ff=>ff.Text.Contains("灵敏度档案"));
 if(w==null)return;timer.Stop();var grid=w.Controls.OfType<DataGridView>().Single();grid.Rows[0].Selected=true;grid.Rows[1].Selected=true;
 WindowsTest.shot(w,"Profiles");w.Close();};timer.Start();library();}
 Console.WriteLine("100 pairs + UI + sqlite + measured DPI PASS");}}
 class SensTest{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){
 f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();f.mode.SelectedIndex=10;
 ((Sens)f.calc).check();f.Close();}}}}
