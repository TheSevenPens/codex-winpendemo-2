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
