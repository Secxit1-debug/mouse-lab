Add-Type -AssemblyName System.Drawing
Set-Location $PSScriptRoot
$icons = @{}
$sizes = 16,20,24,32,40,48,64,96,128,256
foreach($s in $sizes){
 $b=[Drawing.Bitmap]::new(1024,1024)
 $g=[Drawing.Graphics]::FromImage($b)
 $g.SmoothingMode='AntiAlias'
 $g.ScaleTransform(4,4)
 $p=[Drawing.Drawing2D.GraphicsPath]::new()
 $p.AddArc(5,5,112,112,180,90)
 $p.AddArc(139,5,112,112,270,90)
 $p.AddArc(139,139,112,112,0,90)
 $p.AddArc(5,139,112,112,90,90)
 $p.CloseFigure()
 $bg=[Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.Rectangle]::new(0,0,256,256),[Drawing.Color]::FromArgb(31,52,76),[Drawing.Color]::FromArgb(7,13,26),60.0)
 $g.FillPath($bg,$p)
 $edge=[Drawing.Pen]::new([Drawing.Color]::FromArgb(60,88,109),3)
 $g.DrawPath($edge,$p)
 foreach($i in 0..2){
 $x=26+49*$i
 $y=93-21*$i
 $t=$x+(192-$y)*0.39
 $points=[Drawing.PointF[]]@([Drawing.PointF]::new($x,192),[Drawing.PointF]::new($t,$y),[Drawing.PointF]::new(($t+37),$y),[Drawing.PointF]::new(($x+37),192))
 $color=[Drawing.ColorTranslator]::FromHtml(@('#38D5C6','#74F9E5','#76AFFF')[$i])
 $brush=[Drawing.SolidBrush]::new($color)
 $g.FillPolygon($brush,$points)
 $brush.Dispose()
 }
 $g.Dispose();$bg.Dispose();$edge.Dispose();$p.Dispose()
 $out=[Drawing.Bitmap]::new($s,$s)
 $g=[Drawing.Graphics]::FromImage($out)
 $g.InterpolationMode='HighQualityBicubic'
 $g.PixelOffsetMode='Half'
 $g.DrawImage($b,0,0,$s,$s)
 $g.Dispose()
 $stream=[IO.MemoryStream]::new()
 $out.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
 $icons[$s]=$stream.ToArray()
 $stream.Dispose();$b.Dispose();$out.Dispose()
}
[IO.File]::WriteAllBytes("$PWD/MouseLab.png",$icons[256])
$w=[IO.BinaryWriter]::new([IO.File]::Create("$PWD/MouseLab.ico"))
try {
 $w.Write([uint16]0);$w.Write([uint16]1);$w.Write([uint16]$sizes.Count)
 $offset=6+16*$sizes.Count
 foreach($s in $sizes){
 $w.Write([byte]($s%256));$w.Write([byte]($s%256));$w.Write([uint16]0)
 $w.Write([uint16]1);$w.Write([uint16]32)
 $w.Write([int]$icons[$s].Length);$w.Write([int]$offset)
 $offset+=$icons[$s].Length
 }
 foreach($s in $sizes){$w.Write([byte[]]$icons[$s])}
}finally{$w.Dispose()}
