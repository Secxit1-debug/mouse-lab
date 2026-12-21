using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Globalization;
partial class Lab{
 partial class Pro{
 ToolTip hints=new ToolTip{InitialDelay=200,AutoPopDelay=25000,ReshowDelay=90,ShowAlways=true};
 void setupHints(){hints.SetToolTip(diagnostic,"查看主窗口最近一轮回报率测试的独立后台对照和批量读取情况。");
 string[] t={"先点指定 A，再移动参考鼠标。以同样方法指定 B。\n填入 B 当前 DPI，把两只鼠标并排固定，同向平移约 1 秒。\n建议倍率来自分段拟合，对齐偏移并非硬件延迟。",
 "保持自然握姿，左右各横划至少 3 次，每次停顿 0.3 秒。\n软件计算左右中位角，差异过大时提示重测。\n只建议补偿角度，不会修改驱动。",
 "连续快速画圈 8 秒。蓝色包含按键和滚轮，青色仅统计移动。\nP99 表示 99% 的间隔不超过此值。\n中位绝对偏差和四分位距越小，节奏通常越均匀。",
 "测试前按 F6 绑定普通键，F5 开始。也可单击鼠标或滚动滚轮。\n短重按按两次按下之间的时间计算，单位毫秒。\n主动连点也会被统计，不能直接判定故障。"};
 for(int i=0;i<4;i++){Label l=new Label{Text="?",Font=new Font("Segoe UI",10,FontStyle.Bold),TextAlign=ContentAlignment.MiddleCenter,Bounds=new Rectangle(154+161*i,27,25,25),ForeColor=grey,Cursor=Cursors.Help,AccessibleName=titles[i]+" 使用说明"};
 l.Paint+=delegate(object o,PaintEventArgs e){e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(Pen p=new Pen(l.ForeColor,1.4f))e.Graphics.DrawEllipse(p,3,3,19,19);};
 l.MouseEnter+=delegate{l.ForeColor=lime;};l.MouseLeave+=delegate{l.ForeColor=grey;};Controls.Add(l);hints.SetToolTip(l,t[i]);}
 Disposed+=delegate{hints.Dispose();};}
 }
 Button library;Label libraryNote;
 void setupArchive(){initStorage();
 library=add(new Button(),205,134,182,"数据中心   /   回放");library.ForeColor=mint;library.Visible=false;
 libraryNote=new Label{Bounds=new Rectangle(401,143,563,28),ForeColor=muted,Text="SQLite    ·    记录回放    /    历史趋势    /    多轮叠加    /    好友数据包",Visible=false};Controls.Add(libraryNote);
 library.Click+=delegate{try{using(Vault v=new Vault(dir))using(Browser b=new Browser(v))b.ShowDialog(this);}catch(Exception ex){MessageBox.Show(ex.Message);}};}
 partial class Vault:IDisposable{
 const string dll="winsqlite3.dll";
 [DllImport(dll,CharSet=CharSet.Unicode,ExactSpelling=true)]static extern int sqlite3_open16(string file,out IntPtr db);
 [DllImport(dll)]static extern int sqlite3_close(IntPtr db);
 [DllImport(dll)]static extern IntPtr sqlite3_errmsg16(IntPtr db);
 [DllImport(dll,CharSet=CharSet.Unicode,ExactSpelling=true)]static extern int sqlite3_prepare16_v2(IntPtr db,string query,int n,out IntPtr stmt,IntPtr tail);
 [DllImport(dll)]static extern int sqlite3_step(IntPtr s);
 [DllImport(dll)]static extern int sqlite3_finalize(IntPtr s);
 [DllImport(dll)]static extern IntPtr sqlite3_column_text16(IntPtr s,int i);
 [DllImport(dll)]static extern IntPtr sqlite3_column_blob(IntPtr s,int i);
 [DllImport(dll)]static extern int sqlite3_column_bytes(IntPtr s,int i);
 [DllImport(dll)]static extern int sqlite3_bind_blob(IntPtr s,int i,byte[] b,int n,IntPtr copy);
 [DllImport(dll,CharSet=CharSet.Unicode,ExactSpelling=true)]static extern int sqlite3_bind_text16(IntPtr s,int i,string b,int n,IntPtr copy);
 IntPtr db;
 public Vault(string dir){Directory.CreateDirectory(dir);try{check(sqlite3_open16(Path.Combine(dir,"MouseLab5.sqlite"),out db));run("CREATE TABLE IF NOT EXISTS tests(id INTEGER PRIMARY KEY, stamp TEXT, mode TEXT, device TEXT, firmware TEXT, hz TEXT, p99 TEXT, quality TEXT, description TEXT, samples BLOB)",null,null,null);}catch{Dispose();throw;}}
 void check(int rc){if(rc!=0)throw new IOException(db==IntPtr.Zero?"SQLite 无法打开":Marshal.PtrToStringUni(sqlite3_errmsg16(db)));}
 void run(string q,string[] args,byte[] blob,Action<IntPtr> row){
 IntPtr s;check(sqlite3_prepare16_v2(db,q,-1,out s,IntPtr.Zero));
 try{if(args!=null)for(int i=0;i<args.Length;i++)check(sqlite3_bind_text16(s,i+1,args[i],-1,new IntPtr(-1)));
 if(blob!=null)check(sqlite3_bind_blob(s,9,blob,blob.Length,new IntPtr(-1)));
 int r;while((r=sqlite3_step(s))==100)row(s);if(r!=101)check(r);
 }finally{sqlite3_finalize(s);}}
 public void save(string[] a,byte[] b){run("INSERT INTO tests VALUES(NULL,?,?,?,?,?,?,?,?,?)",a,b,null);}
 public List<string[]> rows(){var list=new List<string[]>();run("SELECT id,stamp,mode,device,firmware,hz,p99,quality,description FROM tests ORDER BY id DESC",null,null,s=>list.Add(Enumerable.Range(0,9).Select(i=>Marshal.PtrToStringUni(sqlite3_column_text16(s,i))).ToArray()));return list;}
 public Recording read(string[] row){Recording r=new Recording("#"+row[0]+" "+row[2]);run("SELECT samples FROM tests WHERE id=?",new[]{row[0]},null,s=>{
 int size=sqlite3_column_bytes(s,0);if(size>N*16||size%16!=0)throw new InvalidDataException();
 if(size==0)return;byte[] b=new byte[size];Marshal.Copy(sqlite3_column_blob(s,0),b,0,size);
 using(BinaryReader reader=new BinaryReader(new MemoryStream(b))){double prev=-1;for(int i=0;i<size;i+=16){double t=reader.ReadDouble();r.push(t,prev<0||t-prev>100?-1:t-prev,reader.ReadInt32(),reader.ReadInt32());prev=t;}}
 });return r;}
 public void Dispose(){if(db!=IntPtr.Zero){sqlite3_close(db);db=IntPtr.Zero;}}
 }
 void archive(){
 try{
 byte[] bytes;using(var ms=new MemoryStream())using(var w=new BinaryWriter(ms)){
 for(int j=count;j>0;j--){int i=(pos+N-j)%N;w.Write(times[i]-first);w.Write(xs[i]);w.Write(ys[i]);}bytes=ms.ToArray();}
 string ver=m!=12?"—":((status=="已保存"?trials.Count<=3:trials.Count<3)?fa.Text:fb.Text);
 string diag=m==12?(status=="已保存"?conclusion():notice):headline+"\n"+explain+"\n"+result+"\n"+details();
 double[] sorted=gaps.OrderBy(x=>x).ToArray();string p=sorted.Length>0?pct(sorted,.99).ToString("F4",CultureInfo.InvariantCulture):"—";
 string integrity=readErrors>0?"读取异常":m==12&&status!="已保存"?"未计入":truncated?"截断":breaks100>0?"有中断":count<2?"无移动":(m==0||m==12)&&(coverage<.8||sorted.Length<500)?"样本不足":"未见断段";
 string firstNote=count==0?"无移动事件":breaks100==0?"无 >100 ms 中断":string.Format("首个事件后 {0:F3} s 开始",worstAt/1000);
 diag+=string.Format("\n{0} 条移动记录    覆盖 {1:P1}    >100 ms 中断 {2} 次    最长间隔 {3:F2} ms    {4}\n{5}    界面 CPU {6:F1}%    {7}",count,coverage,breaks100,peakGap,firstNote,"前台直采",cpu,status);
 if(m==12&&status=="已保存")for(int k=0;k<8;k++)diag+="\n"+measures[k]+"   "+num(k,trials.Last()[k]);
 diag+="\nRaw Input 读取错误 "+readErrors+" 次。超长间隔可能来自停手。";if((m==0||m==12)&&count>100)diag+="\n"+speedCheck();if(m==0)diag+="\n"+advice()+"\n"+recentDiagnostic;
 if(m==12&&status=="已保存"&&trials.Count==6)for(int k=0;k<8;k++)diag+="\n"+measures[k]+"   A "+num(k,med(0,k))+"   B "+num(k,med(3,k))+"   差 "+num(k,med(3,k)-med(0,k));
 using(Vault v=new Vault(dir))v.save(new[]{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),modes[m],name.Text+" / "+source+" / "+(link.SelectedIndex==0?transport:link.Text)+" / "+nominal+" DPI",ver,rate.ToString(),p,integrity,diag},bytes);
 }catch(Exception e){MessageBox.Show("数据中心保存失败，仍可导出 CSV。\n"+e.Message);}}
 partial class Browser:StudioWindow{
 Vault db;List<string[]> all,shown;TextBox search;ListView list;TextBox info;Panel trend;ComboBox rates;
 public Browser(Vault v){
 db=v;all=v.rows();Text="XMouse 1.0    /    数据中心";Font=new Font("Microsoft YaHei UI",10);BackColor=Skin.get(Color.FromArgb(14,18,24));ForeColor=Skin.get(Color.White);ClientSize=new Size(1090,692);FormBorderStyle=FormBorderStyle.FixedDialog;StartPosition=FormStartPosition.CenterParent;
 Controls.Add(new Label{Text="设备 / 固件 / 模式",Bounds=new Rectangle(20,26,147,28)});
 search=new TextBox{Bounds=new Rectangle(164,22,222,30)};Controls.Add(search);
 rates=new ComboBox{Bounds=new Rectangle(396,22,113,28),DropDownStyle=ComboBoxStyle.DropDownList};rates.Items.Add("全部 Hz");foreach(string hz in all.Select(r=>r[5]).Distinct())rates.Items.Add(hz);rates.SelectedIndex=0;Controls.Add(rates);
 list=new ListView{View=View.Details,FullRowSelect=true,HideSelection=false,BackColor=Skin.get(Color.FromArgb(23,29,38)),ForeColor=Skin.get(Color.White),Bounds=new Rectangle(20,73,1050,276)};
 string[] h={"时间","测试","设备 / 连接","固件","Hz","P99 ms","记录检查"};int[] widths={176,125,290,115,66,91,168};for(int i=0;i<h.Length;i++)list.Columns.Add(h[i],widths[i]);Controls.Add(list);
 info=new TextBox{Bounds=new Rectangle(20,362,600,255),ForeColor=Skin.get(Color.Gainsboro),BackColor=list.BackColor,ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical};Controls.Add(info);
 shareControls();trend=new Panel{Bounds=new Rectangle(632,362,438,204),BackColor=list.BackColor};Controls.Add(trend);
 trend.Paint+=plot;list.SelectedIndexChanged+=delegate{info.Text=list.SelectedItems.Count==0?"按 Ctrl 选择多轮，最多叠加 4 轮。":selected()[0][8].Replace("\r","").Replace("\n","\r\n");trend.Invalidate();};
 search.TextChanged+=delegate{filter();};rates.SelectedIndexChanged+=delegate{filter();};
 button("联动回放",530,delegate{var r=selected();if(r.Length<1||r.Length>4)throw new Exception("请选择 1 到 4 条记录。");var a=r.Select(db.read).ToArray();if(a.Any(x=>x.time.Count<2))throw new Exception("请选择有移动数据的记录。");using(var q=new Quad(a))q.ShowDialog(this);});
 button("导出报告",710,delegate{var r=selected();if(r.Length==0)throw new Exception("请先选中记录。");using(var d=new SaveFileDialog{FileName="XMouse-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".html",Filter="HTML|*.html"})if(d.ShowDialog()==DialogResult.OK)File.WriteAllText(d.FileName,report(r),Encoding.UTF8);});
 button("恢复为 A / B",890,delegate{var r=selected();if(r.Length<1||r.Length>2)throw new Exception("请选择 1 或 2 条记录。");var a=r.Select(db.read).ToArray();if(a.Any(x=>x.time.Count<2))throw new Exception("无移动数据。");using(Review w=new Review(a[0],a.Length==2?a[1]:null))w.ShowDialog(this);});
 decorate();setupDeletion();filter();}
 public static string report(string[][] rows){
 var b=new StringBuilder("<!doctype html><meta charset=utf-8><title>XMouse 1.0</title><style>body{font:16px/1.7 system-ui;color:#eef6ff;background:#0a101b;max-width:950px;margin:4% auto}article{break-inside:avoid;background:#151f2f;border-radius:14px;padding:18px 28px;margin:24px 0}h2{color:#5de8db}pre{white-space:pre-wrap;font:inherit}small{color:#a3b4c9}@media print{body,article,h2,small{background:white;color:black}}</style><h1>XMouse  /  测试报告</h1><p>上报间隔来自 Windows 移动事件。P99 仅计算不超过 100 ms 的间隔，较长中断单独列出。请在相同设置下对比，无法以此判定硬件延迟或丢包。</p>");
 foreach(var x in rows){var r=x.Select(WebUtility.HtmlEncode).ToArray();b.AppendFormat("<article><h2>#{0}　{2}　{1}</h2><small>{3}　固件 {4}　目标 {5} Hz</small><h3>P99　{6} ms　·　{7}</h3><pre>{8}</pre></article>",r);}return b.ToString();}
 void button(string title,int x,Action act){Button b=new Button{Text=title,Bounds=new Rectangle(x,17,166,37),FlatStyle=FlatStyle.Flat,ForeColor=Look.aqua};Controls.Add(b);b.Click+=delegate{try{act();}catch(Exception ex){MessageBox.Show(ex.Message);}};}
 string[][] selected(){return list.SelectedItems.Cast<ListViewItem>().Select(i=>(string[])i.Tag).ToArray();}
 void filter(){shown=all.Where(r=>(rates.SelectedIndex==0||rates.Text==r[5])&&string.Join(" ",r.Take(6)).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0).ToList();list.BeginUpdate();list.Items.Clear();foreach(var r in shown)list.Items.Add(new ListViewItem(r.Skip(1).Take(7).ToArray()){Tag=r});list.EndUpdate();if(list.Items.Count>0)list.Items[0].Selected=true;else info.Text="暂无匹配记录。完成主窗口测试后自动入库。";trend.Invalidate();}
 void plot(object o,PaintEventArgs e){var g=e.Graphics;var r=selected();var rows=(r.Length>1?r.AsEnumerable():shown.AsEnumerable()).Where(x=>x[6]!="—"&&x[7]=="未见断段").Take(30).Reverse().ToArray();
 g.DrawString("P99 趋势 · 无断段   /   "+rows.Length+" 轮   ·   从旧到新",Font,Skin.Ink,16,13);
 if(rows.Length<2){Look.text(g,"至少需要两轮无中断记录",16,90,15,Look.soft,false);return;}
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var pen=new Pen(Look.edge))for(int j=0;j<4;j++)g.DrawLine(pen,20,58+j*38,417,58+j*38);var y=rows.Select(x=>double.Parse(x[6],CultureInfo.InvariantCulture)).ToArray();float max=(float)Math.Max(.001,y.Max());
 var p=y.Select((v,i)=>new PointF(20+397f*i/(y.Length-1),172-114*(float)v/max)).ToArray();g.DrawLines((Skin.Light?Pens.Teal:Pens.Turquoise),p);foreach(var q in p)g.FillEllipse((Skin.Light?Brushes.Teal:Brushes.Turquoise),q.X-3,q.Y-3,6,6);
 g.DrawString(string.Format("最小 {0:F3}    最大 {1:F3} ms    请核对配置",y.Min(),max),Font,Skin.Light?Brushes.SlateGray:Brushes.Silver,15,184);}
 }
}


