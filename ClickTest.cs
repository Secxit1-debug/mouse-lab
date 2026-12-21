using System;
using System.Windows.Forms;
partial class Lab{
 partial class ClickMeter{
 void checkThat(bool b,string what){if(!b)throw new Exception(what);Console.WriteLine("PASS "+what);}
 public void verify(){
 checkThat(registered,"Raw Input");
 checkThat(Parent==owner&&FindForm()==owner&&Visible,"inline");
 double stamp=now;
 packet(1024,120,stamp);double pos=offset(stamp+60);
 checkThat(pos>0&&pos<12,"upward movement");
 packet(1024,-120,stamp+60);
 checkThat(Math.Abs(offset(stamp+60)-pos)<.001&&offset(stamp+150)<pos&&reverse==1,"continuous reversal");
 reset();
 for(int i=0;i<5;i++){
 int flag=1<<(order[i]*2);
 packet(flag,0,100);packet(flag,0,103);packet(flag*2,0,120);packet(flag,0,180);packet(flag*2,0,200);packet(flag,0,261);packet(flag*2,0,300);
 var k=keys[i];checkThat(k.down==3&&k.up==3&&k.pairs==1&&k.gap.min==80&&k.gap.sum==161&&k.duration.sum==79,"button "+i);}
 packet(1024,120,now);packet(1024,-240,now);checkThat(upWheel==120&&downWheel==240,"wheel");
 var a=new ClickData();a.input(true,10,80);a.input(false,22,80);double glow=a.glow(105);a.input(true,105,80);
 checkThat(glow>.3&&Math.Abs(a.glow(105)-glow)<.001&&a.glow(175)==1,"continuous animation");
 a.cancel();a.input(true,177,80);checkThat(a.pairs==0,"focus loss");
 choose=true;var msg=Message.Create(Handle,256,(IntPtr)65,IntPtr.Zero);PreFilterMessage(ref msg);PreFilterMessage(ref msg);PreFilterMessage(ref msg);msg.Msg=257;PreFilterMessage(ref msg);
 checkThat(custom==Keys.A&&keys[5].down==1&&keys[5].up==1,"custom key and repeat");
 mouseLimit.Value=50;checkThat(keys[0].down==0&&keys[5].down==1,"threshold reset");
 reset();mouseLimit.Value=80;
 for(int i=0;i<18;i++){packet(1,0,now-5000+230*i);packet(2,0,now-4930+230*i);}
 packet(4,0,now-130);packet(8,0,now-98);packet(4,0,now-60);
 packet(1024,840,now);WindowsTest.shot(owner,"DoubleClick");
 owner.changeTheme(true,false);WindowsTest.shot(owner,"DoubleLight");owner.changeTheme(false,false);
 reset();toggleHold();packet(1,0,100);movement(125,3,4);movement(181,20,20);packet(2,0,190);packet(1,0,210);
 packet(1024,-120,215);packet(1024,120,216);
 checkThat(early==1&&maxShift==5&&keys[0].bounce==1&&reverse==1,"hold / displacement / bounce / reversal");
 stopHold();packet(2,0,218);checkThat(early==1,"end hold");
 reset();checkThat(upWheel==0&&keys[2].down==0,"reset");
 double start=now;
 while(now-start<850){Application.DoEvents();System.Threading.Thread.Sleep(1);}
 checkThat(frames==null,"idle");
 }}
 class ClickTest{
 [STAThread]public static void Main(){Application.EnableVisualStyles();using(var f=new Lab()){
 f.Show();Application.DoEvents();
 f.nav[6].PerformClick();{var d=f.meter;Application.DoEvents();d.verify();f.nav[0].PerformClick();}
 if(f.meter.Visible||f.m!=0)throw new Exception("navigate away");if(!f.ok)throw new Exception("host input restore");
 f.Close();}}}}
