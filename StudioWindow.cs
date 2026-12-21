using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

class StudioWindow : Form {
    static readonly Icon appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
    public StudioWindow() { if (appIcon != null) Icon = appIcon; }
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd,int attribute,ref int value,int bytes);
    protected override void OnHandleCreated(EventArgs e){
        base.OnHandleCreated(e);
        refreshCaption();}
    protected void refreshCaption(){if(!IsHandleCreated)return;
        try{
            int dark=Skin.Light?0:1, caption=Skin.Light?0xf9f5f3:0x130e0c, border=Skin.Light?0xe7ddd5:0x251f1c, rounded=2;
            if(DwmSetWindowAttribute(Handle,20,ref dark,4)!=0)DwmSetWindowAttribute(Handle,19,ref dark,4);
            DwmSetWindowAttribute(Handle,35,ref caption,4);
            DwmSetWindowAttribute(Handle,34,ref border,4);
            DwmSetWindowAttribute(Handle,33,ref rounded,4);
        }catch(DllNotFoundException){}catch(EntryPointNotFoundException){}
    }
}
partial class Lab{
    sealed class ChromeButton:Button{
        readonly bool close;
        public ChromeButton(bool exit){
            close=exit;AccessibleName=exit?"关闭":"最小化";
            Bounds=new Rectangle(exit?1129:1089,22,38,38);
            FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;BackColor=Look.bg;
            Cursor=Cursors.Hand;TabStop=false;
        }
        protected override void OnPaint(PaintEventArgs e){
            var a=e.Graphics;a.Clear(BackColor);
            a.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            bool hot=ClientRectangle.Contains(PointToClient(Cursor.Position));
            if(hot)miniBox(a,1,1,36,36,8,close?Skin.get(Color.FromArgb(201,56,72)):Look.raised);
            using(var p=new Pen(hot?Skin.get(Color.White):Skin.get(Color.FromArgb(191,199,212)),1.45f)){
                if(close){a.DrawLine(p,14,14,24,24);a.DrawLine(p,24,14,14,24);}
                else a.DrawLine(p,13,20,25,20);
            }
        }
    }
    void setupChrome(){
        var minimize=new ChromeButton(false);var exit=new ChromeButton(true);
        minimize.Click+=delegate{WindowState=FormWindowState.Minimized;};
        exit.Click+=delegate{Close();};
        Controls.Add(minimize);Controls.Add(exit);
        guide.SetToolTip(minimize,"最小化");guide.SetToolTip(exit,"关闭 XMouse");
    }
    protected override CreateParams CreateParams{
        get{var cp=base.CreateParams;cp.Style|=0x20000;return cp;}
    }
    bool captionHit(IntPtr packed){
        var p=PointToClient(new Point(unchecked((int)packed.ToInt64())));
        return p.Y>=0&&p.Y<72&&p.X>=0&&p.X<Width&&GetChildAtPoint(p)==null;
    }
}
