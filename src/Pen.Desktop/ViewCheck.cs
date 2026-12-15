public partial class Board{
 async Task VerifyView(SelfTest t){
  var clock=Stopwatch.StartNew();
  void Upload(){Present(Stopwatch.GetTimestamp());}
  Camera=new View{X=100,Y=100};
  var block=page.Edit(0);var colors=new uint[4096];var rng=new Random(148);
  for(int i=0;i<4096;i++){
   uint c=colors[i]=(uint)rng.Next(0x1000000);
   block[i]=0xff000000u|(c>>16)|(c&0xff00)|((c&255)<<16);
  }
  Upload();var first=await CanvasShot();
  var partial=clock.Elapsed.TotalMilliseconds;clock.Restart();
  Camera=new View{X=200,Y=100,Angle=90};InvalidateVisual();var second=await CanvasShot();
  var whole=clock.Elapsed.TotalMilliseconds;
  bool same=true;
  for(int i=0;i<4096;i++){
   int x=i%64,y=i/64;
   same&=(first[(100+y)*PixelWidth+100+x]&0xffffff)==colors[i]&&(second[(100+x)*PixelWidth+199-y]&0xffffff)==colors[i];
  }
  t.Check("V3/V4",same,"4096 distinct positions, 0 and 90 degrees");
  t.Check("PF7",tiles.Copies==1,$"one upload for 64 square, transform redraw, screen settle included {partial:F1} / {whole:F1} ms");
  block=page.Edit(0);for(int i=0;i<4096;i++)block[i]=((i/64+i%64)&1)==1?0xffffffff:0xff000000;
  Camera=new View{X=100,Y=100,Zoom=4};Upload();var large=await CanvasShot();
  bool sharp=true;
  for(int i=0;i<256;i++)for(int j=0;j<256;j++)sharp&=(large[(100+j)*PixelWidth+100+i]&255)==(((i/4+j/4)&1)*255);
  Camera.Zoom=.25;InvalidateVisual();var small=await CanvasShot();
  bool gray=true;
  for(int i=1;i<15;i++)for(int j=1;j<15;j++)gray&=(small[(100+j)*PixelWidth+100+i]&255) is >=126 and <=129;
  t.Check("V5",sharp&&gray,$"4x sharp {sharp}, quarter-size gray {gray}");
  page.Finish(true);Camera=Manager.Front.View;Fit();Upload();
 }
}
