$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing
$folder=Join-Path $PSScriptRoot 'Assets/Helion/Resources'
function Get-HelionInk([string]$s){[Drawing.ColorTranslator]::FromHtml($s)}
foreach($v in 'solar','mono','light','icon','banner','fore','back'){
 $wide=$v -eq 'banner'
 $w=if($wide){1600}else{1024}
 $h=if($wide){480}else{1024}
 $b=[Drawing.Bitmap]::new($w,$h)
 $g=[Drawing.Graphics]::FromImage($b)
 $g.SmoothingMode='AntiAlias'
 $a=if($v -in 'solar','mono'){'#142968'}else{'#71EAFF'}
 $c=if($v -eq 'mono'){$a}else{'#6286FF'}
 if($v -in 'icon','banner','back'){
   $fill=[Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.Rectangle]::new(0,0,$w,$h),(Get-HelionInk '#102563'),(Get-HelionInk '#030616'),60.0)
   $g.FillRectangle($fill,0,0,$w,$h);$fill.Dispose()
 }
 $pen=[Drawing.Pen]::new((Get-HelionInk $a),41)
 $rim=[Drawing.Pen]::new((Get-HelionInk $c),55)
 if($wide){
   $g.DrawString('H E L I O N   AR',[Drawing.Font]::new('Segoe UI',77,[Drawing.FontStyle]::Bold),[Drawing.Brushes]::White,477,117)
   $g.DrawString('S I S T E M A    S O L A R',[Drawing.Font]::new('Segoe UI',26),$pen.Brush,496,289)
   $g.TranslateTransform(256,240);$g.ScaleTransform(.4,.4)
 }else{$g.TranslateTransform(512,512)}
 if($v -eq 'fore'){$g.ScaleTransform(.72,.72)}
 if($v -eq 'icon'){$g.ScaleTransform(.83,.83)}
 if($v -ne 'back'){
   $g.DrawArc($rim,-358,-358,716,716,16,226)
   $g.DrawArc($pen,-358,-358,716,716,259,78)
   $g.FillEllipse($pen.Brush,308,-43,86,86)
   $star=[Drawing.Drawing2D.GraphicsPath]::new()
   $star.AddBezier(0,-305,20,-89,55,-42,254,0)
   $star.AddBezier(254,0,55,42,20,89,0,305)
   $star.AddBezier(0,305,-20,89,-55,42,-254,0)
   $star.AddBezier(-254,0,-55,-42,-20,-89,0,-305)
   $g.FillPath($pen.Brush,$star);$star.Dispose()
 }
 $b.Save("$folder/$v.png",[Drawing.Imaging.ImageFormat]::Png)
 $g.Dispose();$b.Dispose();$pen.Dispose();$rim.Dispose()
 if($v -in 'solar','mono','light'){
 "<svg xmlns='http://www.w3.org/2000/svg' viewBox='-512 -512 1024 1024'><circle r='358' fill='none' stroke='$c' stroke-width='55' stroke-dasharray='1412 840' transform='rotate(16)'/><circle r='358' fill='none' stroke='$a' stroke-width='41' stroke-dasharray='488 1800' transform='rotate(259)'/><circle cx='351' r='43' fill='$a'/><path fill='$a' d='M0 -305 C20 -89 55 -42 254 0 C55 42 20 89 0 305 C-20 89 -55 42 -254 0 C-55 -42 -20 -89 0 -305'/></svg>"|Set-Content "$PSScriptRoot/$v.svg"
 }
}