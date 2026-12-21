using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Collections.Generic;
static class Skin{
 internal static bool Light;
 static readonly Dictionary<int,Color> day=new Dictionary<int,Color>(),night=new Dictionary<int,Color>();
 static void pair(int d,int l){var a=Color.FromArgb(d|unchecked((int)0xff000000));var b=Color.FromArgb(l|unchecked((int)0xff000000));day[a.ToArgb()]=b;night[b.ToArgb()]=a;}
 static Skin(){
 pair(0x0c0e13,0xF3F5F9);
 pair(0x181c24,0xFFFFFE);
 pair(0x232833,0xE4EAF2);
 pair(0x2e3541,0xD5DDE7);
 pair(0x6fedd5,0x00796F);
 pair(0xa0b5ff,0x365ABC);
 pair(0xa1abbe,0x51617A);
 pair(0x1c393a,0xD3F2EB);
 pair(0x11141a,0xFCFDFF);
 pair(0x2b313d,0xD8DFEA);
 pair(0x242830,0xE6EBF1);
 pair(0x30373d,0xE3ECF0);
 pair(0x344145,0xCDE9E5);
 pair(0xc3c9d3,0x394B60);
 pair(0xc6cbd5,0x34445C);
 pair(0x8a92a2,0x6F7A8D);
 pair(0x9097a7,0x687388);
 pair(0xbfc7d4,0x3E5067);
 pair(0x33465e,0xCBD9EA);
 pair(0x31455e,0xCEDCEC);
 pair(0x0f1217,0xFEFEFF);
 pair(0x05070b,0xDFEBF4);
 pair(0xcad2e1,0x40506B);
 pair(0x363e52,0xD3DFED);
 pair(0x36414c,0xCDD6E1);
 pair(0x2a2f37,0xD5DBE3);
 pair(0x3e4850,0xB4C1D3);
 pair(0x152031,0xFDFDFE);
 pair(0x151f2f,0xFAFBFC);
 pair(0x0e1218,0xF3F5FA);
 pair(0x171d26,0xFFFFFD);
 pair(0x0a101b,0xF3F6FA);
 pair(0x111a29,0xF4F7FC);
 pair(0x222833,0xE9EFF5);
 pair(0x272b33,0xEEF2F7);
 pair(0x2a384d,0xD0DAE5);
 pair(0x5de8db,0x007670);
 pair(0x7eb1ff,0x225DC0);
 pair(0x8cc4ff,0x305CB8);
 pair(0xa8b3c4,0x546479);
 pair(0xa6b2c3,0x586881);
 pair(0xb089ff,0x7644CE);
 pair(0x213e4e,0xD4EAEF);
 pair(0x304a5e,0xC5DCEA);
 pair(0xfa9b60,0xB64417);
 pair(0xd99bff,0x823CA7);
 pair(0xffffff,0x192337);
 pair(0xdcdcdc,0x364459);
 pair(0xc0c0c0,0x68798A);
 pair(0x87cefa,0x28549A);
 pair(0xff7f50,0xB83E15);
 pair(0x40e0d0,0x007B71);
 pair(0xf5f5f5,0x303C55);
 }
 public static Color get(Color c){Color output;return Light&&day.TryGetValue(c.ToArgb(),out output)?output:c;}
 static Color swap(Color c){Color output;return (Light?day:night).TryGetValue(c.ToArgb(),out output)?output:c;}
 public static Color Text{get{return get(Color.White);}}
 public static Brush Ink{get{return Light?Brushes.MidnightBlue:Brushes.White;}}
 public static void apply(Control c){
 if(c is Button){var a=((Button)c).FlatAppearance;
 a.MouseOverBackColor=swap(a.MouseOverBackColor);a.MouseDownBackColor=swap(a.MouseDownBackColor);}
 c.BackColor=swap(c.BackColor);c.ForeColor=swap(c.ForeColor);
 foreach(Control child in c.Controls)apply(child);
 c.Invalidate();}
}
partial class Lab{
 Button themeSwitch;
 string themeFile{get{return Path.Combine(dir,"appearance.config");}}
 bool realApp{get{return System.Reflection.Assembly.GetEntryAssembly()==typeof(Lab).Assembly && typeof(Lab).Assembly.EntryPoint.DeclaringType==typeof(Lab);}}
 void setupTheme(){
 themeSwitch=add(new Button(),81,637,87,"浅色模式");Look.button(themeSwitch,false);
 themeSwitch.Click+=delegate{changeTheme(!Skin.Light,realApp);};
 guide.SetToolTip(themeSwitch,"切换所有页面和工具窗口的外观");
 bool value=Skin.Light;
 if(realApp)try{value=File.Exists(themeFile)&&File.ReadAllText(themeFile).Trim()=="light";}catch(IOException){}catch(UnauthorizedAccessException){}
 changeTheme(value,false);}
 void changeTheme(bool on,bool remember){
 if(on!=Skin.Light){
 SuspendLayout();Skin.Light=on;
 Skin.apply(this);refreshCaption();meter.palette();
 if(heroArt!=null){heroArt.Dispose();heroArt=null;}
 ResumeLayout(true);Invalidate(true);}
 themeSwitch.Text=on?"深色模式":"浅色模式";
 if(remember)try{Directory.CreateDirectory(dir);File.WriteAllText(themeFile,on?"light":"dark");}
 catch(Exception ex){MessageBox.Show(this,"本次已切换，无法保存偏好。"+ex.Message);}
 }
}
