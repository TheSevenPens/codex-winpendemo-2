using Ink;
public class Sampling{
 [Theory][InlineData(1)][InlineData(1.25)][InlineData(1.5)][InlineData(1.75)][InlineData(2)][InlineData(2.25)][InlineData(3)]
 public void V3_V4_V5_V8(double scale){
  var v=new View();var random=new Random(148);var patch=Enumerable.Range(0,4096).Select(_=>random.Next()).ToArray();
  foreach(int angle in new[]{0,90}){
   v.Anchor(100*scale,100*scale,angle:angle);Assert.False(v.Smooth);
   for(int k=0;k<patch.Length;k++){
    var screen=v.Screen(k%64+.5,k/64+.5);var p=v.Document(Math.Floor(screen.X)+.5,Math.Floor(screen.Y)+.5);
    Assert.Equal(patch[k],patch[(int)p.Y*64+(int)p.X]);
   }
  }
  var tilt=v.Axis(0);var page=new Surface(80,80);var pen=new Stroke(page){Settings=new(){Tip=Tip.Direction}};
  pen.Push(new(40,40,1,0,65,tilt,Phase:Contact.Down));Assert.NotEqual(0u,page.Pixel(40,49));Assert.Equal(0u,page.Pixel(49,40));
  v.Anchor(0,0,4,0);Assert.False(v.Smooth);v.Anchor(0,0,.25);Assert.True(v.Smooth);
 }
}
