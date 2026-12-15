using PenShell;
public partial class Board{
 static readonly BrushInfo[] allBrushes=[new("round","Round","round",false),new("airbrush","Airbrush","airbrush",false),new("pencil","Pencil","pencil",false),new("eraser","Eraser","eraser",true)];
 readonly Dictionary<string,HashSet<string>> promoted=new();
 bool altPick,picking;
 long sprayTime;
 void PrepareTools(){
  if(!Full)return;
  presets["airbrush"]=new(){Tip=Tip.Airbrush,Size=90,FlowMode=true,Flow=.15,Hardness=.05};
  presets["pencil"]=new(){Tip=Tip.Pencil,Size=25};
  foreach(var id in presets.Keys){
   var paths=promoted[id]=["brush.size","brush.opacity"];

   if(id=="airbrush")paths.Add("brush.spray");
  }
 }
 void LoadChoices(){
  if(!Full||shell==null)return;
  foreach(var id in presets.Keys){
   var saved=shell.Prefs.Get("pins."+id,promoted[id].ToArray());
   if(saved!=null)promoted[id]=new(saved);
  }
  #if FAULTS
  if(Faults.Is("forget favorites"))return;
#endif
  var slots=shell.Prefs.Get("favorites",favorites);
  if(slots?.Length==8&&slots.All(x=>x==null||Hex.Valid(x)))favorites=slots;
 }
 bool ArtistValue(string path,object? value){
  switch(path){
   case "brush.promoted":
    var (name,on)=((string,bool))value!;
#if FAULTS
  if(Faults.Is("pin toggle ignored"))return true;
#endif

    if(on)promoted[current].Add(name);else promoted[current].Remove(name);
    shell?.Prefs.Set("pins."+current,promoted[current].ToArray());break;
   case "brush.paintOrErase":presets[current].Erase=current=="eraser"||value?.ToString()=="erase";break;
   case "brush.edge":presets[current].Edge=double.Parse((string)value!,System.Globalization.CultureInfo.InvariantCulture);break;
   case "color.favorites":favorites=((string?[])value!).ToArray();shell?.Prefs.Set("favorites",favorites);shell?.Changed("color");return true;
   default:return false;
  }
  updatePreview?.Invoke();shell?.Changed("brush","settings","status");return true;
 }
 bool ArtistCommand(string id){
  switch(id){
   case "tool.eyedropper":Cancel();tool="eyedropper";shell?.Changed("tool","status");return true;
   case "color.swap":
#if FAULTS
  if(Faults.Is("swap replaces the background"))return true;
#endif
  (fg,bg)=(bg,fg);shell?.Changed("color","status");return true;
   default:return false;
  }
 }
 static string ToHex(uint c)=>$"#{c&255:x2}{(c>>8)&255:x2}{(c>>16)&255:x2}";
 bool Pick(Sample s){
  if(s.Phase==Contact.Down)picking=Full&&(altPick||tool=="eyedropper"||(s.Buttons&1)!=0);
  #if FAULTS
  if(Faults.Is("Alt does not pick a color"))return false;
  if(Faults.Is("eyedropper reads paper only"))if(picking){fg=ToHex(Doc.Paper);return true;}
#endif
  if(!picking)return false;
  if(s.Phase is Contact.Up or Contact.Cancel){picking=false;return true;}
  if(s.X>=0&&s.Y>=0&&s.X<W&&s.Y<H){
   fg=ToHex(Doc.ColorAt((int)s.X,(int)s.Y));shell?.Changed("color","status");
  }
  return true;
 }
 void Spray(){
  if(!route.Active||skip||picking||!stroke.Spraying)return;
  long now=Stopwatch.GetTimestamp();stroke.Advance(Stopwatch.GetElapsedTime(sprayTime,now).TotalSeconds);sprayTime=now;
 }
}
