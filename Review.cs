using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
partial class Lab{
 Button review;Recording previous,current;
 void setupReview(){
 review=add(new Button(),527,12,126,"曲线对比   ↗");review.ForeColor=mint;review.Cursor=Cursors.Hand;
 review.Click+=delegate{using(Review w=new Review(current,previous))w.ShowDialog(this);};}
 void remember(){
 Recording r=new Recording(modes[m]+"  "+DateTime.Now.ToString("HH:mm:ss"));
 for(int j=count;j>0;j--){int i=(pos+N-j)%N;r.push(times[i],dt[i],xs[i],ys[i]);}
 previous=current;current=r;}
 class Recording{
 public string title;public List<double> time=new List<double>();
 public List<double>[] series=Enumerable.Range(0,7).Select(x=>new List<double>()).ToArray();
 double start,x,y,path;int window;
 public Recording(string title){this.title=title;}
 public string angle{get{return Math.Abs(x)<1?"—":(Math.Atan(y/x)*180/Math.PI).ToString("+0.00;-0.00;0")+"°";}}
 public double duration{get{return time[time.Count-1];}}
 public void push(double t,double d,int dx,int dy){
 if(time.Count==0){start=t;d=-1;}
 t-=start;
 if(double.IsNaN(t)||double.IsInfinity(t)||t>86400000||(time.Count>0&&t<duration)||double.IsNaN(d)||double.IsInfinity(d)||d>86400000||d<0&&d!=-1)throw new InvalidDataException("时间数据无效");
 int i=time.Count;time.Add(t);x+=dx;y+=dy;path+=Math.Sqrt((double)dx*dx+(double)dy*dy);
 series[0].Add(d<0?double.NaN:d);series[2].Add(dx);series[3].Add(dy);series[4].Add(path);series[5].Add(x);series[6].Add(y);
 if(d<0)window=i;
 while(window+1<i&&t-time[window+1]>=10)window++;
 double span=t-time[window];
 series[1].Add(span>=5?(path-series[4][window])*1000/span:double.NaN);
 
 }
 public static Recording read(string p){
 using(var s=File.OpenText(p)){
 if(s.ReadLine()!="time_ms,interval_ms,dx,dy")throw new InvalidDataException("请选择 XMouse 导出的原始 CSV。");
 var r=new Recording(Path.GetFileNameWithoutExtension(p));string l;
 while((l=s.ReadLine())!=null){if(r.time.Count>=262144)throw new InvalidDataException("最多支持 262144 行。");
 string[] v=l.Split(',');if(v.Length!=4)throw new InvalidDataException("列数错误");
 double gap=v[1]==""?-1:double.Parse(v[1],CultureInfo.InvariantCulture);r.push(double.Parse(v[0],CultureInfo.InvariantCulture),gap>100?-1:gap,int.Parse(v[2]),int.Parse(v[3]));}
 if(r.time.Count<2)throw new InvalidDataException("至少需要两条移动记录。");return r;}}
 public int index(double t){int k=time.BinarySearch(t);return k<0?~k:k;}
 }
 class Review:StudioWindow{ GPU gpu=new GPU();
 Recording[] data;Color[] colors={Skin.get(Color.FromArgb(93,232,219)),Skin.get(Color.FromArgb(126,177,255))};
 Color muted=Skin.get(Color.FromArgb(166,178,195));Rectangle plot=new Rectangle(90,195,910,292);
 double left,width,total;int kind,hover=-1,drag=-1;double anchor;
 Bitmap cache;Button[] tabs=new Button[7];
 Button btn(string t,int x,int y,int w,Action act){Button b=new Button{Text=t,Bounds=new Rectangle(x,y,w,34),BackColor=Skin.get(Color.FromArgb(34,40,51)),ForeColor=Skin.get(Color.White),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;b.Click+=delegate{act();};Look.button(b,t=="四图联动");Controls.Add(b);return b;}
 public Review(Recording a,Recording b){
 data=new[]{a,b};Text="XMouse   /   曲线对比";ClientSize=new Size(1040,625);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterParent;BackColor=Skin.get(Color.FromArgb(10,16,27));Font=new Font("Microsoft YaHei UI",10);DoubleBuffered=true;
 btn("导入 A",539,19,108,delegate{open(0);});btn("导入 B",656,19,108,delegate{open(1);});btn("交换 A / B",773,19,108,delegate{Array.Reverse(data);refresh();});btn("全览",890,19,110,reset);
 string[] labels={"上报间隔 · ms","速度 · 格/秒","X 单次位移","Y 单次位移","累计路程","水平净位移","垂直净位移"};
 for(int j=0;j<7;j++){int z=j;tabs[j]=btn(labels[j],28+j*141,126,130,delegate{kind=z;refresh();});}
 MouseDown+=delegate(object o,MouseEventArgs e){if(plot.Contains(e.Location)){drag=e.X;anchor=left;Capture=true;}};
 MouseUp+=delegate{drag=-1;Capture=false;};
 MouseMove+=delegate(object o,MouseEventArgs e){hover=plot.Contains(e.Location)?e.X:-1;if(drag>=0){left=clamp(anchor-(e.X-drag)*width/plot.Width);refresh();}else Invalidate();};
 MouseLeave+=delegate{hover=-1;Invalidate();};
 MouseWheel+=delegate(object o,MouseEventArgs e){if(plot.Contains(e.Location))zoom(e.X,e.Delta);};
 btn("四图联动",385,19,138,delegate{if(data[0]==null&&data[1]==null){MessageBox.Show("先导入 CSV 或完成测试。");return;}using(Quad q=new Quad(data.Where(r=>r!=null).ToArray()))q.ShowDialog(this);});DoubleClick+=delegate{reset();};reset();}
 public void zoom(int x,int delta){double q=(x-plot.X)/(double)plot.Width;double w=Math.Min(total,Math.Max(1,width*(delta>0?.65:1/.65)));double l=left+(width-w)*q;width=w;left=clamp(l);refresh();}
 double clamp(double l){return Math.Max(0,Math.Min(total-width,l));}
 void open(int k){using(var d=new OpenFileDialog{Filter="XMouse CSV|*.csv"})if(d.ShowDialog()==DialogResult.OK)try{data[k]=Recording.read(d.FileName);reset();}catch(Exception ex){MessageBox.Show(ex.Message);}}
 void reset(){left=0;width=total=Math.Max(1,data.Max(r=>r==null?0:r.duration));refresh();}
 void refresh(){if(cache!=null){cache.Dispose();cache=null;}for(int j=0;j<7;j++)Look.tab(tabs[j],j==kind);Invalidate();}
 protected override void Dispose(bool d){if(d)gpu.Dispose();if(d&&cache!=null)cache.Dispose();base.Dispose(d);}
 void text(Graphics g,string s,int x,int y,Color c){using(Brush b=new SolidBrush(c))g.DrawString(s,Font,b,x,y);}
 void chart(Graphics g){
 g.Clear(BackColor);using(Brush bg=new SolidBrush(Look.card))g.FillRectangle(bg,plot);
 Look.title(g,"曲线对比","时间轴分析",1040);
 Look.box(g,22,61,993,54,Look.card);
 Look.box(g,20,546,999,68,Look.card);
 double lo=0,hi=0;bool any=false;
 for(int k=0;k<2;k++){
 var r=data[k];int yy=64+26*k;
 text(g,(k==0?"A    ":"B    ")+(r==null?"未载入":r.title.Substring(0,Math.Min(21,r.title.Length))+"   "+r.angle),28,yy,colors[k]);
 if(r==null)continue;
 int n=0;double sum=0,max=double.MinValue,min=double.MaxValue;
 for(int i=r.index(left);i<r.time.Count&&r.time[i]<=left+width;i++){double v=r.series[kind][i];if(double.IsNaN(v))continue;n++;sum+=v;max=Math.Max(max,v);min=Math.Min(min,v);}
 if(n>0){any=true;hi=Math.Max(max,hi);lo=Math.Min(min,lo);}
 text(g,n==0?"选区无有效数据":string.Format("区间样本 {0}      最小 {1:0.###}      平均 {2:0.###}      最大 {3:0.###}",n,min,sum/n,max),400,yy,colors[k]);}
 if(hi<=lo)hi=lo+1;
 using(Pen p=new Pen(Look.edge))for(int j=0;j<=5;j++){
 int y=plot.Bottom-j*plot.Height/5;g.DrawLine(p,plot.Left,y,plot.Right,y);
 text(g,(lo+(hi-lo)*j/5).ToString("0.###"),6,y-10,muted);
 int x=plot.Left+j*plot.Width/5;g.DrawLine(p,x,plot.Top,x,plot.Bottom);text(g,(left+width*j/5).ToString("0.##"),x-25,495,muted);}
 if(!any)text(g,data[0]==null&&data[1]==null?"完成一次移动测试，或导入 XMouse 原始 CSV":"此时间段无有效样本",310,332,colors[0]);
 gpu.begin();for(int k=1;k>=0;k--){
 var r=data[k];if(r==null)continue;
 using(Pen p=new Pen(colors[k],k==0?1:2)){
 gpu.color(p);int prev=-1,py=0,min=0,max=0;
 for(int i=r.index(left);i<r.time.Count&&r.time[i]<=left+width;i++){
 double v=r.series[kind][i];if(double.IsNaN(v)){prev=-1;continue;}
 int x=plot.Left+(int)((r.time[i]-left)*plot.Width/width),y=plot.Bottom-(int)((v-lo)*plot.Height/(hi-lo));
 if(x==prev){min=Math.Min(min,y);max=Math.Max(max,y);}
 else{if(prev>=0&&!double.IsNaN(r.series[0][i]))gpu.line(g,p,prev,py,x,y);min=max=y;}
 if(i+1==r.time.Count||r.time[i+1]>left+width||double.IsNaN(r.series[kind][i+1])||plot.Left+(int)((r.time[i+1]-left)*plot.Width/width)!=x)gpu.line(g,p,x,min,x,max+1);
 prev=x;py=y;}}}try{gpu.finish(g);}catch{gpu.Dispose();chart(g);return;}Text="XMouse  /  曲线对比   /   "+gpu.renderer;
 text(g,"横轴为相对时间 (ms)    ·    滚轮缩放    /    拖动平移    /    双击全览    /    悬停查看最近样本",28,587,muted);
 text(g,kind==0?"间隔尖峰表示程序等待更久，不能直接判定硬件丢包。":kind==1?"速度按约 10 ms 窗口估算。比较时请保持 DPI 一致。":"格为原始计数。名称旁角度为整段起终点连线与水平线的偏角，适合直线测试。",28,558,muted);}
 protected override void OnPaint(PaintEventArgs e){
 if(cache==null){cache=new Bitmap(ClientSize.Width,ClientSize.Height);using(Graphics a=Graphics.FromImage(cache))chart(a);}
 Graphics g=e.Graphics;g.DrawImageUnscaled(cache,0,0);
 if(hover<0)return;g.DrawLine(Pens.White,hover,plot.Top,hover,plot.Bottom);
 double t=left+width*(hover-plot.Left)/plot.Width;
 for(int k=0;k<2;k++){var r=data[k];if(r==null||t>r.duration)continue;
 int i=Math.Min(r.time.Count-1,r.index(t));if(i>0&&t-r.time[i-1]<r.time[i]-t)i--;
 double v=r.series[kind][i];text(g,(k==0?"A    ":"B    ")+r.time[i].ToString("F3")+" ms     "+(double.IsNaN(v)?"分段起点":v.ToString("0.###")),28+480*k,528,colors[k]);}}
 }
}


