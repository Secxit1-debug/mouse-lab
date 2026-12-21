using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class Lab{class Preview{
static void snap(Lab f,string name){f.Refresh();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(Point.Empty,f.Size));b.Save(name+".png");}}
[STAThread]public static void Main(){
Application.EnableVisualStyles();using(var f=new Lab()){
f.Show();Application.DoEvents();snap(f,"Ready");
f.clear();f.rate=1000;f.m=0;f.start=0;f.end=8024;f.pause=true;
using(var r=new BinaryReader(Console.OpenStandardInput()))for(int i=0;i<5538;i++)f.move(256+r.ReadDouble(),r.ReadInt32(),r.ReadInt32());
f.summarize();f.interpret();f.status="已保存";f.run.Text="重新测试   F5";f.arrange();snap(f,"Report");
f.Close();}}}}
