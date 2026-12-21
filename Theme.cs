using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Lab{
 class MenuColors:ProfessionalColorTable{
 public override Color MenuItemSelected{get{return Look.active;}}
 public override Color MenuBorder{get{return Look.edge;}}
 public override Color MenuItemBorder{get{return Look.active;}}
 public override Color ToolStripDropDownBackground{get{return Look.card;}}
 }
 static class Look{
 public static Color bg{get{return Skin.get(Color.FromArgb(12,14,19));}}
 public static Color card{get{return Skin.get(Color.FromArgb(24,28,36));}}
 public static Color raised{get{return Skin.get(Color.FromArgb(35,40,51));}}
 public static Color edge{get{return Skin.get(Color.FromArgb(46,53,65));}}
 public static Color aqua{get{return Skin.get(Color.FromArgb(111,237,213));}}
 public static Color sky{get{return Skin.get(Color.FromArgb(160,181,255));}}
 public static Color soft{get{return Skin.get(Color.FromArgb(161,171,190));}}
 public static Color active{get{return Skin.get(Color.FromArgb(28,57,58));}}
 public static void box(Graphics g,int x,int y,int w,int h,Color c){
 var s=g.SmoothingMode;g.SmoothingMode=SmoothingMode.AntiAlias;
 using(var p=roundBox(x,y,w,h,12))using(var b=new SolidBrush(c))using(var pen=new Pen(edge)){g.FillPath(b,p);g.DrawPath(pen,p);}g.SmoothingMode=s;}
 public static void text(Graphics g,string s,int x,int y,int size,Color c,bool bold){
 using(var f=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))using(var b=new SolidBrush(c))g.DrawString(s,f,b,x,y);}
 public static void title(Graphics g,string s,string sub,int w){
 var state=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
 for(int i=0;i<3;i++){int x=22+i*8;using(var pen=new Pen(i==2?sky:aqua,5))g.DrawLine(pen,x,40,x+6,24-i*3);}
 text(g,s,59,12,22,Skin.get(Color.White),true);text(g,sub,216,21,13,soft,false);
 using(var p=new Pen(edge))g.DrawLine(p,22,55,w-22,55);g.Restore(state);}
 public static void button(Button b,bool main){
 b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.Cursor=Cursors.Hand;b.UseVisualStyleBackColor=false;
 b.BackColor=main?aqua:raised;b.ForeColor=main?bg:Skin.get(Color.White);b.FlatAppearance.MouseOverBackColor=main?Skin.get(Color.White):Skin.get(Color.FromArgb(49,69,94));
 using(var p=roundBox(0,0,b.Width,b.Height,8))b.Region=new Region(p);
 if(main)b.Font=new Font(b.Font,FontStyle.Bold);}
 public static void tab(Button b,bool selected){
 b.ForeColor=selected?aqua:soft;b.BackColor=selected?active:raised;}
 public static void controls(Form f,Button main,int offset){
 f.BackColor=bg;
 foreach(Control c in f.Controls){
 c.Top+=offset;
 if(c is Button)button((Button)c,c==main);
 if(c is TextBox||c is NumericUpDown||c is ComboBox){c.BackColor=raised;c.ForeColor=Skin.get(Color.White);}
 if(c is ComboBox){
 var box=(ComboBox)c;box.FlatStyle=FlatStyle.Flat;box.DrawMode=DrawMode.OwnerDrawFixed;
 box.DrawItem+=delegate(object sender,DrawItemEventArgs e){
 if(e.Index<0)return;
 using(var brush=new SolidBrush((e.State&DrawItemState.Selected)!=0?active:raised))e.Graphics.FillRectangle(brush,e.Bounds);
 TextRenderer.DrawText(e.Graphics,box.GetItemText(box.Items[e.Index]),box.Font,e.Bounds,Skin.get(Color.White),TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);};}
 if(c is NumericUpDown)((NumericUpDown)c).BorderStyle=BorderStyle.FixedSingle;
 }}
 public static Form report(string heading,string sub,string body){
 var w=new StudioWindow{Text="XMouse 1.0   /   "+heading,ClientSize=new Size(720,504),BackColor=bg,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false,Font=new Font("Microsoft YaHei UI",10)};
 var field=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,BackColor=card,ForeColor=Skin.get(Color.White),Bounds=new Rectangle(38,86,646,323),Text=body.Replace("\r","").Replace("\n","\r\n")};
 w.Paint+=delegate(object o,PaintEventArgs e){title(e.Graphics,heading,sub,720);box(e.Graphics,20,69,680,360,card);text(e.Graphics,"可选中文字复制",22,457,13,soft,false);};
 var copy=new Button{Bounds=new Rectangle(442,447,120,36),Text="复制全部"};button(copy,false);
 copy.Click+=delegate{try{Clipboard.SetText(field.Text);copy.Text="已复制";}catch(System.Runtime.InteropServices.ExternalException){copy.Text="复制失败";}};
 var close=new Button{Text="关闭",Bounds=new Rectangle(578,447,120,36),DialogResult=DialogResult.OK};button(close,true);
 w.Controls.AddRange(new Control[]{close,copy,field});w.CancelButton=close;return w;}
 }
 partial class Browser{
 void decorate(){
 DoubleBuffered=true;Look.controls(this,null,52);
 foreach(Control c in Controls)if(c is Button&&c.Text=="联动回放")Look.button((Button)c,true);
 Controls[0].Width=134;
 info.BorderStyle=search.BorderStyle=BorderStyle.None;search.Top+=4;
 info.BackColor=trend.BackColor=list.BackColor=Look.card;
 info.SetBounds(34,427,572,228);list.BorderStyle=BorderStyle.None;list.OwnerDraw=true;
 list.DrawColumnHeader+=delegate(object o,DrawListViewColumnHeaderEventArgs e){
 using(var b=new SolidBrush(Look.raised))e.Graphics.FillRectangle(b,e.Bounds);
 TextRenderer.DrawText(e.Graphics,e.Header.Text,Font,e.Bounds,Look.soft,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);};
 list.DrawItem+=delegate(object o,DrawListViewItemEventArgs e){if(list.View!=View.Details)e.DrawDefault=true;};
 list.DrawSubItem+=delegate(object o,DrawListViewSubItemEventArgs e){
 using(var b=new SolidBrush(e.Item.Selected?Look.active:e.ItemIndex%2==0?Look.card:Skin.get(Color.FromArgb(17,26,41))))e.Graphics.FillRectangle(b,e.Bounds);
 Color c=e.ColumnIndex==6&&e.SubItem.Text=="有中断"?Skin.get(Color.Coral):e.Item.Selected?Look.aqua:Skin.get(Color.White);
 TextRenderer.DrawText(e.Graphics,e.SubItem.Text,Font,e.Bounds,c,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine);};
 var rows=new ImageList{ImageSize=new Size(1,30)};list.SmallImageList=rows;
 list.HandleCreated+=delegate{BeginInvoke((Action)delegate{if(!list.IsDisposed)list.Columns[6].Width=Math.Max(108,list.ClientSize.Width-863);});};Disposed+=delegate{rows.Dispose();};
 Paint+=delegate(object o,PaintEventArgs e){
 Look.title(e.Graphics,"数据中心","本地记录     /     按住 Ctrl 可多选对比",1090);
 Look.box(e.Graphics,20,414,600,255,Look.card);Look.box(e.Graphics,156,68,232,36,Look.raised);};
 }
 }
}

