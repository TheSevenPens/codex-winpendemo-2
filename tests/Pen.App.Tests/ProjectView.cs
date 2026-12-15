using Avalonia;
using Avalonia.Headless.XUnit;
using PenShell.Conformance;
using Ink;
public class ProjectView{
 [Theory][InlineData(1)][InlineData(1.25)][InlineData(1.5)][InlineData(1.75)][InlineData(2)][InlineData(2.25)][InlineData(3)]
 public void V3(double scale){
  var v=new View{X=700,Y=300,Zoom=scale*.6,Angle=31,MirrorX=true};
  var matrix=Tiles.Project(v,scale);
  for(int i=0;i<100;i++){
   var expected=v.Screen(i*2,60);var actual=matrix.MapPoint(i*2,60);
   Assert.True(Math.Abs(expected.X-actual.X*scale)<.0001&&Math.Abs(expected.Y-actual.Y*scale)<.0001);
  }
 }
 [AvaloniaFact]public void V9(){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   var b=(Board)o.App;b.NewDocument(300,200);
   var p=b.CurrentSurface;var random=new Random(148);var expected=new byte[60000];
   random.NextBytes(expected);
   for(int i=0;i<expected.Length;i++){
    int x=i%300,y=i/300;
    p.Edit(y/64*p.Cols+x/64)[(y%64)*64+x%64]=0xff000000u+expected[i]*0x010101u;
   }
   b.Doc.Commit();b.ShowDocument(b.Manager.Front.Id);
   b.Camera=new();b.Camera.Pan(50.25,60.375);b.InvalidateVisual();o.Settle();
   using var image=o.Frame();var start=o.RectOf(b).Position+new Point(50,60);
   var patch=new byte[60000*4];
   unsafe{fixed(byte* ptr=patch)image.CopyPixels(new PixelRect((int)start.X,(int)start.Y,300,200),(nint)ptr,patch.Length,1200);}
   for(int i=0;i<60000;i++)Assert.Equal(expected[i],patch[4*i]);
   // Some Skia backends snap a translated 1:1 image even with linear filtering.
   // Require exact coordinates from the app as well as the observed bytes.
   Assert.Equal(50,b.Camera.X);Assert.Equal(60,b.Camera.Y);Assert.False(b.Camera.Smooth);
  }finally{o.Window.Close();}
 }
 [AvaloniaFact]public void V13(){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   var b=(Board)o.App;var v=b.Camera;v.Anchor(240,280,2,39,true);
   var p=v.Document(b.Bounds.Width/2,b.Bounds.Height/2);var old=b.Bounds.Width;
   o.Shell.Run("view.hidePanels");o.Settle();
   Assert.True(b.Bounds.Width>old);var mapped=v.Screen(p.X,p.Y);
   Assert.InRange(Math.Abs(mapped.X-b.Bounds.Width/2)+Math.Abs(mapped.Y-b.Bounds.Height/2),0,1);
  }finally{o.Window.Close();}
 }
}
