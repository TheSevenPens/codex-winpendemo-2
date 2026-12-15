using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Automation;
using Avalonia.Media;
using Avalonia.Input;
using Avalonia.Headless;
using PenShell;
using PenShell.Conformance;
public class Workflow{
 [AvaloniaFact]public void K1(){
  var c=new HueTriangle(160);
  for(int r=0;r<=255;r+=15)for(int g=0;g<=255;g+=15)for(int b=0;b<=255;b+=15){
   var value=Color.FromRgb((byte)r,(byte)g,(byte)b);c.SetColor(value);
   Assert.Equal(value,HueTriangle.FromHsv(c.Hue,c.Sat,c.Val));
  }
 }
 [AvaloniaFact]public void K2(){
  var c=new HueTriangle(160);c.SetColor(Color.FromRgb(0,100,200));
  c.SetColor(HueTriangle.FromHsv(c.Hue,0,1));Assert.Equal(210,c.Hue);
  c.SetColor(Colors.Gray);Assert.Equal(210,c.Hue);
  c.SetColor(Colors.Blue);c.SetColor(Colors.Gray);Assert.Equal(240,c.Hue);
  Assert.Equal(Colors.Blue,HueTriangle.FromHsv(c.Hue,1,1));
  Assert.True(Hex.Valid("#ABCdef"));Assert.False(Hex.Valid("#23c0"));
  Assert.Equal(Colors.Red,HueTriangle.FromHsv(0,1,1));
 }
 [Fact]public void K9(){
  double L(double r,double g,double b)=>.210454*Math.Cbrt(.41222*r+.53633*g+.05145*b)+.793618*Math.Cbrt(.2119*r+.6807*g+.1074*b)-.004072*Math.Cbrt(.0883*r+.2817*g+.63*b);
  Assert.True(L(1,1,0)>.95&&L(0,0,1)<.5&&Math.Abs(L(1,1,1)-1)<.001);
 }
 [AvaloniaFact]public void Promoted(){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   var b=(Board)o.App;b.NewDocument(300,300);b.Camera=new();o.Shell.OpenSurface("brushSettings");o.Settle();
   void Eye(string name){o.Tap(o.All<Button>(o.Shell.SurfaceLayer).Single(x=>AutomationProperties.GetName(x)==name));o.Settle();}
   Eye("Show Hardness in the brush panel");Eye("Remove Opacity from the brush panel");
   Slider Get(bool fly)=>o.All<Slider>(fly?(Control)o.Shell.SurfaceLayer:o.Shell.SettingsBox).Single(x=>AutomationProperties.GetName(x)=="Hardness");
   void Check()=>Assert.Equal(["Size","Hardness"],o.All<Slider>(o.Shell.SettingsBox).Select(AutomationProperties.GetName));
   Check();
   uint Dab(int y){
    b.Feed(new(100,y,1,0),default);b.Feed(new(100,y,0,1),default);
    return b.CurrentSurface.Pixel(113,y)>>24;
   }
   var hard=Dab(60);Get(true).Value=20;o.Settle();Assert.Equal(20,Get(false).Value);
   var soft=Dab(120);Assert.True(hard>soft);
   Get(false).Value=90;o.Settle();Assert.Equal(90,Get(true).Value);Assert.True(Dab(180)>soft);
   o.Key(Key.Escape);b.SetValue("brush.current","pencil",Phase.End);o.Settle();
   b.SetValue("brush.current","round",Phase.End);o.Settle();Check();Assert.Equal(90,Get(false).Value);
  }finally{o.Window.Close();}
 }
 [AvaloniaFact]public void K5_Pins(){
  var prefs=new Prefs(null);
  Board Make(){
   var b=new Board("2B");_ = new ShellView(b,new(){Stage="2B",Prefs=prefs});return b;
  }
  var b=Make();var colors=new string?[8];colors[4]="#fabced";
  b.SetValue("color.favorites",colors,Phase.End);b.SetValue("brush.promoted",("brush.hardness",true),Phase.End);
  b.SetValue("brush.promoted",("brush.opacity",false),Phase.End);
  b.SetValue("brush.current","pencil",Phase.End);
  var next=Make();Assert.Equal(colors,next.Snapshot().Color!.Favorites);
  var shown=next.Snapshot().Settings!.Where(s=>s.Promoted).Select(s=>s.Path);
  Assert.Contains("brush.hardness",shown);Assert.DoesNotContain("brush.opacity",shown);
  prefs.Set("favorites",new[]{"broken"});Assert.All(Make().Snapshot().Color!.Favorites,Assert.Null);
 }
 [AvaloniaFact]public void WorkflowHistory(){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   var b=(Board)o.App;b.Fit();
   void Set(string path,object value)=>b.SetValue(path,value,Phase.End);
   void Tap(int x,double pressure){
    var p=b.Camera.Screen(x,1500);b.Feed(new(p.X,p.Y,pressure,0),default);b.Feed(new(p.X,p.Y,0,1),default);
   }
   Set("brush.low",10);Set("brush.high",80);
   Set("brush.current","pencil");Set("brush.low",22);Set("brush.size",42);Tap(1000,1);
   var lower=b.Doc.Selected;Assert.NotEqual(0u,lower.Pixels.Pixel(1000,1500));
   b.Run("layer.new");Set("brush.current","round");
   foreach(var (x,p,width) in new[]{(1100,.05,0),(1200,.45,16),(1300,.8,32)}){
    Tap(x,p);Assert.Equal(width,Enumerable.Range(1470,60).Count(y=>b.Doc.Selected.Pixels.Pixel(x,y)!=0));
   }
   var a=b.Doc.Current;b.Run("layer.duplicate");var copy=b.Doc.Current;
   Set("layer.move",(copy,a,false));Set("brush.current","pencil");Set("brush.paintOrErase","erase");Tap(1300,1);
   b.Run("tool.eraser");b.Run("tool.brush");var snap=b.Snapshot();
   Assert.Equal("pencil",snap.CurrentBrushId);Assert.Equal(42,snap.Settings!.Single(x=>x.Path=="brush.size").Value);
   Assert.Equal(22,snap.Settings!.Single(x=>x.Path=="brush.low").Value);
   Assert.Equal("erase",snap.PaintOrErase);
   var current=b.Doc.Selected.Pixels.Pixel(1300,1500);Assert.NotEqual(b.Doc.Layers.Single(x=>x.Id==a).Pixels.Pixel(1300,1500),current);
   for(int i=0;i<3;i++)b.Run("edit.undo");Assert.Equal(a,b.Doc.Current);
   for(int i=0;i<3;i++)b.Run("edit.redo");Assert.Equal(copy,b.Doc.Current);Assert.Equal(current,b.Doc.Selected.Pixels.Pixel(1300,1500));
   Assert.NotEqual(0u,lower.Pixels.Pixel(1000,1500));
   var d=b.Doc.Depth;o.Key(Key.Back);Assert.Equal(d+1,b.Doc.Depth);b.Run("edit.undo");
  }finally{o.Window.Close();}
 }
 [AvaloniaTheory][InlineData("light")][InlineData("dark")][InlineData("system")]
 public void PanelAndMenu(string theme){
  var o=Opened.Open(()=>new Board("2B"),"2B",theme);
  try{
   var b=(Board)o.App;var shell=o.Shell;
   o.Tap(o.All<Button>().Single(c=>AutomationProperties.GetName(c)=="Brush settings"));
   Assert.Contains(o.All<Control>(),v=>AutomationProperties.GetName(v)=="Drag the start and full pressure points");
   o.Drag(new(930,500),new(932,505));Assert.Equal(0,b.Doc.Depth);Assert.False(shell.SurfaceLayer.IsHitTestVisible);
   var row=o.All<Border>().First(v=>v.Classes.Contains("layer-row")&&v.Tag is string id&&id!="paper"&&id!=b.Doc.Current);
   o.Tap(o.RectOf(row).Center,MouseButton.Right);Assert.Equal(row.Tag,b.Doc.Current);
   o.Key(Key.Escape);b.Run("layer.delete");Assert.Equal(2,b.Doc.Layers.Count);b.Run("edit.undo");Assert.Equal(row.Tag,b.Doc.Current);
   b.NewDocument(10,10);b.Doc.Selected.Pixels.Edit(0)[0]=0xffaceca1;b.Doc.Commit();
   var bytes=Images.Export(b.Doc,false);var expected=new Ink.Document(10,10);expected.Selected.Pixels.Edit(0)[0]=0xffaceca1;
   Assert.Equal(Images.Export(expected,false),bytes);Assert.Equal(0xffaceca1u,b.Doc.ColorAt(0,0));
  }finally{o.Window.Close();}
 }
}
