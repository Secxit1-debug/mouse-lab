using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Drawing;
using System.Text.RegularExpressions;
partial class Lab{
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern uint GetRawInputDeviceInfoW(IntPtr device,uint command,StringBuilder data,ref uint size);
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Locate_DevNodeW(out uint node,string id,uint flags);
 [DllImport("cfgmgr32.dll")]static extern int CM_Get_Parent(out uint parent,uint node,uint flags);
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Get_Device_IDW(uint node,StringBuilder name,int len,uint flags);
 [DllImport("cfgmgr32.dll")]static extern int CM_Get_DevNode_PropertyW(uint node,ref Key key,out uint type,byte[] data,ref uint size,uint flags);
 [StructLayout(LayoutKind.Sequential)]struct Key{public Guid fmt;public uint id;}
 string source="移动鼠标以识别设备",transport="待识别",sampleDpi="未测量";
 IntPtr activeId;bool seen;double sampleStart,latest=-10000,observed,sampled=-10000;int events;
 static string identify(IntPtr id,out string kind){
 kind="未知";uint size=1024;StringBuilder sb=new StringBuilder(1024);
 if(GetRawInputDeviceInfoW(id,0x20000007,sb,ref size)==uint.MaxValue){if(size<=0||size>8192)return "未知设备";sb=new StringBuilder((int)size+1);if(GetRawInputDeviceInfoW(id,0x20000007,sb,ref size)==uint.MaxValue)return "未知设备";}
 string path=sb.ToString();if(path.Length<5)return "未知设备";
 string[] parts=path.Substring(4).Split('#');if(parts.Length<3)return "未知设备";
 string device=string.Join("\\",parts,0,3);uint node;
 string model="",chain=device;
 if(CM_Locate_DevNodeW(out node,device,0)==0){
 for(int i=0;i<7;i++){
 sb.Clear();if(CM_Get_Device_IDW(node,sb,1024,0)!=0)break;
 chain+=" "+sb.ToString();
 if(sb.ToString().StartsWith(@"USB\ROOT",StringComparison.OrdinalIgnoreCase))break;
 Key k=new Key{fmt=new Guid("540b947e-8b40-45bc-a8a2-6a0b894cbda2"),id=4};
 uint type;size=1024;byte[] raw=new byte[size];
 if(CM_Get_DevNode_PropertyW(node,ref k,out type,raw,ref size,0)==0&&type==18)model=Encoding.Unicode.GetString(raw,0,(int)size).TrimEnd('\0');
 uint next;if(CM_Get_Parent(out next,node,0)!=0)break;node=next;
 if(sb.ToString().StartsWith(@"USB\VID_")&&!sb.ToString().Contains("&MI_"))break;
 }}
 if(device.Contains("GVINPUT"))return kind="虚拟输入";
 if(chain.Contains("BTH"))kind="蓝牙";
 else if(Regex.IsMatch(model,"dongle|receiver|接收器",RegexOptions.IgnoreCase))kind="无线接收器";
 else if(chain.Contains("USB"))kind="USB · 待确认";
 if(model=="")model=Regex.Match(device,@"VID_\w{4}&PID_\w{4}").Value;
 return model==""?"其他输入":model;
 }
 int candidate,stable,streak;
 double lowRate,highRate;
 readonly int[] tiers={125,250,500,1000,2000,4000,8000};
 double travel;int[] aligned=new int[7];bool motionTooSlow;
 void resetTier(){candidate=stable=streak=0;}
 void restartSample(){resetTier();latest=sampled=-10000;events=0;travel=observed=0;motionTooSlow=false;Array.Clear(aligned,0,7);}
 void expireSample(double t){if(latest>=0&&t-latest>=300){restartSample();Invalidate(new Rectangle(180,630,997,50));}}
 void infer(double value){
 int pick=0;
 for(int k=0;k<tiers.Length;k++){
 int tier=tiers[k];
 if(Math.Abs(value/tier-1)>.04)continue;
 if(events>0&&tier<=1000&&aligned[k]<events*.65)continue;
 pick=tier;break;}
 if(pick==0){resetTier();return;}
 if(candidate!=pick||Math.Max(value,highRate)-Math.Min(value,lowRate)>pick*.055){
 candidate=pick;lowRate=highRate=value;streak=0;stable=0;}
 lowRate=Math.Min(lowRate,value);highRate=Math.Max(highRate,value);
 if(++streak>=3){stable=pick;streak=3;}
}
 string tierSummary(){return stable>0?string.Format("推测 {0} Hz    移动 {1:F0} Hz",stable,observed):"尚未确认档位";}
 void observe(IntPtr id,double t,int dx,int dy){
 if(!seen||id!=activeId){
 seen=true;activeId=id;source=identify(id,out transport);restartSample();sampleDpi="未测量";rounds.Clear();
 if(!pause&&link.SelectedIndex==0){tag=name.Text+" / "+transport+" / "+rate+" Hz / "+nominal+" DPI";if(automatic)group=tag+" / "+dist;}
 Invalidate();}
 double gap=t-latest;
 if(latest<0||gap>80||gap<0){restartSample();sampleStart=latest=t;if(pause)Invalidate(new Rectangle(180,630,997,50));return;}
 latest=t;events++;travel+=Math.Sqrt((double)dx*dx+(double)dy*dy);
 for(int k=0;k<4;k++)if(Math.Abs(gap*tiers[k]/1000-1)<=.25)aligned[k]++;
 double span=t-sampleStart;
 if(span>=500){
 observed=events*1000.0/span;
 motionTooSlow=travel*1000/span<1200||travel<events*1.35;
 if(motionTooSlow)resetTier();else infer(observed);
 sampled=t;sampleStart=t;events=0;travel=0;Array.Clear(aligned,0,7);
 if(pause)Invalidate(new Rectangle(180,631,997,47));}
 }
 string liveStatus(){
 if(observed==0)return latest<0?"快速画圈约 2 秒测回报率":"正在采集移动事件…";
 string prefix="移动 "+observed.ToString("F0")+" Hz    ";
 if(motionTooSlow)return prefix+"请加快移动";
 if(stable==0)return prefix+(streak>0?"验证中 "+streak+" / 3":"档位未确认");
 return prefix+"推测 "+stable+" Hz"+(hz.Text!=stable.ToString()?" · 与目标不同":"");}
 void strip(){
 string title=source.Length>31?source.Substring(0,30)+"…":source;
 using(var pen=new Pen(rim))g.DrawLine(pen,24,626,975,626);
 label(title,24,642,13,Skin.get(Color.White));label(transport,297,642,13,mint);
 label(liveStatus(),424,642,13,stable>0?mint:blue);
 label("上次 DPI   "+sampleDpi,820,642,13,muted);}
}
