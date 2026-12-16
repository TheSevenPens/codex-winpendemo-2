using Ink;
public class Edges{
 [Fact]public void ReportedCrash(){
  var doc=new Document(4000,3000);var surface=doc.Selected.Pixels;
  var pen=new Stroke(surface){Settings=new(){Tip=Tip.Round,Size=32},Commit=doc.Commit};
  pen.Push(new(4023,1500,1,0,Phase:Contact.Down));
  pen.Push(new(4023,1500,0,1,Phase:Contact.Up));
  Assert.Empty(surface.Dirty);Assert.False(doc.Dirty);
 }
 [Theory][InlineData(Tip.Round)][InlineData(Tip.Pencil)][InlineData(Tip.Airbrush)][InlineData(Tip.Eraser)]
 public void CrossAllSides(Tip tip){
  var doc=new Document(301,205);var page=doc.Selected.Pixels;
  var pen=new Stroke(page){Settings=new(){Tip=tip,Erase=tip==Tip.Eraser,Size=12},Commit=doc.Commit};
  pen.Push(new(150,100,1,0,Phase:Contact.Down));
  foreach(var (x,y) in new[]{(380,100),(150,100),(150,290),(150,100),(-90,100),(150,100),(150,-90),(150,100)})
   pen.Push(new(x,y,1,1,65,45,Phase:Contact.Move));
  pen.Push(new(150,100,0,2,Phase:Contact.Up));Assert.Equal(1,doc.Depth);
  if(tip!=Tip.Eraser)foreach(var (x,y) in new[]{(0,100),(300,100),(150,0),(150,204)})Assert.NotEqual(0u,page.Pixel(x,y));
  Assert.True(doc.Undo());Assert.All(page.Blocks,Assert.Null);
 }
}
