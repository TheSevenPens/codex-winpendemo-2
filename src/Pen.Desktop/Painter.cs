using PenShell;
using Avalonia.Interactivity;
public partial class Board{
 public string Version {get;}
 bool Painter=>Version.StartsWith('2');
 bool Full=>Version=="2B";
 bool panHeld,panning,blocked;
 Point panStart;
 double oldW,oldH;
 string tool="brush",current="round";
 string fg="#1c3566",bg="#ffffff";
 string?[] favorites=new string?[8];
 readonly Dictionary<string,BrushSettings> presets=new(){
  ["round"]=new(){Tip=Tip.Round,Minimum=0},["eraser"]=new(){Tip=Tip.Eraser,Size=64,Erase=true,Minimum=0}
 };
 static readonly BrushInfo[] basic=[new("round","Round","round",false),new("eraser","Eraser","eraser",true)];
 public void AttachCanvas(ICanvasHost h,IShell s){
  shell=s;host=h;LoadChoices();h.Surface.Children.Add(this);
  AttachedToVisualTree+=(_,_)=>{if(Win==null)Win=(Window)TopLevel.GetTopLevel(this)!;};
  h.OnResize(size=>{
   if(Win==null||size.Width<=0)return;

#if FAULTS
  if(Faults.Is("the picture slides when the view changes size")){oldW=size.DeviceWidth;oldH=size.DeviceHeight;}
#endif
  if(oldW==0||!Painter)Fit();
   else Camera.Pan((size.DeviceWidth-oldW)/2,(size.DeviceHeight-oldH)/2);
   oldW=size.DeviceWidth;oldH=size.DeviceHeight;ChangedView();
  });
  if(!Painter)return;
  if(Full&&s is ShellView view){WatchSettings(view);ConnectPalette(view);}
  PointerWheelChanged+=(_,e)=>{
   var p=e.GetPosition(this);Camera.Anchor(p.X*Scale,p.Y*Scale,Camera.Zoom*Math.Pow(1.2,e.Delta.Y));ChangedView();e.Handled=true;
  };
  AddHandler(PointerPressedEvent,(_,e)=>{
   blocked=!h.Owns(e);
   if(!blocked&&e.Pointer.Type==PointerType.Pen)e.Pointer.Capture(this);
   if(!blocked&&(panHeld||e.GetCurrentPoint(this).Properties.IsMiddleButtonPressed)){
    panning=true;panStart=e.GetPosition(this);e.Pointer.Capture(this);e.Handled=true;
   }
  },RoutingStrategies.Tunnel,true);
  PointerMoved+=(_,e)=>{
   if(!panning)return;var pt=e.GetPosition(this);Camera.Pan((pt.X-panStart.X)*Scale,(pt.Y-panStart.Y)*Scale);panStart=pt;ChangedView();e.Handled=true;
  };
  PointerReleased+=(_,e)=>{if(panning){panning=false;e.Pointer.Capture(null);e.Handled=true;}blocked=false;};
 }
 void ChangedView(){InvalidateVisual();shell?.Changed("view","status");}
 public Snapshot Snapshot(){
  var snapshot=new Snapshot{
   Revision=Revision,View=new(Camera.Zoom,Camera.Angle,Camera.MirrorX,Camera.MirrorY),
   Brushes=Version=="1"?testBrushes:Full?allBrushes:Painter?basic:[basic[0]],CurrentBrushId=Version=="1"?stroke.Settings.Tip.ToString():current,
   Settings=Settings(),Tool=tool,Color=new(fg,bg,favorites),PaintOrErase=stroke.Settings.Erase?"erase":"paint",
   DocumentSize=new(W,H),Status=[$"{Camera.Zoom:P0}",$"{Camera.Angle}°",$"{current} {stroke.Size:0.#} px"],
   Layers=[new("1","paint","Layer 1",true,false,false,1,"normal",(int)Revision)],CurrentLayerId="1",Paper=new("#ffffff",true)
  };
  return Painter?WithDocument(snapshot):snapshot;
 }

 public new CommandState IsEnabled(string id,object? args=null){
  if(Painter){
   if(Full&&id is "file.import" or "file.exportOnPaper" or "file.exportTransparent" or "layer.duplicate" or "layer.alphaLock" or "layer.toggleLock" or "layer.toggleVisible")return CommandState.On;
   if(Full&&id is "edit.clear" or "layer.clear")return Doc.Selected.Visible&&!Doc.Selected.Locked&&!Doc.Selected.AlphaLocked?CommandState.On:CommandState.Off(Doc.Selected.Locked?"Layer is locked":Doc.Selected.AlphaLocked?"Alpha is locked":"Layer is hidden");
   bool? enabled=id switch{"color.swap"=>true,"layer.new"=>true,"layer.delete"=>Doc.Layers.Count>1&&!Doc.Selected.Locked,"edit.undo"=>Doc.Depth>0,"edit.redo"=>Doc.CanRedo,_=>(bool?)null};
   if(enabled!=null)return enabled.Value?CommandState.On:CommandState.Off("No available edit");
  }
  if(id.StartsWith("view.")||id.StartsWith("brush.")||id.StartsWith("tool.")||id.StartsWith("help.")||shell?.Handles(id)==true)return CommandState.On;
  return CommandState.Off("Unavailable at this stage");
 }
 public void Run(string id,object? args=null){
  if(Full&&id is "file.import" or "file.exportOnPaper" or "file.exportTransparent"){ImageCommand(id);return;}
  if(Full&&ArtistCommand(id))return;
  if(LayerAction(id))return;
  double x=Win==null?0:PixelWidth*.5,y=Win==null?0:PixelHeight*.5;
  switch(id){
   case "view.fit":Fit();break;
   case "view.actual":Camera.Anchor(x,y,1);break;
   case "view.zoomIn":case "view.zoomOut":Camera.Anchor(x,y,Camera.Next(id=="view.zoomIn"));break;
   case "view.rotateLeft":case "view.rotateRight":Camera.Anchor(x,y,angle:Math.Round(Camera.Angle)+(id=="view.rotateLeft"?-15:15));break;
   case "view.resetRotation":Camera.Anchor(x,y,angle:0);break;
   case "view.mirrorX":case "view.mirrorY":Camera.Anchor(x,y,flipX:id=="view.mirrorX",flipY:id=="view.mirrorY");break;
   case "tool.eraser":Choose("eraser");return;
   case "tool.brush":Choose(previous);return;
   case "brush.larger":case "brush.smaller":

#if FAULTS
  if(Faults.Is("a widget that keeps its own copy of the brush size")){stroke.Size+=1;return;}
#endif
  SetValue("brush.size",Math.Clamp(stroke.Size+(id=="brush.larger"?1:-1)*Math.Max(1,Math.Round(.12*stroke.Size)),1,300),Phase.End);return;
  }
  ChangedView();
 }
 void Choose(string id){
  if(!presets.TryGetValue(id,out var b))return;

#if FAULTS
  if(Faults.Is("one pressure curve shared by every brush"))b.Low=stroke.Settings.Low;
#endif
  Cancel();CancelBrushEdit();if(id!="eraser")previous=id;current=id;tool=id=="eraser"?"eraser":"brush";stroke.Settings=b;
  updatePreview?.Invoke();shell?.Changed("brush","tool","status");
 }
 public void SetValue(string path,object? value,Phase phase){
  if(!BeginSetting(path,phase))return;
  if(Full&&ArtistValue(path,value))return;
  if(LayerSetting(path,value,phase))return;
  double N()=>Convert.ToDouble(value,System.Globalization.CultureInfo.InvariantCulture);
  switch(path){
   case "brush.current":
    if(Version=="1"&&Enum.TryParse<Tip>(value?.ToString(),out var tip))stroke.Settings.Tip=tip;
    else if(Painter)Choose((string)value!);return;
   case "brush.size":stroke.Size=Math.Clamp(N(),1,300);updatePreview?.Invoke();shell?.Changed("settings","status");return;
   case "view.zoom":Camera.Anchor(PixelWidth/2d,PixelHeight/2d,N());ChangedView();return;
   case "view.angle":Camera.Anchor(PixelWidth/2d,PixelHeight/2d,angle:N());ChangedView();return;
   default:if(Painter&&path.StartsWith("brush."))ChangeBrush(path,N());return;
   case "color.fg":fg=(string)value!;shell?.Changed("color");return;
  }
 }
 readonly Modifiers modifiers=new();
 public void KeyHeld(string id,bool down)=>Hold(id,"keyboard",down);
 public void Hold(string id,string source,bool down){

#if FAULTS
  if(Faults.Is("tool logic in the shell: the tablet erases with a tap of its own instead of the interaction model's eraser"))if(id=="tool.eraser"&&source=="button")return;
#endif
  if(!modifiers.Set(id,source,down))return;
  if(id=="tool.eyedropperHeld")altPick=down;
  if(id=="tool.pan")panHeld=down;
  if(id=="tool.eraser")EraserKey(down);
 }

 public string Notes()=>"4000 × 3000 px · 8-bit layers. No layered save. Closing loses work. Touch is ignored. No selections, blend modes or transforms.";
}
