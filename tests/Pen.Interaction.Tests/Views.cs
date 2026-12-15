using Ink;
public class Views{
 [Theory][InlineData(1)][InlineData(1.25)][InlineData(1.5)][InlineData(1.75)][InlineData(2)][InlineData(2.25)][InlineData(3)]
 public void V1_V2_V6_V7_V10_V11_V12_V13(double scale){
  double x=350*scale,y=290*scale;
  var v=new View();v.Fit(x*2,y*2);var centre=v.Document(x,y);
  foreach(var z in new[]{.25,.8,2.5,4.3}){
   v.Anchor(x,y,z,31,true,true);
   var q=v.Document(x,y);Assert.Equal(centre.X,q.X,6);Assert.Equal(centre.Y,q.Y,6);
   var p=v.Screen(120.55,934.3);var s=new ContactRouter().Map(new(p.X,p.Y,.65,0),default,v,true);
   Assert.Equal(120.55,s.X,6);Assert.Equal(934.3,s.Y,6);
  }
  v=new();v.Fit(x*2,y*2);while(v.Zoom<1)v.Anchor(x,y,v.Next(true));Assert.Equal(1,v.Zoom);
  for(int i=0;i<30;i++){v.Anchor(x,y,angle:v.Angle+15);Assert.InRange(v.Angle,-180,180);}
  Assert.Equal(270,v.Axis(0));v.Anchor(x,y,angle:0,flipY:true);Assert.Equal(270,v.Axis(90));
  var doc=v.Document(x,y);v.Pan(40,0);Assert.Equal(doc.X,v.Document(x+40,y).X,6);
 }
}
