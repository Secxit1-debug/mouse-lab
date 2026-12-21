using System;
using System.Runtime.InteropServices;
partial class Lab{
 class SensorTest{
 [StructLayout(LayoutKind.Sequential)]struct Entry{public IntPtr id;public uint type;}
 [DllImport("user32.dll")]static extern uint GetRawInputDeviceList([Out]Entry[] a,ref uint n,uint size);
 [STAThread]public static void Main(){Entry[] a=new Entry[256];uint n=256;uint count=GetRawInputDeviceList(a,ref n,(uint)Marshal.SizeOf(typeof(Entry)));
 using(Lab f=new Lab()){for(int i=0;i<count;i++)if(a[i].type==0){string k;Console.WriteLine(identify(a[i].id,out k)+" "+k);
 for(int j=0;j<=4000;j++)f.observe(a[i].id,j*.125,12,0);
 Console.WriteLine(f.observed);}}}
 }}
