using namespace System.Drawing
using namespace System.Drawing.Drawing2D
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$names=(((Get-Content 'Assets/Scripts/Products/ProductData.cs' -Encoding utf8 -Raw) -split 'Names="')[1] -split '"')[0].Split('|')
if($names.Count -ne 113){throw 'Catalog changed'}
$art=[Bitmap]::new(4096,4096)
$g=[Graphics]::FromImage($art)
$g.SmoothingMode="AntiAlias"
$g.TextRenderingHint="AntiAliasGridFit"
$mid=[StringFormat]::new()
$mid.Alignment='Center'
$mid.LineAlignment='Center'
function New-Ink([string]$hex){
 [SolidBrush]::new([ColorTranslator]::FromHtml('#'+$hex))
}
$ivory=New-Ink 'fff2ce'
$gold=New-Ink 'ffba3f'
$dark=New-Ink '152a35'
$leaf=New-Ink '649539'
$red=New-Ink 'b82c28'
$shade=New-Ink '462d22'
$shine=[SolidBrush]::new([Color]::FromArgb(34,255,255,210))
function Add-Lettering($value,$y,$height,$face,$ink,$width=212) {
 $font=[Font]::new($face,[single]$height,[FontStyle]::Bold,[GraphicsUnit]::Pixel)
 $ratio=[Math]::Min(1.0,$width/$g.MeasureString($value,$font).Width)
 $old=$g.Save()
 $g.TranslateTransform(128,$y)
 $g.ScaleTransform($ratio,1)
 $g.DrawString($value,$font,$ink,[PointF]::new(0,0),$mid)
 $g.Restore($old)
 $font.Dispose()
}
$swatches='176e8f c24f23 a21925 134459 713820 912d48 4a761e aa2b48 c45525 29814e 202d4d 30648f 962f27 348259 9c6021 432922 744321 975033 35363a 2d5331 672825 34252e 66321e'.Split()
$palette='1b677e b74224 723229 b5262a 3e7041 793565 254164 106654 d46a22 ab263b 3f5277'.Split()
for($i=0;$i -lt 113;$i++){
 $g.ResetTransform()
 $g.TranslateTransform(256*($i%16),512*[Math]::Floor($i/16))
 $g.SetClip([Rectangle]::new(0,0,256,512))
 $color=if($i -lt 23){$swatches[$i]}else{$palette[($i*7)%11]}
 $ink=New-Ink $color
 $bg=[LinearGradientBrush]::new([Point]::new(0,0),[Point]::new(132,512),$ink.Color,[Color]::FromArgb(16,26,38))
 $g.FillRectangle($bg,0,0,256,512)
 $g.FillRectangle($ink,0,89,256,324)
 for($l=-9;$l -lt 11;$l++){
  $g.FillPolygon($shine,[Point[]]@([Point]::new(128,273),[Point]::new(($l*52),0),[Point]::new(($l*52+31),0)))
 }
 $g.FillRectangle($gold,0,19,256,5)
 $g.FillRectangle($gold,0,486,256,5)
 Add-Lettering ('M 7    /    NO.  '+($i+1).ToString('000')) 49 17 'Arial' $ivory
 $brand=if($i -eq 2){'Night Cola'}elseif($i -eq 10){'Moon Energy'}elseif($i -lt 6){'Blue River'}elseif($i -lt 10){'Fresh Valley'}elseif($i -lt 15){'Lake Side'}elseif($i -lt 23){'Dark Mountain'}elseif($i -lt 26){'Crunchy'}elseif($i -lt 40){'Mill House'}elseif($i -in 42,43,46,103,104){'Port Seven'}elseif($i -lt 60){'Fresh Valley'}elseif($i -lt 70){'Sugar Star'}elseif($i -lt 80){'Crunchy'}elseif($i -lt 82){'Tails'}elseif($i -lt 90){'Daily Care'}elseif($i -lt 99){'Happy Milk'}elseif($i -lt 105){'West Farm'}else{'North Ice'}
 $parts=$brand.Split(' ')
 $face=if($i -in 2,10 -or $i -ge 60 -and $i -lt 80){'Impact'}elseif($i%2 -eq 1){'Georgia'}else{'Arial Black'}
 $g.FillEllipse($dark,13,74,230,151)
 $g.FillEllipse($ivory,12,68,230,151)
 if($parts.Count -gt 1){
  Add-Lettering $parts[0] 115 56 $face $ink 184
  Add-Lettering $parts[1].ToUpper() 168 48 'Impact' $dark 181
 }else{Add-Lettering $brand 144 64 $face $ink 199}
 $g.FillEllipse($gold,74,232,108,108)
 $g.FillEllipse($ivory,80,238,96,96)
 if($i -in 2,10){
  $g.FillEllipse($ink,91,249,74,74)
  $g.FillEllipse($ivory,113,244,56,56)
  Add-Lettering '*' 294 55 'Georgia' $gold 49
 }elseif($i -lt 15 -or $i -in 44,45,48,49,50,51,53,54,112){
  $g.FillEllipse($red,98,271,59,48)
  $g.FillEllipse($leaf,128,250,27,19)
  $g.FillEllipse($ivory,107,279,9,13)
 }elseif($i -lt 23){
  $g.FillEllipse($shade,137,271,34,32)
  $g.FillEllipse($ivory,144,277,19,19)
  $g.FillPie($shade,94,248,62,64,0,180)
  $g.FillEllipse($shade,96,304,67,6)
  foreach($u in 111,122,133){$g.FillEllipse($ink,$u,252,4,19)}
 }elseif($i -lt 42 -or $i -in 78,79){
  $g.FillRectangle($shade,126,262,4,61)
  foreach($u in 263,278,293){
   $g.FillEllipse($ink,106,$u,19,13)
   $g.FillEllipse($ink,131,$u,19,13)
  }
  $g.FillEllipse($ink,121,251,14,16)
 }elseif($i -in 42,43,46,103,104){
  $g.FillEllipse($ink,100,269,51,32)
  $g.FillPie($ink,139,265,24,39,90,180)
  $g.FillEllipse($ivory,110,278,7,7)
 }elseif($i -ge 60 -and $i -lt 78){
  $g.FillEllipse($gold,95,253,66,66)
  foreach($q in 0..7){$g.FillEllipse($shade,(105+($q*17)%40),(268+($q*7)%34),8,8)}
 }else{
  $g.FillEllipse($ink,98,255,60,60)
  Add-Lettering '7' 285 49 'Impact' $ivory
 }
 $g.FillRectangle($ivory,0,351,256,62)
 Add-Lettering $names[$i].ToUpper() 382 35 'Arial' $dark
 Add-Lettering ('NET WT   '+(130+90*($i%10))+' g') 439 21 'Arial' $ivory
 Add-Lettering ('4607000000'+$i.ToString('000')) 466 15 'Consolas' $ivory
 $g.ResetClip()
 $ink.Dispose()
 $bg.Dispose()
}
$art.Save((Join-Path $PWD 'Assets/Resources/Merch.png'),[Imaging.ImageFormat]::Png)
$art.Dispose()
$g.Dispose()
