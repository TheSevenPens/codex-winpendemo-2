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
  Revision=Doc.Revision;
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
   skip=!Doc.Selected.Visible||Doc.Selected.Locked;
   if(skip){shell?.Notice(Doc.Selected.Locked?"Layer is locked":"Layer is hidden",Doc.Current);return;}
   if(s.Eraser){borrowed=stroke.Settings;stroke.Settings=presets["eraser"];}
   stroke.Settings.AlphaLock=Doc.Selected.AlphaLocked;
   stroke.Settings.Color=ParseHex(fg);
  }
  if(skip)return;
  stroke.Push(s);
  if(s.Phase is Contact.Cancel or Contact.Up){
   if(borrowed!=null){stroke.Settings=borrowed;borrowed=null;}
   Revision=Doc.Revision;shell?.Changed("layers","commands","status","documents");
  }
 }
 static uint ParseHex(string hex){
  var val=Convert.ToUInt32(hex.TrimStart('#'),16);return 0xff000000u|(val&255)<<16|(val&65280)|(val>>16&255);
 }
 Snapshot WithDocument(Snapshot s)=>s with{
  Documents=[new(Manager.Front.Id,"Untitled",Doc.Dirty)],CurrentDocumentId=Manager.Front.Id,
  CurrentLayerId=Doc.Current,Layers=Doc.Layers.AsEnumerable().Reverse().Select(l=>new LayerInfo(l.Id,"paint",l.Name,l.Visible,l.Locked,l.AlphaLocked,l.Opacity,"normal",l.Changed)).ToArray(),
  Status=[$"{Camera.Zoom:P0}",$"{Camera.Angle}°{(Camera.MirrorX?" H":"")}{(Camera.MirrorY?" V":"")}",$"{current} {stroke.Size:0} {(stroke.Settings.Erase?"erase":fg)}",Doc.Selected.Name,$"Undo {Doc.Bytes/1048576d:F1} MiB"],
  Revision=Doc.Revision
 };
 bool LayerAction(string id){
  if(!Painter||!(id.StartsWith("layer.")||id.StartsWith("edit.")))return false;
  Cancel();Doc.CancelPreview();
  switch(id){
   case "layer.new":Doc.Add();break;
   case "layer.delete":Doc.Delete();break;
   case "edit.undo":Doc.Undo();break;
   case "edit.redo":Doc.Redo();break;
   default:return false;
  }
  Rebind();return true;
 }
 bool LayerSetting(string path,object? value,Phase phase){
  if(!Painter||!path.StartsWith("layer."))return false;
  Cancel();
  if(path!="layer.opacity")Doc.CancelPreview();
  switch(path){
   case "layer.current":Doc.Current=(string)value!;break;
   case "layer.visible":
    var l=Doc.Layers.FirstOrDefault(l=>l.Id==value?.ToString());if(l!=null)Doc.Change(()=>l.Visible=!l.Visible);break;
   case "layer.opacity":Doc.PreviewOpacity(Convert.ToDouble(value),phase==Phase.End);break;
   default:return false;
  }
  Rebind();return true;
 }
}


