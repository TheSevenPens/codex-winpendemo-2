using Ink;
public class Recovery{
 [Theory][InlineData(true)][InlineData(false)]
 public void AR5(bool undo){
  var d=new Document(256,128);
  void Paint(uint c){
   for(int i=0;i<3;i++)d.Selected.Pixels.Edit(i)[10]=c;
   d.Commit();
  }
  Paint(0xff00ffff);Paint(0xffffffff);Paint(0xff008877);
  if(!undo)d.Undo();
  var before=d.Flatten(false);var current=d.Current;var rev=d.Revision;var position=d.Position;
  d.AfterExchange=n=>{if(n==1)throw new InvalidDataException("tile 2 would not decompress");};
  Assert.False(undo?d.Undo():d.Redo());
  Assert.Equal(before,d.Flatten(false));Assert.Equal(current,d.Current);Assert.Equal(rev,d.Revision);
  Assert.Equal(position,d.Position);Assert.Contains("tile 2",d.LastError);
  Assert.False(d.CanRedo);Assert.Equal(2,d.Depth);
  d.AfterExchange=null;Assert.True(d.Undo());Assert.Null(d.LastError);
  for(int k=0;k<3;k++)Assert.Equal(0xff00ffffu,d.Selected.Pixels.Pixel(10+64*k,0));
  Paint(0xffff0000);Assert.Equal(2,d.Depth);Assert.True(d.Undo());Assert.True(d.Redo());
  Assert.Equal(0xffff0000u,d.Selected.Pixels.Pixel(10,0));
 }
}
