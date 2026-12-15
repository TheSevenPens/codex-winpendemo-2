using Ink;
public class ViewReference{
 public static IEnumerable<object[]> Scales()=>new[]{1,1.25,1.5,1.75,2,2.25,3}.Select(x=>new object[]{x});
 [Theory,MemberData(nameof(Scales))]public void V1(double scale){
  var random=new Random(148);
  for(int i=0;i<500;i++){
   var v=new View{Zoom=(.1+random.NextDouble()*5)*scale,Angle=random.NextDouble()*360-180,MirrorX=i%2==0,MirrorY=i%3==0,X=-600*scale,Y=300*scale};
   var x=random.NextDouble()*4000;var y=random.NextDouble()*3000;
   var s=v.Screen(x,y);var p=v.Document(s.X,s.Y);
   Assert.True(Math.Abs(p.X-x)+Math.Abs(p.Y-y)<1e-9);
  }
 }
 [Theory,MemberData(nameof(Scales))]public void V2(double scale){
  var v=new View{Zoom=.23,X=51,Y=70};var pivot=new XY(scale*230.75,scale*320.125);
  var p=v.Document(pivot.X,pivot.Y);
  foreach(var z in new[]{1.25,.75,3.3}){
   v.Anchor(pivot.X,pivot.Y,z,47,true,true);
   var back=v.Screen(p.X,p.Y);Assert.Equal(pivot.X,back.X,9);Assert.Equal(pivot.Y,back.Y,9);
  }
 }
 [Theory,MemberData(nameof(Scales))]public void V4(double scale){
  var v=new View();
  foreach(var a in new[]{0,90,180,-90}){
   v.Anchor(45.25*scale,15.5*scale,1,a);v.Pan(.25,.75);Assert.False(v.Smooth);
   Assert.Equal(Math.Round(v.X),v.X);Assert.Equal(Math.Round(v.Y),v.Y);
   for(int j=0;j<300;j++){
    var p=v.Screen(j+.5,j+.5);
    Assert.Equal(.5,p.X-Math.Floor(p.X),9);Assert.Equal(.5,p.Y-Math.Floor(p.Y),9);
   }
  }
 }
 [Theory,MemberData(nameof(Scales))]public void V5(double scale){
  var v=new View();v.Anchor(scale,scale,4);Assert.False(v.Smooth);v.Anchor(scale,scale,.25);Assert.True(v.Smooth);
 }
 [Theory,MemberData(nameof(Scales))]public void V6(double scale){
  var v=new View{Zoom=scale,Angle=90,MirrorX=true};
  Assert.Equal(270,v.Axis(0));Assert.Equal(180,v.Axis(90));Assert.Null(v.Axis(null));
  var m=new ContactRouter().Map(new(2,3,.2,0,65,90,0),default,v,true);
  Assert.Equal(180,m.Direction);Assert.Equal(270,m.Twist);
 }
 [Theory,MemberData(nameof(Scales))]public void V7(double scale){
  var v=new View{Zoom=scale*1.4,Angle=47,MirrorX=true,X=500,Y=230};
  var s=new Surface(600,500);var pen=new Stroke(s){Settings=new(){Tip=Tip.Round,Size=12}};
  var r=new ContactRouter();var origin=new XY(200*scale,300*scale);
  for(int i=480;i<=521;i++){
   var p=v.Screen(i,400);pen.Push(r.Map(new(p.X+origin.X,p.Y+origin.Y,i>520?0:1,i),origin,v,true));
  }
  foreach(int x in new[]{480,500,520})Assert.True(s.Pixel(x,400)>>24>200);
  Assert.Equal(0u,s.Pixel(500,410));
 }
 [Theory,MemberData(nameof(Scales))]public void V8(double scale){
  var v=new View{Zoom=scale,Angle=90,MirrorX=true};var q=v.Screen(40,40);
  var s=new Surface(80,80);var p=new Stroke(s){Settings=new(){Tip=Tip.Direction}};
  p.Push(new ContactRouter().Map(new(q.X,q.Y,1,0,65,0),default,v,true));
  double xx=0,yy=0;
  for(int y=0;y<80;y++)for(int x=0;x<80;x++){
   var a=s.Pixel(x,y)>>24;xx+=a*Math.Pow(x-39.5,2);yy+=a*Math.Pow(y-39.5,2);
  }
  Assert.True(yy>2*xx);
 }
 [Fact]public void V10(){
  var v=new View{Zoom=.32};for(int i=0;i<3;i++)v.Zoom=v.Next(true);
  Assert.Equal(2d/3,v.Zoom);Assert.Equal(1,v.Next(true));v.Zoom=1.15;Assert.Equal(1,v.Next(false));
 }
 [Fact]public void V11(){
  var v=new View();for(int i=0;i<48;i++){v.Anchor(0,0,angle:v.Angle+15);Assert.InRange(v.Angle,-180,180);Assert.Equal(0,v.Angle%15);}
  Assert.Equal(0,v.Angle);
 }
 [Theory,MemberData(nameof(Scales))]public void V12(double scale){
  var v=new View{Zoom=scale};v.Anchor(0,0,flipY:true);
  Assert.Equal(-120*scale,v.Screen(0,120).Y,9);Assert.Equal(270,v.Axis(90));Assert.Equal(120,v.Document(0,-120*scale).Y,9);
 }
 [Fact]public void I8(){
  var r=new ContactRouter();var v=new View();
  Contact Send(double pressure)=>r.Map(new(25,25,pressure,1,Buttons:1),default,v,true).Phase;
  Assert.Equal(new[]{Contact.Down,Contact.Up,Contact.Down,Contact.Up},new[]{Send(.4),Send(0),Send(.6),Send(0)});
 }
 [Fact]public void AR2(){
  foreach(var project in new[]{"Pen.Core","Pen.Interaction"}){
   var path=Path.GetFullPath("../../../../../src/"+project,AppContext.BaseDirectory);
   foreach(var f in Directory.GetFiles(path,"*.cs")){
    string body=File.ReadAllText(f);
#if FAULTS
    if(Faults.Is("the interaction model reading the keyboard itself"))body+=" Keyboard.IsKeyDown(key)";
#endif
    Assert.DoesNotMatch(@"\b(Avalonia|WinPenKit|Keyboard|Dispatcher|Window|Stopwatch|DateTime|Control|ScreenPoint|DllImport)\b",body);
   }
  }
 }
}
