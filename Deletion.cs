using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
partial class Lab{
 partial class Vault{
 [DllImport(dll)]static extern int sqlite3_changes(IntPtr db);
 public void erase(string[][] selection){
 if(selection.Length==0)return;
 run("BEGIN IMMEDIATE",null,null,null);
 try{
 foreach(var item in selection){
 run("DELETE FROM tests WHERE id=? AND stamp IS ? AND mode IS ? AND device IS ? AND firmware IS ? AND hz IS ? AND p99 IS ? AND quality IS ? AND description IS ?",item,null,null);
 if(sqlite3_changes(db)!=1)throw new InvalidOperationException("选中的记录已变化，本次未删除任何记录。请重新打开数据中心。");}
 run("COMMIT",null,null,null);
 }catch{run("ROLLBACK",null,null,null);throw;}
 }}
 partial class Browser{
 Button eraseButton;
 void setupDeletion(){
 eraseButton=new Button{Text="删除选中记录",Bounds=new Rectangle(910,11,160,34)};
 Look.button(eraseButton,false);eraseButton.ForeColor=Skin.get(Color.Coral);
 Controls.Add(eraseButton);eraseButton.Enabled=false;
 list.SelectedIndexChanged+=delegate{eraseButton.Enabled=list.SelectedItems.Count>0;};
 list.KeyDown+=delegate(object o,KeyEventArgs e){
 if(e.Control&&e.KeyCode==Keys.A){e.SuppressKeyPress=true;list.BeginUpdate();try{foreach(ListViewItem item in list.Items)item.Selected=true;}finally{list.EndUpdate();}return;}
 if(e.KeyCode==Keys.Delete&&e.Modifiers==Keys.None){e.SuppressKeyPress=true;eraseButton.PerformClick();}};
 eraseButton.Click+=delegate{
 try{removeSelection(delegate(string prompt){return MessageBox.Show(this,prompt,"删除测试记录",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;});}
 catch(Exception ex){MessageBox.Show(this,ex.Message,"数据中心");}};
 }
 void removeSelection(Func<string,bool> confirm){
 var selection=selected();if(selection.Length==0)return;
 string summary=string.Join("\n",selection.Take(4).Select(r=>r[1]+"   "+r[2]+"   "+r[3]));
 if(selection.Length>4)summary+="\n另有 "+(selection.Length-4)+" 条";
 if(!confirm("确定永久删除选中的 "+selection.Length+" 条测试记录及原始轨迹吗？\n\n"+summary+"\n\n此操作无法撤销。文本报告、导出文件和灵敏度档案会保留。"))return;
 db.erase(selection);all=db.rows();
 string activeRate=rates.Text;
 rates.Items.Clear();rates.Items.Add("全部 Hz");
 foreach(var hz in all.Select(r=>r[5]).Distinct())rates.Items.Add(hz);
 rates.SelectedIndex=Math.Max(0,rates.Items.IndexOf(activeRate));
 filter();list.SelectedItems.Clear();eraseButton.Enabled=false;
 info.Text="已删除 "+selection.Length+" 条记录。"+(shown.Count==0?"当前没有匹配记录。":"请选择其他记录查看详情。");
 trend.Invalidate();
 }
 }
}
