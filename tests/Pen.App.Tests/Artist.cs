using PenShell;
using PenShell.Conformance;
using Avalonia.Headless.XUnit;
public class Artist{
 [AvaloniaFact]public void T3_K6_K7_K8(){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   var b=(Board)o.App;b.Fit();var p=b.Camera.Screen(2000,1500);
   void Tap(){b.Feed(new(p.X,p.Y,1,0),default);b.Feed(new(p.X,p.Y,0,1),default);}
   b.SetValue("color.fg","#f0284c",Phase.End);Tap();
   var slot=new string?[8];slot[0]="#f0284c";b.SetValue("color.favorites",slot,Phase.End);
   b.Run("color.swap");Assert.Equal("#ffffff",b.Snapshot().Color!.Fg);
   b.KeyHeld("tool.eyedropperHeld",true);Tap();b.KeyHeld("tool.eyedropperHeld",false);
   Assert.Equal(1,b.Doc.Depth);Assert.Equal("#f0284c",b.Snapshot().Color!.Fg);
   Assert.Equal(slot,b.Snapshot().Color!.Favorites);
  }finally{o.Window.Close();}
 }
}
