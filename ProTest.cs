using System;
using System.Windows.Forms;
using System.Drawing;
partial class Lab{
 partial class Pro{
 public void verify(){
 int tipsFound=0;foreach(Control c in Controls)if(c.Text=="?"&&hints.GetToolTip(c).Length>20)tipsFound++;
 if(tipsFound!=4)throw new Exception("tips");Console.WriteLine("tips "+tipsFound);
 a=(IntPtr)1;b=(IntPtr)2;an="A";bn="B";toggle();
 for(int i=0;i<200;i++){packet(a,begin+i,1,0,0,0);packet(b,begin+i,2,0,0,0);}
 finish();Console.WriteLine(msg);if(!msg.Contains("400"))throw new Exception();
 sb.first+=120;if(match().Contains("DPI"))throw new Exception();
 change(0);toggle();
 for(int i=0;i<1000;i++){int x=6+(int)(4*Math.Sin(i*.064)+Math.Sin(i*.023));packet(a,begin+i,x,0,0,0);packet(b,begin+i+7,2*x,0,0,0);}
 finish();Console.WriteLine(msg+" "+fitNote);if(!msg.Contains("400")||!fitNote.Contains("7 ms"))throw new Exception();
 change(0);toggle();for(int i=0;i<1000;i++){packet(a,begin+i,3,0,0,0);packet(b,begin+i,i<500?2:10,0,0,0);}
 finish();Console.WriteLine(msg);if(msg.Contains("DPI"))throw new Exception();
 change(1);toggle();for(int i=0;i<6;i++)packet(a,begin+i*400,300*(i%2==0?1:-1),6*(i%2==0?1:-1),0,0);
 finish();Console.WriteLine(msg);if(right.Count!=3||left.Count!=3)throw new Exception();
 right.Add(14);if(calibration().Contains("°"))throw new Exception();
 change(2);toggle();begin-=8000;
 for(int i=0;i<8000;i++)packet(a,begin+i,1,0,0,0);packet(a,now,0,0,1,0);
 finish();if(raw!=8001||motion!=8000||history.Length!=7999)throw new Exception();
 using(Bitmap bm=new Bitmap(Width,Height)){DrawToBitmap(bm,new Rectangle(0,0,Width,Height));bm.Save("Timing.png");using(Bitmap small=new Bitmap(bm,620,390))small.Save("preview.png");}
 change(3);toggle();packet(a,begin,0,0,1,0);packet(a,begin+15,0,0,2,0);packet(a,begin+30,0,0,1,0);
 OnKeyDown(new KeyEventArgs(Keys.Space));OnKeyDown(new KeyEventArgs(Keys.Space));OnKeyUp(new KeyEventArgs(Keys.Space));finish();
 if(keys[0].shorts!=1||keys[5].n!=1||keys[5].ups!=1)throw new Exception();
 }}
 class ProTest{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(Lab l=new Lab()){l.Show();Application.DoEvents();using(Pro p=new Pro(l)){p.Show(l);Application.DoEvents();p.verify();p.Close();}if(!l.ok)throw new Exception();l.Close();Console.WriteLine("PASS");}}
 }}


