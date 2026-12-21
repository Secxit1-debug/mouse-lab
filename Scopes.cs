using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using System.Text;
using System.Collections.Generic;
partial class Lab{
 partial class Sens{
 string[] scopes={"",""};
 Button ads;
 static string encode(string s){return Convert.ToBase64String(Encoding.UTF8.GetBytes(s));}
 static string decode(string s){return Encoding.UTF8.GetString(Convert.FromBase64String(s));}
 void openScopes(){
 if(!valid)return;
 using(var w=new ScopeWindow(this)){w.ShowDialog(this);}
 }
 partial class ScopeWindow:StudioWindow{
 readonly Sens owner;
 public DataGridView grid;
 ComboBox side,reference,method;
 TextBox coefficient,global;
 Label setup,note,summary;
 Button one,all;
 bool loading,painting;
 int current=-1;
 string[] labels={"机瞄","红点 / 全息","1.5×","2×","2.5×","3×","3.5×","4×","4.5×","5×","6×","7×","8×","9×","10×","12×","自定义 A","自定义 B"};
 string[] zoom={"1","1.25","1.5","2","2.5","3","3.5","4","4.5","5","6","7","8","9","10","12","1","1"};
 static readonly string[] methods={"准星中心 · 微调","半屏半径 · 50%","相同转身距离","沿用主页面匹配"};
 ViewSpec view{get{return current==0||owner.simple?owner.viewA:owner.viewB;}}
 int game{get{return current==0?owner.a:owner.b;}}
 double hip{get{return current==0?owner.originalTurn:owner.turn;}}
 string stateKey{get{return game+"|"+view.data()+"|"+hip.ToString("R",inv)+"|"+(current==0?owner.firstDpi:owner.lastDpi).Text;}}
 public ScopeWindow(Sens parent){
 owner=parent;Text="XMouse 1.0   /   倍镜灵敏度";BackColor=Look.bg;ForeColor=Skin.get(Color.White);Font=parent.Font;
 StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;ClientSize=new Size(1080,670);DoubleBuffered=true;
 Paint+=delegate(object o,PaintEventArgs e){Look.title(e.Graphics,"倍镜灵敏度","ADS    /    水平腰射与开镜匹配",1080);};
 action(this,"使用说明  ?",914,10,144,help);
 caption(this,"游戏与配置",22,68,200);caption(this,"手感基准",282,68,145);caption(this,"匹配方式",468,68,199);
 mdvTitle=caption(this,"MDV 系数",714,68,132);totalTitle=caption(this,"全局开镜倍率",876,68,178);
 side=pick(this,22,93,245,new[]{"原配置  /  "+games[parent.a],"目标配置  /  "+games[parent.b]},parent.b==3?1:parent.a==3||parent.a==0?0:1);
 reference=pick(this,282,93,168,new[]{"腰射"}.Concat(labels).ToArray(),0);
 method=pick(this,468,93,228,methods,0);
 coefficient=field(this,"1.33",714,94,142);global=field(this,"1",876,94,182);
 sight=pick(this,714,93,344,new[]{"1× 镜 / 冲锋枪、手枪、霰弹枪机瞄","步枪、轻机枪、狙击枪机瞄"},0);
 sight.SelectedIndexChanged+=delegate{if(loading||!apex)return;loading=true;grid.Rows[0].Cells[2].Value="";grid.Rows[0].Cells[4].Value="";loading=false;calculate();};
 setup=caption(this,"",22,139,1038);setup.ForeColor=Look.sky;
 grid=table(this,1036,316,new[]{"瞄具 / 档位","实际倍率","水平 FOV°","当前系数","实测 cm","测量角度°","目标 90° cm","建议系数","计算依据"},new[]{121,88,104,91,91,95,112,112,194});
 grid.Top=173;grid.ReadOnly=false;grid.SelectionMode=DataGridViewSelectionMode.CellSelect;grid.EditMode=DataGridViewEditMode.EditOnEnter;
 grid.RowTemplate.Height=34;
 for(int k=0;k<9;k++){
 var col=grid.Columns[k];col.ReadOnly=k>=6;
 if(k<6){col.DefaultCellStyle.BackColor=Look.raised;((DataGridViewTextBoxColumn)col).MaxInputLength=k==0?24:12;}
 if(k==7){col.DefaultCellStyle.ForeColor=Look.aqua;col.DefaultCellStyle.Font=new Font(Font,FontStyle.Bold);}
 if(k==8)col.DefaultCellStyle.ForeColor=Look.soft;}
 grid.Columns[2].ToolTipText="输入实际开镜水平视野。清空后恢复估算。";
 grid.Columns[4].ToolTipText="选填转过右侧角度时移动的厘米数，优先于 MDV 估算。";
 summary=caption(this,"",22,502,1038);summary.ForeColor=Look.aqua;
 note=caption(this,"",22,535,1038,60);
 one=action(this,"复制选中系数",604,612,147,delegate{copy(false);});
 all=action(this,"复制整表",764,612,128,delegate{copy(true);});
 action(this,"完成",906,612,152,Close,true);
 action(this,"保存为档案",22,612,154,delegate{grid.EndEdit();if(store())owner.saveProfile();});
 action(this,"清空实测距离",188,612,155,delegate{if(MessageBox.Show(this,"清空当前表的实测 90° 距离？","清空实测",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;loading=true;foreach(DataGridViewRow r in grid.Rows)r.Cells[4].Value="";loading=false;calculate();});
 side.SelectedIndexChanged+=delegate{if(loading)return;grid.EndEdit();if(!store()){loading=true;side.SelectedIndex=current;loading=false;return;}load();};
 reference.SelectedIndexChanged+=delegate{calculate();};method.SelectedIndexChanged+=delegate{calculate();};
 coefficient.TextChanged+=delegate{calculate();};global.TextChanged+=delegate{calculate();};
 grid.CellValueChanged+=delegate(object o,DataGridViewCellEventArgs e){if(!loading&&!painting&&e.RowIndex>=0&&e.ColumnIndex<6){
 if(e.ColumnIndex==0){loading=true;int old=reference.SelectedIndex;reference.Items[e.RowIndex+1]=cell(e.RowIndex,0);reference.SelectedIndex=old;loading=false;}
 calculate();}};
 grid.CurrentCellChanged+=delegate{if(!loading&&!painting)buttons();};
 FormClosing+=delegate(object o,FormClosingEventArgs e){grid.EndEdit();if(!store()&&MessageBox.Show(this,"有未通过检查的输入，放弃本页修改？","输入检查",MessageBoxButtons.YesNo)!=DialogResult.Yes)e.Cancel=true;};
 load();
 }
 void help(){if(apex){showApexHelp();return;}
 using(var w=Look.report("倍镜校准","三角洲行动   /   PC 鼠标",
 "1. 在主页面先校准腰射和视野。选择原配置或目标配置，填游戏当前的 MDV 和全局开镜水平倍率。默认 1.33 和 1 只是示例。\n\n2. 选择腰射或最熟悉的一档作为基准。中心模式对齐微调，50% 对齐屏幕中心到侧边的中点，等距模式保留转身距离。\n\n3. 双击表格左侧六列可修改。瞄具名称与倍率均为示例，不代表固定菜单分组。变倍镜分开填每一档。精校或自动适配时，优先填真实水平 FOV；否则按切线放大倍率推算。\n\n4. 在训练场完全开镜后水平转动，量出移动厘米数和转动角度。高倍镜可以只量 15° 或 30°。填当前档位系数及实测距离，计算将绕过 MDV 模型。改动全局倍率、MDV 或精校后请重新测量。\n\n5. 建议值假设单档系数成比例生效。仅 MDV 模式或多个瞄具共用一档时，无法分别应用每行。请以游戏实际档位、范围和步长为准。其他游戏需有线性倍率，建议实测。\n\n完成后暂存本次会话，点保存为档案可下次载入。"))w.ShowDialog(this);}
 string cell(int i,int j){return Convert.ToString(grid.Rows[i].Cells[j].Value).Trim();}
 bool store(){
 if(current<0)return true;
 if(!all.Enabled){summary.Text="请先修正表格或参数，才能保存。";return false;}
 var rows=new List<string>{stateKey,reference.SelectedIndex.ToString(),method.SelectedIndex.ToString(),apex?sight.SelectedIndex.ToString():coefficient.Text,global.Text};
 for(int i=0;i<labels.Length;i++)for(int j=0;j<6;j++)rows.Add(cell(i,j));
 owner.scopes[current]=encode(string.Join("\n",rows));return true;}
 void load(){
 loading=true;current=side.SelectedIndex;setOptics();
 string[] saved=decode(owner.scopes[current]).Split('\n');bool old=saved.Length==5+labels.Length*6;
 bool stale=old&&saved[0]!=stateKey;
 grid.Rows.Clear();reference.Items.Clear();reference.Items.Add("腰射");
 for(int i=0;i<labels.Length;i++){
 var v=old?saved.Skip(5+6*i).Take(6).ToArray():new[]{labels[i],zoom[i],"","1","","90"};
 if(stale){v[4]="";v[2]="";}
 grid.Rows.Add(v[0],v[1],v[2],v[3],v[4],v[5],"","","");reference.Items.Add(v[0]);}
 reference.SelectedIndex=old?int.Parse(saved[1]):0;method.SelectedIndex=old?int.Parse(saved[2]):0;
 sight.SelectedIndex=apex&&old?int.Parse(saved[3]):0;coefficient.Text=old&&!apex&&!stale?saved[3]:game==0?fmt((current==0||owner.simple?owner.da:owner.db).mdv):"1.33";global.Text=old?saved[4]:"1";
 setup.Text=string.Format("腰射水平视野 {0:F2}°     /     {1:F2} cm 转一圈     /     {2}     ·     左侧六列可编辑，倍率为示例，高倍镜可只量 15°，FOV 和实测距离可留空。",view.hf,hip,games[game]);
 note.Text=(stale?"腰射设置已变，旧视野和实测距离已停用，请重新测量。":game==0?"三角洲行动   ·   精校或自动适配可能改变视野。仅 MDV 模式不能分别填写各档，按游戏实际分组应用。":"通用线性倍率模型   ·   非三角洲游戏建议填写实测距离，非线性滑条不适用。")+"\n没有实测值时，按 MDV 和全局倍率估算。实测值只适用于测量时的设置，调整参数后请重新测量。";
 if(apex){
 setup.Text=string.Format("Apex 英雄    /    "+(view.kind==4?"滑条 "+fmt(view.degrees)+"    /    ":"")+"腰射水平视野 {0:F2}°    /    {1:F2} cm 转一圈    ·    灰色视野为估算，可输入实测水平角覆盖。",view.hf,hip);
 note.Text=(stale?"腰射参数已变，旧视野和实测距离已停用。":!old&&saved.Length>1?"旧档案的通用倍镜表不对应 Apex 七档，本页已使用新预设。":"1× 镜和机瞄共用一个系数。变倍镜按当前倍率查表。")+"\n开启按瞄具独立设置。焦距模型下，中心匹配系数可能相同。实际转速优先采用你填写的测量值。";
 }
 loading=false;calculate();
 }
 static double mdv(double t,double u,double k){return k==0?u/t:Math.Atan(k*u)/Math.Atan(k*t);}
 public void calculate(){
 if(loading||painting)return;painting=true;
 try{
 double k,m;bool ok=number(coefficient.Text,out k)&&k<=100;
 if(!number(global.Text,out m)||m<=0||m>100)ok=false;
 var views=new ViewSpec[labels.Length];var speeds=new double[labels.Length];var factors=new double[labels.Length];var tags=new string[labels.Length];
 for(int i=0;i<labels.Length;i++){
 var row=grid.Rows[i];row.Cells[6].Value=row.Cells[7].Value="—";row.Cells[8].Value="检查输入";
 double z=1,fov=0,d=0,c,angle;
 if(!ok||cell(i,0)==""||(!apex&&(!number(cell(i,1),out z)||z<.1||z>100))||!number(cell(i,3),out c)||c<=0||c>100)continue;
 if(cell(i,2)!=""&&(!number(cell(i,2),out fov)||fov<=0||fov>=180))continue;
 if(!number(cell(i,5),out angle)||angle<=0||angle>360)continue;
 if(cell(i,4)!=""&&(!number(cell(i,4),out d)||d<=0))continue;
 var scoped=ViewSpec.parse(view.data());scoped.kind=0;scoped.degrees=fov>0?fov:360*Math.Atan(view.tangent/z)/Math.PI;
 if(apex){
 double auto=apexFov(view,optics[i],i==0&&sight.SelectedIndex==1);
 if(fov==0)scoped.degrees=auto;
 row.Cells[1].Value=(view.tangent/scoped.tangent).ToString("0.###",inv);
 row.Cells[2].Style.NullValue=auto.ToString("F2",inv);
 if(fov==0)row.Cells[2].Value=null;
 row.Cells[2].Style.ForeColor=fov==0?Look.soft:Skin.get(Color.White);
 }
 views[i]=scoped;factors[i]=c;
 speeds[i]=d>0?hip*angle/(360*d):apex?scoped.tangent/view.tangent*c:mdv(view.tangent/view.aspect,scoped.tangent/view.aspect,k)*m*c;
 tags[i]=apex?((d>0?"实测":"焦距估算")+(fov>0?" · 输入视野":" · 预设视野")):(d>0?"实测":"MDV 估算")+(fov>0?" · 视野":" · 倍率");
 row.Cells[2].ToolTipText="计算所用水平视野 "+scoped.hf.ToString("F2")+"°";row.Cells[8].Value="等待基准";
 }
 int r=reference.SelectedIndex-1;var basis=r<0?view:views[r];double speed=r<0?1:speeds[r];
 int option=method.SelectedIndex,mode=option==2?0:option==3?(owner.simple?0:owner.match):1;
 double p=option==1?50:option==3?owner.point:0;
 int done=0;
 for(int i=0;i<labels.Length;i++){
 if(basis==null||views[i]==null)continue;
 double goal=speed*ratio(basis,views[i],mode,p);
 var row=grid.Rows[i];if(double.IsNaN(goal)){row.Cells[8].Value="位置在黑边";continue;}
 double result=factors[i]*goal/speeds[i];
 if(result<.0000005||result>100000){row.Cells[8].Value="超出计算范围";continue;}
 row.Cells[6].Value=(hip/goal/4).ToString("0.###",inv);row.Cells[7].Value=fmt(result);row.Cells[8].Value=i==r?"基准 · "+tags[i]:tags[i];done++;}
 all.Enabled=done==labels.Length;
 summary.Text=!ok?"请核对 MDV 与全局倍率。":basis==null?"基准档位无效，请核对输入。":string.Format("基准 {0}    /    水平视野 {1:F2}°    /    每转 90° 移动 {2:F2} cm     ·     {3}     ·     已计算 {4} / {5} 档",reference.Text,basis.hf,hip/speed/4,matchText(mode,p),done,labels.Length);
 buttons();
 }finally{painting=false;}}
 void buttons(){one.Enabled=grid.CurrentRow!=null&&cell(grid.CurrentRow.Index,7)!="—";one.Text="复制选中系数";all.Text="复制整表";}
 void copy(bool entire){
 grid.EndEdit();if(entire&&!all.Enabled||!entire&&!one.Enabled)return;
 try{string text=entire?string.Join("\r\n",new[]{string.Join("\t",grid.Columns.Cast<DataGridViewColumn>().Select(c=>c.HeaderText))}.Concat(Enumerable.Range(0,labels.Length).Select(i=>string.Join("\t",Enumerable.Range(0,9).Select(j=>apex&&j==2&&cell(i,j)==""?Convert.ToString(grid.Rows[i].Cells[j].Style.NullValue):cell(i,j)))))):cell(grid.CurrentRow.Index,7);
 Clipboard.SetText(text);(entire?all:one).Text="已复制";}catch(System.Runtime.InteropServices.ExternalException){summary.Text="剪贴板忙，请重试。";}}
 }
 }
}


