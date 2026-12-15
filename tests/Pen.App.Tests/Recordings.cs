using Ink;
public class Recordings{
 [Fact] public void R1(){
 string path=Path.Combine(AppContext.BaseDirectory,"roundtrip.json");
 Sample[] samples=Enumerable.Range(0,50).Select(i=>new Sample(20.123456789+i,20.987654321,i/49d,i*4166.666666666667+.123,3,7,271,i%2==1?33:1,i%2==1,"pen",i==0?Contact.Down:i==49?Contact.Up:Contact.Move,-37+i%5,12.5)).ToArray();
 Recording.Save(path,samples);Assert.Equal(samples,Recording.Load(path));
 }
 [Fact]public void TipMask(){
  foreach(var file in new[]{"low-pressure-noise.csv","slow-second-point.csv"}){
   var readings=Recording.Load(Path.Combine(AppContext.BaseDirectory,"recordings",file));
   Assert.All(readings,p=>Assert.Equal(0,p.Buttons));Assert.Equal(Contact.Up,readings[^1].Phase);
  }
 }
 [Fact] public void R2(){
 var data=Recording.Load(Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"recordings"),"wmp*.csv").Single());
 Assert.Equal(2070,data.Length);Assert.All(data,s=>Assert.InRange(s.Pressure,0,1));Assert.Equal(4/1024d,data[0].Pressure);
 }
 [Fact] public void Ninety(){
 var path=Path.Combine(AppContext.BaseDirectory,"recordings","fast-stroke.json");
 var data=Recording.Load(path);Assert.Equal(90,data.Length);
 using var file=System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
 var rows=file.RootElement.GetProperty("strokes")[0].GetProperty("readings");
 var v=new View{Zoom=.25,MirrorX=true,Angle=90,X=1000,Y=1100};
 var router=new ContactRouter();
 for(int i=0;i<90;i++){
 var s=data[i];Assert.Equal(rows[i][3].GetDouble(),s.Pressure,5);
 var t=v.Screen(s.X,s.Y);var m=router.Map(s with{X=t.X,Y=t.Y},default,v,true);
 Assert.Equal(rows[i][1].GetDouble(),m.X,6);Assert.Equal(rows[i][2].GetDouble(),m.Y,6);
 }
 Assert.False(router.Active);
 Assert.Null(Recording.ConvertPoint(default,1024,0,new()).Twist);
 }
}
