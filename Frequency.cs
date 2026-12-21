using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
partial class Lab{
 int[] front=new int[32],back=new int[32];bool timeline=true;Button graphSwitch;
 bool mismatch{get{return mean<=0||Math.Abs(1000/mean-rate)>rate*.2;}}
 bool backgroundLimited{get{return !mismatch&&external&&bgCount>=20&&bgLast-bgFirst>=Math.Max(1000,.8*(last-first))&&ring.ReadInt32(20)==errorStart&&(bgCount-1)*1000/(bgLast-bgFirst)<.6*(count-1)*1000/Math.Max(1,last-first);}}
 void bucket(int[] a,double t){int i=(int)Math.Floor((t-start)/250);if(i>=0&&i<32)a[i]++;}
 Button speedButton;int windowMs=250;
 string chartTitle{get{return "移动频率  /  "+windowMs+" ms";}}
 GapMark hoverGap;
 void setupGraph(){
 speedButton=add(new Button(),551,175,111,"切换实时");
 speedButton.Click+=delegate{windowMs=windowMs==250?32:250;speedButton.Text=windowMs==250?"切换实时":"切换平滑";Invalidate();};
 guide.SetToolTip(speedButton,"实时显示最近 32 ms，平滑显示最近 250 ms。最终统计不变。");
 MouseMove+=delegate(object o,MouseEventArgs e){
 GapMark hit=null;
 if(m==0&&timeline&&graphSwitch.Visible&&e.Y>=274&&e.Y<=466&&e.X>=282&&e.X<=788){
 double ms=(e.X-282)*8000.0/506;
 hit=marks.FirstOrDefault(q=>ms>=q.from&&ms<=q.to);}
 if(hit==hoverGap)return;hoverGap=hit;guide.Hide(this);
 if(hit!=null)guide.Show(string.Format("{0:F3} – {1:F3} 秒   /   {2:F1} ms\n{3}",hit.from/1000,hit.to/1000,hit.to-hit.from,hit.likely?"疑似停手 · "+hit.reason:"原因未明 · 未确认减速或恢复加速"),this,e.X+10,e.Y+18,4000);};
 MouseLeave+=delegate{if(hoverGap!=null){hoverGap=null;guide.Hide(this);}};
 graphSwitch=add(new Button(),680,175,120,"查看分布");graphSwitch.Click+=delegate{timeline=!timeline;speedButton.Visible=timeline;graphSwitch.Text=timeline?"查看分布":"查看时间线";Invalidate();};}
 void frequencyGraph(){
 if(!pause)label(chartFps>0?chartFps.ToString("0")+" FPS":"实时",276,179,13,muted);
 label("前台直采",45,220,15,mint);label(pause&&result!=""?(sharedOK?"后台共享分析":"本地分析"):"移动频率",153,220,15,muted);label("目标 "+(count>0?rate.ToString():hz.Text)+" Hz",270,220,15,muted);
 int target=pause&&result.Length==0?int.Parse(hz.Text):(int)rate;double top=1.2*Math.Max(target,Math.Ceiling(4*front.Max()/(target*.1))*target*.1);
 using(Pen gridPen=new Pen(Skin.get(Color.FromArgb(54,65,76))))using(Pen dash=new Pen(Skin.get(Color.Silver))){
 for(int i=0;i<=4;i++){int y=466-48*i;g.DrawLine(gridPen,102,y,608,y);label((top*i/4).ToString("F0"),43,y-10,13,muted);label((i*2)+" s",94+i*126,480,13,muted);}
 dash.DashStyle=System.Drawing.Drawing2D.DashStyle.Dash;int line=466-(int)(192*target/top);g.DrawLine(dash,102,line,608,line);}
 if(count==0){label(pause?"按 F5 开始，持续快速画圈":"等待鼠标移动",214,360,16,Skin.get(Color.White));return;}
 curve(Math.Min(8000,Math.Max(0,elapsed)),top);
 }
}
