using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Linq;
partial class Lab{
 string headline,explain;double fraction;
 void interpret(){
 fraction=-1;headline="";explain="";
 if(m==0){
 if(suspect&&likelyCount>0&&!truncated&&readErrors==0){
 headline=breaks100==likelyCount?"疑似停手 · 覆盖不足":"存在未明中断";
 explain=string.Format("疑似停手 {0} 次，未明中断 {1} 次。\n有效覆盖 {2:P1}，{3}",likelyCount,breaks100-likelyCount,coverage,coverage<.8?"低于 80%，暂停评分。":"暂停评分。");return;}
 if(suspect){headline=truncated||readErrors>0?"原始记录不完整":breaks100>0?"检测到移动中断":"移动覆盖不足";explain=string.Format("有效覆盖 {0:P1}，超过 100 ms 共 {1} 次。",coverage,breaks100)+(breaks100>0?string.Format("最长 {0:F1} ms，始于第 {1:F3} 秒。",peakGap,worstAt/1000):"请重新测试。");return;}
 if(gaps.Count<500||gaps.Sum()<1500){headline="有效移动太短";explain="持续快速画圈，再测一次。";return;}
 fraction=score/100;
 if(likelyCount>0){headline="疑似停手 · 分段统计";explain=string.Format("疑似停手 {0} 次，共 {1:F0} ms。\n按 {2} 段有效移动合并评分，覆盖 {3:P1}。",likelyCount,gapSum,likelyCount+1,coverage);return;}
 headline=score>=90?"上报节奏较稳":"间隔波动较多";
 explain=string.Format("每 100 次约 {0:F0} 次接近目标周期（±25%）。99% 的间隔不超过 {1:F3} ms。",score,p99);
 }else if(m==1){
 if(result.StartsWith("轨迹")){headline="需要重新划线";explain="单向划完整段，不要折返。";return;}
 double d=100*(measured/nominal-1);headline=Math.Abs(d)<0.05?"接近标称 DPI":(d>0?"比标称快 ":"比标称慢 ")+Math.Abs(d).ToString("F1")+"%";
 explain="沿直尺重复 3 次。直线偏移越小，轨迹越直。";
 }else if(m==3){headline=count==0?"未记录到移动":"静置时有移动";explain=count==0?"确认鼠标已连接并在准备阶段轻移过。":"确认桌面无振动，换个垫面再测一次。";
 }else if(m==6){headline=downs.Sum()+up+down==0?"没有按键或滚轮记录":breaks+rev+quick.Sum()>0?"有事件需要复核":"未见可疑重复触发";explain="仅在单向滚动时检查换向。快速主动连点也会计入短重按。";
 }

 }
 void summary(){
 bold(headline,665,216,19,mint);
 if(fraction>=0){g.FillRectangle(Brushes.DimGray,668,253,286,7);g.FillRectangle(Brushes.Turquoise,668,253,(float)(286*fraction),7);}
 using(Font f=new Font(Font.FontFamily,10))using(Brush b=new SolidBrush(muted)){
 g.DrawString(explain,f,b,new RectangleF(666,271,291,78));
 g.DrawString(m==0?string.Format("{0:F0} Hz    /    抖动 {1:F3} ms\n最长间隔 {2:F2} ms",mean>0?1000/mean:0,sd,peakGap):result,f,Skin.Ink,new RectangleF(666,352,291,113));
 }
 }
}


