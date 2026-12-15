using Ink;
using PenShell;
using PenShell.Conformance;
using Avalonia.Headless.XUnit;
public class Integration{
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
 [Fact]public void PartialRefreshUndoRedo(){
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
