using Ink;
public class TileChecks(ITestOutputHelper log) {
 [Theory][InlineData(1)][InlineData(3)]
 public void WP1_PF3(int scale){
  var page=new Surface(4000,3000);using var screen=new Tiles();
  int key=page.Cols*scale+scale;
  void Paint(){page.Edit(key).AsSpan().Fill(0xff11cc22);screen.Update(page);page.Finish(false);}
  for(int i=0;i<50;i++)Paint();
  var clock=System.Diagnostics.Stopwatch.StartNew();
  for(int i=0;i<500;i++)Paint();
  Assert.True(clock.Elapsed.TotalMilliseconds/500<.5);
  Assert.Equal(1,screen.Copies);screen.Update(page);Assert.Equal(0,screen.Copies);
 }
 [Theory]
 [InlineData(Tip.Fixed)][InlineData(Tip.Width)][InlineData(Tip.Opacity)]
 [InlineData(Tip.Direction)][InlineData(Tip.Amount)][InlineData(Tip.Rotation)]
 [InlineData(Tip.Round)][InlineData(Tip.Eraser)][InlineData(Tip.Airbrush)][InlineData(Tip.Pencil)]
 public void WP2(Tip tip){
  var samples=Recording.Load(Path.Combine(AppContext.BaseDirectory,"recordings","fast-stroke.json"));
  var page=new Surface(4000,3000);page.MeasureAlpha=tip is >=Tip.Width and <=Tip.Rotation;
  var pen=new Stroke(page){Settings=new(){Tip=tip,Size=tip switch{Tip.Eraser=>64,Tip.Airbrush=>90,Tip.Pencil=>25,_=>32},
    FlowMode=tip==Tip.Airbrush,Erase=tip==Tip.Eraser}};using var tiles=new Tiles();var route=new ContactRouter();var view=new View();
  void Play(){
   for(int i=0;i<samples.Length;i++){
    pen.Push(route.Map(samples[i],default,view,true));
    if(i%3==2)tiles.Update(page);
   }
  }
  for(int i=0;i<4;i++)Play();
  long bytes=GC.GetAllocatedBytesForCurrentThread();Play();bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
  log.WriteLine($"{tip}: {bytes} allocated bytes");
  Assert.True(bytes<65536,$"allocated {bytes}");
 }
}
