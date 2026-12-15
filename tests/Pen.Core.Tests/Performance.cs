using Ink;
using System.Diagnostics;
public class Performance(ITestOutputHelper log){
 [Fact]public void PF7(){
  var d=new Document(4000,3000);d.Selected.Pixels.Edit(3)[0]=0xffffffff;d.Compose();
  Assert.Equal([3],d.Composite.Dirty);d.Composite.Dirty.Clear();
  d.Selected.Pixels.Edit(7)[1]=0xff000000;d.Compose();Assert.Equal([7],d.Composite.Dirty);
 }
 [Fact]public void PF6(){
  var d=new Document(2048,2048);
  foreach(var l in d.Layers)for(int y=0;y<4;y++)for(int x=0;x<4;x++)l.Pixels.Blocks[y*32+x]=Enumerable.Repeat(0x80404040u,4096).ToArray();
  d.Refresh();d.Compose();var sw=Stopwatch.StartNew();
  for(int i=0;i<100;i++)d.Compose();
  Assert.True(sw.Elapsed.TotalMilliseconds/100<12);
  log.WriteLine($"256 square composite {sw.Elapsed.TotalMilliseconds/100:F3} ms");
  var p=new Stroke(d.Selected.Pixels){Commit=d.Commit,Settings=new(){Tip=Tip.Round,Size=60}};
  for(int i=0;i<2;i++){
   p.Push(new(20,20,1,0,Phase:Contact.Down));p.Push(new(2000,2000,1,1,Phase:Contact.Move));d.Compose();d.Composite.Dirty.Clear();
   sw.Restart();p.Push(new(2000,2000,0,2,Phase:Contact.Up));sw.Stop();Assert.Empty(d.Selected.Pixels.Dirty);
  }
  log.WriteLine($"Commit {sw.Elapsed.TotalMilliseconds:F4} ms");Assert.True(sw.Elapsed.TotalMilliseconds<4);
 }
}
