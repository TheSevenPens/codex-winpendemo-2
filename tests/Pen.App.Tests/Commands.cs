using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Avalonia.Input;
using PenShell;
using PenShell.Conformance;

public class Commands{
 [AvaloniaTheory]
 [InlineData("C1","wideDock")]
 [InlineData("C2","noShortcut")]
 [InlineData("C3","noTip")]
 [InlineData("C4","tallRows")]
 [InlineData("C5","narrowField")]
 [InlineData("C6","statusPushes")]
 [InlineData("C7","menuOffscreen")]
 [InlineData("C8","tapThrough")]
 [InlineData("C9","clash")]
 [InlineData("C10","themeLeak")]
 [InlineData("C11","minCut")]
 [InlineData("C12","keysInFields")]
 [InlineData("C13","rebuildRows")]
 [InlineData("C14","noDocSize")]
 [InlineData("C15","paintEraseLeft")]
 public void Negative(string id,string mistake){
  var spec=mistake=="clash"?Spec.Load(json=>{
   var pick=json["commands"]!.AsArray().Single(n=>n!["id"]!.GetValue<string>()=="tool.eyedropper");
   pick!["keys"]=new System.Text.Json.Nodes.JsonArray("B");return json;
  }):null;
  var o=Opened.Open(()=>new Board("2B"),faults:[mistake],spec:spec);
  try{

   var failures=Checks.Run(o,id);
   CheckStructure(o,id,failures);Assert.NotEmpty(failures);
  }finally{o.Window.Close();}
 }
 internal static void CheckStructure(Opened o,string id,List<string> failures){
  if(id=="C6"){
   var height=o.RectOf(o.Shell.HostPanel).Height;
   o.Shell.StatusFields.MinHeight=100;o.Settle();
   if(o.RectOf(o.Shell.HostPanel).Height!=height)failures.Add("oversized status moved the host");
  }
  if(id=="C10"){
   o.Shell.Run("view.themeLight");o.Settle();var light=o.Shell.HostPanel.Opacity;
   o.Shell.Run("view.themeDark");o.Settle();
   if(light!=1||o.Shell.HostPanel.Opacity!=1)failures.Add("theme altered canvas opacity");
  }
 }
 [AvaloniaTheory][InlineData("light")][InlineData("dark")][InlineData("system")]
 public void HitTest(string theme){
  var o=Opened.Open(()=>new Board("2B"),theme:theme);
  var s=o.Shell;
  try{
   Assert.Empty(s.Registry.Clashes);
   foreach(var c in s.Registry.All)foreach(var k in c.Keys)Assert.Same(c,s.Registry.ForChord(KeyChord.Parse(k)));
   Button[] Check(){
    o.Settle();
    var rows=o.All<Button>(s.SurfaceLayer).Where(x=>x.Classes.Contains("menu-item")).ToArray();
    Assert.NotEmpty(rows);
    foreach(var row in rows){
     var point=o.RectOf(row).Center;
     var hit=o.Window.InputHitTest(point,false) as Visual;
     Assert.True(hit==row||hit!=null&&row.IsVisualAncestorOf(hit),$"{row.Tag} at {point} hit {hit}");
    }
    return rows;
   }
   foreach(var m in s.Registry.MenuNames()){
    o.Tap(s.MenuBar.Children.OfType<Button>().Single(x=>(string?)x.Tag==m));
    var rows=Check();
    Assert.Equal(s.Registry.MenuItems(m).OfType<Command>().Select(c=>c.Id),rows.Select(b=>(string)b.Tag!));
    s.CloseAll();o.Settle();
   }
   o.Tap(o.All<Button>().Single(b=>AutomationProperties.GetName(b)=="Zoom"));Check();s.CloseAll();o.Settle();
   var other=o.All<Border>().First(x=>x.Classes.Contains("layer-row")&&x.Tag is string id&&id!="paper"&&id!=o.App.Snapshot().CurrentLayerId);
   o.Tap(o.RectOf(other).Center,MouseButton.Right);
   var chosen=(string)other.Tag!;
   Assert.Equal(chosen,o.App.Snapshot().CurrentLayerId);
   var delete=Check().Single(b=>(string?)b.Tag=="layer.delete");o.Tap(delete);
   Assert.DoesNotContain(o.App.Snapshot().Layers!,l=>l.Id==chosen);
   o.Key(Key.Z,RawInputModifiers.Control);Assert.Equal(chosen,o.App.Snapshot().CurrentLayerId);
  }finally{o.Window.Close();}
 }
 [AvaloniaFact]public void Shortcuts(){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   double Size()=>o.App.Snapshot().Settings!.First(s=>s.Path=="brush.size").Value;
   var slider=o.All<Slider>(o.Shell.SettingsBox).First();var size=Size();slider.Focus();o.Key(Key.Right);o.Settle();
   Assert.NotEqual(size,Size());size=Size();
   o.Key(Key.OemCloseBrackets);Assert.True(Size()>size);
   o.Shell.Run("help.shortcuts");o.Settle();
   var search=o.All<TextBox>(o.Shell.SurfaceLayer).Single(x=>AutomationProperties.GetName(x)=="Search shortcuts");
   search.Focus();o.Key(Key.E);Assert.Equal("round",o.App.Snapshot().CurrentBrushId);
   o.Key(Key.Escape);o.Key(Key.E);Assert.Equal("eraser",o.App.Snapshot().CurrentBrushId);
  }finally{o.Window.Close();}
 }
 [AvaloniaTheory][InlineData(1240,800)][InlineData(800,600)][InlineData(640,380)]
 public void T6(int width,int height){
  var o=Opened.Open(()=>new Board("2B"),width:width,height:height);
  try{
   o.Shell.OpenSurface("brushSettings");o.Settle();
   var c=o.All<Control>().Single(x=>AutomationProperties.GetName(x)=="Drag the start and full pressure points");
   var rect=o.RectOf(c);Assert.Equal(rect.Width,rect.Height,3);Assert.True(rect.Width>0);
   Assert.True(rect.Right<=width&&rect.Bottom<=height&&rect.Left>=0,rect.ToString());
   Assert.Same(c,o.Window.InputHitTest(rect.Center));
   var origin=rect.Position+new Point(9,rect.Height-9);
   var top=rect.Position+new Point(rect.Width-9,9);
   o.Drag(origin,origin+new Point(rect.Width/3,0));
   double Value(string path)=>o.App.Snapshot().Settings!.Single(x=>x.Path==path).Value;
   Assert.InRange(Value("brush.low"),30,45);
   o.Drag(top,top-new Point(rect.Width,0));
   Assert.True(Value("brush.high")>Value("brush.low"));
   Assert.Equal(0,((Board)o.App).Doc.Depth);
  }finally{o.Window.Close();}
 }
}


