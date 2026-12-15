using Avalonia.Automation;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using PenShell;

public partial class Board {
 // The shell supplies the HSV widget. A visual transform keeps its live hit
 // coordinates and markers in the same frame, including the paper picker.
 static void OrientPicker(Visual root){
  foreach(var wheel in root.GetVisualDescendants().OfType<HueTriangle>()){
   if(wheel.RenderTransform is RotateTransform)continue;
#if FAULTS
   if(Faults.Is("ring has red at noon"))return;
#endif
   wheel.RenderTransformOrigin=RelativePoint.Center;
   wheel.RenderTransform=new RotateTransform(-60);
   void Limit()=>wheel.Clip=new EllipseGeometry(new Rect(wheel.Bounds.Size).Inflate(2));
   wheel.SizeChanged+=(_,_)=>Limit();Limit();
  }
 }
 static void ExpandHex(object? source){
  if(source is not TextBox field||AutomationProperties.GetName(field)!="Hex color")return;
  var raw=field.Text?.Trim();
  if(raw?.StartsWith('#')==true)raw=raw[1..];
#if FAULTS
  if(Faults.Is("short hex ignored"))return;
#endif
  if(raw is {Length:3}&&raw.All(Uri.IsHexDigit))field.Text="#"+string.Concat(raw.Select(c=>new string(c,2)));
 }
 void ConnectPalette(ShellView view){
  view.AttachedToVisualTree+=(_,_)=>Dispatcher.UIThread.Post(()=>OrientPicker(view.LeftDock));
  view.SurfaceLayer.Children.CollectionChanged+=(_,_)=>Dispatcher.UIThread.Post(()=>OrientPicker(view.SurfaceLayer));
  view.AddHandler(KeyDownEvent,(_,e)=>{
   if(e.Key is Key.Enter or Key.Tab)ExpandHex(e.Source);
  },RoutingStrategies.Tunnel,true);
  int Slot(Border slot){
   if(slot.Parent is not Grid grid)return -1;
   var label=AutomationProperties.GetName(slot);
   if(label!="Empty favorite"&&label?.StartsWith("Favorite ")!=true)return -1;
   return grid.Children.IndexOf(slot);
  }
  async Task Menu(int slot){

#if FAULTS
  if(Faults.Is("favorite context actions ignored"))return;
#endif
  var result=await view.Ask("Favorite "+(slot+1),"Use the current foreground color or empty this slot.","Cancel","Replace","Clear");
   if(result is not ("Clear" or "Replace"))return;
   var copy=favorites.ToArray();copy[slot]=result=="Replace"?fg:null;SetValue("color.favorites",copy,Phase.End);
  }
  view.AddHandler(PointerPressedEvent,(_,e)=>{
   ExpandHex(TopLevel.GetTopLevel(view)?.FocusManager?.GetFocusedElement());
   if(e.Source is Border item&&Slot(item) is int k and >=0 and <8&&e.GetCurrentPoint(view).Properties.IsRightButtonPressed){
    e.Handled=true;Dispatcher.UIThread.Post(()=>_=Menu(k));
   }
  },RoutingStrategies.Tunnel);
  view.AddHandler(ContextRequestedEvent,(_,e)=>{
   if(e.Source is Border item&&Slot(item) is int k and >=0 and <8){
    e.Handled=true;if(!view.OpenSurfaceKinds.Contains("dialog"))_=Menu(k);
   }
  },RoutingStrategies.Tunnel);
 }
}
