using Ink;
public class Geometry{
 [Fact]public void S1(){
  for(int y=0;y<64;y++)for(int x=0;x<64;x++)Assert.Equal(x>=5&&x<15&&y>=5&&y<15?1:0,Pixels.Area(x,y,5,5,10,10));
 }
 [Fact]public void S2(){foreach(int x in new[]{0,1})Assert.Equal(.5,Pixels.Area(x,0,.5,0,1,1),6);}
 [Fact]public void S3(){
  foreach(double a in new[]{0,5,15,30,44,45,46,65,90,135,190,315}){
   double c=Math.Cos(a*Math.PI/180),s=Math.Sin(a*Math.PI/180);bool flip=Math.Abs(s)>Math.Abs(c);
   XY p=new(80-70*c,80-70*s),q=new(80+70*c,80+70*s);
   for(int i=41;i<119;i++){
    double ideal=80+(i+.5-80)*(flip?c/s:s/c),sum=0,total=0;
    for(int j=0;j<160;j++){double w=Pixels.Segment(flip?j:i,flip?i:j,p,q,3);sum+=w*(j+.5);total+=w;}
    Assert.True(Math.Abs(ideal-sum/total)<.1,$"{a} at {i}");
   }
  }
 }
 [Fact]public void Golden(){
  var path=Path.GetFullPath("../../../../golden/coverage.json",AppContext.BaseDirectory);
  var expected=System.Text.Json.JsonSerializer.Deserialize<int[]>(File.ReadAllText(path))!;
  var page=new Surface(32,32);var pen=new Stroke(page){Settings=new(){Tip=Tip.Round,Size=15}};
  pen.Push(new(15.375,17.125,1,0,Phase:Contact.Down));
  Assert.Equal(expected,Enumerable.Range(0,1024).Select(i=>(int)(page.Pixel(i%32,i/32)>>24)));
 }
 [Fact]public void S4(){
  double area=0;for(int i=0;i<1024;i++){double x=i%32-15.5,y=i/32-15.5;area+=Pixels.Disk(x*x+y*y,5);}
  Assert.True(Math.Abs(area/(Math.PI*25)-1)<.01);
 }
 [Fact]public void D5(){
  var page=new Surface(77,81);page.Edit(3)[0]=123;page.Finish(false);
  page=Pixels.Grow(page,801,802);Assert.Equal(123u,page.Pixel(64,64));page.Edit(12+12*page.Cols)[32*64+32]=77;
  Assert.Equal(77u,page.Pixel(800,800));Assert.Same(page,Pixels.Grow(page,21,11));
 }
 [Fact]public void C1(){
  Assert.Equal(0xff7f7f7fu,Pixels.Over(0x80000000,0xffffffff));
  for(uint a=0;a<=255;a++)for(int b=0;b<=255;b++)Assert.Equal((uint)Math.Round(a*b/255d)*0x01010101,Pixels.Scale(a*0x01010101,b));
 }
}
