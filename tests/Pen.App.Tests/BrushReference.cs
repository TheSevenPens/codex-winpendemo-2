using Ink;
public class BrushReference{
 static (Surface page,List<Dab> dabs) Render(IEnumerable<Sample> readings,BrushSettings? settings=null){
  var page=new Surface(800,500){MeasureAlpha=true};
  var marks=new List<Dab>();var pen=new Stroke(page){Settings=settings??new(){Size=20,Tip=Tip.Width,Spacing=.125},Observe=marks.Add};
  var route=new ContactRouter();var v=new View();
  foreach(var s in readings)pen.Push(route.Map(s,default,v,true));
  if(route.Active)pen.Push(new(0,0,0,0,Phase:Contact.Up));
  return(page,marks);
 }
 static Sample[] Take(string name)=>Recording.Load(Path.Combine(AppContext.BaseDirectory,"recordings",name+".csv"));
 static Sample[] Line(int count)=>Enumerable.Range(0,count+1).Select(i=>new Sample(10+i*100d/count,50,.5,i)).ToArray();
 [Fact]public void B1(){
  var a=Render(Line(1)).dabs;var b=Render(Line(100)).dabs;Assert.Equal(a.Count,b.Count);
  for(int i=0;i<a.Count;i++)Assert.True(Math.Abs(a[i].X-b[i].X)<1e-9);
 }
 [Fact]public void B2(){
  var d=Render(Line(1)).dabs;Assert.True(d.Count>60);
  Assert.All(d.Zip(d.Skip(1)),p=>Assert.Equal(1.375,p.Second.X-p.First.X,9));
 }
 [Fact]public void B4(){
  var data=Take("slow-second-point");
  var a=Render(data).page;var b=Render(data.Select((s,i)=>s with{Us=5000*i})).page;
  Assert.NotEmpty(a.Alpha);foreach(var (k,v) in a.Alpha)Assert.Equal(v,b.Alpha[k]);
  for(int i=0;i<a.Blocks.Length;i++)Assert.Equal(a.Blocks[i],b.Blocks[i]);
 }
 [Fact]public void B5(){
  var (p,d)=Render(Take("low-pressure-noise"));
  Assert.True(d.Count>10);Assert.All(d,a=>Assert.True(a.Diameter>=2));
  Assert.All(d.Zip(d.Skip(1)),pair=>Assert.True(pair.Second.X-pair.First.X<=pair.First.Diameter));
 }
 [Fact]public void B7(){
  var seq=Enumerable.Repeat(new Sample(50,60,1,0),100).Concat(Enumerable.Range(1,5).Select(i=>new Sample(50+i*20,60,1,0))).ToArray();
  var d=Render(seq).dabs;var changed=seq.Distinct().ToArray();
  Assert.Equal(100,seq.Count(x=>x.X==50));Assert.Single(changed,x=>x.X==50);Assert.Equal(20,changed[1].X-changed[0].X);
  Assert.Single(d,x=>x.X==50);Assert.InRange(d.Zip(d.Skip(1)).Max(pair=>pair.Second.X-pair.First.X),1,2.5+1e-9);
 }
 [Fact]public void B8(){
  var path=Enumerable.Range(0,401).Select(i=>new Sample(20+i*.5,40,1,i)).ToArray();
  double Draw(bool flow)=>Render(path,new(){Tip=Tip.Width,Size=10,Spacing=.1,FlowMode=flow,Flow=.3,Opacity=flow?1:.3}).page.OpacityAt(120,40);
  var spot=Render([new Sample(120,40,1,0)],new(){Tip=Tip.Width,Size=10,FlowMode=true,Flow=.3});
  Assert.Equal(.3,spot.page.OpacityAt(120,40),6);
  Assert.True(Draw(true)>.95);Assert.InRange(Math.Abs(Draw(false)-.3),0,1e-6);
 }
 [Fact]public void B9(){
  var page=new Surface(150,120){MeasureAlpha=true};var p=new Stroke(page){Settings=new(){Tip=Tip.Opacity,Size=20}};
  void Line(bool cross){
   p.Push(new(20,100,.2,0,Phase:Contact.Down));p.Push(new(70,100,.2,1,Phase:Contact.Move));
   if(cross)p.Push(new(20,100,.2,2,Phase:Contact.Move));p.Push(new(20,100,0,3,Phase:Contact.Up));
  }
  Line(true);Assert.InRange(Math.Abs(page.OpacityAt(40,100)-.2),0,1e-6);
  Line(false);Assert.InRange(Math.Abs(page.OpacityAt(40,100)-.36),0,1e-6);
 }
 [Fact]public void B10(){
  foreach(int rate in new[]{100,0}){
   var page=new Surface(120,80){MeasureAlpha=true};int n=0;
   var p=new Stroke(page){Observe=_=>n++,Settings=new(){Tip=Tip.Airbrush,Spray=true,Rate=rate,FlowMode=true,Flow=.2}};
   p.Push(new(60,40,.5,0,Phase:Contact.Down));
   for(int i=1;i<=100;i++){p.Advance(.005);p.Push(new(60,40,.5,5000*i,Phase:i==100?Contact.Up:Contact.Move));}
   Assert.Equal(rate/2+1,n);Assert.Equal(1-Math.Pow(.8,n),page.OpacityAt(60,40),6);
  }
 }
 [Fact]public void AlphaCancel(){
  var page=new Surface(200,200){MeasureAlpha=true};var pen=new Stroke(page){Settings=new(){Tip=Tip.Opacity}};
  for(int i=1;i<=6;i++){
   pen.Push(new(50,50,.2,1,Phase:Contact.Down));
   pen.Push(new(50,50,0,2,Phase:i%2==0?Contact.Cancel:Contact.Up));
   Assert.Equal(1-Math.Pow(.8,(i+1)/2),page.OpacityAt(50,50),6);
  }
 }
 [Fact]public void C3(){
  var (page,_)=Render(Line(100),new(){Tip=Tip.Opacity});
  Assert.Equal(.5,page.OpacityAt(40,50),6);
 }
}
