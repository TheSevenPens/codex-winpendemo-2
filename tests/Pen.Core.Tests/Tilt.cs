using Ink;
public class Tilt{
 [Fact]public void Ellipses(){
  var b=new BrushSettings{Tip=Tip.Amount};
  var p=new Sample(50,50,1,0,65,90,25);
  Assert.True(Stroke.Shape(b,p).Diameter>Stroke.Shape(b,p with{Lean=2}).Diameter);
  b.Tip=Tip.Direction;Assert.Equal(90,Stroke.Shape(b,p).Angle);
  b.Tip=Tip.Rotation;Assert.Equal(25,Stroke.Shape(b,p).Angle);
  var page=new Surface(100,100);var pen=new Stroke(page){Settings=b};
  pen.Push(p with{Phase=Contact.Down,Twist=90});Assert.NotEqual(0u,page.Pixel(50,60));Assert.Equal(0u,page.Pixel(60,50));
 }
}
