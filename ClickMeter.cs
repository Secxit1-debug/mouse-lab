using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;
using System.Threading;
partial class Lab{
 class Measure{
 public int n;public double last,min,sum;
 public void add(double d){last=d;if(n++==0||d<min)min=d;sum+=d;}
 public string show(int i){return n==0?"—":(i==0?last:i==1?min:sum/n).ToString("0.0")+" ms";}
 }
 class ClickData{
 double initial;public int down,up,pairs,bounce;public bool held,linked;public double press,flash=-10000,released=-10000;
 public Measure gap=new Measure(),duration=new Measure();
 public void input(bool on,double t,int limit){
 if(on==held)return;
 if(on)initial=glow(t);held=on;
 if(on){if(linked){gap.add(t-press);if(t-press<=limit)pairs++;}
 press=flash=t;down++;linked=true;}
 else{up++;duration.add(t-press);released=t;}}
 public void cancel(){held=linked=false;released=-10000;flash=-10000;}
 public double glow(double t){
 double age=t-flash;if(age<0)return 0;
 double rise=1-(1-initial)*Math.Pow(1-Math.Min(1,age/48),3);
 if(held)return rise;
 double tail=Math.Max(0,t-Math.Max(released,flash+55));
 return rise*Math.Pow(Math.Max(0,1-tail/230),2);}
 }
 ClickMeter meter;
 partial class ClickMeter:UserControl,IMessageFilter{
 readonly Lab owner;
 ClickData[] keys=new ClickData[6];
 string[] names={"左键","中键","右键","前进","后退"};
 int[] order={0,2,1,4,3};
 int upWheel,downWheel;double wheelTime=-10000;bool positive,choose,registered;
 Keys custom=Keys.None;
 NumericUpDown mouseLimit,keyLimit;
 Button select,resetButton;
 readonly Font small=new Font("Microsoft YaHei UI",12,GraphicsUnit.Pixel),title=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel),number=new Font("Segoe UI",32,FontStyle.Bold,GraphicsUnit.Pixel);
 Color paper,edge,ink,soft,accent,tint;
 double now{get{return owner.now;}}
 Button button(string label,int x,int y,int w,Action fn){
 var b=new Button{Text=label,Bounds=new Rectangle((int)(x*.862),(int)((y-58)*.98),(int)(w*.862),32),FlatStyle=FlatStyle.Flat,TabStop=false,Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;
 b.Click+=delegate{fn();ActiveControl=null;};Controls.Add(b);return b;}
 NumericUpDown limit(int x,int y){
 var v=new NumericUpDown{Bounds=new Rectangle((int)(x*.862),(int)((y-58)*.98),70,30),Minimum=1,Maximum=500,Value=80,TextAlign=HorizontalAlignment.Center,BorderStyle=BorderStyle.FixedSingle};
 v.Enter+=delegate{keys[5].cancel();choose=false;Invalidate();};Controls.Add(v);return v;}
 public void palette(){
 BackColor=Look.bg;paper=Look.card;edge=Look.edge;ink=Skin.Text;soft=Look.soft;accent=Look.aqua;tint=Look.active;
 foreach(Control c in Controls){c.BackColor=paper;c.ForeColor=ink;}
 holdToggle.BackColor=tint;holdToggle.ForeColor=accent;select.BackColor=accent;select.ForeColor=Look.bg;Invalidate();}
 public ClickMeter(Lab lab){
 owner=lab;Text="XMouse 1.0   /   微动双击与滚轮";Font=new Font("Microsoft YaHei UI",10);
 Bounds=new Rectangle(180,72,1000,608);Visible=false;DoubleBuffered=true;
 resetButton=owner.add(new Button(),707,24,80,"重置");resetButton.Visible=false;
 Look.button(resetButton,false);
 resetButton.Click+=delegate{reset();};
 owner.guide.SetToolTip(resetButton,"清空面板的按键、滚轮和位移统计");
 owner.guide.SetToolTip(owner.run,"F5 开始或结束一轮定时检测，结果写入本地历史");
 mouseLimit=limit(981,92);keyLimit=limit(985,613);

 holdToggle=button("开始长按检测",585,473,134,toggleHold);
 button("重置统计",923,12,100,reset);
 select=button("选择按键",54,603,101,delegate{choose=true;Invalidate();});
 button("清除按键",166,603,88,delegate{choose=false;custom=Keys.None;keys[5]=new ClickData();Invalidate();});
 mouseLimit.ValueChanged+=delegate{for(int i=0;i<5;i++)keys[i]=new ClickData();stopHold();maxShift=0;leftAt=-10000;Invalidate();};
 keyLimit.ValueChanged+=delegate{keys[5]=new ClickData();Invalidate();};
 reset();palette();}
 void reset(){for(int i=0;i<6;i++)keys[i]=new ClickData();upWheel=downWheel=reverse=direction=0;maxShift=0;leftAt=-10000;stopHold();wheelStart=wheelEnd=0;wheelTime=-10000;choose=false;Invalidate();}
 public void page(bool show){
 registered=owner.ok;mouseLimit.Enabled=keyLimit.Enabled=select.Enabled=holdToggle.Enabled=owner.pause;resetButton.Visible=show;resetButton.Enabled=owner.pause;
 if(Visible==show)return;
 Visible=show;
 if(show){BringToFront();Application.AddMessageFilter(this);}
 else{Application.RemoveMessageFilter(this);interrupt();stopFrames();}
 }
 public void beginRound(){bool h=holding;reset();if(h)toggleHold();owner.hold.Checked=h;}
 public void endRound(){if(holding)stopHold();}
 public void interrupt(){
 foreach(var k in keys)if(k!=null)k.cancel();if(holding)stopHold();leftAt=-10000;choose=false;Invalidate();}
 protected override void Dispose(bool disposing){
 if(disposing&&!IsDisposed){Application.RemoveMessageFilter(this);stopFrames();if(lineArt!=null)lineArt.Dispose();idle.Dispose();small.Dispose();title.Dispose();number.Dispose();}
 base.Dispose(disposing);}
 public bool PreFilterMessage(ref Message m){
 if(!Visible||!owner.ContainsFocus)return false;
 if(m.Msg!=256&&m.Msg!=257)return false;
 Keys code=(Keys)m.WParam.ToInt32();bool pressed=m.Msg==256;
 if(code==Keys.F5){if(pressed&&(m.LParam.ToInt64()&0x40000000)==0){if(holding&&owner.pause)stopHold();else owner.toggle();}return true;}
 if(mouseLimit.ContainsFocus||keyLimit.ContainsFocus)return false;
 if(pressed&&code==Keys.Escape){if(choose){choose=false;Invalidate();}else if(!owner.pause)owner.finish(false);else interrupt();return true;}
 if(choose&&pressed){custom=code;keys[5]=new ClickData();choose=false;Invalidate();return true;}
 if(custom==Keys.None||custom!=code)return false;
 if(!pressed||(m.LParam.ToInt64()&0x40000000)==0){keys[5].input(pressed,now,(int)keyLimit.Value);animate();}
 return true;}
 void packet(int flags,int wheel,double t){
 for(int j=0;j<5;j++){int bit=1<<(2*order[j]);
 if((flags&bit)!=0&&!keys[j].held){
 if(holding&&lockedKey<0)lockedKey=j;
 if(j==0){leftAt=t;dx=dy=0;}
 if(keys[j].up>0&&keys[j].linked&&t-keys[j].released<40)keys[j].bounce++;
 keys[j].input(true,t,(int)mouseLimit.Value);}
 if((flags&(bit<<1))!=0&&keys[j].held&&holding&&lockedKey==j)early++;
 if((flags&(bit<<1))!=0)keys[j].input(false,t,(int)mouseLimit.Value);}
 if((flags&1024)!=0&&wheel!=0){wheelStart=offset(t);wheelEnd=wheelStart+Math.Sign(wheel)*Math.Min(18,Math.Max(6,Math.Abs(wheel)/10.0));if(direction!=0&&direction!=Math.Sign(wheel))reverse++;direction=Math.Sign(wheel);positive=wheel>0;if(positive)upWheel+=wheel;else downWheel-=wheel;wheelTime=t;}
 animate();}
 public void raw(double t,IntPtr p,int f,int x,int y){
 if(!Visible||!owner.ContainsFocus)return;
 if(t-leftAt<=80)movement(t,x,y);
 if(f!=0){Point loc=PointToClient(Cursor.Position);
 if(ClientRectangle.Contains(loc)&&GetChildAtPoint(loc)==null){
 if((f&341)!=0&&ActiveControl!=null)ActiveControl=null;packet(f,Marshal.ReadInt16(p,6),t);}
 else for(int i=0;i<5;i++)if(keys[i].held&&(f&(2<<(order[i]*2)))!=0){packet(2<<(order[i]*2),0,t);}
 }}
 System.Windows.Forms.Timer idle=new System.Windows.Forms.Timer{Interval=350};
 Thread frames;volatile bool done;double until;int queued;bool fine;
 void animate(){
 until=now+300;
 if(frames==null){
 fine=timeBeginPeriod(1)==0;done=false;
 idle.Tick-=check;idle.Tick+=check;idle.Start();
 frames=new Thread(new ThreadStart(delegate{while(!done){
 if(Interlocked.Exchange(ref queued,1)==0)try{BeginInvoke((Action)frame);}catch(InvalidOperationException){return;}
 Thread.Sleep(8);}})){IsBackground=true};frames.Start();}
 Invalidate();}
 void frame(){Interlocked.Exchange(ref queued,0);if(!IsDisposed)Invalidate();}
 void check(object o,EventArgs e){if(now>=until)stopFrames();}
 void stopFrames(){idle.Stop();done=true;if(frames!=null)frames.Join();frames=null;if(fine)timeEndPeriod(1);fine=false;}
 Color mix(Color a,Color b,double v){return Color.FromArgb((int)(a.R+(b.R-a.R)*v),(int)(a.G+(b.G-a.G)*v),(int)(a.B+(b.B-a.B)*v));}
 Graphics canvas;
 void box(int x,int y,int w,int h,double v){
 using(var path=roundBox(x,y,w,h,15))using(var b=new SolidBrush(mix(paper,tint,v)))using(var pen=new Pen(mix(edge,accent,v*.72))){canvas.FillPath(b,path);canvas.DrawPath(pen,path);}}
 void txt(string s,int x,int y,int w,Color c,int align=0,Font f=null){
 var fonts=f??small;
 using(var fmt=new StringFormat{Alignment=align==1?StringAlignment.Center:align==2?StringAlignment.Far:StringAlignment.Near,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter})
 using(var brush=new SolidBrush(c))canvas.DrawString(s,fonts,brush,new RectangleF(x,y,w,f==number?45:24),fmt);}
  void rule(int x,int y,int u,int v){using(var pen=new Pen(edge))canvas.DrawLine(pen,x,y,u,v);}
 Bitmap lineArt;int paints,reverse,direction,lockedKey=-1,early;
 double dx,dy,leftAt=-10000,maxShift;
 Button holdToggle;bool holding;
 void movement(double t,int x,int y){
 if(t<leftAt||t-leftAt>80)return;
 dx+=x;dy+=y;maxShift=Math.Max(maxShift,Math.Sqrt(dx*dx+dy*dy));}
 void stopHold(){holding=false;holdToggle.Text="开始长按检测";Invalidate();}
 void toggleHold(){if(holding){stopHold();return;}holding=true;lockedKey=-1;early=0;holdToggle.Text="结束长按  F5";Invalidate();}
 void measureCell(Measure d,int x,int y){
 txt(d.show(0),x,y,150,ink,1,title);
 txt(d.n==0?"—":string.Format("{0:0.#}  /  {1:0.#}",d.min,d.sum/d.n),x,y+21,150,soft,1);}
 double wheelStart,wheelEnd;
 double offset(double t){double u=Math.Min(1,Math.Max(0,(t-wheelTime)/235));return wheelEnd+(wheelStart-wheelEnd)*Math.Pow(1-u,3);}
 void spin(double t){
 double u=Math.Max(0,(t-wheelTime)/260);if(u>=1)return;
 float phase=(float)(offset(t)%4),sign=positive?-1:1;
 var state=canvas.Save();
 canvas.SetClip(new RectangleF(-5,-73,10,34),CombineMode.Intersect);
 using(var b=new SolidBrush(Color.FromArgb(230,17,34,42)))canvas.FillRectangle(b,-5,-73,10,34);
 using(var p=new Pen(Color.FromArgb((int)(200-120*u),Look.aqua),1.25f))
 for(int n=-80;n<-30;n+=4)canvas.DrawLine(p,-5,n-phase,5,n-phase);
 canvas.Restore(state);
 float y=-56+sign*(float)(25+9*(1-Math.Pow(1-u,3)));
 using(var p=new Pen(Color.FromArgb((int)(255*(1-u*u)),Look.aqua),1.6f)){
 canvas.DrawLine(p,-4,y-sign*4,0,y);canvas.DrawLine(p,0,y,4,y-sign*4);}
 }
 void plotMouse(double t){
 box(20,66,310,338,0);
 txt("实时按键",40,83,120,ink,0,title);txt("RAW INPUT",188,83,119,soft,2);
 var state=canvas.Save();
 if(lineArt==null){lineArt=new Bitmap(182,290,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
 using(var layer=Graphics.FromImage(lineArt))renderMouse(layer,91,145,1.29f);}
 canvas.DrawImageUnscaled(lineArt,84,101);
 canvas.TranslateTransform(175,246);canvas.ScaleTransform(1.29f,1.29f);
 using(var p=new Pen(Color.FromArgb(120,accent),.8f)){
 for(int i=0;i<5;i++){
 double v=keys[i].glow(t);
 using(var b=new SolidBrush(Color.FromArgb((int)(162*v),accent))){
 if(i==0||i==2){
 var q=canvas.Save();if(i==0)canvas.ScaleTransform(-1,1);
 using(var path=new GraphicsPath()){
 path.AddBezier(2,-94,19,-94,42,-85,46,-74);path.AddLine(46,-74,44,-17);
 path.AddBezier(44,-17,43,-10,24,-7,2,-7);path.AddLine(2,-7,2,-22);path.AddLine(2,-22,11,-31);
 path.AddLine(11,-31,11,-79);path.AddLine(11,-79,2,-87);path.CloseFigure();canvas.FillPath(b,path);}
 canvas.Restore(q);}
 else if(i==1)canvas.FillRectangle(b,-6,-75,12,38);
 else canvas.FillRectangle(b,-54,i==3?-11:9,9,17);}
 if(i>=3){float y=i==3?-5:17;canvas.DrawLine(p,-76,y,-53,y);canvas.DrawEllipse(p,-79,y-1.5f,3,3);}
 }}
 spin(t);canvas.Restore(state);
 txt("前进",34,227,36,keys[3].held?accent:soft,1);txt("后退",34,256,36,keys[4].held?accent:soft,1);
 txt(registered?"在图中单击，观察对应区域":"输入注册失败，请重新打开",36,374,278,registered?soft:Skin.get(Color.Coral),1);}
 protected override void OnPaint(PaintEventArgs e){
 paints++;canvas=e.Graphics;canvas.ScaleTransform(1000f/1160,.98f);canvas.TranslateTransform(0,-58);canvas.SmoothingMode=SmoothingMode.AntiAlias;double t=now;
 plotMouse(t);
 box(344,66,794,338,0);
 txt("按键明细",365,88,104,ink,0,title);txt("时间单位 ms    ·    下行显示最小值 / 平均值",462,88,337,soft);
 txt("双击阈值",896,90,74,soft);txt("ms",1070,91,45,soft);
 string[] headers={"按键","按下 / 抬起","疑似双击","短重按","连按间隔","按住时长"};
 int[] xx={365,469,587,688,773,945};
 for(int i=0;i<6;i++)txt(headers[i],xx[i],129,i>=4?150:i==1?108:90,soft,i==0?0:1);
 rule(363,157,1117,157);
 for(int i=0;i<5;i++){
 var k=keys[i];int y=160+i*47;double v=k.glow(t);
 if(v>0)miniBox(canvas,355,y,770,45,8,mix(paper,tint,v));
 using(var b=new SolidBrush(mix(edge,accent,v)))canvas.FillEllipse(b,366,y+19,7,7);
 txt(names[i],383,y+10,70,k.held?accent:ink,0,title);
 txt(k.down+"  /  "+k.up,469,y+10,108,ink,1,title);
 txt(k.pairs.ToString(),587,y+10,90,k.pairs>0?Skin.get(Color.Coral):ink,1,title);
 txt(k.bounce.ToString(),688,y+10,90,k.bounce>0?Skin.get(Color.Coral):soft,1);
 measureCell(k.gap,773,y);measureCell(k.duration,945,y);}
 box(20,418,310,124,0);txt("滚轮",40,431,100,ink,0,title);txt("单向滚动检查换向",146,431,160,soft,2);
 for(int j=0;j<3;j++){int x=31+j*96;double v=j==(positive?0:1)?Math.Max(0,1-(t-wheelTime)/235):0;
 txt(j==2?reverse.ToString():((j==0?upWheel:downWheel)/120.0).ToString("0.##"),x,457,96,mix(ink,accent,v),1,number);
 txt(j==0?"↑  上滚":j==1?"↓  下滚":"换向",x,505+(int)((j==0?-6:6)*Math.Sin(v*Math.PI)),96,mix(soft,accent,v),1);}
 box(344,418,398,124,0);txt("长按断触",365,431,100,ink,0,title);
 txt(holding?(lockedKey<0?"等待按下":names[lockedKey]+"检测中"):"提前释放",577,431,140,holding?accent:soft,2);
 txt(early+" 次",364,464,177,early>0?Skin.get(Color.Coral):ink,0,number);
 txt("开始后按住一键，按 F5 结束再松开",365,508,344,soft);
 box(756,418,382,124,0);txt("左击位移",778,431,168,ink,0,title);txt("按下后 80 ms 内",930,431,186,soft,2);
 txt(maxShift.ToString("0.0")+" counts",778,461,330,ink,0,number);txt("记录本轮最大偏移，包含手部移动",778,508,336,soft);
 box(20,556,1118,116,keys[5].glow(t));var a=keys[5];
 txt("自定义键盘键   /   "+(choose?"请按键":custom==Keys.None?"未选择":custom.ToString()),54,568,225,ink,0,title);
 rule(280,573,280,654);
 txt("按下 / 抬起",300,570,131,soft,1);txt(a.down+"  /  "+a.up,300,611,131,ink,1,title);
 txt("疑似双击",426,570,105,soft,1);txt(a.pairs.ToString(),426,611,105,ink,1,title);
 txt("连按间隔",552,570,150,soft,1);measureCell(a.gap,552,600);
 txt("按住时长",729,570,150,soft,1);measureCell(a.duration,729,600);
 txt("独立双击阈值",956,570,150,soft,1);txt("ms",1070,613,45,soft);
 }
 }
}