using PenShell;
public partial class Board{
 public Workspace Manager{get;}=new();
 public Document Doc=>Manager.Front.Document;
 public void NewDocument(int width,int height){
  Cancel(true);var item=Manager.New(width,height);ShowDocument(item.Id);
 }
 public void ShowDocument(string id){
  Cancel(true);Manager.Show(id);
  Camera=Manager.Front.View;W=Doc.Width;H=Doc.Height;
  tiles.Dispose();tiles=new();Doc.Refresh();Rebind();
  shell?.Changed("all");
 }
 void Rebind(){
  page=Doc.Selected.Pixels;
  if(strokePage!=page){
   strokePage=page;stroke=new(page){Commit=Doc.Commit,Settings=presets[current]};
  }
  Revision=Manager.Documents.Sum(item=>item.Document.Revision);
  shell?.Changed("documents","layers","commands","status");
  if(Win!=null)Present(Stopwatch.GetTimestamp());
 }
 Surface? strokePage;
 bool skip;
 BrushSettings? borrowed;
 void Paint(Sample s){
  if(Pick(s))return;
  if(s.Phase==Contact.Down){
   sprayTime=Stopwatch.GetTimestamp();
   if(held!=null)drewWhileHeld=true;
   skip=Doc.Selected.AlphaLocked&&(s.Eraser||stroke.Settings.Erase);
   if(skip){shell?.Notice("Alpha is locked",Doc.Current);return;}

#if FAULTS
  if(Faults.Is("ignore layer lock"))Doc.Selected.Locked=false;
#endif
  skip=!Doc.Selected.Visible||Doc.Selected.Locked;
   if(skip){shell?.Notice(Doc.Selected.Locked?"Layer is locked":"Layer is hidden",Doc.Current);return;}
   if(s.Eraser){borrowed=stroke.Settings;stroke.Settings=presets["eraser"];}
   stroke.Settings.AlphaLock=Doc.Selected.AlphaLocked;

#if FAULTS
  if(Faults.Is("ignore alpha lock"))stroke.Settings.AlphaLock=false;
#endif
  stroke.Settings.Color=ParseHex(fg);
#if FAULTS
  if(Faults.Is("stroke changes favorites"))favorites[0]=fg;
#endif

  }
  if(skip)return;
  stroke.Push(s);
  if(s.Phase is Contact.Cancel or Contact.Up){

#if FAULTS
  if(Faults.Is("the eraser end switches to the eraser brush for good"))borrowed=null;
#endif
  if(borrowed!=null){stroke.Settings=borrowed;borrowed=null;}
   Revision=Manager.Documents.Sum(item=>item.Document.Revision);
   if(s.Phase==Contact.Up){
#if FAULTS
  if(Faults.Is("stale layer thumbnail"))return;
#endif
  UpdateThumbnail();shell?.Changed("status");}
  }
 }
 static uint ParseHex(string hex){
  var val=Convert.ToUInt32(hex.TrimStart('#'),16);return 0xff000000u|(val&255)<<16|(val&65280)|(val>>16&255);
 }
 Snapshot WithDocument(Snapshot s)=>s with{
  Paper=new(ToHex(Doc.Paper),Doc.PaperVisible),
  Documents=[new(Manager.Front.Id,"Untitled",Doc.Dirty)],CurrentDocumentId=Manager.Front.Id,
  CurrentLayerId=Doc.Current,Layers=Doc.Layers.AsEnumerable().Reverse().Select(l=>new LayerInfo(l.Id,"paint",l.Name,l.Visible,l.Locked,l.AlphaLocked,l.Opacity,"normal",l.Changed)).ToArray(),
  Status=[$"{Camera.Zoom:P0}",$"{Camera.Angle}°{(Camera.MirrorX?" H":"")}{(Camera.MirrorY?" V":"")}",$"{current} {stroke.Size:0} {(stroke.Settings.Erase?"erase":fg)}",Doc.Selected.Name,$"Undo {Doc.Bytes/1048576d:F1} MiB",PainterInput],
  Revision=Manager.Documents.Sum(item=>item.Document.Revision)
 };
 bool LayerAction(string id){
  if(!Painter||!(id.StartsWith("layer.")||id.StartsWith("edit.")))return false;
  Cancel();Doc.CancelPreview();
  switch(id){
   case "layer.duplicate":Doc.Duplicate();break;
   case "edit.clear":case "layer.clear":
    if(!Doc.Clear())shell?.Notice(Doc.Selected.Locked?"Layer is locked":Doc.Selected.AlphaLocked?"Alpha is locked":"Layer is hidden",Doc.Current);
    break;
   case "layer.toggleLock":Doc.Change(()=>Doc.Selected.Locked=!Doc.Selected.Locked);break;
   case "layer.toggleVisible":Doc.Change(()=>Doc.Selected.Visible=!Doc.Selected.Visible);break;
   case "layer.alphaLock":Doc.Change(()=>Doc.Selected.AlphaLocked=!Doc.Selected.AlphaLocked);break;
   case "layer.new":Doc.Add();break;
   case "layer.delete":Doc.Delete();break;
   case "edit.undo":case "edit.redo":
    if(!(id=="edit.undo"?Doc.Undo():Doc.Redo())&&Doc.LastError is {} error)shell?.Notice(error);
    break;

   default:return false;
  }
  Rebind();return true;
 }
 bool LayerSetting(string path,object? value,Phase phase){
  if(!Painter||(!path.StartsWith("layer.")&&path!="paper.color"))return false;
  Cancel();
  if(path!="layer.opacity")Doc.CancelPreview();
  switch(path){
   case "layer.current":Doc.Current=(string)value!;break;
   case "paper.color":Doc.Change(()=>Doc.Paper=ParseHex((string)value!));break;
   case "layer.name":
    var (uid,name)=((string,string))value!;Doc.Change(()=>Doc.Layers.Single(x=>x.Id==uid).Name=name);break;
   case "layer.move":
    var (source,target,above)=((string,string,bool))value!;Doc.Move(source,target,above);break;
   case "layer.locked":case "layer.alphaLocked":
    var a=Doc.Layers.Single(x=>x.Id==value?.ToString());
    if(path=="layer.locked")Doc.Change(()=>a.Locked=!a.Locked);else Doc.Change(()=>a.AlphaLocked=!a.AlphaLocked);break;
   case "layer.visible":
    if(value?.ToString()=="paper"){Doc.Change(()=>Doc.PaperVisible=!Doc.PaperVisible);break;}
    var l=Doc.Layers.FirstOrDefault(l=>l.Id==value?.ToString());if(l!=null)Doc.Change(()=>l.Visible=!l.Visible);break;
   case "layer.opacity":Doc.PreviewOpacity(Convert.ToDouble(value),phase==Phase.End);break;
   default:return false;
  }
  Rebind();return true;
 }
}
