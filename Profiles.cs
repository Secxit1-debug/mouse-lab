using System;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
partial class Lab{
 partial class Sens{
 Form dialog(string title,string hint,int w,int h){
 var d=new StudioWindow{ClientSize=new Size(w,h),Font=Font,Text="XMouse 1.0   /   "+title,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,BackColor=Look.bg,ForeColor=Skin.get(Color.White),MaximizeBox=false,MinimizeBox=false};
 d.Paint+=delegate(object o,PaintEventArgs e){Look.title(e.Graphics,title,hint,w);};return d;}
 static Label caption(Control f,string s,int x,int y,int w,int h=25){
 var c=new Label{Text=s,Bounds=new Rectangle(x,y,w,h),ForeColor=Look.soft,AutoEllipsis=true};f.Controls.Add(c);return c;}
 void guide(){
 using(var w=Look.report("换算说明","水平腰射  /  关闭加速",
 "倍镜灵敏度：先核对腰射参数与视野，再选择原配置或目标配置。以腰射或一档倍镜作基准，填写当前档位系数与开镜后转动的角度和距离，保存档案可一并保留。\n\n视野与分辨率：同游戏换画面设置时，在跨游戏页两边选择同款游戏。默认匹配转身距离；屏幕比例按整屏半宽，输出像素按最终显示像素。0 对应准星中心的微调。切换游戏会重置为等距转身。更改影响旋转的设置后请重新实测校准。\n\n换游戏：选择两款游戏，输入原 DPI、游戏内灵敏度和目标 DPI。把右侧结果填入目标游戏。换 DPI：选「只换 DPI」，同游戏设置不变。中间按钮可反向换算。\n\n预设来自社区测量，仅作起点。三角洲行动请按实际视野及屏幕距离系数校准。PUBG 按第一人称 90° 视野的指数模型估算。彩虹六号假设默认倍数 0.02。Fortnite 用百分数，8% 填 8。游戏只接受部分档位时取最近值并实测。\n\n校准：在训练场用尺子量水平转一圈的移动距离，填当时的 DPI、灵敏度和距离。修改游戏视野或倍率后重新校准。自定义游戏假设线性响应。\n\n每转一圈低于 25 cm 标为偏高，高于 45 cm 标为偏低。分档仅供参考。eDPI 为 DPI × 游戏灵敏度，PUBG 使用非线性滑条，改看转身距离。\n\n可用宽度请扣除鼠标占用和障碍。青色与蓝色表示距离在范围内，橙色表示超出。实测 DPI 自动匹配近期同设备、同标称档位的记录，也可以手选。"))w.ShowDialog(this);}
 void calibrate(bool target){
 int j=target?b:a;if(j==0){deltaSetup(target);return;}
 using(var d=dialog("校准转身距离",games[j],585,372)){
 caption(d,"在训练场对准固定参照物，水平转一圈后量出鼠标移动距离。\n填入测量时的参数，保持腰射视野、倍率不变。",22,72,550,48);
 caption(d,"测量时 DPI",22,132,148);caption(d,"测量时灵敏度",202,132,156);caption(d,"一圈距离  cm",382,132,165);
 var dp=field(d,target?lastDpi.Text:firstDpi.Text,22,160,155);
 var se=field(d,target?(valid?fmt(answer):"1"):input.Text,202,160,155);
 var cm=field(d,"",382,160,155);
 var manual=new CheckBox{Text="手动填角系数",Bounds=new Rectangle(22,213,150,32),Visible=j!=4};d.Controls.Add(manual);
 var coef=field(d,(target?rightYaw:leftYaw).ToString("0.##########",inv),202,215,155);coef.Visible=j!=4;coef.Enabled=false;
 manual.CheckedChanged+=delegate{coef.Enabled=manual.Checked;dp.Enabled=se.Enabled=cm.Enabled=!manual.Checked;};
 var msg=caption(d,j==4?"按 PUBG 指数滑条拟合当前视野。":"没有系数也能校准，填上方三项即可。",22,264,540);msg.ForeColor=Look.sky;
 Action<double> apply=v=>{if(target)cb=v;else ca=v;update();d.Close();};
 action(d,"恢复预设",22,312,120,delegate{apply(0);});
 if(!simple)action(d,"视野与分辨率",152,312,161,delegate{configure();});
 action(d,"应用校准",401,312,154,delegate{
 double x,y,z,k;
 if(manual.Checked){if(!number(coef.Text,out k))k=0;}
 else if(number(dp.Text,out x)&&x>=1&&number(se.Text,out y)&&allowed(j,y)&&number(cm.Text,out z)&&z>0)k=914.4/(x*factor(j,y)*z);else k=0;
 if(k<1e-9||k>1000){msg.Text="请核对 DPI、灵敏度、实际距离或角系数。";msg.ForeColor=Skin.get(Color.Coral);return;}apply(k);},true);
 d.ShowDialog(this);}}
 class Reading{public string when,device,value;}
 List<Reading> readings(){
 var all=new List<Reading>();
 using(var v=new Vault(host.dir))foreach(var row in v.measurements()){
 var m=Regex.Match(row[2],@"(?:中位数|实测)\s+([0-9]+(?:[.,][0-9]+)?)\s*DPI");
 double num;if(!m.Success||!number(m.Groups[1].Value,out num)||num<1||num>100000)continue;
 all.Add(new Reading{when=row[0],device=row[1],value=fmt(num)});}
 return all;}
 void autoMeasure(){
 if(lastAuto=="")lastAuto="800";
 if(deviceA!=""||firstDpi.Text!=lastAuto)return;
 double nominalDpi;
 if(number(host.dpi.Text,out nominalDpi)&&nominalDpi>=1){busy=true;firstDpi.Text=lastAuto=fmt(nominalDpi);busy=false;update();}
 if(host.source=="移动鼠标以识别设备")return;
 try{var r=readings().FirstOrDefault(z=>z.device.StartsWith(host.name.Text+" / "+host.source+" / "+(host.link.SelectedIndex==0?host.transport:host.link.Text)+" / ",StringComparison.Ordinal)&&z.device.EndsWith(" / "+lastAuto+" DPI",StringComparison.Ordinal));
 if(r==null)return;
 if(Math.Abs(double.Parse(r.value,inv)/nominalDpi-1)>.2){notice="最近的实测值与标称相差超过 20%，保留标称值。可点「实测 DPI」手选。";Invalidate();return;}
 busy=true;firstDpi.Text=lastAuto=r.value;busy=false;update();notice="已带入 "+r.when+" 的同设备实测值，原 DPI 可直接修改。";Invalidate();
 }catch(Exception){notice="未能读取 DPI 历史，可手动输入。";Invalidate();}}
 void measure(){
 try{var all=readings();
 using(var d=dialog("实测 DPI","选择一条记录，指定用于哪一侧",852,430)){
 var grid=table(d,810,272,new[]{"测试时间","鼠标 / 连接 / 标称 DPI","实测 DPI"},new[]{178,485,110});
 foreach(var r in all)grid.Rows.Add(r.when,r.device,r.value);
 if(all.Count==0)caption(d,"暂无记录，先在「直线与 DPI」完成一次测试。",32,109,735);
 Action<bool> use=target=>{if(grid.CurrentRow==null)return;var r=all[grid.CurrentRow.Index];busy=true;if(target){lastDpi.Text=r.value;deviceB=r.device;}else{firstDpi.Text=r.value;deviceA=r.device;}busy=false;update();notice="已应用 "+r.when+" 的实测 DPI，保存档案时可填写鼠标名称。";d.Close();};
 action(d,"去测 DPI",22,370,122,delegate{d.Close();host.mode.SelectedIndex=1;});
 action(d,"用作原 DPI",522,370,140,delegate{use(false);}).Enabled=all.Count>0;
 action(d,"用作目标 DPI",675,370,154,delegate{use(true);},true).Enabled=all.Count>0;d.ShowDialog(this);}
 }catch(Exception ex){MessageBox.Show(ex.Message);}}
 static DataGridView table(Form d,int w,int h,string[] columns,int[] sizes){
 var grid=new DataGridView{Bounds=new Rectangle(21,73,w,h),ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,RowHeadersVisible=false,EnableHeadersVisualStyles=false,BackgroundColor=Look.card,GridColor=Look.edge,BorderStyle=BorderStyle.None,CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,ColumnHeadersHeight=34};
 grid.ColumnHeadersDefaultCellStyle.BackColor=Look.raised;grid.ColumnHeadersDefaultCellStyle.ForeColor=Look.soft;grid.ColumnHeadersDefaultCellStyle.SelectionBackColor=Look.raised;
 grid.DefaultCellStyle.BackColor=Look.card;grid.DefaultCellStyle.ForeColor=Skin.get(Color.White);grid.DefaultCellStyle.SelectionBackColor=Look.active;grid.DefaultCellStyle.SelectionForeColor=Look.aqua;grid.RowTemplate.Height=36;
 for(int i=0;i<columns.Length;i++){int j=grid.Columns.Add("col"+i,columns[i]);grid.Columns[j].Width=sizes[i];grid.Columns[j].SortMode=DataGridViewColumnSortMode.NotSortable;}
 d.Controls.Add(grid);return grid;}
 string pack(string one,string two){
 return string.Join("\t",new[]{a.ToString(),b.ToString(),firstDpi.Text,input.Text,lastDpi.Text,pad.Text,ca.ToString("R",inv),(simple?ca:cb).ToString("R",inv),simple?"1":"0",one,two,fmt(answer),turn.ToString("0.##",inv),(simple?0:match).ToString(),point.ToString("R",inv),viewA.data(),(simple?viewA:viewB).data(),scopes[0],scopes[1],da.pack(),(simple?da:db).pack()});}
 void restore(string[] p){
 busy=true;try{src.SelectedIndex=int.Parse(p[0]);dst.SelectedIndex=int.Parse(p[1]);firstDpi.Text=p[2];input.Text=p[3];lastDpi.Text=p[4];pad.Text=p[5];ca=double.Parse(p[6],inv);cb=double.Parse(p[7],inv);deviceA=p[9];deviceB=p[10];resetViews(p);da=Delta.load(p.Length>=21?p[19]:null);db=Delta.load(p.Length>=21?p[20]:null);scopes=p.Length>=19?new[]{p[17],p[18]}:new[]{"",""};}
 finally{busy=false;}mode(p[8]=="1");}
 void saveProfile(){
 if(!valid)return;
 using(var d=dialog("保存档案","保存在本机 XMouse 数据库",612,292)){
 caption(d,"方案名称",22,73,190);var title=field(d,games[a]+" → "+games[b],22,100,565);
 caption(d,"原鼠标",22,148,210);caption(d,"目标鼠标",314,148,220);
 var one=field(d,deviceA==""?host.name.Text:deviceA,22,175,270);var two=field(d,deviceB==""?"鼠标 B":deviceB,314,175,273);
 one.MaxLength=two.MaxLength=128;
 action(d,"保存",441,233,146,delegate{
 if(new[]{title,one,two}.Any(t=>string.IsNullOrWhiteSpace(t.Text)||t.Text.Contains("\t"))){MessageBox.Show("请填写名称和鼠标，不能含制表符。");return;}
 try{using(var v=new Vault(host.dir))v.addProfile(title.Text.Trim(),pack(one.Text,two.Text));deviceA=one.Text;deviceB=two.Text;notice="已保存至灵敏度档案 · "+title.Text;Invalidate();d.Close();}
 catch(Exception ex){MessageBox.Show(ex.Message);}},true);d.ShowDialog(this);}}
 static string strategy(string[] p){return (p.Length>=19&&(p[17]!=""||p[18]!="")?"含倍镜 · ":"")+(p.Length>=17?matchText(int.Parse(p[13]),double.Parse(p[14],inv)):"等距转身");}
 void library(){
 try{using(var v=new Vault(host.dir))using(var d=dialog("灵敏度档案","并排核对各方案的 DPI、灵敏度和转身距离",1050,475)){
 var grid=table(d,1008,295,new[]{"档案","原游戏 / 鼠标","DPI × 灵敏度","目标游戏 / 鼠标","DPI × 灵敏度","cm/360°"},new[]{148,196,161,196,171,105});
 grid.MultiSelect=true;var items=v.profiles();
 Action fill=delegate{grid.Rows.Clear();foreach(var row in items){
 var p=row[2].Split('\t');grid.Rows.Add(row[1],games[int.Parse(p[0])]+" / "+p[9],p[2]+" × "+p[3],games[int.Parse(p[1])]+" / "+p[10],p[4]+" × "+p[11],p[12]);}};
 fill();var note=caption(d,"",22,384,990);
 Action show=delegate{
 if(grid.SelectedRows.Count==2){
 var distances=grid.SelectedRows.Cast<DataGridViewRow>().Select(q=>double.Parse((string)q.Cells[5].Value,inv)).ToArray();
 note.Text=string.Format("两套方案每转一圈相差 {0:0.##} cm，转身 180° 相差 {1:0.##} cm。",Math.Abs(distances[0]-distances[1]),Math.Abs(distances[0]-distances[1])/2);return;}
 if(grid.SelectedRows.Count>2){note.Text="按住 Ctrl 只选两行即可比较转身距离。";return;}
 note.Text=grid.CurrentRow==null||grid.CurrentRow.Index<0||grid.CurrentRow.Index>=items.Count?"暂无档案。先完成换算，再点击「保存为档案」。":strategy(items[grid.CurrentRow.Index][2].Split('\t'))+"    /    可用宽度 "+items[grid.CurrentRow.Index][2].Split('\t')[5]+" cm    ·    按住 Ctrl 选两行对比，单选一行载入。";};
 grid.SelectionChanged+=delegate{show();};show();
 action(d,"删除选中",22,422,115,delegate{if(grid.CurrentRow==null||grid.SelectedRows.Count!=1){MessageBox.Show("请只选一套档案。");return;}var i=grid.CurrentRow.Index;if(MessageBox.Show("删除档案「"+items[i][1]+"」？","删除档案",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;v.removeProfile(items[i][0]);grid.Rows.Clear();items.RemoveAt(i);fill();show();});
 action(d,"载入方案",880,422,146,delegate{if(grid.CurrentRow==null||grid.SelectedRows.Count!=1){MessageBox.Show("请只选一套档案。");return;}restore(items[grid.CurrentRow.Index][2].Split('\t'));notice=match==0?"已载入 "+items[grid.CurrentRow.Index][1]:"";Invalidate();d.Close();},true);
 d.ShowDialog(this);}}
 catch(Exception ex){MessageBox.Show(ex.Message);}}
 }
}

