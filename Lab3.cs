using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.IO;
using System.Linq;
partial class Lab{
 string[] modes={"回报率与稳定性","直线与 DPI","","静止漂移","","","微动与滚轮","","","","游戏灵敏度中心","历史对比","竞技固件对比"};
 string[] tips={"持续快速画圈 8 秒。选择鼠标实际设置的 Hz。仅统计非零移动事件。","沿直尺水平或垂直单向移动指定距离，按 F5 结束。","","先轻动一下锁定设备，2 秒后松手，静置 8 秒。","","","单击各键，单向滚动。测断触请勾选长按检测，按 F5 开始，按住一个键直至再次按 F5。","","","","选择游戏和 DPI，保持腰射转身距离。","每轮自动保存。按设备和连接方式标记后，可多选记录并复制。","同一鼠标、接口和设置。每轮快速匀速画圈 8 秒，先测 A 三轮，手动换固件后再测 B 三轮。"};
 CheckBox hold=new CheckBox();int breaks;int locked=-1; ComboBox mode=new ComboBox(),hz=new ComboBox(),link=new ComboBox();
 TextBox name=new TextBox(),dpi=new TextBox(),cm=new TextBox();
 Button run,export,folder;
 ListBox history=new ListBox();
 Panel calc;
 string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MouseLab3");
 int m,rate;double start,end,dist,nominal,cpu;string tag="",status="就绪",result="";
 Process proc=Process.GetCurrentProcess();
 double now{get{return (Stopwatch.GetTimestamp()-origin)*1000.0/Stopwatch.Frequency;}}
 double elapsed{get{return (pause?end:now)-start;}}
 Timer timer=new Timer{Interval=33};
 T add<T>(T c,int x,int y,int w,string text) where T:Control{
 c.Bounds=new Rectangle(x,y,w,34);c.BackColor=Skin.get(Color.FromArgb(36,40,48));c.ForeColor=Skin.get(Color.White);c.Text=text;Controls.Add(c);
 Button b=c as Button;if(b!=null){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;}
 return c;}
 void combo(ComboBox c,string[] opts,int index){c.DropDownStyle=ComboBoxStyle.DropDownList;c.Items.AddRange(opts);c.SelectedIndex=index;}
 CheckBox autoDist=new CheckBox();
 bool automatic{get{return m==1&&autoDist.Checked;}}
 List<double> rounds=new List<double>();
 string group="";
 double rest{get{return count<2||path<10?0:Math.Min(1,Math.Max(0,(now-last)/500));}}
 void roundResult(){
 if(!automatic||result.StartsWith("轨迹"))return;
 rounds.Add(measured);fraction=rounds.Count/3.0;
 headline=string.Format("第 {0} 轮   {1:F1} DPI",rounds.Count,measured);
 explain="已保存本轮。移回直尺起点，再按 F5 开始下一轮。";
 if(rounds.Count==3){
 double median=rounds.OrderBy(x=>x).ElementAt(1);
 headline=string.Format("中位数  {0:F1} DPI",median);
 explain=string.Format("相对标称 {0} DPI 偏差 {1:+0.00;-0.00;0}%\n三轮读数  {2}",nominal,(median/nominal-1)*100,string.Join(" / ",rounds.Select(x=>x.ToString("F1"))));
 }
 }
 string hint{get{return automatic?"用直尺单向移动指定距离，停稳 0.5 秒自动结算。每轮回到起点后按 F5，三轮取中位数。":tips[m];}}
 Lab(){
 Text="XMouse 1.0   •   Studio   /   鼠标实验室";ClientSize=new Size(1180,680);Font=new Font("Microsoft YaHei UI",10);BackColor=Skin.get(Color.FromArgb(12,14,19));DoubleBuffered=true;FormBorderStyle=FormBorderStyle.None;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;KeyPreview=true;
 add(mode,24,77,176,"");combo(mode,modes,0);
 add(name,212,77,133,"鼠标 A");name.MaxLength=15;
 add(link,357,77,99,"");combo(link,new[]{"自动识别","有线","2.4 GHz","蓝牙","其他"},0);
 add(hz,468,77,90,"");combo(hz,new[]{"125","250","500","1000","2000","4000","8000"},3);
 add(dpi,570,77,84,"800");add(cm,666,77,75,"10");
 run=add(new Button(),754,74,222,"开始测试   F5");run.BackColor=Skin.get(Color.FromArgb(15,118,105));run.Click+=delegate{toggle();};
 export=add(new Button(),714,12,123,"原始 CSV");export.Click+=delegate{save();};export.Enabled=false;
 folder=add(new Button(),846,12,130,"报告文件夹");folder.Click+=delegate{try{Directory.CreateDirectory(dir);Process.Start("explorer.exe","\""+dir+"\"");}catch(Exception ex){MessageBox.Show(ex.Message);}};
 history.Bounds=new Rectangle(24,198,952,429);history.BackColor=BackColor;history.ForeColor=mint;history.HorizontalScrollbar=true;history.SelectionMode=SelectionMode.MultiExtended;history.ItemHeight=27;history.IntegralHeight=false;history.Visible=false;Controls.Add(history);
 history.KeyDown+=delegate(object o,KeyEventArgs e){if(e.Control&&e.KeyCode==Keys.C&&history.SelectedItems.Count>0)Clipboard.SetText(string.Join(Environment.NewLine,history.SelectedItems.Cast<string>()));};
 add(hold,660,474,302,"长按检测 · 按住至 F5 结束");hold.Visible=false; calculator(); setupHelp(); layout();setupFirmware();setupReview();setupPro();setupArchive();
 add(autoDist,665,12,210,"停稳 0.5 秒自动结算");autoDist.Checked=true;autoDist.Visible=false;autoDist.ForeColor=mint;setupCalm();setupGraph();skin();setupChrome();meter=new ClickMeter(this);Controls.Add(meter);arrange();
 autoDist.CheckedChanged+=delegate{updateHelp();rounds.Clear();clear();result="";status="就绪";export.Enabled=false;arrange();};
 mode.SelectedIndexChanged+=delegate{if(!sections.Any(group=>group.Contains(mode.SelectedIndex))){mode.SelectedIndex=m;return;}rounds.Clear();m=mode.SelectedIndex;graphSwitch.Visible=m==0;expanded=false;autoDist.Visible=m==1;hold.Visible=false;history.Visible=m==11;calc.Visible=m==10;run.Enabled=true;run.Visible=m<10||m==12;export.Enabled=false;status="就绪";result="";clear();style();firmControls();deleteText.Visible=library.Visible=m==11;libraryNote.Visible=m==11;if(m==11)load();Invalidate();};
 KeyDown+=delegate(object o,KeyEventArgs e){if(e.KeyCode==Keys.F5&&(m<10||m==12))toggle();if(e.KeyCode==Keys.Escape&&!pause)finish(false);};
 timer.Tick+=delegate{drain();expireSample(now);if(pause)return;if(m==12){if(elapsed>=8000)finish(true);else Invalidate();return;}if(automatic){if(rest>=1)finish(true);else if(elapsed>=30000)finish(false);else Invalidate();return;}if(elapsed>=(m==0?8000:m==3?10000:30000))finish(true);else if(m!=0)Invalidate();};timer.Start();clear();setupTextDelete();setupTheme();
 }
 bool positive(string s,out double v){return double.TryParse(s,out v)&&v>0&&v<1000000;}
 void load(){reportFiles.Clear();history.Items.Clear();deleteText.Enabled=false;try{if(Directory.Exists(dir))foreach(var file in new DirectoryInfo(dir).GetFiles("*.txt").OrderByDescending(x=>x.Name).Take(300)){history.Items.Add(File.ReadLines(file.FullName).FirstOrDefault()??"");reportFiles.Add(file);}}catch(Exception ex){MessageBox.Show(ex.Message);}if(history.Items.Count==0)history.Items.Add("尚无记录。完成一次测试后自动保存。");}
 void toggle(){
 if(!pause){finish(m!=12);return;}if(m==12&&!canStartFirm())return;
 if(!ok||!positive(cm.Text,out dist)||!positive(dpi.Text,out nominal)){expanded=true;arrange();MessageBox.Show(!ok?"Raw Input 注册失败":"距离和 DPI 请填写正数");return;}
 rate=int.Parse(hz.Text);tag=name.Text+" / "+(link.SelectedIndex==0?transport:link.Text)+" / "+rate+" Hz / "+nominal+" DPI";
 if(automatic){string key=tag+" / "+dist;if(group!=key||rounds.Count==3)rounds.Clear();group=key;}
 clear();result="";status=automatic?"第 "+(rounds.Count+1)+" / 3 轮":"采集中";start=now;if(external&&m==0)ring.Write(24,1);if(m==0||m==12)restartSample();cpu=proc.TotalProcessorTime.TotalMilliseconds;pause=false;timer.Interval=16;lockUI();Focus();if(m==0&&!pause)startChart();
 if(m==6){meter.beginRound();Cursor.Clip=RectangleToScreen(new Rectangle(210,207,598,298));}
 }
 void lockUI(){if(!pause)expanded=false;arrange();library.Enabled=review.Enabled=proButton.Enabled=pause;foreach(Button b in nav)b.Enabled=pause;autoDist.Enabled=pause;hold.Enabled=pause;foreach(Control c in new Control[]{mode,name,link,hz,dpi,cm,folder})c.Enabled=pause;export.Enabled=pause&&count>0;run.Text=pause?"重新测试   F5":"结束并保存   F5";firmControls();Invalidate();}
 protected override void OnDeactivate(EventArgs e){if(meter!=null)meter.interrupt();if(!pause)finish(false);base.OnDeactivate(e);}
 protected override void OnFormClosing(FormClosingEventArgs e){if(!pause)finish(false);base.OnFormClosing(e);}
 void finish(bool keep){
 if(pause)return;if(external&&m==0)ring.Write(24,0);drain();if(pause)return;end=now;pause=true;stopChart();timer.Interval=33;if(m==6){Cursor.Clip=Rectangle.Empty;meter.endRound();}
 lockUI();if(keep&&count>1)remember();if(!keep){status="已取消";export.Enabled=false;return;}
 cpu=(proc.TotalProcessorTime.TotalMilliseconds-cpu)*100/Math.Max(1,elapsed)/Environment.ProcessorCount;
 
 if(m==12){saveFirm();archive();return;}if((m!=3&&m!=6&&m<7&&count<2)||(m==3&&elapsed<9900)||(m==0&&gaps.Count<10)){status="样本不足，未保存";return;}
 summarize();interpret();if(m==0){if(mismatch)fraction=-1;if(!suspect&&mismatch){headline="实测与目标不符";explain="目标是手填设置，请核对设备和驱动。";}recentDiagnostic=DateTime.Now.ToString("HH:mm:ss")+"   "+analysisLabel()+"\n"+comparison()+"\n"+(backgroundLimited?"后台可能被系统限速。":"")+"独立对照不参与评分。\n"+(external&&IntPtr.Size==8&&ring.ReadInt32(48)==0?"后台批量补读 "+(ring.ReadInt32(40)-batchStart)+" 条排队输入":"批量补读不可用")+"\n批量补读仅统计事件数量，不用于抖动测量。";}roundResult();detail.Visible=true;arrange();if(m==1&&!result.StartsWith("轨迹"))sampleDpi=(automatic&&rounds.Count==3?rounds.OrderBy(v=>v).ElementAt(1):measured).ToString("F1");status="已保存";archive();if(automatic&&rounds.Count>0&&rounds.Count<3)run.Text="下一轮   F5";
 try{Directory.CreateDirectory(dir);DateTime date=DateTime.Now;
 File.WriteAllText(Path.Combine(dir,date.ToString("yyyyMMdd-HHmmss-fff")+".txt"),date.ToString("MM-dd HH:mm")+"   "+tag+"   "+modes[m]+"   "+headline+"   "+result.Replace("\n","   ")+"   CPU "+cpu.ToString("F2")+"%"+"\r\n"+explain+"\r\n"+hint+"\r\n"+details()+"\r\n"+advice()+"\r\n"+rules+"\r\n采集时长 "+elapsed.ToString("F0")+" ms   本进程 CPU "+cpu.ToString("F2")+"%   "+count+" 条移动事件。仅供同条件对照，非硬件延迟。",System.Text.Encoding.UTF8);}
 catch(Exception ex){status="保存失败";MessageBox.Show(ex.Message);}
 }
 List<double> gaps=new List<double>();int[] bins=new int[7],downs,ups,quick;
 double[] press,release,held;int up,down,rev,sign,odd,shots,hits,tracked,inside,valid;
 double path,peak,clickShift,clickAt,ox,oy,err,stop,sq,first,score,peakGap;
 const string rules="上报分 = 落在目标周期 ±25% 的间隔占比。>1.75 倍记长间隔，>100 ms 分段。";
 int errorStart,readErrors;int breaks100;double worstAt,gapSum;bool truncated;
 double coverage{get{return Math.Max(0,Math.Min(1,(last-first-gapSum)/Math.Max(1,Math.Max(last-first,elapsed))));}}
 bool suspect{get{return readErrors>0||breaks100>likelyCount||truncated||coverage<.8;}}
 void clear(){marks.Clear();likelyCount=0;sharedOK=false;batchStart=external?ring.ReadInt32(40):0;Array.Clear(front,0,32);Array.Clear(back,0,32);bgCount=0;bgFirst=bgLast=0;errorStart=external?ring.ReadInt32(20):0;readErrors=0;breaks100=0;worstAt=gapSum=0;truncated=false;locked=-1;breaks=0;mouse=IntPtr.Zero;pos=count=up=down=rev=sign=odd=shots=hits=tracked=inside=valid=0;px=py=path=peak=clickShift=err=stop=sq=score=peakGap=0;last=clickAt=first=-1000;bins=new int[7];downs=new int[5];ups=new int[5];quick=new int[5];press=new double[5];release=new double[5];held=new double[5];gaps.Clear();trail.Clear();trail.Enqueue(PointF.Empty);start=end=0;}
 double len(double x,double y){return Math.Sqrt(x*x+y*y);}
 void move(double t,int x,int y){if(m==0)bucket(front,t);
 if(m==3&&t-start<2000)return;
 double d=count==0?-1:t-last;if(count==N)truncated=true;
 if(count>0&&d>100){if(m==0)marks.Add(new GapMark{index=count,from=last-start,to=t-start});breaks100++;gapSum+=d;if(d>peakGap){peakGap=d;worstAt=last-first;}}
 if(d>100)d=-1;
 if(count==0)first=t;
 if(d>=0){double r=d*rate/1000;gaps.Add(d);sq+=d*d;if(d>peakGap){peakGap=d;worstAt=last-first;}if(r>1.75)odd++;if(Math.Abs(r-1)<=.25)valid++;bins[r<.5?0:r<.75?1:r<=1.25?2:r<=1.5?3:r<=1.75?4:r<=2.5?5:6]++;}
 times[pos]=t;dt[pos]=d;xs[pos]=x;ys[pos]=y;pos=(pos+1)%N;count=Math.Min(count+1,N);last=t;px+=x;py+=y;path+=len(x,y);peak=Math.Max(peak,len(px,py));
 if(t-clickAt<=80)clickShift=Math.Max(clickShift,len(px-ox,py-oy));
 if(t-clickAt<=150)stop=Math.Max(stop,len(px-ox,py-oy));
 if(m!=0&&m<7){trail.Enqueue(new PointF((float)px,(float)py));}
 
 }
 void keys(double t,int f,int v){
 for(int j=0;j<5;j++){
 if((f&(1<<(2*j)))!=0){
 if(downs[j]>0&&ups[j]>0&&t-release[j]<40)quick[j]++;
 if(locked<0)locked=j;downs[j]++;press[j]=t;
 if(j==0){
 clickAt=t;ox=px;oy=py;
 }}
 if((f&(2<<(2*j)))!=0){if(ups[j]>=downs[j])continue;if(hold.Checked&&j==locked)breaks++;ups[j]++;release[j]=t;held[j]=t-press[j];}}
 if((f&1024)!=0&&v!=0){if(sign*v<0)rev++;sign=Math.Sign(v);if(v>0)up+=v;else down-=v;}}
 double mean,sd,p95,p99,p999,rms,measured;
 double pct(double[] a,double p){return a.Length==0?0:a[(int)Math.Ceiling(a.Length*p)-1];}
 void summarize(){if(m==0)classify();
 int n=gaps.Count;sharedOK=m==0&&sharedStats();if(!sharedOK){double[] a=gaps.ToArray();Array.Sort(a);
 mean=n==0?0:a.Average();sd=Math.Sqrt(Math.Max(0,sq/Math.Max(1,n)-mean*mean));p95=pct(a,.95);p99=pct(a,.99);p999=pct(a,.999);}score=100.0*valid/Math.Max(n,1);
 double axis=Math.Max(Math.Abs(px),Math.Abs(py)),net=len(px,py);measured=axis*2.54/dist;
 double sum=0;foreach(PointF p in trail)sum+=Math.Pow((p.X*py-p.Y*px)/Math.Max(1,net),2);rms=Math.Sqrt(sum/trail.Count);

 switch(m){
 case 0:result=string.Format("{0:F1} Hz    抖动 {1:F3} ms    长间隔 {2}\nP95 {3:F3}   P99 {4:F3}   P99.9 {5:F3} ms\n{6}",mean>0?1000/mean:0,sd,odd+breaks100,p95,p99,p999,mismatch?"目标不匹配，暂停评分":suspect?"覆盖不足或中断，暂停评分":n>=500&&mean*n>=1500?(likelyCount>0?"分段稳定分  ":"上报稳定分  ")+score.ToString("F1")+" / 100":"有效移动不足 1.5 秒或 500 个间隔，暂不评分");break;
 case 1:
 result=string.Format("{0} cm    实测 {1:F1} DPI    偏差 {2:+0.00;-0.00;0}%\n直线偏移 RMS {3:F2} counts    用时 {4:F0} ms",dist,measured,(measured/nominal-1)*100,rms,last-first);
 if(net<10||net<path*.65){result="轨迹回折或位移不足，请重测";break;}
 break;
 case 3:result=string.Format("静置位移峰值 {0:F1} counts\n累计路径 {1:F1} counts   移动事件 {2}",peak,path,count);break;
 case 6:result=string.Format("短间隔重按 {0} 次    滚轮换向 {1} 次\n左击后 80 ms 最大位移 {2:F1} counts",quick.Sum(),rev,clickShift);if(hold.Checked)result+=locked<0?"\n未检测到按下":"\n长按键 "+("左右中45"[locked])+" 提前释放 "+breaks+" 次";break;
 }
 }
 string details(){
 if(m==6)return string.Join("\n",Enumerable.Range(0,5).Select(j=>string.Format("{0}    按下 {1}    释放 {2}    短重按 {3}    上次按住 {4:F0} ms","左右中45"[j],downs[j],ups[j],quick[j],held[j])))+string.Format("\n滚轮 ↑ {0:F1}    ↓ {1:F1}    换向 {2}",up/120.0,down/120.0,rev);
 if(m==0&&gaps.Count==0&&breaks100==0)return "开始后持续画圈，观察青色柱的占比。";if(m==0)return string.Format("间隔数 {0}    最长 {1:F3} ms    长间隔 {2}    超过 100 ms  {3} 次    覆盖 {4:P1}",gaps.Count,peakGap,odd+breaks100,breaks100,coverage)+markReport();
 return string.Format("X  {0}     Y  {1}     路径  {2:F1} counts",px,py,path);}
 string advice(){if(m==0&&result=="")return "持续画圈。橙色代表长间隔，可能来自运动速度变化或系统调度。";if(m==0&&suspect&&likelyCount>0&&likelyCount==breaks100&&coverage<.8)return "有效移动不足 80%，本轮保留数据。下次尽量连续画圈，减少停顿时间。";if(m==0&&suspect)return "请连续画圈并复测。中断也可能来自停手或系统调度，不能据此判定丢包。";if(m==0&&gaps.Count>0&&Math.Abs(1000/Math.Max(.000001,mean)-rate)>rate*.2)return "测得频率与目标相差超过 20%，请核对驱动档位、DPI 和移动速度。";if(m==0&&likelyCount>0)return "灰色为疑似停手，原始间隔已保留。分段评分只统计移动期间的间隔。";if(m==0)return score<90?"保持足够速度，换接口或降低一档 Hz 复测。长间隔不能证明丢包。":"同条件重复三次，对比 P99 和最长间隔。";
 if(m==6)return "释放后 40 ms 内重按标记为可疑。长按期间意外释放请复测，不能直接判定断触。";
 return m==3?"测试前轻移锁定鼠标。零事件也可能表示设备未连接。":"结果包含手部误差。固定距离和方向，重复三次取中位数。";}
 protected override void OnPaint(PaintEventArgs e){
 g=e.Graphics;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
 if(m==0&&!pause){
 notePaint();
 if(new Rectangle(207,169,946,357).Contains(e.ClipRectangle)){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.TranslateTransform(180,0);
 if(timeline){card(24,166,612,363);card(648,166,328,363);
 label(chartTitle,40,177,16,mint);frequencyGraph();readout();return;}
 g.TranslateTransform(-180,0);}
 }
 header();if(m==6)return;
 if(m==12){drawFirm();strip();return;}if(m==10)return;if(m>=10){label(m==11?"Ctrl 多选，Ctrl+C 复制。横向滚动查看完整数据，报告目录保留各轮详情。":"换算基于相同的每厘米旋转角度。",24,637,15,muted);return;}
 card(24,166,612,363);card(648,166,328,363);
 if(m==0&&pause&&result.Length==0){hero();}else{
 label(m==0?(timeline?chartTitle:"上报间隔分布"):m==6?"按键事件   /   累计":"原始轨迹   /   自动缩放",40,177,16,mint);
 if(m==0&&timeline){frequencyGraph();}else if(m==0&&gaps.Count==0){standby();}else if(m==0){
 grid();int max=Math.Max(1,bins.Max());string[] labels={"极短","较短","接近目标","略长","偏长","较长","极长"};
 for(int j=0;j<7;j++){int h=(int)(210.0*bins[j]/max);int left=46+j*83;g.FillRectangle(j==2?Brushes.Turquoise:j>4?Brushes.Coral:Brushes.CornflowerBlue,left,466-h,64,h);label((bins[j]/(double)Math.Max(1,gaps.Count)).ToString("P1"),left,440-h,14,Skin.get(Color.White));label(labels[j],left,477,13,muted);}
 }else if(m==6){int k=0;foreach(string s in details().Split('\n'))label(s,42,230+43*k++,17,Skin.get(Color.White));}
 else if(trail.Count<=1){standby();}else {grid();
 PointF[] points=trail.ToArray();float l=points.Min(q=>q.X),r=points.Max(q=>q.X),u=points.Min(q=>q.Y),b=points.Max(q=>q.Y);float scale=Math.Min(540/Math.Max(1,r-l),260/Math.Max(1,b-u));
 int step=Math.Max(1,points.Length/2500);PointF prev=PointF.Empty;
 using(Pen pen=new Pen(blue,2))for(int j=0;j<points.Length;j+=step){PointF q=new PointF(330+(points[j].X-(r+l)/2)*scale,355+(points[j].Y-(b+u)/2)*scale);if(j>0)g.DrawLine(pen,prev,q);prev=q;}}
 }if(m==0)readout();else{
 label(""+(pause&&result.Length==0?"设备概览":"本轮    /    "+(elapsed/1000).ToString("F1")+" s"),666,178,16,mint);
 string live=m==0?string.Format("有效移动上报率\n{0:F1} Hz\n\n长间隔    {1}\n样本数    {2}",gaps.Count==0?0:1000*gaps.Count/Math.Max(.001,(last-first-gapSum)),odd+breaks100,gaps.Count):m==6?"提前释放    "+breaks+"    短重按    "+quick.Sum()+"\n滚轮换向    "+rev:details();
 if(automatic&&!pause)live=string.Format("第 {0} / 3 轮    标称 {1} DPI\n\n沿直尺移动 {2} cm\n\n{3}",rounds.Count+1,nominal,dist,rest==0?"等待移动":string.Format("已静止 {0:F2} / 0.50 秒",rest*.5));string content=result.Length>0?result+"\n\nCPU   "+cpu.ToString("F2")+" %":pause?"F5 开始新一轮":m==3&&elapsed<2000?"准备静置…":live;
 if(result.Length>0){summary();}else if(pause){device();}else{
 using(Font f=new Font(Font.FontFamily,11))g.DrawString(content,f,Skin.Ink,new RectangleF(666,237,299,224));
 double limit=m==0?8000:m==3?10000:30000;
 g.FillRectangle(Brushes.DimGray,667,501,287,3);g.FillRectangle(Brushes.Turquoise,667,501,(int)(287*Math.Min(1,(automatic?rest:elapsed/limit))),3);}
 }
 if(pause&&result.Length==0){
 if(m==0&&status=="就绪"){fillBox(24,548,952,56,10,surface);latin("ESC",43,568,13,mint);label("取消本轮测试",87,566,14,muted);label("将鼠标悬停在标题旁的问号上，查看测量说明",650,566,13,muted);}else label(status=="就绪"?shortHint():status,24,563,15,muted);
 }else{
 using(Font small=new Font(Font.FontFamily,10))using(Brush ink=new SolidBrush(muted))g.DrawString(pause?advice():"正在采集，按 Esc 可取消本轮。",small,ink,new RectangleF(24,562,770,56));
 }
 strip();
 }
}




