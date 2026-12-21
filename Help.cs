using System;
using System.Drawing;
using System.Windows.Forms;
partial class Lab{
 readonly Label helpIcon=new Label();
 readonly ToolTip guide=new ToolTip{InitialDelay=230,ReshowDelay=120,AutoPopDelay=20000,ShowAlways=true,UseAnimation=false,UseFading=false};
 readonly string[] helpText={"快速画圈约 2 秒，在底栏查看推测档位。移动过慢或间隔不稳时不推测档位。\n选择实际回报率，按 F5 连续快速画圈 8 秒。\n青色越高，越多间隔接近目标周期。长间隔不一定是丢包。",
"用直尺测实际 DPI，并对比驱动中的标称值。\n每轮按 F5，单向移动填写的距离，停稳半秒后再移回起点。\n三轮取中位数。正偏差表示实测偏高，负偏差表示偏低。",
"",
"检查鼠标放着不动时有没有移动信号。\n按 F5 后先轻移一下，在两秒内松手，静置 8 秒。\n若有移动，先排除桌面振动，再换个垫面复测。",
"",
"",
"检查按键重复触发、长按中断和滚轮反向。\n按 F5 后逐个单击并单向滚动。测断触时勾选长按检测，按住至 F5 结束。\n短重按也可能来自主动连点，建议重复验证。",
"",
"",
"",
"换鼠标或游戏时，尽量保持转一圈所需的手部移动距离。\n选择原游戏和目标游戏，填原 DPI、原灵敏度和目标 DPI。\n同游戏改画面时，两侧选同款游戏，点击「视野与分辨率」。只改 DPI 用「只换 DPI」。关闭加速，不含开镜。预设可按实测转身距离校准。",
"比较不同鼠标、连接方式或参数下的测试结果。\n按住 Ctrl 多选，按 Ctrl+C 复制记录。横向滚动查看完整内容。\n建议比较相同条件下的多轮结果，点击打开报告查看详情。"
 };
 void setupHelp(){
 helpIcon.Size=new Size(28,28);helpIcon.Top=26;helpIcon.Cursor=Cursors.Help;
 helpIcon.Paint+=delegate(object sender,PaintEventArgs e){
 Color c=helpIcon.ClientRectangle.Contains(helpIcon.PointToClient(Cursor.Position))?mint:muted;
 e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(Pen p=new Pen(c,1.6f))e.Graphics.DrawEllipse(p,4,4,20,20);
 using(Font f=new Font("Segoe UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
 TextRenderer.DrawText(e.Graphics,"?",f,helpIcon.ClientRectangle,c,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);
 };
 helpIcon.MouseEnter+=delegate{helpIcon.Invalidate();};
 helpIcon.MouseLeave+=delegate{helpIcon.Invalidate();};
 Controls.Add(helpIcon);Disposed+=delegate{guide.Dispose();};
 }
 void updateHelp(){
 using(Font f=new Font("Microsoft YaHei UI",24,FontStyle.Bold,GraphicsUnit.Pixel))
 helpIcon.Left=212+TextRenderer.MeasureText(m==6?"微动双击与滚轮":modes[m],f,Size.Empty,TextFormatFlags.NoPadding).Width;
 helpIcon.AccessibleName=modes[m]+" 使用说明";guide.ToolTipTitle=modes[m];
 string body=m==11?"打开数据中心筛选与回放 5.0 测试。旧版文字记录仍在下方。":m==12?"对比两版固件在同一台电脑上的移动事件稳定性。\n输入版本名，按 F5 快速画圈，三轮后手动切换固件。\n比较各项中位数。P99 表示 99% 的间隔不超过这个值。\n长间隔不能证明丢包，程序不读取或刷写固件。":helpText[m];
 if(m==6)body="在鼠标线稿上单击或滚动，直接查看对应按键和上下滚动反馈。\n疑似双击按相邻两次按下计算，短重按按释放后 40 ms 内再次按下计算。\n长按检测时按住按键直至 F5。定时检测会重置面板，结束时保存本轮报告。";
 if(m==1&&!autoDist.Checked)body="用直尺测实际 DPI，并对比标称值。\n按 F5 沿直尺移动设定距离，到达终点再按 F5。\n正偏差表示实测偏高，负偏差表示偏低。";
 guide.SetToolTip(helpIcon,body);
 }
}
