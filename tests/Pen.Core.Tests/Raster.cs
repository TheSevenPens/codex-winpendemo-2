using Ink;
public class Raster{
 [Fact]public void CancelRestoresEveryBlock(){
 var page=new Surface(4000,3000);var pen=new Stroke(page);
 pen.Push(new(50,50,1,0,Phase:Contact.Down));pen.Push(new(50,50,0,1,Phase:Contact.Up));
 Assert.NotEqual(0u,page.Pixel(50,50));var before=page.Blocks.ToArray();
 pen.Push(new(55,52,1,2,Phase:Contact.Down));pen.Push(new(3000,2200,1,3,Phase:Contact.Move));
 Assert.NotEqual(0u,page.Pixel(3000,2200));
 pen.Push(new(0,0,0,4,Phase:Contact.Cancel));Assert.True(before.SequenceEqual(page.Blocks));
 }
}
