using PenShell;
public partial class Board{
 (string path,string brush,BrushSettings before)? edit;
 string? cancelledPath;
 void CancelBrushEdit(){

#if FAULTS
  if(Faults.Is("switch keeps uncommitted brush changes"))return;
#endif
  if(edit is not {} e)return;
  presets[e.brush]=e.before;
  if(current==e.brush)stroke.Settings=e.before;
  cancelledPath=e.path;edit=null;
 }
 bool BeginSetting(string path,Phase phase){
  if(!Painter||!path.StartsWith("brush.")||path is "brush.current" or "brush.promoted")return true;
  if(phase==Phase.Begin){
   CancelBrushEdit();cancelledPath=null;
   edit=(path,current,presets[current].Copy());
  }else if(path==cancelledPath){
   if(phase==Phase.End)cancelledPath=null;
   return false;
  }else if(phase==Phase.End)edit=null;
  return true;
 }
}
