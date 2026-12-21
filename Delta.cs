using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
partial class Lab{
 partial class Sens{
 class Delta{
 public int model;public double mdv=1.33,h=1;
 public string pack(){return model+";"+mdv.ToString("R",inv)+";"+h.ToString("R",inv);}
 public static Delta load(string s){if(s==null)return new Delta{model=2};var fields=s.Split(';');return new Delta{model=int.Parse(fields[0]),mdv=double.Parse(fields[1],inv),h=double.Parse(fields[2],inv)};}
 public double value(ViewSpec v){
 if(model!=0)return model==1?.01:model==2?.022:.0009;
 double t=v.tangent/v.aspect;
 double scale=mdv==0?t*16/9:Math.Atan(mdv*t)/Math.Atan(mdv*9/16);
 return .01*h*scale;}
 }
 Delta da=new Delta(),db=new Delta();
 string deltaLabel(bool target){
 var opt=target?db:da;double custom=target?cb:ca;
 string tag=custom>0?"自定校准":opt.model==0?"模型估算":opt.model==1?"90° 参考":"待核对";
 return tag+"  ·  "+fmt(target?rightYaw:leftYaw);}
 void deltaSetup(bool target){
 var v=target?viewB:viewA;var opt=target?db:da;
 double actual=target?cb:ca;
 using(var w=dialog("三角洲行动","腰射水平角系数    /    每计数、每单位灵敏度的旋转角",770,570)){
 caption(w,"系数来源",24,72,280);caption(w,"屏幕距离系数",494,72,120);caption(w,"水平倍率",629,72,110);
 var source=pick(w,24,101,446,new[]{"按视野估算   /   0.01 基准 + MDV 修正","固定 0.01   /   SensConverterPro · Pexy","固定 0.022   /   旧版 · DF Loadouts","固定 0.0009   /   用户提供的网站反推","用训练场实测反推","手动指定当前有效角系数"},actual>0?5:opt.model);
 var md=field(w,fmt(opt.mdv),494,102,112);var horiz=field(w,fmt(opt.h),629,102,112);
 var desc=caption(w,"",24,152,719,56);
 string[] names={"测量 DPI","游戏灵敏度","水平转角 °","鼠标距离 cm","手动系数"};
 string[] def={target?lastDpi.Text:firstDpi.Text,target&&valid?fmt(answer):target?"1":input.Text,"90","",actual>0?actual.ToString("0.############",inv):""};
 var fields=new TextBox[5];for(int i=0;i<5;i++){caption(w,names[i],24+i*146,213,134);fields[i]=field(w,def[i],24+i*146,241,130);}
 var preview=caption(w,"",24,294,725,48);preview.Font=new Font(Font.FontFamily,12,FontStyle.Bold);
 caption(w,"固定来源对照    /    800 DPI、灵敏度 1、水平倍率 1 时的理论转身距离",24,352,728);
 caption(w,"0.0100      114.30 cm       SensConverterPro、Pexy，参考视野 90°\n0.0220        51.95 cm       DF Loadouts、PSA Method，旧版预设\n0.0009    1270.00 cm       Mouse Sensitivity Converter，接口反推",24,385,720,81);
 caption(w,"固定来源仅用于对照。实测已包含视野与倍率，不再重复修正。",24,476,726);
 Delta chosen=null;double measured=0;
 var apply=action(w,"应用系数",593,514,148,delegate{
 if(target){db=chosen;cb=measured;}else{da=chosen;ca=measured;}update();w.Close();},true);
 action(w,"取消",460,514,116,w.Close);
 Action refresh=delegate{
 int model=source.SelectedIndex;
 md.Enabled=horiz.Enabled=model==0;
 for(int i=0;i<5;i++)fields[i].Enabled=model==(i==4?5:4);
 chosen=Delta.load(opt.pack());chosen.model=model>=4?0:model;measured=0;
 desc.Text=model==0?string.Format("当前水平视野 {0:F2}°。以 16:9 的 90° 为基准，按垂直屏幕距离模型推算。\n非官方公式。视野在主页面「视野与分辨率」修改，建议用训练场复核。",v.hf):model==4?"保持现有视野和水平倍率，在训练场腰射，水平转过已知角度，用尺量出移动距离。\n建议重复三次，填中位数。切勿用开镜数据。":model==5?"手动输入当前设置下的有效角系数。修改视野、水平倍率或 MDV 后请重新校准。":"固定值只用于复现参考网站的等距换算，不包含额外的视野与水平倍率修正。";
 double dpi,sens,deg,cm;bool good=true;
 if(model==0)good=number(md.Text,out chosen.mdv)&&chosen.mdv<=5&&number(horiz.Text,out chosen.h)&&chosen.h>=.1&&chosen.h<=6;
 if(model==4){if(number(fields[0].Text,out dpi)&&dpi>=1&&number(fields[1].Text,out sens)&&sens>0&&number(fields[2].Text,out deg)&&deg>0&&deg<=360&&number(fields[3].Text,out cm)&&cm>0)measured=2.54*deg/(dpi*sens*cm);else good=false;}
 if(model==5)good=number(fields[4].Text,out measured);
 double k=model>=4?measured:chosen.value(v);
 apply.Enabled=good&&k>=1e-9&&k<=1000;preview.ForeColor=apply.Enabled?Look.aqua:Skin.get(Color.Coral);
 preview.Text=apply.Enabled?string.Format("有效系数  {0:0.########}      /      800 DPI、灵敏度 1 时转一圈  {1:F2} cm",k,914.4/(800*k)):"请检查输入。MDV 范围 0–5，水平倍率范围 0.1–6。";};
 foreach(Control c in w.Controls)if(c is TextBox)c.TextChanged+=delegate{refresh();};
 source.SelectedIndexChanged+=delegate{refresh();};refresh();w.ShowDialog(this);}}
 }
}
