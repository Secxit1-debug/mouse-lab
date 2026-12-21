using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Globalization;
partial class Lab{
 Button xyButton;
 partial class XY:StudioWindow{
 Lab host;Recording data;List<double> active=new List<double>();List<double> times{get{return session.Checked?data.time:active;}}
 Rectangle plot;Button run,end,export,import,history;CheckBox session;
 CheckBox[] layer=new CheckBox[6];TextBox left,right;
 double start,lo,hi,anchor;int drag=-1,hover=-1,cur;bool select,live,paused,split=true,dirty;IntPtr device;
 string state="就绪";
 Color[] ink={Skin.get(Color.FromArgb(176,137,255)),Look.aqua};
 Button btn(string name,int x,int y,int w,Action fn,bool main=false){
 var b=new Button{Text=name,Bounds=new Rectangle(x,y,w,34)};Look.button(b,main);Controls.Add(b);b.Click+=delegate{fn();};return b;}
 CheckBox check(string t,int x,int y,bool on,Color c){
 var box=new CheckBox{Text=t,Checked=on,Bounds=new Rectangle(x,y,111,31),ForeColor=c,Appearance=Appearance.Button,FlatStyle=FlatStyle.Flat,TextAlign=ContentAlignment.MiddleCenter,Cursor=Cursors.Hand};
 box.FlatAppearance.BorderSize=0;box.FlatAppearance.CheckedBackColor=Skin.get(Color.FromArgb(33,62,78));box.FlatAppearance.MouseOverBackColor=Skin.get(Color.FromArgb(48,74,94));
 box.BackColor=Look.bg;box.ForeColor=on?c:Look.soft;
 using(var shape=roundBox(0,0,111,31,6))box.Region=new Region(shape);
 Controls.Add(box);box.CheckedChanged+=delegate{box.ForeColor=box.Checked?c:Look.soft;Invalidate();};return box;}
 TextBox input(int x){var t=new TextBox{Bounds=new Rectangle(x,82,91,25),BackColor=Look.raised,ForeColor=Skin.get(Color.White),BorderStyle=BorderStyle.FixedSingle};Controls.Add(t);return t;}
 public XY(Lab owner,Recording rec){
 host=owner;Text="XMouse 1.0   /   XY 位移分析";Font=new Font("Microsoft YaHei UI",10);BackColor=Look.bg;ForeColor=Skin.get(Color.White);DoubleBuffered=true;KeyPreview=true;StartPosition=FormStartPosition.CenterParent;
 ClientSize=new Size(1150,650);MinimumSize=Size;
 history=btn("历史记录",333,10,108,load);
 import=btn("导入 CSV",451,10,108,delegate{file(false);});export=btn("导出 CSV",569,10,108,delegate{file(true);});
 btn("重置",691,10,90,delegate{if(discard())set(null);});
 end=btn("结束",795,10,94,finish);
 run=btn("开始   S",902,10,224,toggle,true);
 session=check("保留中断",23,79,true,Look.soft);session.CheckedChanged+=delegate{full();};
 left=input(182);right=input(336);btn("应用区间",441,77,106,range);btn("全览",557,77,85,full);
 string[] names={"X  水平","Y  垂直","连线","垂线","趋势线","标记中断"};
 for(int i=0;i<6;i++){int j=i;layer[i]=check(names[i],881+i%2*120,426+40*(i/2),i!=2,i<2?ink[i]:Skin.get(Color.White));layer[i].Anchor=AnchorStyles.Top|AnchorStyles.Right;}
 initRate();
 FormClosing+=delegate(object o,FormClosingEventArgs e){if(live&&!paused)toggle();if(!discard())e.Cancel=true;};
 Deactivate+=delegate{if(live&&!paused)toggle();};
 Resize+=delegate{Invalidate();};set(rec);}
 bool route(IntPtr h){return RegisterRawInputDevices(new Device[]{new Device{page=1,usage=2,hwnd=h}},1,(uint)Marshal.SizeOf(typeof(Device)));}
 protected override void OnShown(EventArgs e){base.OnShown(e);reader=new Reader(this);if(!reader.ok){run.Enabled=false;state="输入注册失败";}}
 protected override void OnFormClosed(FormClosedEventArgs e){clock(false);if(reader!=null)reader.Dispose();canvas.Dispose();if(cache!=null)cache.Dispose();host.ok=route(host.Handle);base.OnFormClosed(e);}
 bool discard(){return !dirty||MessageBox.Show(this,"本轮尚未导出 CSV，放弃这些样本？","XY 位移分析",MessageBoxButtons.YesNo)==DialogResult.Yes;}
 void set(Recording rec){
 clock(false);lastStop=-1;foreach(var sum in sums)sum.start=-1;live=paused=dirty=false;device=IntPtr.Zero;split=true;data=rec??new Recording("新采集");
 active.Clear();for(int i=0;i<data.time.Count;i++)appendTime(i);
 state=rec==null?"就绪":"已载入";sync();full();}
 void appendTime(int i){active.Add(i==0?0:active[i-1]+(double.IsNaN(data.series[0][i])?0:data.time[i]-data.time[i-1]));}
 void sync(){end.Enabled=live;history.Enabled=import.Enabled=!live;export.Enabled=(!live||paused)&&active.Count>=2;run.Text=!live?"开始采集   S":paused?"继续采集   S":"暂停采集   S";Invalidate();}
 void toggle(){
 if(!live){if(!discard())return;set(null);live=true;start=host.now;}
 else {paused=!paused;if(paused){clock(false);collect();}}clock(live&&!paused);
 split=true;state=paused?"暂停":"采集中";sync();full();}
 void finish(){clock(false);if(active.Count<N)collect();live=paused=false;state="已结束";sync();full();}
 void push(double t,int x,int y){
 if(active.Count>=N){finish();state="样本已满";return;}
 double d=active.Count==0?-1:t-originTime-data.duration;
 if(active.Count==0)originTime=t;
 data.push(t,split||d>100?-1:d,x,y);split=false;appendTime(active.Count);dirty=true;}
 double originTime;
 void load(){
 try{using(var v=new Vault(host.dir))using(var w=new StudioWindow{Text="选择历史记录",BackColor=Look.bg,ClientSize=new Size(730,410),StartPosition=FormStartPosition.CenterParent}){
 var list=new ListBox{Dock=DockStyle.Fill,BackColor=Look.card,ForeColor=Skin.get(Color.White),Font=Font,HorizontalScrollbar=true};var rows=v.rows();foreach(var row in rows)list.Items.Add(row[1]+"    "+row[2]+"    "+row[3]);
 var ok=new Button{Text="载入选中记录",Height=40,Dock=DockStyle.Bottom,DialogResult=DialogResult.OK};Look.button(ok,true);ok.Region=null;w.Controls.Add(list);w.Controls.Add(ok);list.DoubleClick+=delegate{w.DialogResult=DialogResult.OK;};
 if(w.ShowDialog(this)==DialogResult.OK&&list.SelectedIndex>=0){var r=v.read(rows[list.SelectedIndex]);if(r.time.Count<2)MessageBox.Show("没有足够移动数据");else if(discard())set(r);}
 }}catch(Exception ex){MessageBox.Show(ex.Message);}}
 void file(bool write){
 try{using(FileDialog d=write?(FileDialog)new SaveFileDialog{FileName="XY-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".csv"}:new OpenFileDialog()){
 d.Filter="XMouse CSV|*.csv";if(d.ShowDialog(this)!=DialogResult.OK)return;
 if(!write){var r=Recording.read(d.FileName);if(discard())set(r);return;}
 using(var w=new StreamWriter(d.FileName)){w.WriteLine("time_ms,interval_ms,dx,dy");for(int i=0;i<active.Count;i++)w.WriteLine(string.Format(CultureInfo.InvariantCulture,"{0:R},{1},{2},{3}",data.time[i],double.IsNaN(data.series[0][i])?"":data.series[0][i].ToString("R",CultureInfo.InvariantCulture),data.series[2][i],data.series[3][i]));}
 dirty=false;state="已导出";Invalidate();}}catch(Exception ex){MessageBox.Show(ex.Message);}}
 double total{get{return Math.Max(.001,active.Count==0?1:times.Last());}}
 void full(){view(0,total);}
 void view(double a,double b){double w=Math.Min(total,Math.Max(.001,b-a));lo=Math.Max(0,Math.Min(total-w,a));hi=lo+w;left.Text=lo.ToString("0.###");right.Text=hi.ToString("0.###");Invalidate();}
 void range(){double a,b;if(double.TryParse(left.Text,out a)&&double.TryParse(right.Text,out b)&&a>=0&&b>a&&a<total&&b<=total+.001)view(a,Math.Min(b,total));else MessageBox.Show("请填写有效区间，单位为毫秒。");}
 double at(int x){return lo+(hi-lo)*Math.Min(1,Math.Max(0,(x-plot.X)/(double)plot.Width));}
 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(e.KeyCode==Keys.S&&run.Enabled&&!e.Modifiers.HasFlag(Keys.Control)){toggle();e.SuppressKeyPress=true;}if(e.KeyCode==Keys.Escape)Close();if(e.KeyCode==Keys.Enter&& (left.Focused||right.Focused))range();}
 protected override void OnMouseWheel(MouseEventArgs e){if(!plot.Contains(e.Location))return;double w=(hi-lo)*(e.Delta>0?.75:1.333333),a=at(e.X)-w*(e.X-plot.X)/plot.Width;view(a,a+w);}
 protected override void OnMouseDown(MouseEventArgs e){if(!plot.Contains(e.Location))return;drag=hover=e.X;anchor=lo;select=(ModifierKeys&Keys.Shift)!=0;Capture=true;}
 protected override void OnMouseMove(MouseEventArgs e){hover=plot.Contains(e.Location)?e.X:-1;if(drag>=0&&!select){double w=hi-lo,x=anchor-(e.X-drag)*w/plot.Width;view(x,x+w);}else if(!live||paused)Invalidate();}
 protected override void OnMouseUp(MouseEventArgs e){if(drag>=0&&select&&Math.Abs(e.X-drag)>3)view(at(Math.Min(e.X,drag)),at(Math.Max(e.X,drag)));drag=-1;Capture=false;Invalidate();}
 protected override void OnDoubleClick(EventArgs e){full();}
 int index(double t,bool upper){int a=0,b=active.Count;while(a<b){int m=(a+b)/2;if(times[m]<t||upper&&times[m]==t)a=m+1;else b=m;}return a;}
 static double[] stats(double[] a){
 if(a.Length==0)return new double[4];Array.Sort(a);double mean=a.Average();int n=a.Length;
 return new[]{mean,Math.Sqrt(a.Sum(v=>(v-mean)*(v-mean))/n),(a[n/2]+a[(n-1)/2])/2,a[(int)Math.Ceiling(.95*n)-1]};}
 void trace(Graphics g,int axis,int begin,int stop,double extent){
 Color c=ink[axis];var v=data.series[2+axis];int zero=plot.Y+plot.Height/2;double scale=plot.Height*.46/extent;
 using(var stem=new Pen(Color.FromArgb(55,c)))using(var line=new Pen(c))using(var smooth=new Pen(Color.FromArgb(200,c),2)){
 int old=-1,prev=0;float trend=0;Queue<float> window=new Queue<float>();float sum=0;
 for(int i=begin;i<stop;){
 int x=plot.X+(int)((times[i]-lo)*plot.Width/(hi-lo));
 bool gap=double.IsNaN(data.series[0][i]);
 if(gap){if(i>0&&layer[5].Checked)stroke(g,Pens.Coral,x,plot.Top,x,plot.Bottom);old=-1;window.Clear();sum=0;}
 double min=v[i],max=min,s=0;int n=0;
 do{min=Math.Min(min,v[i]);max=Math.Max(max,v[i]);s+=v[i];n++;i++;}
 while(i<stop&&!double.IsNaN(data.series[0][i])&&plot.X+(int)((times[i]-lo)*plot.Width/(hi-lo))==x);
 int y=zero-(int)Math.Round(scale*s/n),top=zero-(int)Math.Round(scale*max),bottom=zero-(int)Math.Round(scale*min);
 if(layer[3].Checked)stroke(g,stem,x,Math.Min(zero,top),x,Math.Max(zero,bottom));
 stroke(g,line,x,top,x+1,bottom);
 if(old>=0&&layer[2].Checked)stroke(g,line,old,prev,x,y);
 if(layer[4].Checked){window.Enqueue(y);sum+=y;if(window.Count>9)sum-=window.Dequeue();float avg=sum/window.Count;if(old>=0)stroke(g,smooth,old,trend,x,avg);trend=avg;}
 old=x;prev=y;
 }}}
 protected override void OnPaint(PaintEventArgs e){
 double before=host.now;var g=e.Graphics;int w=ClientSize.Width,h=ClientSize.Height,x=w-282;plot=new Rectangle(86,179,x-121,h-280);
 Look.title(g,"XY 位移分析","",w);
 Look.text(g,"起点",142,84,13,Look.soft,false);Look.text(g,"终点",296,84,13,Look.soft,false);
 Look.text(g,"ms     "+state+"   /   "+data.title.Substring(0,Math.Min(29,data.title.Length)),663,85,14,Look.aqua,false);
 Look.box(g,21,132,x-39,h-196,Look.card);Look.box(g,x,132,260,h-196,Look.card);
 int begin=index(lo,false),stop=index(hi,true);cur=stop-begin;double extent=1;
 Look.text(g,"每次上报位移   /   count",40,143,15,Skin.get(Color.White),true);
 Look.text(g,"区间统计     "+cur+" 个样本",x+16,153,16,Skin.get(Color.White),true);
 string[] names={"均值","标准差","中位数","P95"};
 for(int j=0;j<4;j++)Look.text(g,names[j],x+16,231+j*40,14,Look.soft,false);
 for(int k=0;k<2;k++){
 var summary=sums[k];summary.update(data.series[2+k],begin,stop);
 if(layer[k].Checked&&cur>0)extent=Math.Max(extent,summary.max);
 var q=summary.q;int xx=x+94+k*82;
 Look.text(g,k==0?"X":"Y",xx,194,15,ink[k],true);
 for(int j=0;j<4;j++)Look.text(g,cur==0?"—":q[j].ToString("0.##"),xx,231+j*40,13,ink[k],false);}
 extent=Math.Ceiling(extent/4)*4;
 using(var pen=new Pen(Look.edge)){
 for(int j=0;j<=8;j++){
 int xx=plot.Left+j*plot.Width/8,yy=plot.Top+plot.Height/2+(int)((j-4)*plot.Height*.115);
 g.DrawLine(j==4?Pens.SlateGray:pen,plot.Left,yy,plot.Right,yy);g.DrawLine(pen,xx,plot.Top,xx,plot.Bottom);
 Look.text(g,((4-j)*extent/4).ToString(),32,yy-8,12,Look.soft,false);
 Look.text(g,(lo+(hi-lo)*j/8).ToString("0.##"),xx-18,plot.Bottom+8,12,Look.soft,false);}
 g.DrawLine(pen,x+16,405,x+244,405);}
 if(cur==0)Look.text(g,active.Count==0?"按 S 开始采集，或载入历史记录":"此区间无移动记录",plot.Left+115,plot.Top+130,17,Look.soft,false);
 if(cur>0)graph(g,begin,stop,extent);
 if(hover>=plot.Left&&hover<=plot.Right&&cur>0){
 if(drag>=0&&select)using(var brush=new SolidBrush(Color.FromArgb(45,Look.sky)))g.FillRectangle(brush,Math.Min(drag,hover),plot.Top,Math.Abs(drag-hover),plot.Height);
 g.DrawLine(Pens.LightSlateGray,hover,plot.Top,hover,plot.Bottom);
 int i=Math.Min(stop-1,index(at(hover),false));if(i>begin&&at(hover)-times[i-1]<times[i]-at(hover))i--;
 Look.text(g,string.Format("最近样本  {0:F2} ms     X  {1}     Y  {2}",times[i],data.series[2][i],data.series[3][i]),plot.Left+168,144,14,Look.aqua,false);}
 Look.text(g,"滚轮缩放    ·    拖动平移    ·    Shift 拖动框选    ·    双击全览    ·    橙线为分段起点    ·    关闭“保留中断”可折叠暂停及超过 100 ms 的间隔",22,h-43,14,Look.soft,false);
 double stamp=host.now;cost=cost*.85+(stamp-before)*.15;
 if(live&&!paused){frames++;if(stamp-sampleStart>=500){fps=frames*1000.0/(stamp-sampleStart);frames=0;sampleStart=stamp;}}
 Look.box(g,x+12,540,236,36,Look.raised);Look.text(g,(canvas.enabled?"Direct2D":"CPU")+"    /    "+(live&&!paused?fps.ToString("0")+" FPS":"静态")+"    /    "+cost.ToString("0.0")+" ms",x+22,549,13,Look.aqua,false);
 }
 }
}


