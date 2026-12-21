using System;
using System.Linq;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Globalization;
partial class Lab{
 TextBox fa,fb;Button fresh;
 List<double[]> trials=new List<double[]>();
 string setup="",notice="";
 string session{get{return Path.Combine(dir,"FirmwareAB5.tsv");}}
 string[] measures={"有效移动上报率  Hz","间隔抖动  ms","P99 间隔  ms","长间隔占比  %","接近目标周期  %","每秒移动计数","P99.9 间隔  ms","最长间隔  ms"};
 string[] notes={"越接近目标越好","越低越均匀","越低尾部波动越小","超过目标周期 1.75 倍","在目标周期 ±25% 内","用来核对手速","少数较长间隔","观察极端波动"};
 void setupFirmware(){
 fa=add(new TextBox(),280,175,225,"普通固件");fb=add(new TextBox(),660,175,225,"竞技固件");fa.MaxLength=fb.MaxLength=20;
 fresh=add(new Button(),1010,171,143,"新建对比");
 fresh.Click+=delegate{if(trials.Count>0&&MessageBox.Show("保留已保存报告并重新开始？","新建对比",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 try{if(File.Exists(session))File.Move(session,session+"."+Guid.NewGuid().ToString("N"));trials.Clear();notice=setup="";status="就绪";clear();export.Enabled=false;firmControls();Invalidate();}catch(Exception e){MessageBox.Show(e.Message);}};
 restoreFirm();firmControls();
 }
 void restoreFirm(){
 if(!File.Exists(session))return;
 try{var lines=File.ReadAllLines(session);string[] a=lines[0].Split('\t');setup=a[0];fa.Text=a[1];fb.Text=a[2];
 foreach(string l in lines.Skip(1)){var v=l.Split('\t').Select(x=>double.Parse(x,CultureInfo.InvariantCulture)).ToArray();if(v.Length!=8||trials.Count>=6)throw new InvalidDataException();trials.Add(v);}
 }catch{notice="记录无法读取，请新建对比。";trials.Clear();}}
 void firmControls(){
 if(fa==null)return;fresh.Visible=fa.Visible=fb.Visible=m==12;
 if(m!=12)return;
 fa.ReadOnly=!pause||trials.Count>0;fb.ReadOnly=!pause||trials.Count>3;fresh.Enabled=pause;
 int n=trials.Count;
 run.Enabled=n<6;run.Text=!pause?"取消本轮   Esc":n==6?"六轮已完成":string.Format("开始 {0}   第 {1} / 3 轮    F5",n<3?"A":"B",n%3+1);
 }
 bool canStartFirm(){
 if(trials.Count>=6)return false;
 if(fa.Text.Trim()==""||fb.Text.Trim()==""||fa.Text.Trim()==fb.Text.Trim()){notice="请填写两个不同的固件名称。";Invalidate();return false;}
 notice="";return true;}
 double med(int startIndex,int j){var a=trials.Skip(startIndex).Take(3).Select(x=>x[j]).OrderBy(x=>x).ToArray();return (a[a.Length/2]+a[(a.Length-1)/2])/2;}
 string num(int j,double x){return x.ToString(j==0||j==5?"F0":j==3||j==4?"F2":"F3");}
 string conclusion(){
 if(trials.Count<6)return trials.Count==3?"A 已完成。请手动切换至 B，保持其余条件相同。":"完成两组各三轮后显示中位数对比。";
 if(Math.Abs(med(3,5)/Math.Max(.001,med(0,5))-1)>.2)return "两组手速相差超过 20%，建议控制速度后重测。";
 double amin=trials.Take(3).Min(x=>x[2]),amax=trials.Take(3).Max(x=>x[2]),bmin=trials.Skip(3).Min(x=>x[2]),bmax=trials.Skip(3).Max(x=>x[2]);
 if((bmax<amin||amax<bmin)&&Math.Abs(med(3,2)-med(0,2))<.001)return "P99 差距不足 0.001 ms，建议复测。";
 return bmax<amin?"B 的 P99 三轮都更低，请同时核对最长间隔。":amax<bmin?"A 的 P99 三轮都更低，请同时核对最长间隔。":"两组 P99 范围重叠，暂时看不出稳定优势。";}
 void saveFirm(){
 double duration=gaps.Sum();
 status="需重测";
 if(readErrors>0||truncated||breaks100>0||duration<6500||last-first-duration>100||gaps.Count<500||elapsed<7900){notice="连续移动不足。保持快速画圈 8 秒，中途不要停顿。";return;}
 string config=source+" / "+transport+" / "+link.Text+" / "+rate+" Hz / "+nominal+" DPI";
 if(trials.Count>0&&config!=setup){notice="设备或配置改变，本轮未计入。请恢复下方配置。";return;}
 setup=config;double avg=duration/gaps.Count;var sorted=gaps.ToArray();Array.Sort(sorted);
 double[] row={1000/avg,Math.Sqrt(Math.Max(0,sq/gaps.Count-avg*avg)),pct(sorted,.99),100.0*odd/gaps.Count,100.0*valid/gaps.Count,1000*path/elapsed,pct(sorted,.999),peakGap};
 trials.Add(row);
 try{
 Directory.CreateDirectory(dir);
 var lines=new List<string>{setup+"\t"+fa.Text+"\t"+fb.Text};
 lines.AddRange(trials.Select(v=>string.Join("\t",v.Select(x=>x.ToString("R",CultureInfo.InvariantCulture)))));
 string tmp=session+".tmp";File.WriteAllLines(tmp,lines,System.Text.Encoding.UTF8);
 if(File.Exists(session))File.Replace(tmp,session,null);else File.Move(tmp,session);
 }catch(Exception e){trials.RemoveAt(trials.Count-1);notice="保存失败 "+e.Message;return;}
 firmControls();status="已保存";notice="";
 try{
 var report=new List<string>{"竞技固件对比   "+fa.Text+" / "+fb.Text+"   "+trials.Count+" 轮   "+conclusion(),setup,"A = "+fa.Text+"    B = "+fb.Text,"轮次\t"+string.Join("\t",measures)};
 for(int i=0;i<trials.Count;i++)report.Add((i<3?"A":"B")+(i%3+1)+"\t"+string.Join("\t",trials[i].Select((x,j)=>num(j,x))));
 if(trials.Count==6)for(int j=0;j<8;j++)report.Add(measures[j]+"   A 中位数 "+num(j,med(0,j))+"    B 中位数 "+num(j,med(3,j))+"    B−A "+num(j,med(3,j)-med(0,j)));
 report.Add("只统计前台非零移动事件。长间隔 > 1.75 倍目标周期，接近目标为 ±25%。百分比变化按百分点。受手速与系统调度影响，不代表物理延迟或丢包。");
 File.WriteAllLines(Path.Combine(dir,"AB-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".txt"),report,System.Text.Encoding.UTF8);
 }catch(Exception e){notice="已保存进度，报告写入失败 "+e.Message;}
 }
 void drawFirm(){
 int n=trials.Count;bold("A",28,174,18,blue);bold("B",408,174,18,mint);
 label("固件",52,177,14,muted);label("固件",432,177,14,muted);
 card(24,219,952,287);
 label("指标    /    各轮中位数",44,231,15,muted);bold("A    "+Math.Min(n,3)+" / 3",316,229,16,blue);bold("B    "+Math.Max(0,n-3)+" / 3",464,229,16,mint);label("B − A",609,231,15,muted);label("怎么看",748,231,15,muted);
 for(int j=0;j<8;j++){int y=264+j*30;g.DrawLine(Pens.DimGray,44,y-7,954,y-7);label(measures[j],44,y,15,Skin.get(Color.White));
 label(n>0?num(j,med(0,j)):"—",316,y,16,blue);label(n>3?num(j,med(3,j)):"—",464,y,16,mint);
 double d=n==6?med(3,j)-med(0,j):0;label(n==6?(d>.0005?"+":"")+num(j,d)+(j==3||j==4?" 个百分点":""):"—",609,y,14,Skin.get(Color.White));label(notes[j],748,y,14,muted);}
 if(!pause){g.FillRectangle(Brushes.Turquoise,24,511,(int)(952*Math.Min(1,elapsed/8000)),4);}
 bold(!pause?string.Format("持续画圈    {0:F1} / 8 秒     已采集 {1} 个间隔",elapsed/1000,gaps.Count):notice!=""?notice:conclusion(),24,525,17,notice!=""?Color.Orange:mint);
 label(setup==""?"测试进度自动保存，可重启后继续。":setup,24,562,14,Skin.get(Color.White));
 if(n==6)label(string.Format("P99 相对变化 {0:+0.0;-0.0;0}%    抖动变化 {1:+0.000;-0.000;0} ms    最长间隔变化 {2:+0.000;-0.000;0} ms",(med(3,2)/Math.Max(.000001,med(0,2))-1)*100,med(3,1)-med(0,1),med(3,7)-med(0,7)),24,596,14,blue);
 else if(n>0)label("结果受手速和系统调度影响。",24,596,14,muted);
 }
}


