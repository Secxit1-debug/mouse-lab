using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Diagnostics;
partial class Lab{
 class Test50{
 static void check(bool pass,string title){Console.WriteLine(title+" "+pass);if(!pass)throw new Exception(title);}
 static void shot(Form f,string name){using(Bitmap bm=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bm,new Rectangle(0,0,bm.Width,bm.Height));using(Bitmap s=new Bitmap(bm,710,420))s.Save(name+".png");}}
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();using(Lab f=new Lab()){
 f.dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());f.Show();Application.DoEvents();
 for(int j=0;j<4;j++){f.hz.SelectedIndex=6;f.toggle();f.start=f.now-8000;
 for(int i=0;i<64000;i++)f.move(f.start+i*.125+.032*Math.Sin(i*.005+j)+(j==1&&i>=32000?180:0),(int)(4*Math.Cos(i*.0005)+1.5*Math.Sin(i*.001+j)),(int)(4*Math.Sin(i*.0005)+Math.Cos(i*.001+j)));
 f.finish(true);}
 using(Vault v=new Vault(f.dir)){
 var rows=v.rows();check(rows.Count==4,"rows");check(rows[0][7]=="未见断段"&&rows[2][7]=="有中断","quality");var data=rows.Select(v.read).ToArray();
 check(data[0].time.Count==64000,"raw");check(Browser.report(rows.ToArray()).Contains("中断"),"report");
 string pack=Path.Combine(f.dir,"test.mlab");v.package(pack,rows.Take(2).ToArray());
 using(Vault other=new Vault(Path.Combine(f.dir,"friend"))){
 check(other.import(pack)==2&&other.import(pack)==0,"share and deduplicate");
 check(other.read(other.rows()[0]).time.Count==64000,"import samples");
 var bad=File.ReadAllBytes(pack);bad[20]^=1;File.WriteAllBytes(pack,bad);
 bool rejected=false;try{other.import(pack);}catch(InvalidDataException){rejected=true;}check(rejected&&other.rows().Count==2,"corrupt rejection");}
 using(Browser b=new Browser(v)){b.Show(f);Application.DoEvents();shot(b,"db");b.Close();}
 using(Quad q=new Quad(data)){q.Show(f);Application.DoEvents();Console.WriteLine(q.Text);
 q.mark();foreach(Plot plot in q.panels)plot.Update();
 q.verifyDraw();
 check(q.data[2].nearest(4100)==-1,"gap");
 Stopwatch sw=Stopwatch.StartNew();
 for(int i=0;i<15;i++){q.selectors[0].SelectedIndex=i;q.zoom(255,i%2==0?120:-120);Application.DoEvents();}
 Console.WriteLine("15 redraws "+sw.ElapsedMilliseconds);
 check(q.panels.All(p=>p.lines.Count>0),"panels");q.Close();}
 }
 using(Pro p=new Pro(f)){p.Show(f);Application.DoEvents();shot(p,"pro");p.Close();}
 f.mode.SelectedIndex=11;Application.DoEvents();shot(f,"library");f.Close();}}}}

