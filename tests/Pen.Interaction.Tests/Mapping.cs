using Ink;
public class Mapping{
 [Fact] public void WA1(){
 foreach(var a in new[]{typeof(View).Assembly,typeof(Sample).Assembly}){
 Assert.True(a.GetTypes().Length>2);
 Assert.DoesNotContain(a.GetReferencedAssemblies(),r=>r.Name!.StartsWith("Avalonia")||r.Name.StartsWith("WinPenKit"));
 }}
 [Theory][InlineData(1)][InlineData(1.25)][InlineData(1.5)][InlineData(1.75)][InlineData(2)][InlineData(2.25)][InlineData(3)]
 public void WorkedExample(double scale){
 var v=new View{Zoom=.25,Angle=90,MirrorX=true,X=1000,Y=1100};
 var o=new XY(-200+40*scale,32*scale);
 var p=new ContactRouter().Map(new(o.X+900,o.Y+450,.1,0),o,v,true);
 Assert.Equal(2600,p.X,6);Assert.Equal(400,p.Y,6);
 Assert.Equal(900,v.Screen(2600,400).X,6);Assert.Equal(450,v.Screen(2600,400).Y,6);
 }
}
