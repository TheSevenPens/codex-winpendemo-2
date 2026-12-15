using Ink;
public class DisplayMath{
 public static IEnumerable<object[]> Scales()=>new[]{1,1.25,1.5,1.75,2,2.25,3}.Select(z=>new object[]{z});
 [Theory,MemberData(nameof(Scales))]public void D1(double scale){
  foreach(var w in new[]{401.25,699.5,760,1187.125}){
   var pixels=Board.Physical(w,scale);Assert.True(pixels>=w*scale&&pixels-1<w*scale);
  }
 }
 [Theory,MemberData(nameof(Scales))]public void D3(double scale){
  var o=MappingMath.Origin(-1250,27,47.25,21.875,scale);
  var v=new View{Zoom=scale/2};var router=new ContactRouter();
  foreach(var p in new[]{new XY(0,0),new XY(1400,1200),new XY(30.125,25.625)}){
   var raw=new Sample(-1250+(47.25+p.X/2)*scale,27+(21.875+p.Y/2)*scale,1,0);
   var m=router.Map(raw,o,v,true);
   Assert.Equal(p.X,m.X,9);Assert.Equal(p.Y,m.Y,9);
   var pos=v.Screen(m.X,m.Y);Assert.Equal(raw.X,o.X+pos.X,9);Assert.Equal(raw.Y,o.Y+pos.Y,9);
  }
 }
 [Theory,MemberData(nameof(Scales))]public void D4(double scale){
  var o=MappingMath.Origin(84,29,Math.Round(121.25*scale)/scale,Math.Round(218.5*scale)/scale,scale);
  Assert.Equal(Math.Round(o.X),o.X,9);Assert.Equal(Math.Round(o.Y),o.Y,9);
 }
}
