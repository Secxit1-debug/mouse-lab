using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
partial class Lab{
 Button proButton;Pro pro;
 void setupPro(){
 proButton=add(new Button(),10,638,160,"进阶实验室   ↗");proButton.ForeColor=mint;proButton.Cursor=Cursors.Hand;
 proButton.Click+=delegate{using(Pro p=new Pro(this)){pro=p;try{p.ShowDialog(this);}finally{pro=null;}}};}
 partial class Pro:StudioWindow{
 bool route(IntPtr h){return RegisterRawInputDevices(new Device[]{new Device{page=1,usage=2,hwnd=h}},1,(uint)Marshal.SizeOf(typeof(Device)));}
 protected override void OnShown(EventArgs e){base.OnShown(e);if(!route(Handle))msg="输入注册失败，请重开窗口";}
 protected override void OnFormClosed(FormClosedEventArgs e){lab.ok=route(lab.Handle);base.OnFormClosed(e);}
 protected override void WndProc(ref Message m){
 if(m.Msg==255&&lab!=null&&(live||select!=0)){
 double t=now;uint len=128,h=(uint)(8+2*IntPtr.Size);
 uint got=GetRawInputData(m.LParam,0x10000003,lab.buf,ref len,h);
 if(got!=uint.MaxValue&&got>=h+24&&Marshal.ReadInt32(lab.buf)==0){
 IntPtr p=IntPtr.Add(lab.buf,(int)h);
 if((Marshal.ReadInt16(p)&1)==0)packet(Marshal.ReadIntPtr(lab.buf,8),t,Marshal.ReadInt32(p,12),Marshal.ReadInt32(p,16),Marshal.ReadInt16(p,4),Marshal.ReadInt16(p,6));}}
 base.WndProc(ref m);}

 Lab lab;Color lime=Skin.get(Color.FromArgb(111,237,213)),ice=Skin.get(Color.FromArgb(140,196,255)),grey=Skin.get(Color.FromArgb(168,179,196));
 Button diagnostic;Button[] tabs=new Button[4];Button start,compare,saveImage;NumericUpDown option;Timer ui=new Timer{Interval=16};
 int page;bool live;double begin,stop;IntPtr a,b;string an,bn,msg="";int select;
 string[] titles={"双鼠标匹配","握姿角度校准","报告时序","按键计时"};
 string[] tips={"分别点选 A、B 后移动对应鼠标。两只并排固定，按 F5 同步单向平移，再按 F5 停止。","向左、向右各自然横划至少 3 次，每划停顿 0.3 秒。按 F5 结束，查看建议补偿角。","持续快速画圈 8 秒。对比全部鼠标包和非零移动事件，查看间隔分布。","按 F5 后在空白区域测试鼠标或按指定键。F6 再按一个键可改绑，F5 结束。"};
 Recording ra,rb;
 class Stroke{
 public double x,y,path,first=-1,last=-1;public int n;
 public void push(double t,int dx,int dy){if(n++==0)first=t;last=t;x+=dx;y+=dy;path+=Math.Sqrt((double)dx*dx+(double)dy*dy);}
 public double net{get{return Math.Sqrt(x*x+y*y);}}
 public double angle{get{return Math.Atan(y/x)*180/Math.PI;}}
 public bool straight{get{return net>=100&&net>=path*.85;}}
 }
 Stroke sa,sb,stroke;List<double> left,right,intervals;int reject,raw,motion;double[] history;int[] packets,moves;
 class Timing{
 public int n,shorts,ups;public double last=-1,held,gaps,min=double.MaxValue;public bool down;
 public void hit(double t,bool press,double limit){
 if(press==down)return;down=press;
 if(press){if(n>0){double gap=t-last;min=Math.Min(min,gap);gaps+=gap;if(gap<limit)shorts++;}last=t;n++;}
 else{ups++;held+=t-last;}}
 }
 Timing[] keys;Keys custom=Keys.Space;bool bind;int wheelUp,wheelDown;
 Button button(string title,int x,int y,int width,Action fn){
 Button c=new Button{Text=title,Bounds=new Rectangle(x,y,width,36),FlatStyle=FlatStyle.Flat,BackColor=Skin.get(Color.FromArgb(34,40,51)),ForeColor=Skin.get(Color.White),TabStop=false,Cursor=Cursors.Hand};
 c.FlatAppearance.BorderSize=0;c.Click+=delegate{fn();};Controls.Add(c);return c;}
 public Pro(Lab owner){
 lab=owner;Text="XMouse 1.0   /   进阶实验室";ClientSize=new Size(1020,670);StartPosition=FormStartPosition.CenterParent;MaximizeBox=false;FormBorderStyle=FormBorderStyle.FixedSingle;DoubleBuffered=true;BackColor=Skin.get(Color.FromArgb(12,14,19));Font=new Font("Microsoft YaHei UI",10);KeyPreview=true;
 for(int i=0;i<4;i++){int j=i;tabs[i]=button(titles[i],24+161*i,22,128,delegate{change(j);});}
 start=button("开始   F5",810,22,184,toggle);start.BackColor=lime;start.ForeColor=BackColor;
 button("指定 A",24,112,100,delegate{choose(1);});button("指定 B",361,112,100,delegate{choose(2);});
 option=new NumericUpDown{Bounds=new Rectangle(868,117,124,32),Minimum=1,Maximum=100000,Value=800};Controls.Add(option);
 compare=button("叠加曲线",674,22,124,delegate{using(Review r=new Review(ra,rb))r.ShowDialog(this);});
 saveImage=button("保存结果图",866,513,128,delegate{
 using(SaveFileDialog dialog=new SaveFileDialog{Filter="PNG|*.png",FileName=titles[page]+DateTime.Now.ToString("-yyyyMMdd-HHmmss")+".png"}){
 if(dialog.ShowDialog()!=DialogResult.OK)return;
 try{saveImage.Visible=false;using(Bitmap pic=new Bitmap(Width,Height)){DrawToBitmap(pic,new Rectangle(0,0,Width,Height));pic.Save(dialog.FileName,System.Drawing.Imaging.ImageFormat.Png);}}
 catch(Exception ex){MessageBox.Show(ex.Message);}finally{saveImage.Visible=true;}}});
 Button diag=button("后台诊断",674,22,124,delegate{if(!live)using(var w=Look.report("后台诊断","最近一次回报率测试",lab.recentDiagnostic))w.ShowDialog(this);});
 diagnostic=diag;setupHints();Look.controls(this,start,56);
 compare.Paint+=delegate(object o,PaintEventArgs pe){if(!compare.Enabled){pe.Graphics.Clear(Look.raised);TextRenderer.DrawText(pe.Graphics,compare.Text,compare.Font,compare.ClientRectangle,grey,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);}};ui.Tick+=delegate{if(!live)return;lab.drain();if(now-begin>=(page==2?8000:30000))finish();Invalidate();};ui.Start();
 Deactivate+=delegate{if(live)finish();select=0;bind=false;};FormClosed+=delegate{ui.Dispose();};change(0);}
 double now{get{return lab.now;}}
 void change(int j){if(live)return;if(page!=0&&j==0&&a==b){b=IntPtr.Zero;bn=null;}diagnostic.Visible=j==2;page=j;select=0;bind=false;option.Visible=j==0||j==3;option.Value=j==3?40:800;
 Controls[5].Visible=true;Controls[6].Visible=j==0;
 for(int i=0;i<4;i++)Look.tab(tabs[i],i==page);reset();Invalidate();}
 void reset(){fitNote="";saveImage.Visible=false;sa=new Stroke();sb=new Stroke();stroke=new Stroke();left=new List<double>();right=new List<double>();intervals=new List<double>();reject=raw=motion=wheelUp=wheelDown=0;
 packets=new int[32];moves=new int[32];history=null;keys=Enumerable.Range(0,6).Select(i=>new Timing()).ToArray();ra=new Recording("A");rb=new Recording("B");compare.Enabled=false;compare.Visible=page==0;begin=stop=0;msg="";}
 void choose(int j){if(live)return;reset();select=j;msg="请只移动鼠标 "+(j==1?"A":"B")+"。";Invalidate();}
 protected override void OnKeyDown(KeyEventArgs e){
 if(e.KeyCode==Keys.Escape){select=0;bind=false;if(live)finish();else Close();return;}
 if(e.KeyCode==Keys.F5){if(!e.Modifiers.HasFlag(Keys.Alt))toggle();e.SuppressKeyPress=true;return;}
 if(page==3){
 if(e.KeyCode==Keys.F6&&!live){bind=true;msg="按下要测试的单个键";Invalidate();}
 else if(bind){custom=e.KeyCode;bind=false;reset();Invalidate();}
 else if(live&&e.KeyCode==custom)keys[5].hit(now,true,(double)option.Value);
 if(live||bind||e.KeyCode==custom)e.Handled=true;}
 base.OnKeyDown(e);}
 protected override void OnKeyUp(KeyEventArgs e){if(live&&page==3&&e.KeyCode==custom)keys[5].hit(now,false,(double)option.Value);base.OnKeyUp(e);}
 void toggle(){
 if(live){finish();return;}
 if(page==0&&(a==IntPtr.Zero||b==IntPtr.Zero||a==b)){msg="请先分别指定两只独立的鼠标。";Invalidate();return;}
 reset();select=0;bind=false;begin=now;live=true;diagnostic.Enabled=false;start.Text="结束   F5";option.Enabled=false;
 foreach(Button bt in tabs)bt.Enabled=false;Controls[5].Enabled=Controls[6].Enabled=false;ActiveControl=null;Invalidate();}
 void closeStroke(){
 if(stroke.n>0){if(stroke.straight&&Math.Abs(stroke.angle)<30)(stroke.x>0?right:left).Add(stroke.angle);else reject++;}
 stroke=new Stroke();}
 public void packet(IntPtr id,double t,int x,int y,int f,int wheel){
 if(id==IntPtr.Zero||(live&&t<begin))return;
 bool moving=x!=0||y!=0;
 if(!live&&select!=0&&moving){
 if(page==0&&id==(select==1?b:a)){msg="该设备已占用，请移动另一只鼠标。";Invalidate();return;}
 string kind;string s=identify(id,out kind);if(select==1){a=id;an=s;}else{b=id;bn=s;}select=0;msg="设备已选定";Invalidate();return;}
 if(!live)return;
 if(a==IntPtr.Zero&&(moving||f!=0)){a=id;string kind;an=identify(id,out kind);}
 if(id!=a&&(page!=0||id!=b))return;
 if(page==3){for(int j=0;j<5;j++){if((f&(1<<(2*j)))!=0)keys[j].hit(t,true,(double)option.Value);if((f&(2<<(2*j)))!=0)keys[j].hit(t,false,(double)option.Value);}
 if((f&1024)!=0){if(wheel>0)wheelUp+=wheel;else wheelDown-=wheel;}return;}
 if(page==2){int k=Math.Max(0,Math.Min(31,(int)((t-begin)/250)));packets[k]++;raw++;if(moving){motion++;moves[k]++;if(sa.n>0)intervals.Add(t-sa.last);sa.push(t,x,y);}return;}
 if(!moving)return;
 if(page==1){if(t-stroke.last>250)closeStroke();stroke.push(t,x,y);return;}
 Stroke st=id==a?sa:sb;Recording rec=id==a?ra:rb;
 if(st.n<262144)rec.push(t,st.n==0||t-st.last>100?-1:t-st.last,x,y);
 st.push(t,x,y);}
 static double q(double[] v,double p){return v[Math.Max(0,(int)Math.Ceiling(v.Length*p)-1)];}
 static double med(List<double> values){var v=values.OrderBy(z=>z).ToArray();return (v[v.Length/2]+v[(v.Length-1)/2])/2;}
 string match(){
 if(!sa.straight||!sb.straight)return "有效位移不足或发生折返，请同步单向直划。";
 double overlap=Math.Min(sa.last,sb.last)-Math.Max(sa.first,sb.first),span=Math.Max(sa.last,sb.last)-Math.Min(sa.first,sb.first);
 double cos=(sa.x*sb.x+sa.y*sb.y)/(sa.net*sb.net);
 if(span<100||overlap<span*.8||cos<.97)return "两鼠标时间重叠不足、移动过短或方向不一致，请重测。";
 return advanced();}
 string calibration(){
 if(left.Count<3||right.Count<3)return "左右各需至少 3 次有效划动。";
 double l=med(left),r=med(right);
 if(Math.Abs(l-r)>3||left.Concat(right).Any(x=>Math.Abs(x-(l+r)/2)>5))return "手势差异较大，保持自然握姿后重测。";
 return string.Format("建议补偿 {0:+0.00;-0.00;0}°    /    左右差 {1:F2}°",-(l+r)/2,Math.Abs(l-r));}
 void finish(){lab.drain();
 stop=now;live=false;diagnostic.Enabled=true;saveImage.Visible=true;option.Enabled=true;foreach(Button bt in tabs)bt.Enabled=true;Controls[5].Enabled=Controls[6].Enabled=true;start.Text="重新测试   F5";
 if(page==0){compare.Enabled=sa.n>1&&sb.n>1;msg=match();}
 if(page==1){closeStroke();msg=calibration();}
 if(page==2){history=intervals.OrderBy(t=>t).ToArray();msg=history.Length<10?"样本不足，请持续画圈。":"采集完成 · 统计程序接收间隔";}
 if(page==3)msg="计时结束 · 短间隔重按不代表硬件故障。";
 Invalidate();}
 Graphics g;
 void line(string text,int x,int y,Color color,int size=15){using(Font f=new Font(Font.FontFamily,size,GraphicsUnit.Pixel))using(Brush b=new SolidBrush(color))g.DrawString(text,f,b,x,y);}
 string shortName(string n){return n==null?"未选择":n.Substring(0,Math.Min(20,n.Length));}
 protected override void OnPaint(PaintEventArgs e){
 g=e.Graphics;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
 Look.title(g,"进阶实验室","XMouse    /    STUDIO   1.0",1020);
 g.TranslateTransform(0,56);
 Look.box(g,24,104,970,52,Look.card);
 line(tips[page],24,74,grey);
 line(an==null&&page!=0?"首个活动鼠标":shortName(an),132,119,ice);
 if(page==0)line(shortName(bn),466,119,lime);
 if(option.Visible)line(page==0?"B 当前 DPI":"短间隔 ms",770,119,grey);
 if(page<2){
 Look.box(g,24,170,477,256,Look.card);Look.box(g,516,170,478,256,Look.card);
 Look.box(g,24,435,970,52,Look.card);
 }else{
 Look.box(g,24,170,970,326,Look.card);
 using(var pen=new Pen(Look.edge)){
 if(page==2){for(int j=0;j<=4;j++)g.DrawLine(pen,50,370-j*33,970,370-j*33);
 for(int j=0;j<=8;j++)g.DrawLine(pen,51+j*116,238,51+j*116,370);
 if(raw==0)line("按 F5 开始，连续画圈 8 秒",417,290,grey);}
 else for(int j=0;j<7;j++)g.DrawLine(pen,44,215+j*36,960,215+j*36);}
 }
 double sec=((live?now:stop)-begin)/1000;
 if(page<=1){
 for(int i=0;i<2;i++){
 int x=51+490*i;Color c=i==0?ice:lime;
 if(page==0){
 var state=g.Save();g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 g.TranslateTransform(x+352,246);
 using(var brush=new SolidBrush(Color.FromArgb(20,c)))g.FillEllipse(brush,-60,-60,120,120);
 using(var outline=new Pen(Color.FromArgb(100,c)))g.DrawEllipse(outline,-60,-60,120,120);
 renderMouse(g,0,0,.54f);g.Restore(state);
 Stroke st=i==0?sa:sb;line(i==0?"A   参考鼠标":"B   待匹配鼠标",x,201,c,19);
 line(st.net.ToString("F0")+"  格",x,252,Skin.get(Color.White),30);
 using(var track=new SolidBrush(Look.edge))g.FillRectangle(track,x,320,400,7);using(Brush bar=new SolidBrush(c))g.FillRectangle(bar,x,320,(int)(400*st.net/Math.Max(1,Math.Max(sa.net,sb.net))),7);
 line(st.n+" 个移动事件     "+Math.Max(0,st.last-st.first).ToString("F0")+" ms",x,359,grey);
 }else{var angles=i==0?left:right;
 using(var arrow=new Pen(c,3)){arrow.EndCap=System.Drawing.Drawing2D.LineCap.ArrowAnchor;
 g.DrawLine(arrow,x+(i==0?401:337),249,x+(i==0?337:401),249);}line(i==0?"向左划动":"向右划动",x,201,c,19);
 line(angles.Count+" 次    "+(angles.Count==0?"—":med(angles).ToString("F2")+"°"),x,248,Skin.get(Color.White),30);
 using(var grid=new Pen(Look.edge))for(int j=0;j<5;j++)g.DrawLine(grid,x,312+j*24,x+408,312+j*24);g.DrawLine(Pens.Gray,x,360,x+408,360);
 foreach(double angle in angles.Skip(Math.Max(0,angles.Count-12)))using(Pen p=new Pen(c,2))g.DrawLine(p,x,360,x+408,360+(float)(angle*1.8));}}
 line(page==0?(fitNote==""?"同步等距离直划。对齐偏移仅用于匹配轨迹，不能作为硬件延迟。":fitNote):"已排除 "+reject+" 次短划或斜划。正角表示向右下偏，补偿角的方向需核对驱动。",51,447,grey);}
 else if(page==2){
 line("全部鼠标包    "+(raw/Math.Max(.001,sec)).ToString("F0")+" Hz",48,190,ice,20);
 line("非零移动    "+(motion/Math.Max(.001,sec)).ToString("F0")+" Hz",460,190,lime,20);
 double max=Math.Max(1,packets.Max());
 for(int i=0;i<32;i++){int h=(int)(130*packets[i]/max),v=(int)(130*moves[i]/max);g.FillRectangle(Brushes.CornflowerBlue,52+29*i,370-h,10,h);g.FillRectangle(Brushes.Turquoise,63+29*i,370-v,10,v);}
 for(int j=0;j<=8;j++)line(j+" s",45+115*j,374,grey,12);
 line("每组 250 ms    /    蓝色包含点击和滚轮，青色仅计移动。",48,397,grey,13);
 if(history!=null&&history.Length>=10){
 double mid=q(history,.5);var dev=history.Select(z=>Math.Abs(z-mid)).OrderBy(z=>z).ToArray();
 line(string.Format("中位数 {0:F3}    P99 {1:F3}    中位绝对偏差 {2:F3}    四分位距 {3:F3} ms",mid,q(history,.99),q(dev,.5),q(history,.75)-q(history,.25)),48,431,Skin.get(Color.White),17);}}
 else{
 int[] xs={45,198,303,436,589,765};string[] heads={"按键","按下","短重按","平均按住","平均按下间隔","最短按下间隔"};
 for(int j=0;j<6;j++)line(heads[j],xs[j],187,grey);
 for(int j=0;j<6;j++){Timing k=keys[j];string[] values={j==5?custom.ToString():new[]{"左键","右键","中键","侧键 1","侧键 2"}[j],k.n.ToString(),k.shorts.ToString(),k.ups>0?(k.held/k.ups).ToString("F1"):"—",k.n>1?(k.gaps/(k.n-1)).ToString("F1"):"—",k.n>1?k.min.ToString("F1"):"—"};
 for(int z=0;z<6;z++)line(values[z],xs[z],222+j*36,k.down?lime:Skin.get(Color.White));}
 line("单位 ms       滚轮向上 "+(wheelUp/120.0).ToString("F1")+" 格      向下 "+(wheelDown/120.0).ToString("F1")+" 格",45,453,ice);}
 if(live)using(var b=new SolidBrush(lime))g.FillRectangle(b,24,503,(float)(970*Math.Min(1,sec/(page==2?8:30))),3);
 line(live?"正在采集    "+sec.ToString("F1")+" s":msg==""?"准备就绪    /    F5 开始":msg,25,519,lime,19);
 line(new[]{"仅对比本轮两只设备。曲线按各自首个移动事件对齐。","每次划动至少 100 格。只给出建议值，保持游戏设置不变。","报告率包含静止时间。数据受系统调度影响，不能直接推断物理延迟。","仅在本窗口统计指定键的按下与释放，不保存输入内容。"}[page],25,565,grey);
 }}
}

