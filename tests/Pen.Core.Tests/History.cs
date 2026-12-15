using Ink;
public class History{
 static void Dot(Document d,int x,uint color=0xff0000ff){
  var p=d.Selected.Pixels;int key=x/64;
  p.Edit(key)[x%64]=color;d.Commit();
 }
 [Fact]public void L1_L2_L3(){
  var d=new Document(256,256);Dot(d,5);d.PreviewOpacity(.5,true);Assert.Equal(0xff8080ff,d.ColorAt(5,0));
  d.PreviewOpacity(1,true);d.Add();Dot(d,5,0xffff0000);d.Selected.Pixels.Edit(0)[5]=0;
  Assert.Equal(0xff0000ff,d.ColorAt(5,0));d.Commit();Assert.Equal(0xff0000ff,d.ColorAt(5,0));
  d.PreviewOpacity(.7,true);d.Selected.Pixels.Edit(0)[3]=Pixels.Scale(0xff123456,153);
  var preview=d.ColorAt(3,0);d.Commit();Assert.Equal(preview,d.ColorAt(3,0));
 }
 [Fact]public void L4_L5_L6(){
  var d=new Document(2048,2048);var id=d.Current;Dot(d,33);
  Assert.InRange(d.Bytes,1,4*16384);d.Add();var other=d.Current;Dot(d,45);d.PreviewOpacity(.3,false);d.PreviewOpacity(.4,true);
  d.Change(()=>d.Layers.First(x=>x.Id==id).Visible=false);d.Delete();
  Assert.Equal(6,d.Depth);d.Undo();Assert.Equal(other,d.Current);Assert.Equal(.4,d.Selected.Opacity);
  d.Undo();d.Undo();Assert.Equal(1,d.Selected.Opacity);d.Undo();Assert.Equal(0u,d.Selected.Pixels.Pixel(45,0));
  d.Undo();Assert.Equal(id,d.Current);d.Undo();Assert.Equal(0u,d.Selected.Pixels.Pixel(33,0));
  for(int i=0;i<6;i++)Assert.True(d.Redo());Assert.Equal(id,d.Current);Assert.False(d.Selected.Visible);
 }
 [Fact]public void L7(){
  var d=new Document(100,100){Budget=300000};
  for(uint i=1;i<=40;i++)Dot(d,3,i);
  Assert.True(d.Dropped>0&&d.Bytes<=d.Budget);
  while(d.Undo()){}Assert.Equal((uint)d.Dropped,d.Selected.Pixels.Pixel(3,0));while(d.Redo()){}Assert.Equal(40u,d.Selected.Pixels.Pixel(3,0));
  var full=new Document(4000,3000);var p=full.Selected.Pixels;
  for(int k=0;k<p.Blocks.Length;k++)p.Blocks[k]=new uint[4096];
  full.Delete();Assert.True(full.Bytes>=48000000);
 }
}
