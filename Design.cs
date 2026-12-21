using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Lab{
 Color rim{get{return Skin.get(Color.FromArgb(43,49,61));}}
 static GraphicsPath roundBox(float x,float y,float w,float h,float r){
 var p=new GraphicsPath();float d=2*r;
 p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;}
 void fillBox(int x,int y,int w,int h,int r,Color color){
 using(var p=roundBox(x,y,w,h,r))using(var b=new SolidBrush(color))g.FillPath(b,p);}
 void latin(string text,float x,float y,float size,Color color){
 using(var f=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))using(var b=new SolidBrush(color))g.DrawString(text,f,b,x,y);}
 void skin(){
 foreach(Button btn in new[]{speedButton,xyButton,run,settings,more,graphSwitch,review,proButton,detail}){
 var b=btn;using(var p=roundBox(0,0,b.Width,b.Height,9))b.Region=new Region(p);
 b.BackColor=b==run?mint:Skin.get(Color.FromArgb(35,40,51));b.ForeColor=b==run?BackColor:b==proButton?mint:Skin.get(Color.White);
 b.FlatAppearance.MouseOverBackColor=b==run?Skin.get(Color.White):Skin.get(Color.FromArgb(51,70,94));
 }
 foreach(var b in groups){
 b.Font=new Font(Font.FontFamily,9,FontStyle.Bold);b.Padding=new Padding(7,0,0,0);
 b.Paint+=delegate(object o,PaintEventArgs e){e.Graphics.Clear(rail);TextRenderer.DrawText(e.Graphics,((Button)o).Text,b.Font,new Rectangle(9,0,149,40),muted,TextFormatFlags.VerticalCenter|TextFormatFlags.Left);};}
 foreach(var btn in nav)btn.Paint+=railItem;
 foreach(var b in new[]{speedButton,xyButton,review,proButton,settings,more,run,detail,graphSwitch})b.Paint+=actionPaint;
 Disposed+=delegate{if(heroArt!=null)heroArt.Dispose();};
 }
 void shell(){
 using(var b=new SolidBrush(rail))g.FillRectangle(b,0,0,180,680);
 using(var pen=new Pen(rim)){g.DrawLine(pen,179,0,179,680);g.DrawLine(pen,16,72,163,72);g.DrawLine(pen,16,476,163,476);}
 for(int i=0;i<3;i++){int x=15+i*9,y=32-i*4;using(var brush=new SolidBrush(i==2?blue:mint))g.FillPolygon(brush,new[]{new Point(x,49),new Point(x+7,y),new Point(x+14,y),new Point(x+7,49)});}
 latin("XMouse",54,18,23,Skin.get(Color.White));latin("V  1.0",22,645,13,muted);
 }
 void configRow(string who){
 
 string[] names={"设备备注","连接方式","目标回报率","标称 DPI","移动距离"};
 string[] values={who,link.SelectedIndex==0?(transport=="待识别"?"自动识别":transport):link.Text,hz.Text+" Hz",dpi.Text+" DPI",cm.Text+" cm"};
 if(m!=0&&m!=12){
 names[2]="标称 DPI";values[2]=dpi.Text+" DPI";
 names[3]="移动距离";values[3]=cm.Text+" cm";}
 int n=m==0||m==12||needsDistance()?4:m==3||m==6?2:3;
 fillBox(24,80,952,66,11,surface);for(int i=0;i<n;i++){int x=24+952*i/n;
 if(i>0)using(var pen=new Pen(rim))g.DrawLine(pen,x,96,x,130);
 label(names[i],x+19,89,12,muted);bold(values[i],x+18,109,16,i==2?mint:Skin.get(Color.White));}
 }
 static void miniBox(Graphics g,int x,int y,int w,int h,int r,Color c){
 using(var path=roundBox(x,y,w,h,r))using(var b=new SolidBrush(c))g.FillPath(b,path);}
 void metric(string key,string val,int y){
 using(var pen=new Pen(rim))g.DrawLine(pen,670,y-12,953,y-12);
 label(key,670,y,14,muted);
 using(var f=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))using(var fmt=new StringFormat{Alignment=StringAlignment.Far})g.DrawString(val,f,Skin.Ink,new RectangleF(746,y,206,27),fmt);}
 void readout(){
 bool ready=pause&&result.Length==0;
 label(ready?"目标回报率":pause?"实测回报率":"实时回报率",670,187,15,muted);
 double value=pause?(mean>0?1000/mean:0):1000*gaps.Count/Math.Max(.001,last-first-gapSum);
 string num=ready?hz.Text:value.ToString("F1");
 latin(num,665,210,45,Skin.get(Color.White));latin("Hz",677+num.Length*26-(ready?0:12),235,17,mint);
 if(ready){
 fillBox(672,275,92,26,8,Look.active);label("等待采集",688,279,14,mint);
 metric("目标间隔",(1000.0/int.Parse(hz.Text)).ToString("0.###")+" ms",331);
 metric("测试时长","8 秒",381);metric("采集方式",external?"独立采集":"前台直采",431);metric("停手识别","自动",481);}
 else if(pause){
 bold(headline,668,276,16,suspect||mismatch?Skin.get(Color.Coral):mint);
 metric("有效覆盖",coverage.ToString("P1"),328);metric("间隔抖动",sd.ToString("F3")+" ms",370);
 metric("P99 间隔",p99.ToString("F3")+" ms",412);metric("疑似停手",likelyCount+" 次",454);
 label(fraction>=0?"稳定分   "+score.ToString("F1")+" / 100":"暂停评分 · 查看完整数据",670,491,14,mint);}
 else{label("采集中",670,278,16,mint);metric("移动事件",count+" 条",334);metric("长间隔",(odd+breaks100)+" 次",388);
 metric("已用时间",(elapsed/1000).ToString("F1")+" / 8 秒",443);fillBox(670,492,280,6,3,rim);using(var b=new SolidBrush(mint))g.FillRectangle(b,670,492,(float)Math.Min(280,280*elapsed/8000),6);}
 }
}
