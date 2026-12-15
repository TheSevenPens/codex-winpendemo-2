using PenShell;
public partial class Board{
 string previous="round";
 string? held;
 bool drewWhileHeld;
 long eraserAt;
 IReadOnlyList<SettingInfo> Settings(){
  var b=stroke.Settings;
  if(!Painter)return [new("brush.size","Size","slider",b.Size,1,300)];
  return [
   new("brush.size","Size","slider",b.Size,1,300),
   new("brush.opacity","Opacity","slider",b.Opacity*100),
   new("brush.low","Start %","slider",b.Low*100,0,99),
   new("brush.high","Full %","slider",b.High*100,1,100),
   new("brush.bend","Bend","slider",b.Bend*100,-100,100),
   new("brush.position","Position","slider",b.PositionSmooth*100,0,95),
   new("brush.pressure","Pressure","slider",b.PressureSmooth*100,0,95),
   new("brush.taper","Taper","slider",b.Taper,0,500),
   new("brush.end","End taper","check",b.EndTaper?1:0),
   new("brush.min","Min width","slider",b.MinWidth,0,30)
  ];
 }
 void ChangeBrush(string path,double n){
  var b=presets[current];double frac=n/100;
  switch(path){
   case "brush.opacity":b.Opacity=frac;break;
   case "brush.low":b.Low=Math.Clamp(frac,0,Math.Max(0,b.High-.01));break;
   case "brush.high":b.High=Math.Clamp(frac,Math.Min(1,b.Low+.01),1);break;
   case "brush.bend":b.Bend=frac;break;
   case "brush.position":b.PositionSmooth=frac;break;
   case "brush.pressure":b.PressureSmooth=frac;break;
   case "brush.taper":b.Taper=n;break;
   case "brush.end":b.EndTaper=n!=0;break;
   case "brush.min":b.MinWidth=n;break;
  }
  shell?.Changed("settings","status");InvalidateVisual();
 }
 void EraserKey(bool down){
  if(down&&held==null){
   held=current;eraserAt=Stopwatch.GetTimestamp();drewWhileHeld=false;
   if(current!="eraser")Choose("eraser");
  }else if(!down&&held!=null){
   var restore=held;held=null;
   if(drewWhileHeld||Stopwatch.GetElapsedTime(eraserAt).TotalMilliseconds>=250){
    if(current!=restore)Choose(restore);
   }else if(restore=="eraser")Choose(previous);
  }
 }
}
