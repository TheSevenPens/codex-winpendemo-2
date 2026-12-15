using Ink;
public class BrushTests {
 readonly Surface page=new(800,500);
 readonly List<Dab> dabs=[];
 Stroke Pen(Tip tip=Tip.Width,double size=20){
  var p=new Stroke(page){Observe=dabs.Add};p.Settings.Tip=tip;p.Size=size;return p;
 }
 void Play(Stroke p,Sample[] samples){
  var route=new ContactRouter();var view=new View();
  foreach(var s in samples)p.Push(route.Map(s,default,view,true));
  if(route.Active)p.Push(new(0,0,0,0,Phase:Contact.Up));
 }
 static Sample[] Load(string name)=>Recording.Load(Path.Combine(AppContext.BaseDirectory,"recordings",name+".csv"));
 [Fact]public void B1_B2_B7(){
  var p=Pen();p.Settings.Spacing=.125;
  Play(p,[new(50,50,.5,0),new(150,50,.5,1)]);
  var first=dabs.ToArray();dabs.Clear();
  Play(p,Enumerable.Range(0,101).Select(i=>new Sample(50+i,50,.5,i)).ToArray());
  Assert.Equal(first.Length,dabs.Count);
  for(int i=0;i<first.Length;i++){Assert.Equal(first[i].X,dabs[i].X,9);Assert.Equal(50+1.375*i,dabs[i].X,9);}
  dabs.Clear();var seq=Enumerable.Repeat(new Sample(50,60,1,0),100).Concat(Enumerable.Range(1,5).Select(i=>new Sample(50+i*20,60,1,0))).ToArray();
  Assert.Equal(100,seq.Count(x=>x.X==50));Assert.Equal(20,seq.Distinct().ElementAt(1).X-50);Play(p,seq);
  Assert.Single(dabs.Where(d=>d.X==50));Assert.Equal(41,dabs.Count);
 }
 [Fact]public void B3(){
  Play(Pen(),[new(10,50,.01,0),new(510,50,1,1)]);
  Assert.True(dabs.Count>50);foreach(var d in dabs)Assert.Equal(20*(.1+.9*(.01+.99*(d.X-10)/500)),d.Diameter,9);
 }
 [Fact]public void B4_B5(){
  var data=Load("slow-second-point");var p=Pen();Play(p,data);
  var q=new BrushTests();q.Play(q.Pen(),data.Select((s,i)=>s with{Us=i*5000}).ToArray());
  for(int i=0;i<page.Blocks.Length;i++)Assert.True(page.Blocks[i].AsSpan().SequenceEqual(q.page.Blocks[i]));
  dabs.Clear();Play(p,Load("low-pressure-noise"));Assert.True(dabs.Count>10&&dabs.Min(d=>d.Diameter)>=2);
 }
 [Fact]public void B6(){
  var data=Load("wmpointer-hardware-stroke");Recording.Place(data,800,500);Play(Pen(Tip.Width,30),data);
  var seen=new bool[400000];var todo=new Queue<int>();int At(Dab d)=>(int)d.Y*800+(int)d.X;
  todo.Enqueue(At(dabs[0]));
  while(todo.TryDequeue(out int k)){
   if(k<0||k>=seen.Length||seen[k]||page.Pixel(k%800,k/800)>>24<128)continue;
   seen[k]=true;todo.Enqueue(k+1);todo.Enqueue(k-1);todo.Enqueue(k+800);todo.Enqueue(k-800);
  }
  Assert.True(dabs.Count>100);Assert.All(dabs,d=>Assert.True(seen[At(d)]));
 }
 [Fact]public void B8_B9_C3(){
  var p=Pen(Tip.Opacity);Play(p,[new(20,100,.2,0),new(70,100,.2,1),new(20,100,.2,2)]);
  Assert.Equal(51u,page.Pixel(40,100)>>24);Play(p,[new(20,100,.2,0),new(70,100,.2,1)]);
  Assert.Equal(92u,page.Pixel(40,100)>>24);
  double flow=0,cap=0;for(int i=0;i<10;i++){flow=Stroke.Deposit(flow,.3,true);cap=Stroke.Deposit(cap,.3,false);}
  Assert.True(flow>.95);Assert.Equal(.3,cap,6);Assert.Equal(.36,Stroke.Deposit(.2,.2,true),6);
 }
}
