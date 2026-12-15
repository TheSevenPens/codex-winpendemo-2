using PenShell;
public class OptionsTests{
 [Fact]public void SettingsAndKeys(){
  var b=new Board("2A");double Size()=>b.Snapshot().Settings![0].Value;
  void Set(double n)=>b.SetValue("brush.size",n,Phase.End);
  double Grow(double start){Set(start);for(int i=0;i<5;i++)b.Run("brush.larger");return Size()/start;}
  Assert.InRange(Math.Abs(Grow(20)-Grow(100)),0,.12);
  Set(3);b.Run("brush.larger");Assert.Equal(4,Size());Set(300);b.Run("brush.larger");Assert.Equal(300,Size());b.Run("brush.smaller");Assert.True(Size()<300);
  Set(32);b.SetValue("brush.low",10,Phase.End);b.SetValue("brush.high",80,Phase.End);
  b.KeyHeld("tool.eraser",true);b.KeyHeld("tool.eraser",false);Assert.Equal("eraser",b.Snapshot().CurrentBrushId);
  Set(90);b.SetValue("brush.low",30,Phase.End);b.Run("tool.brush");Assert.Equal(32,Size());Assert.Equal(10,b.Snapshot().Settings![2].Value);
 }
}
