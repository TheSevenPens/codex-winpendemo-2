using Ink;
using PenShell;
public class Documents{
 [Fact]public void TwoDocuments(){
  var b=new Board("2A");var first=b.Manager.Front;
  b.Camera.Angle=35;
  var old=LongSession.Hash(first.Document);
  b.NewDocument(1001,777);Assert.Equal(1001,b.Snapshot().DocumentSize!.Width);
  b.Doc.Selected.Pixels.Edit(0)[0]=0xff00ff00;b.Doc.Commit();
  b.SetValue("layer.opacity",.2,Phase.End);b.Run("layer.new");b.Run("layer.delete");b.Run("edit.undo");
  Assert.Equal(4,b.Doc.Layers.Count);Assert.Equal(3,b.Doc.Depth);Assert.Equal(0,first.Document.Depth);
  b.ShowDocument(first.Id);Assert.Equal(35,b.Camera.Angle);Assert.Equal(old,LongSession.Hash(b.Doc));
 }
}
