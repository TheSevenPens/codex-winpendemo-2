using Ink;
public class Recordings{
 [Fact] public void R1(){
 string path=Path.Combine(AppContext.BaseDirectory,"roundtrip.json");
 Sample[] samples=[new(1.22222222222,-2.32,.0032,.12121212,3,7,13,2,true,"pen",Contact.Move,3,2)];
 Recording.Save(path,samples);Assert.Equal(samples,Recording.Load(path));
 }
 [Fact] public void R2(){
 var data=Recording.Load(Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"recordings"),"wmp*.csv").Single());
 Assert.Equal(2070,data.Length);Assert.Equal(4/1024d,data[0].Pressure);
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
