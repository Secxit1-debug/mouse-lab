using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Linq;
partial class Lab{
 Button[] groups=new Button[2];int[][] sections={new[]{0,1,6,3},new[]{10,11,12}};
 string[] categories={"设备检测","工具与数据"};
 Button settings,more,detail;bool expanded;
 bool needsDistance(){return m==1;}
 string shortHint(){
 if(m==0)return "快速画圈 8 秒，保持连续移动。";
 if(m==1&&automatic)return "沿直尺单向移动 "+cm.Text+" 厘米，停稳半秒自动结算。重复三轮取中位数。";
 if(m==6)return "单击各键并单向滚动。检测断触时勾选长按检测，按住按键直到测试结束。";
 if(m==12)return "保持同一设备和参数，A、B 各测三轮。每轮连续画圈 8 秒。";
 return hint;}
 void setupCalm(){
 folder.Visible=export.Visible=false;
 for(int i=0;i<groups.Length;i++){int j=i;var b=groups[i]=add(new Button(),10,90,160,"");b.Font=new Font(Font.FontFamily,11,FontStyle.Bold);b.BackColor=rail;b.Cursor=Cursors.Hand;b.Click+=delegate{nav[sections[j][0]].PerformClick();};}
 for(int i=0;i<13;i++){int j=i;nav[i].Visible=false;nav[i].Text="     "+modes[i];nav[i].Click+=delegate{if(m==j)expandGroup(Array.FindIndex(sections,s=>s.Contains(j)));};}
 xyButton=add(new Button(),12,488,156,"XY 位移分析   ↗");Look.button(xyButton,false);xyButton.ForeColor=mint;
 guide.SetToolTip(xyButton,"查看每次上报的 X / Y 位移、趋势与区间统计。支持实时采集、历史记录和 CSV。");
 xyButton.Click+=delegate{using(var w=new XY(this,current))w.ShowDialog(this);};
 review.Bounds=new Rectangle(12,537,156,38);review.Text="曲线对比   ↗";review.ForeColor=Skin.get(Color.White);
 proButton.Bounds=new Rectangle(12,586,156,38);proButton.Text="进阶实验室   ↗";
 settings=add(new Button(),673,24,112,"测试设置");settings.Click+=delegate{expanded=!expanded;arrange();};
 more=add(new Button(),795,24,94,"更多  ▾");more.Click+=delegate{
 var pop=new ContextMenuStrip{Font=Font,ShowImageMargin=false,BackColor=Look.card,ForeColor=Skin.get(Color.White),Renderer=new ToolStripProfessionalRenderer(new MenuColors())};
 pop.Items.Add("数据中心",null,delegate{try{using(Vault v=new Vault(dir))using(Browser b=new Browser(v))b.ShowDialog(this);}catch(Exception ex){MessageBox.Show(ex.Message);}});
 pop.Items.Add("导出本轮 CSV",null,delegate{save();}).Enabled=export.Enabled;
 pop.Items.Add("打开报告文件夹",null,delegate{try{Directory.CreateDirectory(dir);Process.Start("explorer.exe","\""+dir+"\"");}catch(Exception ex){MessageBox.Show(ex.Message);}});
 pop.Closed+=delegate{BeginInvoke((Action)delegate{pop.Dispose();});};pop.Show(more,0,more.Height);};
 detail=add(new Button(),1015,553,140,"完整数据  ↗");detail.Click+=delegate{
 string info=tag+"\n\n"+headline+"\n"+explain+"\n\n"+result+"\n\n"+details()+"\n\n"+(m==0?rules+"\n":"")+advice()+"\n\n界面 CPU "+cpu.ToString("F1")+" %";
 using(var w=Look.report("完整数据",modes[m],info))w.ShowDialog(this);};
 foreach(Button b in new[]{settings,more,detail})b.Cursor=Cursors.Hand;
 autoDist.Bounds=new Rectangle(927,103,225,32);
 foreach(Control c in new Control[]{name,link,hz,dpi,cm})c.Top=106;
 arrange();ActiveControl=run;}
 void expandGroup(int index){
 SuspendLayout();int top=78;
 for(int i=0;i<groups.Length;i++){Button b=groups[i];b.Bounds=new Rectangle(10,top,160,41);b.Text=categories[i];b.Tag=index==i?(object)true:null;b.TextAlign=ContentAlignment.MiddleLeft;b.ForeColor=sections[i].Contains(m)?mint:Skin.get(Color.White);b.Enabled=pause;top+=42;
 foreach(int j in sections[i]){nav[j].Visible=true;{nav[j].Bounds=new Rectangle(12,top,156,39);top+=41;}}top+=9;}
 ResumeLayout();}
 void arrange(){
 expandGroup(Array.FindIndex(sections,s=>s.Contains(m)));
 if(meter!=null)meter.page(m==6);bool test=(m<10&&m!=6)||m==12;
 xyButton.Enabled=pause;settings.Visible=test;settings.Enabled=more.Enabled=pause;settings.Text=expanded?"收起设置  −":"测试设置  +";
 more.Left=(test||m==6)?795:975;
 foreach(Control c in new Control[]{name,link,hz,dpi,cm})c.Visible=expanded&&test&&(c!=cm||needsDistance());
 autoDist.Visible=m==1&&expanded;
 if(graphSwitch!=null){graphSwitch.Visible=m==0&&(!pause||result.Length>0);speedButton.Visible=graphSwitch.Visible&&timeline;}detail.Visible=pause&&m<10&&result.Length>0;detail.SetBounds(m==6?536:1015,m==6?24:553,m==6?79:140,34);detail.Text=m==6?"报告":"完整数据  ↗";Invalidate();}
}

