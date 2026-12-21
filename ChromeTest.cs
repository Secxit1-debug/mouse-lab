using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
partial class Lab{
 class ChromeTest{
 [STAThread]public static void Main(){
 Application.EnableVisualStyles();
 using(var f=new Lab()){
 f.Show();Application.DoEvents();
 if(f.Size!=f.ClientSize)throw new Exception("border");
 var p=f.PointToScreen(new Point(350,42));
 var msg=Message.Create(f.Handle,132,IntPtr.Zero,(IntPtr)((p.Y<<16)|(p.X&65535)));
 f.WndProc(ref msg);if(msg.Result!=(IntPtr)2)throw new Exception("drag");
 var controls=f.Controls.OfType<ChromeButton>().OrderBy(b=>b.Left).ToArray();
 controls[0].PerformClick();Application.DoEvents();
 if(f.WindowState!=FormWindowState.Minimized)throw new Exception("min");
 f.WindowState=FormWindowState.Normal;Application.DoEvents();
 if(!f.Visible||f.WindowState!=FormWindowState.Normal)throw new Exception("restore");
 controls[1].PerformClick();Application.DoEvents();
 if(!f.IsDisposed)throw new Exception("close");
 Console.WriteLine("PASS border, caption, minimize, restore, close");}}}}
