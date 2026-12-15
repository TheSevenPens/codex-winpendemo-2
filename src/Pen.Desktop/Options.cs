using PenShell;
public partial class Board{
 string previous="round";
 string? held;
 bool drewWhileHeld;
 long eraserAt;
 IReadOnlyList<SettingInfo> Settings(){
  var b=stroke.Settings;
  if(!Painter)return [new("brush.size","Size","slider",b.Size,1,300)];
  List<SettingInfo> rows=[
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
  if(!Full)return rows;
  if(current is "round" or "eraser"){
   rows.Add(new("brush.edge","Edge","choice",b.Edge,Options:[new("0","None"),new("0.5","Weak"),new("1","Medium"),new("2","Strong")],ChoiceValue:b.Edge.ToString(System.Globalization.CultureInfo.InvariantCulture)));
   rows.Add(new("brush.hardness","Hardness","slider",b.Hardness*100));
  }
  if(current=="pencil")rows.Add(new("brush.grain","Grain","slider",b.Grain*100));
  if(current=="airbrush"){
   rows.Add(new("brush.flow","Flow","slider",b.Flow*100));
   rows.Add(new("brush.rate","Rate","slider",b.Rate,0,120));
   rows.Add(new("brush.spray","Spray while held still","check",b.Spray?1:0));
  }
  return rows.Select(r=>r with{Promoted=promoted[current].Contains(r.Path)}).ToArray();
 }
 void ChangeBrush(string path,double n){
  var b=presets[current];double frac=n/100;
#if FAULTS
  if(Faults.Is("curve nodes allowed to cross"))if(path=="brush.high"){b.High=frac;return;}
#endif

  switch(path){
   case "brush.hardness":b.Hardness=frac;break;
   case "brush.grain":b.Grain=frac;break;
   case "brush.flow":b.Flow=frac;break;
   case "brush.rate":b.Rate=n;break;
   case "brush.spray":b.Spray=n!=0;break;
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
  updatePreview?.Invoke();shell?.Changed("settings","status");InvalidateVisual();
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
