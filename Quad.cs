using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
partial class Lab{
 class Analysis{
 public Recording r;public double[][] s=new double[13][];public List<int> holes=new List<int>();
 public Analysis(Recording data){
 r=data;int n=r.time.Count;
 for(int k=0;k<7;k++)s[k]=r.series[k].ToArray();
 for(int k=7;k<13;k++)s[k]=new double[n];
 if(n==0)return;
 int j=0;double dx=s[5][n-1],dy=s[6][n-1],len=Math.Sqrt(dx*dx+dy*dy);
 for(int i=0;i<n;i++){
 double t=r.time[i];if(double.IsNaN(s[0][i])){j=i;if(i>0)holes.Add(i);}
 while(j+1<i&&t-r.time[j+1]>=20)j++;
 double dt=t-r.time[j];
 s[7][i]=dt>=10?(i-j)*1000/dt:double.NaN;
 s[8][i]=dt>=10?(s[5][i]-s[5][j])*1000/dt:double.NaN;
 s[9][i]=dt>=10?(s[6][i]-s[6][j])*1000/dt:double.NaN;
 s[10][i]=dt>=10?(s[1][i]-s[1][j])*1000/dt:double.NaN;
 s[11][i]=len>0?(s[5][i]*dy-s[6][i]*dx)/len:double.NaN;
 s[12][i]=i==0?double.NaN:t-r.time[i-1];
 }}
 public int nearest(double t){if(t<0||t>r.duration)return -1;int i=Math.Min(r.time.Count-1,r.index(t));if(i>0&&double.IsNaN(s[0][i])&&t<r.time[i]&&t>r.time[i-1])return -1;
 return i>0&&t-r.time[i-1]<r.time[i]-t?i-1:i;}
 }
 partial class Quad:StudioWindow{
 public Analysis[] data;public Plot[] panels=new Plot[4];public ComboBox[] selectors=new ComboBox[4];Label[] values=new Label[4];Label info;CheckBox smooth;
 Color[] palette={Skin.get(Color.FromArgb(93,232,219)),Skin.get(Color.FromArgb(126,177,255)),Skin.get(Color.FromArgb(250,155,96)),Skin.get(Color.FromArgb(217,155,255))};
 string[] names={"间隔 · ms","速度 · 格/s","X 位移 · 格","Y 位移 · 格","累计路程 · 格","X 位置 · 格","Y 位置 · 格","回报率 · Hz","X 速度 · 格/s","Y 速度 · 格/s","加速度 · 格/s²","直线偏离 · 格","含中断间隔 · ms","二维轨迹 · 格","间隔分布 · ms"};
 double from,span,full,tick=-1,anchor;int drag=-1,idx;double[] low=new double[4],high=new double[4],x0=new double[4],ratio=new double[4];bool ready;
 const int W=496,H=185;
 Label label(int x,int y,int w,string text,Color c){var l=new Label{Text=text,Bounds=new Rectangle(x,y,w,24),ForeColor=c,AutoEllipsis=true};Controls.Add(l);return l;}
 Button button(int x,int w,string title,Action a){Button b=new Button{Text=title,Bounds=new Rectangle(x,14,w,32),FlatStyle=FlatStyle.Flat,ForeColor=palette[0]};Controls.Add(b);b.Click+=delegate{a();};return b;}
 public Quad(Recording[] records){
 data=records.Select(r=>new Analysis(r)).ToArray();full=span=Math.Max(1,records.Max(r=>r.duration));ClientSize=new Size(1060,675);StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;Text="XMouse   /   四图联动";Font=new Font("Microsoft YaHei UI",9);BackColor=Skin.get(Color.FromArgb(10,16,27));ForeColor=Skin.get(Color.White);
 Paint+=delegate(object sender,PaintEventArgs e){
 Look.title(e.Graphics,"四图联动","",1060);
 for(int i=0;i<4;i++)Look.box(e.Graphics,12+520*(i%2),80+253*(i/2),516,238,Look.card);
 Look.box(e.Graphics,12,590,1036,70,Look.card);};
 smooth=new CheckBox{Text="趋势线",Bounds=new Rectangle(243,17,96,28)};Controls.Add(smooth);smooth.CheckedChanged+=delegate{draw();};
 button(345,123,"下一处中断",jump);button(480,107,"全览",delegate{from=0;span=full;tick=-1;draw();});
 button(600,134,"绘制测速",bench);info=label(752,22,290,"",Skin.get(Color.Silver));
 for(int i=0;i<data.Length;i++)label(22+i*255,57,248,((char)(65+i))+"   "+data[i].r.title,palette[i]);
 int[] defaults={12,7,1,13};
 for(int j=0;j<4;j++){int k=j,x=22+520*(j%2),y=89+253*(j/2);
 ComboBox box=selectors[j]=new ComboBox{Bounds=new Rectangle(x,y,153,24),DropDownStyle=ComboBoxStyle.DropDownList,BackColor=Skin.get(Color.FromArgb(39,43,51)),ForeColor=Skin.get(Color.White),FlatStyle=FlatStyle.Flat};
 box.Items.AddRange(names);box.SelectedIndex=defaults[j];Controls.Add(box);box.SelectedIndexChanged+=delegate{draw();};
 values[j]=label(x+161,y+3,339,"",palette[0]);
 Plot p=panels[j]=new Plot{Bounds=new Rectangle(x,y+34,W,H)};Controls.Add(p);
 p.MouseDown+=delegate(object o,MouseEventArgs e){p.Focus();drag=e.X;anchor=from;p.Capture=true;};
 p.MouseUp+=delegate{drag=-1;p.Capture=false;};
 p.MouseMove+=delegate(object o,MouseEventArgs e){
 if(drag>=0){from=clamp(anchor+(drag-e.X)*span/W);draw();}
 else if(box.SelectedIndex<13){tick=from+span*Math.Max(0,Math.Min(1,e.X/(double)(W-1)));mark();}};
 p.MouseWheel+=delegate(object o,MouseEventArgs e){zoom(e.X,e.Delta);};
 p.DoubleClick+=delegate{span=full;from=0;draw();};
 }
 label(22,601,1018,"悬停时间曲线同步定位   ·   滚轮缩放   ·   拖动平移   ·   橙线标记超过 100 ms 的断段   ·   浅色为趋势",Look.soft).BackColor=Look.card;
 label(22,632,1018,"按首个移动事件对齐。速度与回报率按短窗口估算，间隔分布按当前区间内各组共同最大值等宽分箱。",Look.soft).BackColor=Look.card;
 Look.controls(this,null,0);foreach(var c in values)c.BackColor=Look.card;ready=true;Shown+=delegate{draw();foreach(Plot p in panels)p.Update();Text+="   /   "+(panels.Any(p=>p.soft)?"CPU 回退":panels[0].engine.renderer);};}
 double clamp(double v){return Math.Max(0,Math.Min(full-span,v));}
 public void zoom(int px,int delta){double q=px/(double)W,w=Math.Min(full,Math.Max(1,span*(delta>0?.65:1/.65))),l=from+(span-w)*q;span=w;from=clamp(l);draw();}
 void jump(){var holes=data.SelectMany(d=>d.holes.Select(i=>d.r.time[i-1])).Distinct().OrderBy(t=>t).ToArray();
 if(holes.Length==0){info.Text="没有超过 100 ms 的中断";return;}tick=holes[idx++%holes.Length];span=Math.Min(full,1500);from=clamp(tick-span*.25);draw();}
 void bench(){var watch=Stopwatch.StartNew();for(int i=0;i<20;i++){tick=from+span*i/20;mark();foreach(var p in panels)p.Update();}watch.Stop();info.Text="四图游标重绘   "+(watch.Elapsed.TotalMilliseconds/20).ToString("F2")+" ms / 轮";}
 int X(double t){return (int)Math.Round((t-from)*(W-1)/span);}
 float Y(int k,double v){return (float)(H-8-(H-16)*(v-low[k])/(high[k]-low[k]));}
 int end(Analysis d){return Math.Min(d.r.time.Count,d.r.index(from+span+.000001));}
 public void draw(){
 if(!ready)return;
 for(int k=0;k<4;k++){
 int mode=selectors[k].SelectedIndex;
 var p=panels[k];p.dirty=true;var l=p.lines;l.Clear();
 Color grid=Skin.get(Color.FromArgb(42,56,77));
 for(int i=1;i<8;i++)l.Add(new Edge(grid,i*62,0,i*62,H));
 for(int i=1;i<5;i++)l.Add(new Edge(grid,0,i*37,W,i*37));
 double lo=0,hi=0,mx=0,mn=0;
 foreach(Analysis d in data){var s=d.s[mode==13?6:mode==14?0:mode];int b=end(d);
 for(int i=d.r.index(from);i<b;i++){double v=s[i];if(double.IsNaN(v))continue;lo=Math.Min(lo,v);hi=Math.Max(hi,v);if(mode==13){mx=Math.Max(mx,d.s[5][i]);mn=Math.Min(mn,d.s[5][i]);}}}
 low[k]=lo;high[k]=Math.Max(hi,lo+.00001);
 if(mode==13){ratio[k]=Math.Min((W-20)/Math.Max(1,mx-mn),(H-20)/Math.Max(1,hi-lo));x0[k]=(W-(mx+mn)*ratio[k])/2;low[k]=(H-(hi+lo)*ratio[k])/2;}
 for(int z=data.Length-1;z>=0;z--){
 Analysis d=data[z];int a=d.r.index(from),b=end(d);Color c=palette[z];
 if(mode==13){float x=0,y=0;int skip=Math.Max(1,(b-a)/3000);bool first=true;
 for(int i=a;i<b;i++){if(double.IsNaN(d.s[0][i]))first=true;if((i-a)%skip!=0&&i<b-1)continue;
 float u=(float)(x0[k]+d.s[5][i]*ratio[k]),v=(float)(low[k]+d.s[6][i]*ratio[k]);if(!first)l.Add(new Edge(c,x,y,u,v));x=u;y=v;first=false;}continue;}
 if(mode==14){int[] buckets=new int[32];for(int i=a;i<b;i++)if(!double.IsNaN(d.s[0][i]))buckets[Math.Min(31,(int)(32*d.s[0][i]/high[k]))]++;
 for(int i=0;i<32;i++){int x=i*15+6+z*3;l.Add(new Edge(c,x,H-3,x,H-3-(H-9)*buckets[i]/Math.Max(1,b-a)));}continue;}
 double[] s=d.s[mode];double trend=double.NaN;int prev=-1;float py=0,ema=0;
 for(int i=a;i<b;){
 int xx=X(d.r.time[i]);double max=double.NegativeInfinity,min=double.PositiveInfinity,sum=0;int n=0;
 while(i<b&&X(d.r.time[i])==xx){
 if(double.IsNaN(d.s[0][i])){prev=-1;trend=double.NaN;if(i>0)l.Add(new Edge(Color.OrangeRed,xx,0,xx,H));}
 if(!double.IsNaN(s[i])){max=Math.Max(max,s[i]);min=Math.Min(min,s[i]);sum+=s[i];n++;}i++;}
 if(n==0){prev=-1;continue;}
 float y=Y(k,sum/n);l.Add(new Edge(c,xx,Y(k,max),xx,Y(k,min)+1));
 if(prev>=0)l.Add(new Edge(c,prev,py,xx,y));
 if(smooth.Checked){trend=double.IsNaN(trend)?sum/n:.88*trend+.12*sum/n;float v=Y(k,trend);if(prev>=0)l.Add(new Edge(Skin.get(Color.WhiteSmoke),prev,ema,xx,v));ema=v;}
 prev=xx;py=y;}
 }}
 mark();}
 public void mark(){
 info.Text=string.Format("{0:F0}–{1:F0} ms   {2}",from,from+span,tick<0?"":tick.ToString("F2")+" ms");
 for(int k=0;k<4;k++){int m=selectors[k].SelectedIndex;var p=panels[k];p.cursor.Clear();var labels=new List<string>();
 bool visible=tick>=from&&tick<=from+span;
 if(visible&&m<13)p.cursor.Add(new Edge(Skin.get(Color.White),X(tick),0,X(tick),H));
 for(int z=0;z<data.Length&&visible;z++){
 var d=data[z];int i=d.nearest(tick);string value="—";if(i>=0){
 float x,y;if(m==13){x=(float)(x0[k]+d.s[5][i]*ratio[k]);y=(float)(low[k]+d.s[6][i]*ratio[k]);value=d.s[5][i]+","+d.s[6][i];}
 else{double v=d.s[m==14?0:m][i];if(double.IsNaN(v)){labels.Add((char)(65+z)+" —");continue;}value=v.ToString("0.###");
 x=m==14?Math.Min(31,(int)(32*v/high[k]))*15+6+z*3:X(tick);y=m==14?H/2:Y(k,v);}
 p.cursor.Add(new Edge(palette[z],x-5,y,x+5,y));p.cursor.Add(new Edge(palette[z],x,y-5,x,y+5));}
 labels.Add((char)(65+z)+" "+value);}
 values[k].Text=visible?string.Join("   ",labels):m==13?"等比例轨迹    /    以首个位置为原点":string.Format("{0:0.###} — {1:0.###}",low[k],high[k]);p.Invalidate();}
 }
 }}

