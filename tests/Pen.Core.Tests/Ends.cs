using Ink;
public class Ends{
 [Fact]public void I9(){
  var page=new Surface(200,150);var stroke=new Stroke(page);stroke.Settings.Tip=Tip.Opacity;
  stroke.Push(new(45,50,1,0,Phase:Contact.Down));stroke.Push(new(120,50,0,20,Phase:Contact.Up));
  Assert.NotEqual(0u,page.Pixel(45,50));Assert.Null(page.Blocks[1]);
 }
}
