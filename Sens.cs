using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
partial class Lab{
 void calculator(){calc=new Sens(this);calc.Bounds=new Rectangle(24,75,952,589);calc.Visible=false;Controls.Add(calc);}
 partial class Vault{
 void profileTable(){run("CREATE TABLE IF NOT EXISTS sensitivity_v1(id INTEGER PRIMARY KEY,title TEXT,settings TEXT)",null,null,null);}
 public void addProfile(string title,string settings){profileTable();run("INSERT INTO sensitivity_v1(title,settings) VALUES(?,?)",new[]{title,settings},null,null);}
 public void removeProfile(string id){profileTable();run("DELETE FROM sensitivity_v1 WHERE id=?",new[]{id},null,null);}
 public List<string[]> profiles(){profileTable();return sensRows("SELECT id,title,settings FROM sensitivity_v1 ORDER BY id DESC");}
 public List<string[]> measurements(){return sensRows("SELECT stamp,device,description FROM tests WHERE mode='直线与 DPI' AND quality NOT IN ('读取异常','截断') ORDER BY id DESC LIMIT 100");}
 List<string[]> sensRows(string sql){var rows=new List<string[]>();run(sql,null,null,s=>rows.Add(Enumerable.Range(0,3).Select(i=>Marshal.PtrToStringUni(sqlite3_column_text16(s,i))??"").ToArray()));return rows;}
 }
 partial class Sens:Panel{
 readonly Lab host;
 static readonly string[] games={"三角洲行动","无畏契约","CS2","Apex 英雄","PUBG","守望先锋 2","彩虹六号：围攻","使命召唤：战区","Fortnite","自定义游戏"};
 static readonly double[] yaw={.01,.07,.022,.022,.005,.0066,.0057295779513,.0066,.005555,0};
 static readonly string[] notes={"估算值 · 建议按当前视野和屏幕距离系数校准","腰射 · 不含开镜倍率","默认 m_yaw · 0.022","Apex · 在视野与分辨率中核对游戏滑条","估算值 · 第一人称 90° FOV，滑条 0–100","默认水平旋转设置","默认倍数 0.02 · 按游戏支持的档位取整","默认腰射 · 不含开镜倍率","按百分数填写，例如 8% 填 8","请先校准或输入角系数"};
 static readonly CultureInfo inv=CultureInfo.InvariantCulture;
 static string fmt(double v){return v.ToString("0.######",inv);}
 static bool number(string s,out double v){return double.TryParse(s.Trim().Replace(',','.'),NumberStyles.AllowDecimalPoint,inv,out v)&&v>=0&&v<=1000000;}
 static double factor(int i,double s){return i==4?Math.Pow(10,s/50):s;}
 static double inverse(int i,double v){return i==4?50*Math.Log10(v):v;}
 static bool allowed(int i,double s){return i==4?s>=0&&s<=100:s>0&&s<=1000000&&(i!=8||s<=100);}
 public static double convert(int i,int j,double dpi,double sens,double target,double a,double b){return inverse(j,dpi*factor(i,sens)*a/(target*b));}
 ComboBox src,dst;TextBox firstDpi,lastDpi,input,pad;
 Button cross,same,copy,save,flip,calA,calB;
 bool simple,busy,valid;
 double ca,cb,turn,widthCm,answer,edA,edB;
 string error="",notice="",lastAuto="",deviceA="",deviceB="";
 static Button action(Control owner,string caption,int x,int y,int w,Action fn,bool primary=false){
 var b=new Button{Bounds=new Rectangle(x,y,w,34),Text=caption};Look.button(b,primary);b.Click+=delegate{fn();};owner.Controls.Add(b);return b;}
 static TextBox field(Control owner,string initial,int x,int y,int w){
 var t=new TextBox{Text=initial,MaxLength=32,BackColor=Look.raised,ForeColor=Skin.get(Color.White),BorderStyle=BorderStyle.FixedSingle,Bounds=new Rectangle(x,y,w,28),Font=new Font("Microsoft YaHei UI",11)};owner.Controls.Add(t);return t;}
 ComboBox game(int x,int index){
 var c=new ComboBox{Bounds=new Rectangle(x,104,260,30),DropDownStyle=ComboBoxStyle.DropDownList,BackColor=Look.raised,ForeColor=Skin.get(Color.White),FlatStyle=FlatStyle.Flat,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=23};
 c.Items.AddRange(games);c.SelectedIndex=index;
 c.DrawItem+=delegate(object o,DrawItemEventArgs e){if(e.Index<0)return;using(var b=new SolidBrush((e.State&DrawItemState.Selected)!=0?Look.active:Look.raised))e.Graphics.FillRectangle(b,e.Bounds);TextRenderer.DrawText(e.Graphics,games[e.Index],Font,e.Bounds,Skin.get(Color.White),TextFormatFlags.VerticalCenter|TextFormatFlags.Left);};
 Controls.Add(c);return c;}
 public Sens(Lab f){
 host=f;DoubleBuffered=true;BackColor=Look.bg;ForeColor=Skin.get(Color.White);Font=f.Font;
 cross=action(this,"跨游戏换算",1,2,128,delegate{mode(false);});
 same=action(this,"只换 DPI",137,2,116,delegate{mode(true);});
 action(this,"实测 DPI",648,2,126,measure);
 action(this,"灵敏度档案   ↗",784,2,167,library);
 display=action(this,"视野与分辨率",265,2,167,configure);ads=action(this,"倍镜灵敏度   ↗",444,2,191,openScopes,true);src=game(21,0);dst=game(519,1);
 calA=action(this,"校准",293,101,138,delegate{calibrate(false);});
 calB=action(this,"校准",791,101,138,delegate{calibrate(true);});
 firstDpi=field(this,"800",21,170,175);input=field(this,"2",215,170,216);lastDpi=field(this,"1600",519,170,151);
 flip=action(this,"⇄",456,147,40,swap);
 copy=action(this,"复制结果",790,217,139,copyValue,true);
 pad=field(this,"49",455,298,81);
 save=action(this,"保存为档案",790,544,160,saveProfile,true);
 action(this,"换算说明",655,544,123,guide);
 foreach(var t in new[]{firstDpi,input,lastDpi,pad})t.TextChanged+=delegate{if(!busy){if(t==firstDpi)deviceA="";if(t==lastDpi)deviceB="";update();}};
 src.SelectedIndexChanged+=delegate{if(!busy){scopes[0]="";ca=0;da=new Delta();viewA=ViewSpec.initial(a);match=0;point=0;update();}};
 dst.SelectedIndexChanged+=delegate{if(!busy){scopes[1]="";cb=0;db=new Delta();viewB=ViewSpec.initial(b);match=0;point=0;update();}};
 VisibleChanged+=delegate{if(Visible)autoMeasure();};mode(false);}
 int a{get{return src.SelectedIndex;}}int b{get{return simple?a:dst.SelectedIndex;}}
 double leftYaw{get{return ca>0?ca:a==0?da.value(viewA):yaw[a];}}double rightYaw{get{return simple?leftYaw:cb>0?cb:b==0?db.value(viewB):yaw[b];}}
 void mode(bool only){simple=only;Look.tab(same,only);Look.tab(cross,!only);dst.Visible=calB.Visible=!only;update();}
 void update(){
 calA.Text=a==0?"来源与校准":"校准";calB.Text=b==0?"来源与校准":"校准";display.Enabled=!simple;
 gain=simple?1:ratio(viewA,viewB,match,point);
 notice="";error="";valid=false;copy.Text="复制结果";
 double x,y,s;
 if(!number(firstDpi.Text,out x)||!number(lastDpi.Text,out y)||x<1||y<1)error="请填写有效的原 DPI 和目标 DPI。";
 else if(!number(input.Text,out s)||!allowed(a,s))error="请核对游戏灵敏度范围。";
 else if(!number(pad.Text,out widthCm)||widthCm<1||widthCm>500)error="请填写 1 到 500 厘米的可用宽度。";
 else if(leftYaw<=0||rightYaw<=0)error="请点自定义游戏旁的校准按钮。";
 else{
 answer=convert(a,b,x*gain,s,y,leftYaw,rightYaw);
 if(b==4)answer=Math.Round(answer,9);
 originalTurn=914.4/(x*leftYaw*factor(a,s));turn=originalTurn/gain;edA=x*s;edB=y*answer;
 if(!allowed(b,answer)||fmt(answer)=="0"&&b!=4)error="结果超出目标范围，请调整目标 DPI。";
 else if(turn<.01||turn>100000)error="转身距离超出显示范围，请检查参数。";
 else valid=true;}
 ads.Enabled=copy.Enabled=save.Enabled=flip.Enabled=valid;Invalidate();}
 void swap(){
 if(!valid)return;busy=true;var d=firstDpi.Text;firstDpi.Text=lastDpi.Text;lastDpi.Text=d;input.Text=fmt(answer);
 Array.Reverse(scopes);var id=deviceA;deviceA=deviceB;deviceB=id;
 if(!simple){var temp=da;da=db;db=temp;var oldView=viewA;viewA=viewB;viewB=oldView;int old=a;src.SelectedIndex=b;dst.SelectedIndex=old;double z=ca;ca=cb;cb=z;}
 busy=false;update();}
 void copyValue(){if(!valid)return;try{Clipboard.SetText(fmt(answer));copy.Text="已复制";}catch(ExternalException){copy.Text="请重试";}}
 static void txt(Graphics g,string s,int x,int y,int size,Color c,bool strong=false){Look.text(g,s,x,y,size,c,strong);}
 static string level(double t){return t<25?"偏高":t>45?"偏低":"适中";}
 protected override void OnPaint(PaintEventArgs e){
 base.OnPaint(e);var g=e.Graphics;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
 var soft=Look.soft;var mint=Look.aqua;var white=Skin.get(Color.White);
 
 Look.box(g,1,50,450,218,Look.card);Look.box(g,499,50,451,218,Look.card);
 txt(g,"原游戏",20,65,18,white,true);txt(g,"目标游戏",518,65,18,white,true);
 txt(g,"01     /     FROM",309,69,12,Look.sky,true);txt(g,"02     /     TO",820,69,12,mint,true);
 if(simple)txt(g,games[a]+"    ·    沿用原设置",518,106,16,Look.sky,true);
 txt(g,"原 DPI",20,144,14,soft);txt(g,a==8?"游戏灵敏度  %":"游戏灵敏度",214,144,14,soft);
 txt(g,"目标 DPI",518,144,14,soft);txt(g,b==8?"新灵敏度  %":"新灵敏度",693,144,14,soft);
 txt(g,valid?fmt(answer):"—",690,162,valid&&fmt(answer).Length>10?21:26,mint,true);
 txt(g,a==0?deltaLabel(false):ca>0?"已校准 · 当前配置":notes[a],20,222,13,ca>0?mint:soft);
 txt(g,simple?"同游戏等效换算":b==0?deltaLabel(true):cb>0?"已校准 · 当前配置":b==4?"第一人称 · 90° FOV":b==6?"默认倍数 0.02 · 注意取整":b==9?"先校准角系数":"复制后填入目标游戏",518,224,13,soft);
 Look.box(g,1,283,563,243,Look.card);Look.box(g,578,283,372,243,Look.card);
 txt(g,"目标鼠标垫移动距离",20,299,17,white,true);txt(g,"可用宽度  cm",352,303,13,soft);
 txt(g,"目标手感分析",598,299,17,white,true);txt(g,simple?"只换 DPI":matchText(match,point),754,302,12,mint);
 if(!valid){txt(g,error,20,376,16,Skin.get(Color.Coral));txt(g,"等待有效输入",598,373,15,soft);return;}
 for(int i=0;i<3;i++){
 double cm=turn/(4>>i);int yy=352+i*39;
 txt(g,(90<<i)+"°",21,yy-8,14,white);
 using(var pen=new Pen(Look.raised,8))g.DrawLine(pen,84,yy,408,yy);
 int end=84+(int)(324*Math.Min(1,cm/widthCm));
 Color c=cm>widthCm?Skin.get(Color.Coral):i==1?mint:Look.sky;
 using(var pen=new Pen(c,5))g.DrawLine(pen,84,yy,end,yy);
 using(var dot=new SolidBrush(c))g.FillEllipse(dot,end-5,yy-5,10,10);
 txt(g,cm.ToString("0.##")+" cm",424,yy-10,14,c,true);}
 txt(g,turn<=widthCm?"从垫面中间出发，单侧空间足够转身 180°。":turn/2<=widthCm?"从边缘出发能转 180°，从中间出发空间不足。":"整段可用宽度也不足以转 180°，需要抬鼠。",20,478,14,white);
 txt(g,turn.ToString("0.##")+" cm / 360°",598,335,21,mint,true);txt(g,level(turn),878,339,15,Look.sky,true);
 txt(g,turn<25?"转向更省距离，微调需要更细的控制。":turn>45?"微调空间大，转身需要更大幅度。":"转身幅度和微调空间相对均衡。",598,379,14,soft);
 txt(g,"原 eDPI      "+(a==4?"非线性":edA.ToString("0.##")),598,420,14,white);
 txt(g,"新 eDPI      "+(b==4?"非线性":edB.ToString("0.##")),598,449,14,white);
 txt(g,"eDPI 仅适合同游戏、相同设置下对比。",598,485,13,soft);
 txt(g,notice!=""?notice:!simple&&match!=0?string.Format("水平视野 {0:F1}° → {1:F1}°    转身距离 {2:F2} → {3:F2} cm    角速度 ×{4:0.####}",viewA.hf,viewB.hf,originalTurn,turn,gain):"默认保持转身距离。要匹配准星移动，请在跨游戏换算中打开「视野与分辨率」。",1,553,14,notice!=""?mint:soft);
 }
 }
}
