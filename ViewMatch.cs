using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Globalization;
partial class Lab{
 partial class Sens{
 class ViewSpec{
 public int w=1920,h=1080,sw=1920,sh=1080,kind,scale;
 public double degrees=90;
 public static ViewSpec initial(int game){
 int[] kinds={3,0,2,4,0,3,1,0,0,0};
 int[] examples={90,103,90,90,90,103,60,100,80,90};
 return new ViewSpec{kind=kinds[game],degrees=examples[game]};}
 public double aspect{get{return (double)w/h;}}
 public double tangent{get{return Math.Tan((kind==4?70*(1+(degrees-70)*.01375):degrees)*Math.PI/360)*(kind==0?1:aspect/(kind==1?1:kind==2||kind==4?4.0/3:16.0/9));}}
 public double active{get{return scale==0?sw:scale==1?Math.Min(sw,sh*aspect):w;}}
 public double hf{get{return 360*Math.Atan(tangent)/Math.PI;}}
 public double vf{get{return 360*Math.Atan(tangent/aspect)/Math.PI;}}
 public string data(){return string.Join(",",new[]{w.ToString(),h.ToString(),sw.ToString(),sh.ToString(),kind.ToString(),scale.ToString(),degrees.ToString("R",inv)});}
 public static ViewSpec parse(string text){var v=text.Split(',');return new ViewSpec{w=int.Parse(v[0]),h=int.Parse(v[1]),sw=int.Parse(v[2]),sh=int.Parse(v[3]),kind=int.Parse(v[4]),scale=int.Parse(v[5]),degrees=double.Parse(v[6],inv)};}
 }
 ViewSpec viewA=ViewSpec.initial(0),viewB=ViewSpec.initial(1);
 int match;double point,originalTurn,gain=1;
 Button display;
 static readonly string[] matchNames={"转身距离","屏幕比例","输出像素"};
 static string matchText(int m,double p){return m==0?"等距转身":matchNames[m]+(p==0?" · 中心":" · "+fmt(p)+(m==1?"%":" px"));}
 static double ratio(ViewSpec l,ViewSpec r,int mode,double pos){
 if(mode==0)return 1;
 // The selected point is measured from the physical display centre, not the active image edge.
 double x=mode==1?pos*l.sw/200:pos,y=mode==1?pos*r.sw/200:pos;
 if(pos<0||x>l.active/2+1e-7||y>r.active/2+1e-7)return double.NaN;
 double a=l.tangent/l.active,b=r.tangent/r.active;
 if(pos==0)return b/a*(mode==1?(double)r.sw/l.sw:1);
 return Math.Atan(2*y*b)/Math.Atan(2*x*a);}
 void resetViews(string[] p){
 if(p.Length>=17){match=int.Parse(p[13]);point=double.Parse(p[14],inv);viewA=ViewSpec.parse(p[15]);viewB=ViewSpec.parse(p[16]);}
 else{match=0;point=0;viewA=ViewSpec.initial(a);viewB=ViewSpec.initial(b);}}
 static ComboBox pick(Control d,int x,int y,int w,string[] names,int selected){
 var c=new ComboBox{Bounds=new Rectangle(x,y,w,29),DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=Look.raised,ForeColor=Skin.get(Color.White),DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=23};
 c.Items.AddRange(names);c.SelectedIndex=selected;
 c.DrawItem+=delegate(object o,DrawItemEventArgs e){if(e.Index<0)return;using(var b=new SolidBrush((e.State&DrawItemState.Selected)!=0?Look.active:Look.raised))e.Graphics.FillRectangle(b,e.Bounds);TextRenderer.DrawText(e.Graphics,names[e.Index],c.Font,e.Bounds,Skin.get(Color.White),TextFormatFlags.Left|TextFormatFlags.VerticalCenter);};
 d.Controls.Add(c);return c;}
 class Editor{
 TextBox deg,w,h,sw,sh;ComboBox kind,scale;Label computed;
 public Editor(Form f,int x,int game,ViewSpec p){
 var heading=caption(f,(x<400?"原游戏     /    ":"目标游戏     /    ")+games[game],x,146,395);heading.ForeColor=x<400?Look.sky:Look.aqua;heading.Font=new Font(f.Font,FontStyle.Bold);
 caption(f,"游戏 FOV  °",x,184,125);caption(f,"视野定义",x+140,184,198);
 deg=field(f,fmt(p.degrees),x,209,122);kind=pick(f,x+140,208,265,new[]{"实际水平视野","垂直视野","水平 · 4:3 基准","水平 · 16:9 基准","Apex 游戏滑条 · 估算"}.Take(game==3?5:4).ToArray(),p.kind);
 caption(f,"游戏画面  px",x,263,132);w=field(f,p.w.ToString(),x+140,257,118);caption(f,"×",x+263,261,22);h=field(f,p.h.ToString(),x+287,257,118);
 caption(f,"显示器输出  px",x,308,136);sw=field(f,p.sw.ToString(),x+140,302,118);caption(f,"×",x+263,306,22);sh=field(f,p.sh.ToString(),x+287,302,118);
 caption(f,"缩放方式",x,353,125);scale=pick(f,x+140,347,265,new[]{"全屏拉伸","等比适配 · 保留黑边","原始尺寸 · 居中 1:1"},p.scale);
 computed=caption(f,"",x,394,414,51);computed.ForeColor=Look.aqua;}
 public ViewSpec read(){
 var v=new ViewSpec{kind=kind.SelectedIndex,scale=scale.SelectedIndex};
 if(!number(deg.Text,out v.degrees)||v.degrees<1||v.degrees>179||!int.TryParse(w.Text,out v.w)||!int.TryParse(h.Text,out v.h)||!int.TryParse(sw.Text,out v.sw)||!int.TryParse(sh.Text,out v.sh)||new[]{v.w,v.h,v.sw,v.sh}.Any(n=>n<1||n>65536)){
 computed.Text="视野需为 1–179°，分辨率需为正整数。";return null;}
 if(v.scale==2&&(v.w>v.sw||v.h>v.sh)){computed.Text="原尺寸超出显示器，请选择适配或拉伸。";return null;}
 if(v.kind==4&&(v.degrees<70||v.degrees>110)){computed.Text="Apex 滑条请填 70–110，或选择实际水平视野。";return null;}
 computed.Text=string.Format("水平 {0:F2}°     垂直 {1:F2}°     画面比例 {2:F3}\n有效画宽 {3:0.##} px     占屏宽 {4:P1}",v.hf,v.vf,v.aspect,v.active,v.active/v.sw);return v;}
 }
 void configure(){
 using(var f=dialog("视野与分辨率","参数是示例，请按当前游戏的实际腰射设置核对",950,631)){
 f.Paint+=delegate(object o,PaintEventArgs e){Look.box(e.Graphics,21,128,446,330,Look.card);Look.box(e.Graphics,482,128,446,330,Look.card);};
 var type=pick(f,22,76,217,new[]{"转身距离 · cm/360°","屏幕比例 · 水平","输出像素 · 水平"},match);
 var spot=field(f,fmt(point),256,76,89);
 var unit=caption(f,"",363,80,555,32);
 var l=new Editor(f,41,a,viewA);var r=new Editor(f,502,b,viewB);
 foreach(Control c in f.Controls)if(c is Label&&c.Top>=128&&c.Top<458)c.BackColor=Look.card;
 var summary=caption(f,"",22,472,905,30);summary.Font=new Font(f.Font,FontStyle.Bold);
 var desc=caption(f,"",22,506,910,52);
 var confirm=new CheckBox{Text="确认两边的转身校准仍适用于上述画面设置",Bounds=new Rectangle(22,574,550,31),ForeColor=Look.sky};f.Controls.Add(confirm);
 var apply=action(f,"应用设置",769,572,158,delegate{
 viewA=l.read();viewB=r.read();match=type.SelectedIndex;point=match==0?0:double.Parse(spot.Text.Trim().Replace(',','.'),inv);
 update();f.Close();},true);
 Action refresh=delegate{
 var x=l.read();var y=r.read();int m=type.SelectedIndex;double z=0;spot.Enabled=m!=0;
 unit.Text=m==0?"保持每转一圈的鼠标移动距离，不使用画面比例修正。":m==1?"%    0 匹配准星附近，100 匹配从中心到屏幕边缘。":"px    从中心向右的输出像素数，0 匹配中心每像素的速度。";
 desc.Text=m==0?"同一游戏仅改变分辨率时，若视角旋转设置没变，转身距离也不变。":"适用于普通透视画面，仅匹配选定位置。屏幕比例按整块屏幕计算，目标不能位于黑边。\n请填实际游戏画面尺寸，不填内部渲染缩放。若游戏锁定视野，请选择实际水平视野。";
 bool complete=x!=null&&y!=null&&(m==0||number(spot.Text,out z));
 double q=complete?ratio(x,y,m,z):double.NaN;
 confirm.Visible=complete&&((ca>0&&viewA.data()!=x.data())||(cb>0&&viewB.data()!=y.data()));
 apply.Enabled=complete&&!double.IsNaN(q)&&(!confirm.Visible||confirm.Checked);
 summary.ForeColor=!complete||double.IsNaN(q)?Skin.get(Color.Coral):Look.aqua;
 summary.Text=!complete?"请核对视野、分辨率和匹配距离。":double.IsNaN(q)?"选定位置超出有效画面，请减小距离。":string.Format("目标旋转速度 × {0:0.####}     /     目标转身距离为原来的 {1:0.##}%",q,100/q);
 };
 foreach(Control c in f.Controls)if(c is TextBox||c is ComboBox){
 EventHandler changed=delegate{confirm.Checked=false;refresh();};
 if(c is TextBox)c.TextChanged+=changed;else ((ComboBox)c).SelectedIndexChanged+=changed;}
 confirm.CheckedChanged+=delegate{refresh();};refresh();f.ShowDialog(this);}}
 }
}

