using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using PenShell;
using PenShell.Conformance;
using Ink;
using System.Runtime.InteropServices;

public class Interactive{
 static void With(Action<Opened,Board> test){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   var b=(Board)o.App;b.NewDocument(301,301);b.Camera=new View{X=50,Y=50};o.Settle();test(o,b);
  }finally{o.Window.Close();}
 }
 static void Input(Board b,int x,int y,double pressure,bool eraser=false,string source="pen"){
  var p=b.Camera.Screen(x,y);
  b.Feed(new(p.X,p.Y,pressure,0,Eraser:eraser,Pointer:source),default);
 }
 static void Tap(Board b,int x=150,int y=150,bool eraser=false){
  Input(b,x,y,1,eraser);Input(b,x,y,0,eraser);
 }
 static byte[] Pixels(Bitmap bmp){
  int n=bmp.PixelSize.Width*4;byte[] dst=new byte[n*bmp.PixelSize.Height];
  unsafe{fixed(byte* p=dst)bmp.CopyPixels(new PixelRect(bmp.PixelSize),(nint)p,dst.Length,n);}
  return dst;
 }
 [AvaloniaFact]public void MousePastEdge()=>With((o,b)=>{
  var start=o.RectOf(b).Position;
  o.Window.MouseDown(start+new Point(170,170),MouseButton.Left);
  for(int x=180;x<=420;x+=10)o.Window.MouseMove(start+new Point(x,170),RawInputModifiers.LeftMouseButton);
  o.Window.MouseUp(start+new Point(420,170),MouseButton.Left);
  b.DrainMouse();o.Settle();
  Assert.Equal(1,b.Doc.Depth);Assert.False(b.HasContact);
  Assert.NotEqual(0u,b.CurrentSurface.Pixel(300,120));
  b.Run("edit.undo");Assert.Equal(0u,b.CurrentSurface.Pixel(300,120));
 });
 [AvaloniaFact]public void C2()=>With((o,b)=>{
  byte[] Patch(){
   b.InvalidateVisual();o.Settle();using var shot=o.Frame();var xy=o.RectOf(b).Position+new Point(170,170);
   var data=new byte[60*60*4];
   unsafe{fixed(byte* p=data)shot.CopyPixels(new PixelRect((int)xy.X,(int)xy.Y,60,60),(nint)p,data.Length,240);}
   return data;
  }
  var blank=Patch();Input(b,150,150,0);var outlined=Patch();Assert.False(blank.SequenceEqual(outlined));
  Input(b,-100,150,0);Assert.Equal(blank,Patch());Assert.False(b.Doc.Dirty);
 });
 [AvaloniaFact]public void I4()=>With((o,b)=>{
  var at=o.RectOf(b).Center;o.Tap(at,MouseButton.Right);Assert.Equal(0,b.PendingMouse);
  Input(b,110,110,1,source:"touch");Assert.False(b.HasContact);Assert.All(b.CurrentSurface.Blocks,Assert.Null);
 });
 [AvaloniaFact]public void I5()=>With((o,b)=>{
  Input(b,100,100,1);Input(b,220,200,1,source:"mouse");Input(b,220,200,0,source:"mouse");
  Assert.True(b.HasContact);Assert.Equal(0u,b.CurrentSurface.Pixel(220,200));Input(b,100,100,0);Assert.Equal(1,b.Doc.Depth);
 });
 [AvaloniaFact]public void I6()=>With((o,b)=>{
  var hash=LongSession.Hash(b.Doc);Input(b,75,75,1);Assert.NotEqual(hash,LongSession.Hash(b.Doc));
  b.Cancel(true);Assert.Equal(hash,LongSession.Hash(b.Doc));Tap(b);Assert.Equal(1,b.Doc.Depth);
 });
 [AvaloniaFact]public void I7()=>With((o,b)=>{
  Input(b,75,75,1);b.LoseContact();Assert.False(b.HasContact);
  Assert.Equal(0u,b.CurrentSurface.Pixel(75,75));Tap(b);Assert.Equal(1,b.Doc.Depth);
 });
 [AvaloniaFact]public void I10(){
  var b=new Board("1");var w=new Window{Content=b,Width=450,Height=350};
  try{
   w.Show();b.Win=w;b.Camera=new();Input(b,75,75,1);Assert.True(b.HasContact);
   b.ResetSurface();Input(b,90,100,1);Input(b,95,105,0);Assert.False(b.HasContact);
   Assert.All(b.CurrentSurface.Blocks,Assert.Null);Tap(b);Assert.NotEqual(0u,b.CurrentSurface.Pixel(150,150));
  }finally{w.Close();}
 }
 [AvaloniaFact]public void I11()=>With((o,b)=>{
  Input(b,110,110,0);Assert.True(b.HasOutline);Input(b,-200,110,0);Assert.False(b.HasOutline);
 });
 [AvaloniaFact]public void I12()=>With((o,b)=>{
  Input(b,110,110,0,source:"mouse");Tap(b);Assert.Equal(1,b.Doc.Depth);
 });
 [AvaloniaFact]public void I13(){
  var p=new Surface(256,256);var s=new Stroke(p){Settings=new(){Tip=Tip.Width}};
  foreach(bool eraser in new[]{true,false}){
   int x=eraser?40:100;
   s.Push(new(x,100,1,0,Eraser:eraser,Phase:Contact.Down));s.Push(new(x,100,0,1,Phase:Contact.Up));
   uint color=p.Pixel(x,100);Assert.Equal(eraser,(color&255)>(color>>16&255));
  }
 }
 [AvaloniaFact]public void LM1()=>With((o,b)=>History(o,b,false));
 [AvaloniaFact]public void LM2()=>With((o,b)=>History(o,b,true));
 static void History(Opened o,Board b,bool move){
  var d=b.Doc;var a=d.Current;
  string State(){
   o.Settle(3);var text=LongSession.Hash(d);
   foreach(var l in d.Layers){
    var row=o.All<Border>().Single(x=>x.Classes.Contains("layer-row")&&Equals(x.Tag,l.Id));
    var img=(Bitmap)o.All<Image>(row).Single().Source!;
    var visible=Pixels(img);
    // Compare the visible, cached thumbnail with fresh sampling from this layer.
    using var fresh=b.Thumbnail(l.Id,img.PixelSize.Width,img.PixelSize.Height)!;
    Assert.True(visible.SequenceEqual(Pixels(fresh)),l.Name+" stale thumbnail");
    text+=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(visible));
   }
   return text;
  }
  var log=new List<string>();
  void Step(Action action){log.Add(State());action();}
  Step(()=>Tap(b));
  if(move){
   Step(()=>b.Run("layer.duplicate"));var copy=d.Current;
   Step(()=>b.SetValue("layer.move",(copy,a,false),Phase.End));
   Step(()=>Tap(b,150,150,true));
   Assert.NotEqual(0u,d.Layers.Single(x=>x.Id==a).Pixels.Pixel(150,150));Assert.Equal(0u,d.Selected.Pixels.Pixel(150,150));
  }else{
   Step(()=>b.Run("layer.new"));Step(()=>Tap(b,100,100));Step(()=>b.SetValue("layer.opacity",.4,Phase.End));
   Step(()=>b.SetValue("layer.visible",a,Phase.End));Step(()=>b.Run("layer.delete"));
  }
  log.Add(State());
  for(int i=log.Count-2;i>=0;i--){b.Run("edit.undo");Assert.Equal(log[i],State());}
  for(int i=1;i<log.Count;i++){b.Run("edit.redo");Assert.Equal(log[i],State());}
 }
 [AvaloniaFact]public void LM3()=>With((o,b)=>{
  Tap(b);foreach(var command in new[]{"layer.locked","layer.visible"}){
   b.SetValue(command,b.Doc.Current,Phase.End);var state=LongSession.Hash(b.Doc);var depth=b.Doc.Depth;
   Tap(b);Tap(b,150,150,true);b.Run("edit.clear");o.Settle();
   Assert.Equal(depth,b.Doc.Depth);Assert.Equal(state,LongSession.Hash(b.Doc));
   Assert.Contains(o.All<TextBlock>(),x=>x.Text?.Contains(command.EndsWith("locked")?"locked":"hidden")==true);
   b.SetValue(command,b.Doc.Current,Phase.End);
  }
 });
 [AvaloniaFact]public void LM4()=>With((o,b)=>{
  var p=b.CurrentSurface;var block=p.Edit(2+2*p.Cols);int idx=22*64+22;
  block[idx]=0x80000080;block[idx+1]=0xff0000ff;b.Doc.Commit();
  b.SetValue("layer.alphaLocked",b.Doc.Current,Phase.End);b.SetValue("color.fg","#00ff00",Phase.End);
  Tap(b);Assert.Equal(0u,p.Pixel(149,150));Assert.Equal(0x80008000u,p.Pixel(150,150));Assert.Equal(0xff00ff00u,p.Pixel(151,150));
  var hash=LongSession.Hash(b.Doc);var n=b.Doc.Depth;Tap(b,150,150,true);Assert.Equal(hash,LongSession.Hash(b.Doc));Assert.Equal(n,b.Doc.Depth);
 });
 [AvaloniaFact]public void LP1()=>With((o,b)=>{
  b.SetValue("paper.color","#4783e1",Phase.End);Assert.Equal(0xffe18347u,b.Doc.ColorAt(50,50));
  Tap(b);var c=b.Doc.ColorAt(150,150);
  b.SetValue("layer.visible","paper",Phase.End);Assert.Equal(0u,b.Doc.ColorAt(50,50));Assert.Equal(c,b.Doc.ColorAt(150,150));
  using var shot=o.Frame();var bytes=Pixels(shot);
  var start=o.RectOf(b).Position+new Point(60,60);int i=((int)start.Y*shot.PixelSize.Width+(int)start.X)*4;
  Assert.NotEqual(bytes[i],bytes[i+64]);Assert.Equal(bytes[i],bytes[i+128]);
  b.Run("edit.undo");Assert.Equal(0xffe18347u,b.Doc.ColorAt(50,50));
 });
 [AvaloniaFact]public void K6()=>With((o,b)=>{
  string?[] slots=["#fe2222",null,null,null,null,null,null,null];b.SetValue("color.favorites",slots,Phase.End);
  b.SetValue("color.fg","#f0284c",Phase.End);Tap(b);Assert.Equal(0xff4c28f0u,b.CurrentSurface.Pixel(150,150));
  b.SetValue("color.fg","#eeeeee",Phase.End);Assert.Equal(slots,b.Snapshot().Color!.Favorites);
 });
 [AvaloniaFact]public void K7()=>With((o,b)=>{
  var c=b.Snapshot().Color!;o.Key(Key.X);Assert.Equal(c.Fg,b.Snapshot().Color!.Bg);Assert.Equal(c.Bg,b.Snapshot().Color!.Fg);
  o.Key(Key.X);Assert.Equal(c.Fg,b.Snapshot().Color!.Fg);Assert.Equal(c.Bg,b.Snapshot().Color!.Bg);
 });
 [AvaloniaFact]public void K8()=>With((o,b)=>{
  b.SetValue("color.fg","#ffff00",Phase.End);Tap(b);var hash=LongSession.Hash(b.Doc);
  foreach(var theme in new[]{"Light","Dark","System"}){
   o.Shell.Run("view.theme"+theme);o.Settle();
   b.SetValue("color.fg","#abcdef",Phase.End);b.KeyHeld("tool.eyedropperHeld",true);Tap(b);b.KeyHeld("tool.eyedropperHeld",false);
   Assert.Equal("#ffff00",b.Snapshot().Color!.Fg);Assert.Equal(hash,LongSession.Hash(b.Doc));Assert.Equal(1,b.Doc.Depth);
  }
 });
 [AvaloniaFact]public void DirtyClose()=>With((o,b)=>{
  b.GuardClose();Tap(b);o.Window.Close();o.Window.Close();o.Settle();
  void Press(string text){
   var btn=o.All<Button>().Single(x=>x.Content?.ToString()==text);
   o.Tap(o.RectOf(btn).Center);o.Settle();
  }
  Press("Cancel");Assert.True(o.Window.IsVisible);Assert.True(b.Doc.Dirty);
  o.Window.Close();o.Settle();Press("Discard");Assert.False(o.Window.IsVisible);
 });
 [AvaloniaFact]public void T5()=>With((o,b)=>{
  b.SetValue("brush.low",30,Phase.End);b.SetValue("brush.size",13,Phase.End);Tap(b);
  b.Run("tool.eraser");Assert.Equal(0,b.Snapshot().Settings!.Single(s=>s.Path=="brush.low").Value);
  b.Run("tool.brush");Tap(b,150,150,true);Assert.Equal(0u,b.CurrentSurface.Pixel(150,150));
  Assert.Equal(13,b.Snapshot().Settings![0].Value);Assert.Equal(30,b.Snapshot().Settings!.Single(s=>s.Path=="brush.low").Value);
  Tap(b);Assert.NotEqual(0u,b.CurrentSurface.Pixel(150,150));
 });
 [AvaloniaFact]public void SwitchCancelsPreview()=>With((o,b)=>{
  b.SetValue("brush.size",19,Phase.End);b.SetValue("brush.size",19,Phase.Begin);
  b.SetValue("brush.size",80,Phase.Change);b.Run("tool.eraser");b.SetValue("brush.size",82,Phase.End);
  Assert.Equal(64,b.Snapshot().Settings![0].Value);b.Run("tool.brush");Assert.Equal(19,b.Snapshot().Settings![0].Value);
 });
}
