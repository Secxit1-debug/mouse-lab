using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
partial class Lab{
 partial class Sens{
 partial class ScopeWindow{
 bool apex{get{return game==3;}}
 Label mdvTitle,totalTitle;
 ComboBox sight;
 string[] regularLabels,regularZoom;
 static readonly int[] optics={1,2,3,4,6,8,10};
 // Community approximation in horizontal 4:3 FOV space. A manual scope FOV takes precedence.
 static double apexFov(ViewSpec hipView,int optic,bool iron){
 double baseAngle=optic==1?(iron?55:60):optic==6?13.3125:optic==10?8.01:360*Math.Atan(Math.Tan(35*Math.PI/180)/optic)/Math.PI;
 double tan43=hipView.tangent*4/3/hipView.aspect;
 return 360*Math.Atan(Math.Tan(Math.Atan(tan43)*baseAngle/70)*hipView.aspect*.75)/Math.PI;
 }
 void setOptics(){
 if(regularLabels==null){regularLabels=labels;regularZoom=zoom;}
 labels=apex?new[]{"1× / 机瞄","2×","3×","4×","6×","8×","10×"}:regularLabels;
 zoom=apex?optics.Select(x=>x.ToString()).ToArray():regularZoom;
 mdvTitle.Text=apex?"1 倍档视野参考":"MDV 系数";
 coefficient.Visible=global.Visible=totalTitle.Visible=!apex;sight.Visible=apex;
 grid.Columns[0].ReadOnly=grid.Columns[1].ReadOnly=apex;
 grid.Columns[1].HeaderText=apex?"有效倍率":"实际倍率";
 grid.Columns[1].ToolTipText=apex?"按焦距算出的有效倍率，可能不同于镜身标称。":"填实际放大倍率。";
 grid.Columns[2].DefaultCellStyle.NullValue="";
 grid.Columns[0].DefaultCellStyle.BackColor=grid.Columns[1].DefaultCellStyle.BackColor=apex?Look.card:Look.raised;
 }
 void showApexHelp(){
 using(var w=Look.report("Apex 英雄","PC 鼠标  /  单独设置每个瞄具",
 "在游戏内启用按瞄具独立设置，使用各档系数。此页不叠加全局 ADS 倍率。先在视野与分辨率中核对 Apex 滑条或实际视野。\n\n1 倍镜与机瞄共用一档。按常用枪械切换参考视野，切换时会清除本档手动视野和实测距离。变倍镜按当前倍率用对应行。\n\n默认按焦距比例估算，所以匹配准星中心时多个倍率可能同为 1。想沿用当前 1 倍镜的手感，请填写 1 倍档当前系数，再选它作基准。等距转身可能需要超出游戏范围的系数。\n\n水平 FOV 列的灰字是估算值。填入实际开镜水平角可覆盖，清空恢复。完全开镜后，记录水平转动的角度和鼠标移动厘米数，填在同一行。实测优先于焦距估算。切换武器、技能视野或移动状态后请重新核对。\n\n复制结果后按游戏支持的范围和步长手动填写，最后在训练场复核。"))w.ShowDialog(this);}
 }
 }
}
