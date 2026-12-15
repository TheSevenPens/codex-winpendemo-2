using Ink;
public class PressureCases{
 [Fact]public void Q1_Q2_Q3(){
  var b=new BrushSettings{Low=.1,High=.8};
  Assert.Equal(.5,b.Curve(.45),8);
  foreach(double bend in new[]{-1d,0d,1d}){
   b.Bend=bend;var points=Enumerable.Range(0,101).Select(i=>b.Curve(i/100d)).ToList();
   Assert.Equal(0,points[9]);Assert.Equal(1,points[82]);Assert.True(points.SequenceEqual(points.Order()));
   if(bend!=0)Assert.True((points[45]-.5)*bend>0);
  }
  foreach(var width in new[]{.025,5}){
   double prev=0,sum=0;
   for(int i=0;i<100;i++){double v=i%2==0?width:-width;var next=BrushSettings.Filter(prev,v,.85);sum+=Math.Abs(next-prev);prev=next;Assert.Equal(v,BrushSettings.Filter(prev,v,0));}
   Assert.True(sum<width*99);
  }
 }
 static (Surface,Stroke) Make(bool oracle,bool taper){
  var page=new Surface(2048,500);var pen=new Stroke(page){FullTailOracle=oracle};
  pen.Settings=new(){Tip=Tip.Round,Taper=taper?150:0,EndTaper=taper,MinWidth=2,PositionSmooth=taper?0:.85,Size=taper?200:20};
  pen.Push(new(50,200,1,0,Phase:Contact.Down));pen.Push(new(1900,200,1,100,Phase:Contact.Move));
  if(taper){pen.Push(new(1600,360,1,200,Phase:Contact.Move));pen.Push(new(1500,170,1,300,Phase:Contact.Move));}
  pen.Push(new(1999,200,0,400,Phase:Contact.Up));return(page,pen);
 }
 [Fact]public void Q4(){var (p,_)=Make(false,false);Assert.NotEqual(0u,p.Pixel(1900,200));Assert.Equal(0u,p.Pixel(1999,200));}
 [Fact]public void Q5(){
  var (p,s)=Make(false,true);var (q,all)=Make(true,true);
  Assert.InRange(s.TailTiles,1,all.TailTiles-1);
  for(int i=0;i<p.Blocks.Length;i++)Assert.True((p.Blocks[i]??new uint[4096]).AsSpan().SequenceEqual(q.Blocks[i]??new uint[4096]));
  for(int x=50;x<=1900;x++)Assert.NotEqual(0u,p.Pixel(x,200));
  Assert.Equal(0u,p.Pixel(50,205));Assert.NotEqual(0u,p.Pixel(1500,170));
  Assert.Equal(2,s.Settings.Diameter(.001,200,300));
 }
 [Theory][InlineData(.05,0)][InlineData(.45,16)][InlineData(.8,32)]
 public void Q6_T5(double pressure,int width){
  var p=new Surface(128,64);var pen=new Stroke(p){Settings=new(){Tip=Tip.Round,Low=.1,High=.8}};
  pen.Push(new(64,32,pressure,0,Phase:Contact.Down));pen.Push(new(64,32,0,1,Phase:Contact.Up));
  Assert.Equal(width,Enumerable.Range(0,64).Count(y=>p.Pixel(64,y)>>24>=128));
 }
}
