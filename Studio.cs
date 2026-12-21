using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Lab{
 Button[] nav=new Button[13];
 Color rail{get{return Skin.get(Color.FromArgb(17,20,26));}}
 Color surface{get{return Skin.get(Color.FromArgb(24,28,36));}}
 void layout(){
 foreach(Control c in Controls)c.Left+=180;
 mode.Visible=false;
 Control[] inputs={name,link,hz,dpi,cm};int[] left={24,196,329,456,581};
 for(int i=0;i<5;i++){
 Control c=inputs[i];c.SetBounds(left[i]+180,83,(i==4?730:left[i+1])-left[i]-16,26);
 c.Font=new Font("Microsoft YaHei UI",10,GraphicsUnit.Point);
 if(c is TextBox)((TextBox)c).BorderStyle=BorderStyle.FixedSingle;
 if(c is ComboBox){ComboBox box=(ComboBox)c;box.FlatStyle=FlatStyle.Flat;box.DrawMode=DrawMode.OwnerDrawFixed;box.ItemHeight=22;box.DrawItem+=delegate(object o,DrawItemEventArgs e){if(e.Index<0)return;using(Brush bg=new SolidBrush((e.State&DrawItemState.Selected)!=0?Skin.get(Color.FromArgb(52,65,69)):box.BackColor))e.Graphics.FillRectangle(bg,e.Bounds);e.Graphics.DrawString(box.Items[e.Index].ToString(),box.Font,Skin.Ink,e.Bounds.X+4,e.Bounds.Y+1);};}
 c.TextChanged+=delegate{Invalidate();};}
 run.Bounds=new Rectangle(900,21,169,40);run.BackColor=mint;run.ForeColor=BackColor;run.Font=new Font(Font,FontStyle.Bold);run.FlatAppearance.MouseOverBackColor=Skin.get(Color.White);
 foreach(Button b in new[]{run,export,folder})b.Cursor=Cursors.Hand;
 export.Text="导出 CSV";folder.Text="打开报告   ↗";
 history.BorderStyle=BorderStyle.None;history.BackColor=surface;history.ForeColor=Skin.get(Color.White);
 calc.BackColor=BackColor;
 for(int i=0;i<13;i++){int n=i;Button b=nav[i]=add(new Button(),10,95+i*36+(i>=7?35:0)+(i>=10?35:0),160,"  "+(i+1).ToString("00")+"    "+modes[i]);b.TextAlign=ContentAlignment.MiddleLeft;b.Font=new Font(Font.FontFamily,9.5f);b.Cursor=Cursors.Hand;b.FlatAppearance.MouseOverBackColor=Skin.get(Color.FromArgb(48,55,61));b.Click+=delegate{

 mode.SelectedIndex=n;};}
 export.Paint+=delegate(object o,PaintEventArgs e){if(!export.Enabled){e.Graphics.Clear(surface);TextRenderer.DrawText(e.Graphics,export.Text,export.Font,export.ClientRectangle,muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);}};ActiveControl=run;style();}
 void style(){updateHelp();for(int i=0;i<13;i++){nav[i].BackColor=i==m?Skin.get(Color.FromArgb(28,57,58)):rail;nav[i].ForeColor=i==m?mint:Skin.get(Color.FromArgb(195,201,211));}
 if(groups[0]!=null)arrange();
 run.Text=m==6?"定时检测   F5":"开始测试   F5";}
 void bold(string s,int x,int y,int size,Color col){using(Font f=new Font("Microsoft YaHei UI",size,FontStyle.Bold,GraphicsUnit.Pixel))using(Brush b=new SolidBrush(col))g.DrawString(s,f,b,x,y);}
 void card(int x,int y,int w,int h){
 using(GraphicsPath p=new GraphicsPath()){
 p.AddArc(x,y,22,22,180,90);p.AddArc(x+w-22,y,22,22,270,90);p.AddArc(x+w-22,y+h-22,22,22,0,90);p.AddArc(x,y+h-22,22,22,90,90);p.CloseFigure();
 using(Brush b=new SolidBrush(surface))g.FillPath(b,p);using(Pen pen=new Pen(Skin.get(Color.FromArgb(43,49,61))))g.DrawPath(pen,p);}}
 void header(){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 shell();
 g.TranslateTransform(180,0);bold(m==6?"微动双击与滚轮":modes[m],22,23,24,Skin.get(Color.White));
 g.FillEllipse(ok?Brushes.Turquoise:Brushes.Orange,263,38,7,7);label(!ok?"等待输入注册":status,277,31,14,muted);
 if(m==6||m==10)return;if(m==11){label(m==11?"在数据中心回放测试，或从下方查看旧版文字报告。":hint,24,88,15,muted);return;}
 if(expanded){
 string[] fields={"设备备注","连接方式","目标  Hz","标称  DPI","距离  cm"};int[] xs={24,196,329,456,581};
 for(int i=0;i<5;i++)if(i!=4||needsDistance())label(fields[i],xs[i],80,13,muted);
 }else{
 string who=name.Text.Length>11?name.Text.Substring(0,11)+"…":name.Text;
 configRow(who);}}
 void grid(){using(Pen p=new Pen(Skin.get(Color.FromArgb(42,47,55)))){for(int i=0;i<=12;i++)g.DrawLine(p,54+i*46,227,54+i*46,479);for(int i=0;i<=6;i++)g.DrawLine(p,54,227+i*42,606,227+i*42);}}
 void standby(){
 grid();using(Pen p=new Pen(Skin.get(Color.FromArgb(62,72,80)))){for(int i=30;i<=120;i+=30)g.DrawEllipse(p,330-i,353-i,2*i,2*i);}
 using(Pen pen=new Pen(mint,2)){g.DrawArc(pen,240,263,180,180,207,52);g.DrawArc(pen,240,263,180,180,27,52);}
 g.FillEllipse(Brushes.Turquoise,325,348,10,10);label(pause?"按 F5 开始采集":"等待移动事件",277,486,14,muted);}
 void device(){
 renderMouse(g,812,338,1.1f);label("示意图   /   "+(link.SelectedIndex==0?transport:link.Text),667,469,13,muted);bold("目标 "+hz.Text+" Hz",842,465,15,mint);}
}




