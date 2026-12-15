using Ink;
public class Pipeline{
 [Fact]public void Q1(){
  var b=new BrushSettings{Low=.1,High=.8};
  Assert.Equal(0,b.Curve(.08));Assert.Equal(1,b.Curve(.85));Assert.Equal(.5,b.Curve(.45),6);
  foreach(var bend in new[]{-1.0,0,1}){
   b.Bend=bend;double prev=0;
   for(int i=0;i<=1000;i++){double v=b.Curve(i/1000d);Assert.InRange(v,prev,1);prev=v;}
   if(bend!=0)Assert.True(bend*(b.Curve(.45)-.5)>0);
  }
 }
 static void Smooth(bool pressure){
  var gen=new Random(148);var raw=Enumerable.Range(0,300).Select(i=>(2*gen.NextDouble()-1)*(pressure?.1:1.5)+(pressure?.5:100)).ToArray();
  double[] Run(double strength){
   var s=new Surface(320,200);var b=new BrushSettings{Tip=Tip.Round,PressureSmooth=pressure?strength:0,PositionSmooth=pressure?0:strength};
   var p=new Stroke(s){Settings=b};var values=new double[raw.Length];
   for(int i=0;i<raw.Length;i++){
    p.Push(new(i,pressure?100:raw[i],pressure?raw[i]:1,i,Phase:i==0?Contact.Down:Contact.Move));
    values[i]=pressure?p.Smoothed.Pressure:p.Smoothed.Y;
   }
   return values;
  }
  double Dev(double[] a)=>Math.Sqrt(a.Skip(20).Select((x,i)=>Math.Pow(pressure?x-a[i+19]:x-100,2)).Average());
  Assert.Equal(raw,Run(0));Assert.True(Dev(Run(.7))<Dev(raw)*.6);
 }
 [Fact]public void Q2()=>Smooth(true);
 [Fact]public void Q3()=>Smooth(false);
 [Fact]public void Q5(){
  var p=new Surface(900,300);var b=new BrushSettings{Tip=Tip.Round,Size=200,MinWidth=1,Taper=150,EndTaper=true};
  var engine=new Stroke(p){Settings=b};
  var dabs=new List<Dab>();engine.Observe=dabs.Add;
  for(int x=50;x<=850;x+=10)engine.Push(new(x,150,1,x,Phase:x==50?Contact.Down:Contact.Move));
  for(int x=50;x<400;x++)Assert.True(p.Pixel(x,150)>0,$"start gap {x}");
  engine.Push(new(850,150,0,900,Phase:Contact.Up));
  Assert.Equal(850,dabs[^1].X,8);
  for(int x=52;x<=848;x++)Assert.True(p.Pixel(x,150)>0,$"end gap {x}");
  Assert.True(p.Pixel(60,160)==0&&p.Pixel(840,160)==0&&p.Pixel(400,240)>0);
  Assert.Equal(2,new BrushSettings{Size=20,MinWidth=2}.Diameter(.01,20,20));
  foreach(var tip in new[]{Tip.Round,Tip.Pencil}){
   uint[] Draw(bool full){
    var d=new Document(900,300);
    var pen=new Stroke(d.Selected.Pixels){FullTailOracle=full,Settings=new(){Tip=tip,Size=80,Taper=200,EndTaper=true,Grain=.5}};
    void Add(double x,double y,bool first=false)=>pen.Push(new(x,y,first?1:.9,x,90-.5*180/Math.PI,.6*180/Math.PI,Phase:first?Contact.Down:Contact.Move));
    for(int i=50;i<=850;i+=7)Add(i,120,i==50);
    for(int i=850;i>=500;i-=7)Add(i,160+(850-i)*.1);
    pen.Push(new(500,195,0,0,Phase:Contact.Up));return d.Flatten(false);
   }
   Assert.True(Draw(false).AsSpan().SequenceEqual(Draw(true)),tip.ToString());
  }
 }
 [Fact]public void Q6(){
  var p=new Surface(256,32);
  var b=new Stroke(p){Settings=new(){Tip=Tip.Round,Low=.1,MinWidth=2}};
  b.Push(new(5,15,.05,0,Phase:Contact.Down));b.Push(new(200,15,.05,1,Phase:Contact.Move));
  b.Push(new(200,15,0,2,Phase:Contact.Up));Assert.All(p.Blocks,x=>Assert.True(x==null||x.All(c=>c==0)));
 }
}
