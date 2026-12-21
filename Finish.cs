using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Lab{
 void railItem(object sender,PaintEventArgs e){
 var b=(Button)sender;var a=e.Graphics;int i=Array.IndexOf(nav,b);
 bool selected=i==m,hot=b.Enabled&&b.ClientRectangle.Contains(b.PointToClient(Cursor.Position));
 Color ink=b.Enabled?(selected?mint:hot?Skin.get(Color.White):Skin.get(Color.FromArgb(198,203,213))):Skin.get(Color.FromArgb(138,146,162));
 a.SmoothingMode=SmoothingMode.AntiAlias;a.Clear(rail);
 if(selected||hot)miniBox(a,0,0,155,38,9,selected?Look.active:Look.raised);
 using(var p=new Pen(ink,1.35f)){
 p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
 a.TranslateTransform(12,11);
 switch(i){
 case 0:a.DrawLines(p,new[]{new Point(0,9),new Point(4,9),new Point(6,2),new Point(10,15),new Point(12,9),new Point(16,9)});break;
 case 1:a.DrawRectangle(p,0,4,16,9);for(int k=1;k<5;k++)a.DrawLine(p,3*k,4,3*k,k%2==0?8:6);break;
 case 6:a.DrawRectangle(p,3,1,10,15);a.DrawLine(p,8,3,8,7);break;
 case 3:a.DrawEllipse(p,2,2,12,12);a.DrawEllipse(p,7,7,2,2);a.DrawLine(p,8,0,8,4);a.DrawLine(p,8,12,8,16);break;
 case 10:a.DrawEllipse(p,1,1,14,14);a.DrawEllipse(p,5,5,6,6);a.DrawLine(p,8,8,16,0);break;
 case 11:a.DrawArc(p,1,1,14,14,210,310);a.DrawLine(p,8,4,8,8);a.DrawLine(p,8,8,11,10);break;
 case 12:for(int j=0;j<3;j++)a.DrawLine(p,3+5*j,14,3+5*j,8-3*j);a.DrawLine(p,0,15,16,15);break;
 }
 a.ResetTransform();}
 TextRenderer.DrawText(a,i==6?"微动双击与滚轮":modes[i],b.Font,new Rectangle(37,0,119,38),ink,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
 }
 void actionPaint(object sender,PaintEventArgs e){
 var b=(Button)sender;var a=e.Graphics;
 bool side=b==xyButton||b==review||b==proButton;
 bool hot=b.Enabled&&b.ClientRectangle.Contains(b.PointToClient(Cursor.Position));
 a.Clear(side?rail:(b==graphSwitch||b==speedButton)?surface:BackColor);
 a.SmoothingMode=SmoothingMode.AntiAlias;
 var face=hot?b.FlatAppearance.MouseOverBackColor:b.BackColor;
 var ink=b.Enabled?b.ForeColor:Skin.get(Color.FromArgb(144,151,167));
 miniBox(a,0,0,b.Width-1,b.Height-1,9,face);
 if(b.Focused&&b.Enabled)using(var p=new Pen(b==run?Color.FromArgb(80,0,0,0):blue))using(var path=roundBox(2,2,b.Width-5,b.Height-5,7))a.DrawPath(p,path);
 if(side){
 TextRenderer.DrawText(a,b.Text.Replace("↗","").Trim(),b.Font,new Rectangle(12,0,b.Width-36,b.Height),ink,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);
 using(var p=new Pen(ink,1.3f)){int x=b.Width-21,y=b.Height/2-4;a.DrawLine(p,x,y,x+7,y);a.DrawLine(p,x+7,y,x+7,y+7);a.DrawLine(p,x,y+7,x+7,y);}
 }else TextRenderer.DrawText(a,b.Text,b.Font,b.ClientRectangle,ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
 }
 Bitmap heroArt;
 void hero(){
 if(heroArt==null){
 heroArt=new Bitmap(612,363,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
 var canvas=g;
 using(var a=Graphics.FromImage(heroArt)){
 g=a;try{
 g.SmoothingMode=SmoothingMode.AntiAlias;g.TranslateTransform(-24,-166);
 using(var clip=roundBox(24,166,612,363,14))g.SetClip(clip);
 using(var b=new LinearGradientBrush(new Rectangle(24,166,612,363),Skin.get(Color.FromArgb(15,18,23)),Skin.get(Color.FromArgb(5,7,11)),24f))g.FillRectangle(b,24,166,612,363);
 using(var gridPen=new Pen(Color.FromArgb(14,160,191,206),.8f)){
 for(int x=319;x<=607;x+=24)g.DrawLine(gridPen,x,182,x,509);
 for(int y=203;y<509;y+=24)g.DrawLine(gridPen,319,y,607,y);
 gridPen.DashPattern=new float[]{6,5};gridPen.Color=Color.FromArgb(80,167,197,215);
 g.DrawLine(gridPen,463,176,463,518);g.DrawLine(gridPen,308,347,616,347);}
 using(var pen=new Pen(Skin.get(Color.FromArgb(108,151,178)),1)){
 foreach(int x in new[]{361,565})foreach(int y in new[]{198,496}){
 g.DrawLine(pen,x-4,y,x+4,y);g.DrawLine(pen,x,y-4,x,y+4);}}
 renderMouse(g,463,347,1.52f);
 }finally{g=canvas;}}}
 g.DrawImageUnscaled(heroArt,24,166);using(var p=new Pen(rim))using(var path=roundBox(24,166,612,363,13))g.DrawPath(p,path);
 latin("P O L L I N G     R A T E",53,199,12,mint);
 bold("连续画圈 8 秒",50,251,29,Skin.get(Color.White));
 label("保持快速、平稳的移动",53,309,15,Skin.get(Color.FromArgb(202,210,225)));
 label("自动识别停顿与回报率档位",53,338,15,Skin.get(Color.FromArgb(202,210,225)));
 fillBox(55,451,42,26,6,Skin.get(Color.FromArgb(54,62,82)));latin("F5",65,455,13,Skin.get(Color.White));label("开始测试",107,454,14,Skin.get(Color.White));
 latin("TOP  VIEW",548,505,10,muted);
 }
}
