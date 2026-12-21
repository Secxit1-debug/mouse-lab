using System;
using System.Linq;
using System.Collections.Generic;
partial class Lab{
 partial class Pro{
 string fitNote="";
 struct Vec{
 public double x,y;
 public static Vec operator -(Vec a,Vec b){return new Vec{x=a.x-b.x,y=a.y-b.y};}
 public double power{get{return x*x+y*y;}}
 }
 static Vec at(Recording r,double t){
 int i=r.index(t);if(i>=r.time.Count)i=r.time.Count-1;
 double w=i==0?1:Math.Min(1,(t-r.time[i-1])/Math.Max(1e-9,r.time[i]-r.time[i-1]));
 return new Vec{x=r.series[5][i]-(1-w)*r.series[2][i],y=r.series[6][i]-(1-w)*r.series[3][i]};}
 class Estimate{public double gain,lag,error,rotation,spread;public int segments;}
 Estimate solve(int shift){
 double begin=Math.Max(sa.first,sb.first-shift),end=Math.Min(sa.last,sb.last-shift);
 int n=Math.Min(128,(int)((end-begin)/12));if(n<8)return null;
 double aa=0,bb=0,dot=0,cross=0;var ratios=new List<double>();
 Vec a0=at(ra,begin-sa.first),b0=at(rb,begin+shift-sb.first);
 for(int i=1;i<=n;i++){
 double t=begin+(end-begin)*i/n;
 Vec a1=at(ra,t-sa.first),b1=at(rb,t+shift-sb.first),u=a1-a0,v=b1-b0;
 a0=a1;b0=b1;aa+=u.power;bb+=v.power;dot+=u.x*v.x+u.y*v.y;cross+=u.x*v.y-u.y*v.x;
 if(Math.Min(u.power,v.power)>=16)ratios.Add(Math.Sqrt(u.power/v.power));}
 if(aa<=0||bb<=0||ratios.Count<6)return null;
 double gain=Math.Sqrt(aa/bb),mid=med(ratios);
 return new Estimate{gain=gain,lag=shift,segments=n,error=Math.Sqrt(Math.Max(0,1-(dot*dot+cross*cross)/(aa*bb))),rotation=Math.Atan2(cross,dot)*180/Math.PI,spread=med(ratios.Select(x=>Math.Abs(x-mid)).ToList())/mid};}
 string advanced(){
 fitNote="";if(sa.n!=ra.time.Count||sb.n!=rb.time.Count||Math.Min(sa.n,sb.n)<12)return "记录不完整，请重新划动。";
 Estimate best=null;
 for(int j=-24;j<=24;j++){var v=solve(j);if(v!=null&&(best==null||v.error+.00005*Math.Abs(j)<best.error+.00005*Math.Abs(best.lag)))best=v;}
 if(best==null)return "有效分段不足，请用约一秒完成一次较长直划。";
 double worst=0;
 double t0=Math.Max(sa.first,sb.first-best.lag),t1=Math.Min(sa.last,sb.last-best.lag);
 foreach(int bins in new[]{4,8,16,32}){
 for(int i=0;i<bins*2-1;i++){
 double t=t0+(t1-t0)*i/(2*bins),e=t+(t1-t0)/bins;
 Vec u=at(ra,e-sa.first)-at(ra,t-sa.first),v=at(rb,e+best.lag-sb.first)-at(rb,t+best.lag-sb.first);
 double aLen=Math.Sqrt(u.power),bLen=Math.Sqrt(v.power);
 if(Math.Max(aLen,bLen*best.gain)<20)continue;
 double error=Math.Abs(aLen-bLen*best.gain)-2*(1+best.gain);
 worst=Math.Max(worst,error/Math.Max(aLen,bLen*best.gain));
 }}
 if(worst>.075){fitNote=string.Format("局部位移比例偏差 {0:P1}（已留计数量化余量）",worst);return "局部移动不一致，请固定两只鼠标后重测。";}
 fitNote=string.Format("{0} 段    对齐偏移 {1} ms    方向差 {2:F2}°    残差 {3:P1}    分段离散 {4:P1}",best.segments,best.lag,best.rotation,best.error,best.spread);
 if(best.error>.12||best.spread>.05||Math.Abs(best.gain*sb.net/sa.net-1)>.06)return "位移拟合不一致，请固定两只鼠标后再测。";
 return string.Format("B 建议调至 {0:F0} DPI    /    拟合倍率 {1:F4}",(double)option.Value*best.gain,best.gain);}
 }}
