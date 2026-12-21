using System;
using System.IO;
using System.Windows.Forms;
partial class Lab{class PauseTest{
 [STAThread]public static void Main(string[] args){
 using(Lab f=new Lab()){
 f.Show();Application.DoEvents();f.rate=1000;f.m=0;
 for(int k=0;k<6;k++){
 f.clear();f.start=0;f.end=8000;
 for(int i=0;i<7500;i++){
 bool slow=i>=3000&&i<3060;
 f.move(i+(i>=3000?(k==2?1100:200):0)+(k==4&&i>=6000?200:0),slow&&k!=1?2:10,0);}
 if(k==3)f.readErrors++;
 if(k==5)f.end=10000;
 f.summarize();f.interpret();Console.WriteLine(f.headline+" "+f.markReport());
 if(f.suspect!=(k!=0)||k==0&&!f.result.Contains("分段稳定分")||k==4&&f.likelyCount!=1)throw new Exception();
 }
 for(int k=0;k<7;k++){
 f.clear();f.start=0;f.end=8000;
 for(int i=0;i<6700;i++){
 int off=i<3000?2999-i:i-3000;
 int speed=off<40?7:off<80?9:10;
 if(k==1&&i>=3000||k==2)speed=10;
 if(k==6&&off>=40&&off<80)speed=6;
 f.move(i+(i<3000?0:k==3?1300:k==4?1050:997),speed,0);}
 if(k==5)f.truncated=true;
 f.summarize();
 if(f.likelyCount!=((k==0||k==4)?1:0))throw new Exception("dual "+k);
 }
 if(args.Length>0){
 f.clear();f.start=0;f.end=8012;
 using(var r=new BinaryReader(Console.OpenStandardInput()))for(int i=0;i<int.Parse(args[0]);i++)f.move(r.ReadDouble(),r.ReadInt32(),r.ReadInt32());
 f.summarize();f.interpret();Console.WriteLine(f.headline+" "+f.result+f.markReport());
 if(args[0]=="5538"){if(!f.sharedOK||!f.suspect||f.likelyCount!=4||Math.Round(1000/f.mean,1)!=995.0)throw new Exception();}
 else if(!f.sharedOK||f.suspect||f.likelyCount!=1||Math.Round(1000/f.mean,1)!=995.9)throw new Exception();
 }
 f.Close();}}}}
