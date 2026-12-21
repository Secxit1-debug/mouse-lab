using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
partial class Lab{
 class GapMark {
 public int index;
 public double from,to;
 public bool likely; public string reason;
 }
 readonly List<GapMark> marks=new List<GapMark>();
 int likelyCount;
 // Compare equal 40 ms windows on the same side of the gap.
 int ramp(int index,int step){
 double near=0,mid=0,far=0,span=0;
 int a=0,b=0,c=0;
 for(int j=index;j>=0&&j<count;j+=step){
 double t=step*(times[j]-times[index]);
 if(t>140)break;
 if(j!=index&&dt[step>0?j:j+1]<0)return 0;
 span=t;
 if(t<40){near+=len(xs[j],ys[j]);a++;}
 if(t>=40&&t<80){mid+=len(xs[j],ys[j]);c++;}
 if(t>=80&&t<120){far+=len(xs[j],ys[j]);b++;}
 }
 if(span<120||a<2||b<4||far<12)return 0;
 if(near<.55*far)return 2;
 // A moderate change needs a sustained trend and corroboration across the gap.
 return c>=3&&near<.8*far&&mid>near&&mid<=1.25*far?1:0;
 }
 void classify(){
 likelyCount=0;
 foreach(GapMark gap in marks){
 gap.likely=false;gap.reason="";
 if(truncated||readErrors!=0)continue;
 double duration=gap.to-gap.from;
 int before=ramp(gap.index-1,-1),after=ramp(gap.index,1);
 if(duration<=1250&&before>0&&after>0)gap.reason="停前减速、恢复后加速";
 else if(duration<=1000&&before==2)gap.reason="停前明显减速";
 else if(duration<=1000&&after==2)gap.reason="恢复后明显加速";
 gap.likely=gap.reason.Length>0;
 if(gap.likely)likelyCount++;
 }}
 string markReport(){
 if(m!=0||marks.Count==0)return "";
 StringBuilder s=new StringBuilder();
 foreach(GapMark gap in marks)s.AppendFormat("\n{0:F3}–{1:F3} 秒   {2:F3} ms   {3}",gap.from/1000,gap.to/1000,gap.to-gap.from,gap.likely?"疑似停手（"+gap.reason+"）":"原因未明");
 return s.ToString();
 }
 void drawMarks(){
 if(marks.Count==0)return;
 if(!pause)classify();
 label("灰：疑似停手",393,221,13,Color.LightGray);
 label("橙：未明",500,221,13,Skin.get(Color.Coral));
 foreach(GapMark gap in marks){
 float x=102+(float)Math.Max(0,gap.from)*506/8000;
 float right=102+(float)Math.Min(8000,gap.to)*506/8000;
 if(right<=x)continue;
 using(Brush band=new SolidBrush(Color.FromArgb(45,gap.likely?Color.LightGray:Skin.get(Color.Coral))))
 g.FillRectangle(band,x,274,right-x,192);
 using(var p=new Pen(Color.FromArgb(148,gap.likely?Color.LightGray:Skin.get(Color.Coral)))){p.DashStyle=System.Drawing.Drawing2D.DashStyle.Dash;g.DrawLine(p,x,274,x,466);g.DrawLine(p,right,274,right,466);}
 }}
}
