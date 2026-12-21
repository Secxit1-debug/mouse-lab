using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Collections.Generic;
partial class Lab{
 Button deleteText;
 readonly List<FileInfo> reportFiles=new List<FileInfo>();
 void setupTextDelete(){
 deleteText=add(new Button(),982,134,174,"删除选中文本报告");
 Look.button(deleteText,false);deleteText.ForeColor=Skin.get(Color.Coral);
 deleteText.Visible=false;deleteText.Enabled=false;
 history.SelectedIndexChanged+=delegate{deleteText.Enabled=history.SelectedIndices.Count>0&&reportFiles.Count>0;};
 deleteText.Click+=delegate{
 try{eraseReports(prompt=>MessageBox.Show(this,prompt,"删除文本报告",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes);}
 catch(Exception ex){MessageBox.Show(this,ex.Message,"文本报告");load();}};}
 void eraseReports(Func<string,bool> ask){
 if(reportFiles.Count==0)return;
 var chosen=history.SelectedIndices.Cast<int>().Select(i=>reportFiles[i]).ToArray();
 if(chosen.Length==0)return;
 if(chosen.Any(f=>!System.Text.RegularExpressions.Regex.IsMatch(f.Name,@"^\d{8}-\d{6}-\d{3}\.txt$")))throw new IOException("所选内容包含其他文件，仅支持删除 XMouse 自动生成的时间戳报告。");
 if(!ask("永久删除选中的 "+chosen.Length+" 份本地 TXT 报告？数据库记录不受影响。\n\n"+string.Join("\n",chosen.Take(5).Select(file=>file.Name))))return;
 foreach(var file in chosen){
 var current=new FileInfo(file.FullName);
 if(!current.Exists||!String.Equals(current.DirectoryName,Path.GetFullPath(dir),StringComparison.OrdinalIgnoreCase)||
 (current.Attributes&FileAttributes.ReparsePoint)!=0||current.LastWriteTimeUtc!=file.LastWriteTimeUtc||current.Length!=file.Length)
 throw new IOException("报告已更改，请刷新后重新选择。");}
 foreach(var file in chosen)file.Delete();
 load();}
}

