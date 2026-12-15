using Ink;
using PenShell;
using PenShell.Conformance;
using Avalonia.Headless.XUnit;
public class Integration{
 [AvaloniaTheory][InlineData("2A")][InlineData("2B")]
 public void Crossing(string version){
  var o=Opened.Open(()=>new Board(version),version);
  try{
   var b=(Board)o.App;b.NewDocument(320,320);b.Camera=new(){Zoom=1.2,Angle=30,MirrorX=true,X=420,Y=200};
   void Mark(int x,double p){
    var s=b.Camera.Screen(x,140);b.Feed(new(s.X,s.Y,p,1),default);
   }
   void Set(string key,double value)=>b.SetValue(key,value,Phase.End);
   Set("layer.opacity",.5);Set("brush.opacity",20);
   for(int i=1;i<=2;i++){
    Mark(60,1);Mark(210,1);Mark(60,1);Mark(60,0);
    Assert.Equal(i==1?51u:92u,b.CurrentSurface.Pixel(150,140)>>24);
    Assert.Equal(i==1?26u:46u,b.Doc.ColorAt(150,140,false)>>24);
   }
   b.NewDocument(320,320);b.Camera=new();Set("brush.opacity",100);Set("brush.low",10);Set("brush.high",80);
   b.Run("tool.eraser");Set("brush.low",32);b.Run("tool.brush");
   foreach(var (x,p,width) in new[]{(40,.05,0),(125,.45,16),(220,.8,32)}){
    Mark(x,p);Mark(x,0);Assert.Equal(width,Enumerable.Range(100,80).Count(y=>b.CurrentSurface.Pixel(x,y)!=0));
   }
  }finally{o.Window.Close();}
 }
 [AvaloniaFact]public void FrontDocument(){
  var o=Opened.Open(()=>new Board("2A"),"2A");
  try{
   var b=(Board)o.App;
   var old=b.Manager.Front;string start=LongSession.Hash(old.Document);
   b.NewDocument(1001,777);b.Fit();o.Settle();
   var p=b.Camera.Screen(500,320);b.Feed(new(p.X,p.Y,1,0),default);b.Feed(new(p.X,p.Y,0,1),default);
   Assert.NotEqual(0u,b.Doc.Selected.Pixels.Pixel(500,320));
   b.SetValue("layer.opacity",.2,Phase.Begin);b.SetValue("layer.opacity",.4,Phase.Change);b.SetValue("layer.opacity",.3,Phase.End);
   b.Run("layer.new");b.Run("layer.delete");b.Run("edit.undo");o.Settle();
   Assert.Equal(3,b.Doc.Depth);Assert.Equal(4,b.Doc.Layers.Count);
   b.ShowDocument(old.Id);o.Settle();Assert.Equal(start,LongSession.Hash(b.Doc));Assert.Equal(0,b.Doc.Depth);
  }finally{o.Window.Close();}
 }
 [Fact]public void C4(){
  var d=new Document(301,179);var paint=new Stroke(d.Selected.Pixels){Commit=d.Commit,Settings=new(){Tip=Tip.Round,Size=44}};
  void Verify(){
   d.Compose();
   for(int y=0;y<d.Height;y++)for(int x=0;x<d.Width;x++)Assert.Equal(d.ColorAt(x,y,false),d.Composite.Pixel(x,y));
   d.Composite.Dirty.Clear();
  }
  paint.Push(new(20,21,1,0,Phase:Contact.Down));Verify();
  paint.Push(new(299,170,1,100,Phase:Contact.Move));Verify();
  paint.Push(new(299,170,0,101,Phase:Contact.Up));Verify();
  d.Undo();Verify();d.Redo();Verify();
 }
}
