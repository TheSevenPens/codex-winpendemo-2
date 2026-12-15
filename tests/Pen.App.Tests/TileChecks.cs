using Ink;
public class TileChecks {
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
 [Fact]public void WP2(){
  var samples=Recording.Load(Path.Combine(AppContext.BaseDirectory,"recordings","fast-stroke.json"));
  var page=new Surface(4000,3000);var pen=new Stroke(page);using var tiles=new Tiles();var route=new ContactRouter();var view=new View();
  void Play(){
   for(int i=0;i<samples.Length;i++){
    pen.Push(route.Map(samples[i],default,view,true));
    if(i%3==2)tiles.Update(page);
   }
  }
  for(int i=0;i<4;i++)Play();
  long bytes=GC.GetAllocatedBytesForCurrentThread();Play();bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
  Assert.True(bytes<65536,$"allocated {bytes}");
 }
}
