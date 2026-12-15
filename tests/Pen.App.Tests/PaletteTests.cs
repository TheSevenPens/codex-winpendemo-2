using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Headless.XUnit;
using PenShell.Conformance;
using PenShell;

public class PaletteTests {
 static Opened Open()=>Opened.Open(()=>new Board("2B"));
 [AvaloniaFact]public void K3(){
  var o=Open();
  try{
   var field=o.All<TextBox>().Single(x=>AutomationProperties.GetName(x)=="Hex color");
   void Verify(string value,string expected,Key key=Key.Enter){
    field.Focus();field.Text=value;o.Key(key);
    Assert.Equal(expected,o.App.Snapshot().Color!.Fg);
   }
   Verify("#AbC","#aabbcc");Verify("#f0","#aabbcc");Verify("#12345","#aabbcc");
   Verify("0fface","#0fface");Verify("#1c3","#11cc33",Key.Tab);
  }finally{o.Window.Close();}
 }
 [AvaloniaFact]public void K4(){
  var o=Open();
  try{
   var w=o.All<HueTriangle>().Single();
   var mid=w.TranslatePoint(w.Bounds.Center-w.Bounds.Position,o.Window)!.Value;
   var r=w.Bounds.Width/2;
   Assert.Equal(w.Bounds.Width,w.Bounds.Height,3);
   Point At(double deg,double radius)=>mid+new Point(radius*Math.Cos(deg*Math.PI/180),radius*Math.Sin(deg*Math.PI/180));
   var s=w.Sat;var v=w.Val;
   foreach(var (angle,expected) in new[]{(-150,0),(-90,60),(90,240)}){
    o.Tap(At(angle,r-8));
    Assert.True(Math.Abs((w.Hue-expected+540)%360-180)<1,$"angle={angle} hue={w.Hue} expected={expected} mid={mid} r={r} transform={w.RenderTransform} hit={o.Window.InputHitTest(At(angle,r-8))}");
    Assert.Equal(s,w.Sat,4);Assert.Equal(v,w.Val,4);
   }
   o.Drag(At(-90,r-7),At(-150,6));Assert.Equal(s,w.Sat,4);Assert.Equal(v,w.Val,4);
   foreach(var (angle,expected) in new[]{(-150,"#ff0000"),(-30,"#ffffff"),(90,"#000000")}){
    o.Drag(mid,At(angle,r+15));Assert.Equal(expected,o.App.Snapshot().Color!.Fg);
   }
   Assert.Equal(0,((Board)o.App).Doc.Depth);
  }finally{o.Window.Close();}
 }
 [AvaloniaFact]public void K5(){
  var o=Open();
  try{
   var items=o.All<Border>().Where(b=>AutomationProperties.GetName(b)=="Empty favorite").ToList();
   Assert.Equal(8,items.Count);
   var b=(Board)o.App;
   string? Slot(int i)=>b.Snapshot().Color!.Favorites[i];
   void Color(string hex){b.SetValue("color.fg",hex,Phase.End);o.Settle();}
   Color("#ff0000");o.Tap(items[0]);Assert.Equal("#ff0000",Slot(0));
   Color("#00ff00");o.Tap(items[1]);o.Tap(items[0]);Assert.Equal("#ff0000",b.Snapshot().Color!.Fg);
   o.Drag(o.RectOf(items[1]).Center,o.RectOf(items[0]).Center);
   Assert.Equal("#00ff00",Slot(0));Assert.Equal("#ff0000",Slot(1));
   void Menu(string action){
    o.Tap(o.RectOf(items[0]).Center,MouseButton.Right);o.Settle();
    o.Tap(o.All<Button>(o.Shell.SurfaceLayer).Single(x=>x.Content as string==action));o.Settle();
   }
   Menu("Replace");Assert.Equal("#ff0000",Slot(0));Menu("Clear");Assert.Null(Slot(0));
   Assert.Equal(0,b.Doc.Depth);
  }finally{o.Window.Close();}
 }
 [AvaloniaFact]public void Reload(){
  var path=Path.Combine(AppContext.BaseDirectory,Guid.NewGuid()+".json");
  Board New(){
   var board=new Board("2B");
   _=new ShellView(board,new ShellOptions{Stage="2B",Prefs=new Prefs(path)});
   return board;
  }
  try{
   var a=New();var colors=new string?[8];colors[6]="#7d4682";
   a.SetValue("color.favorites",colors,Phase.End);
   a.SetValue("brush.promoted",("brush.hardness",true),Phase.End);
   a.SetValue("brush.promoted",("brush.opacity",false),Phase.End);
   var b=New();Assert.Equal(colors,b.Snapshot().Color!.Favorites);
   var paths=b.Snapshot().Settings!.Where(x=>x.Promoted).Select(x=>x.Path);
   Assert.Contains("brush.hardness",paths);Assert.DoesNotContain("brush.opacity",paths);
   File.WriteAllText(path,"{broken");Assert.All(New().Snapshot().Color!.Favorites,Assert.Null);
  }finally{File.Delete(path);}
 }
}

