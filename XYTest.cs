using System;
using System.Windows.Forms;
partial class Lab{
 partial class XY{
 public void test(){
 var q=stats(new double[]{3,1,2});
 if(q[0]!=2||q[2]!=2||q[3]!=3)throw new Exception("stats");
 view(100,200);Refresh();if(cur!=101)throw new Exception("range");
 reader.Dispose();reader=null;toggle();push(12,1,2);push(13,3,4);toggle();toggle();push(1013,5,6);push(1014,7,8);finish();dirty=false;
 if(active[3]!=2||data.duration!=1002||data.series[2][3]!=7)throw new Exception("pause");
 }}
 class XYTest{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){
 f.Show();Application.DoEvents();var r=new Recording("模拟数据   /   1000 Hz");
 for(int i=0;i<=1000;i++)r.push(i,1,(int)Math.Round(28*Math.Sin(i*.017)),(int)Math.Round(12*Math.Cos(i*.017)));
 using(var w=new XY(f,r)){w.Show();Application.DoEvents();WindowsTest.shot(w,"XY");w.test();w.Close();}f.Close();}}}}

