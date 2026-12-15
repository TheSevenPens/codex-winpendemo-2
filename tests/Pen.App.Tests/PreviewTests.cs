using Avalonia.Headless.XUnit;
using PenShell;
public class PreviewTests{
 [AvaloniaFact]public void T6(){
  var b=new Board("2B");var p=b.Preview();Assert.Contains(p.Blocks,x=>x!=null);
  b.SetValue("brush.opacity",0,Phase.End);Assert.All(b.Preview().Blocks,x=>Assert.True(x==null||x.All(c=>c==0)));
  b.Run("tool.eraser");Assert.Contains(b.Preview().Blocks,x=>x!=null&&x.Any(c=>c!=0xff986444));
  Assert.False(b.Doc.Dirty);Assert.Equal(0,b.Doc.Depth);Assert.All(b.Doc.Selected.Pixels.Blocks,Assert.Null);
 }
}
