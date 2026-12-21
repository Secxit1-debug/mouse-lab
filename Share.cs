using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Globalization;
using System.Text;
partial class Lab{
 void initStorage(){
 try{using(var v=new Vault(dir)){}}
 catch(Exception e){MessageBox.Show("本机数据库无法打开，仍可使用 CSV 导出。\n"+e.Message);}}
 string speedCheck(){
 var a=new List<double[]>();double ms=0,length=0;int n=0,longs=0;
 for(int i=count;i>0;i--){int j=(pos+N-i)%N;if(dt[j]<0){ms=length=n=longs=0;continue;}
 ms+=dt[j];length+=len(xs[j],ys[j]);n++;if(dt[j]*rate>1750)longs++;
 if(ms>=100){a.Add(new[]{length/ms,(double)n,(double)longs});ms=length=n=longs=0;}}
 if(a.Count<12)return "连续样本不足，暂不比较速度。";
 var sorted=a.OrderBy(v=>v[0]).ToArray();var slow=sorted.Take(a.Count/4);var fast=sorted.Skip(a.Count-a.Count/4);
 if(fast.Average(x=>x[0])<slow.Average(x=>x[0])*1.1)return "移动速度差异不足，暂不比较速度。";
 double l=slow.Sum(v=>v[2])/slow.Sum(v=>v[1]),h=fast.Sum(v=>v[2])/fast.Sum(v=>v[1]);
 return string.Format("按约 100 ms 分窗，最慢与最快各取四分之一。长间隔占比：慢 {0:P2}，快 {1:P2}。",l,h)+(h-l>.01?"快速段高出超过 1 个百分点，请以相同设置复测。":"");}
 partial class Vault{
 const int limit=64*1024*1024;
 byte[] raw(string id){byte[] b=null;run("SELECT samples FROM tests WHERE id=?",new[]{id},null,s=>{int n=sqlite3_column_bytes(s,0);if(n<0||n>16*N)throw new InvalidDataException();b=new byte[n];if(n>0)System.Runtime.InteropServices.Marshal.Copy(sqlite3_column_blob(s,0),b,0,n);});return b;}
 public void package(string file,string[][] rows){
 if(rows.Length<1||rows.Length>30)throw new InvalidDataException("请选 1–30 轮。");
 using(MemoryStream ms=new MemoryStream())using(BinaryWriter w=new BinaryWriter(ms)){
 w.Write(0x35424c4d);w.Write(rows.Length);
 foreach(var row in rows){for(int i=1;i<9;i++){byte[] b=Encoding.UTF8.GetBytes(row[i]);if(b.Length>65536)throw new InvalidDataException();w.Write(b.Length);w.Write(b);}
 var data=raw(row[0]);w.Write(data.Length);w.Write(data);if(ms.Length>limit-32)throw new InvalidDataException("超过 64 MB，请分批导出。");}
 w.Flush();using(var hash=System.Security.Cryptography.SHA256.Create())w.Write(hash.ComputeHash(ms.GetBuffer(),0,(int)ms.Length));
 File.WriteAllBytes(file,ms.ToArray());}}
 static byte[] block(BinaryReader r,int max){int n=r.ReadInt32();if(n<0||n>max||n>r.BaseStream.Length-r.BaseStream.Position)throw new InvalidDataException("数据包长度有误");return r.ReadBytes(n);}
 public int import(string file){
 if(new FileInfo(file).Length>limit)throw new InvalidDataException("数据包过大");
 var bytes=File.ReadAllBytes(file);
 using(var h=System.Security.Cryptography.SHA256.Create())if(bytes.Length<40||!h.ComputeHash(bytes,0,bytes.Length-32).SequenceEqual(bytes.Skip(bytes.Length-32)))throw new InvalidDataException("文件损坏或不是 XMouse 兼容数据包。");
 using(BinaryReader reader=new BinaryReader(new MemoryStream(bytes,0,bytes.Length-32))){
 if(reader.ReadInt32()!=0x35424c4d)throw new InvalidDataException();int n=reader.ReadInt32();if(n<1||n>30)throw new InvalidDataException();
 int added=0;run("BEGIN IMMEDIATE",null,null,null);
 try{for(int i=0;i<n;i++){
 var a=new string[8];for(int j=0;j<8;j++){a[j]=new UTF8Encoding(false,true).GetString(block(reader,65536));if(a[j].Contains("\0"))throw new InvalidDataException();}
 double value;if(a[5]!="—"&&(!double.TryParse(a[5],NumberStyles.Float,CultureInfo.InvariantCulture,out value)||!(value>=0&&value<=100)))throw new InvalidDataException("P99 数据无效");
 byte[] b=block(reader,N*16);if(b.Length%16!=0)throw new InvalidDataException();
 double prev=0;for(int j=0;j<b.Length;j+=16){double t=BitConverter.ToDouble(b,j);if(!(t>=prev&&t<=86400000))throw new InvalidDataException("时间轴有误");prev=t;}
 bool found=false;run("SELECT id FROM tests WHERE stamp=? AND mode=? AND device=? AND firmware=? AND hz=? AND p99=? AND quality=? AND description=? AND coalesce(samples,x'')=coalesce(?,x'') LIMIT 1",a,b,s=>found=true);
 if(!found){save(a,b);added++;}
 }
 if(reader.BaseStream.Position!=reader.BaseStream.Length)throw new InvalidDataException();
 run("COMMIT",null,null,null);return added;}catch{run("ROLLBACK",null,null,null);throw;}
 }}}
 partial class Browser{
 void shareControls(){
 Button a=new Button{Bounds=new Rectangle(632,579,209,40),Text="导出选中 · 好友包",BackColor=Skin.get(Color.FromArgb(93,232,219)),ForeColor=Color.Black,FlatStyle=FlatStyle.Flat};
 Button b=new Button{Bounds=new Rectangle(854,579,216,40),Text="导入好友包",FlatStyle=FlatStyle.Flat,ForeColor=Skin.get(Color.LightSkyBlue)};
 Controls.Add(a);Controls.Add(b);
 a.Click+=delegate{try{var rows=selected();if(rows.Length==0){MessageBox.Show("请选择测试记录。");return;}
 using(var d=new SaveFileDialog{Filter="XMouse 测试数据|*.mlab",FileName="XMouse-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".mlab",Title="包含选中记录的时间、设备备注、固件、测试结果和原始移动轨迹"})if(d.ShowDialog()==DialogResult.OK){db.package(d.FileName,rows);MessageBox.Show("已导出 "+rows.Length+" 轮。请只分享 .mlab 文件。");}}
 catch(Exception e){MessageBox.Show(e.Message);}};
 b.Click+=delegate{try{using(var d=new OpenFileDialog{Filter="XMouse 测试数据|*.mlab"})if(d.ShowDialog()==DialogResult.OK){int added=db.import(d.FileName);all=db.rows();search.Text="";rates.Items.Clear();rates.Items.Add("全部 Hz");foreach(string hz in all.Select(r=>r[5]).Distinct())rates.Items.Add(hz);rates.SelectedIndex=0;filter();MessageBox.Show("新增 "+added+" 轮，重复记录已跳过。");}}catch(Exception e){MessageBox.Show(e.Message);}};
 }}
}
