using System.Runtime.CompilerServices;
[assembly:InternalsVisibleTo("Pen.App.Tests")]
public partial class Board{
 internal bool HasContact=>route.Active;
 internal bool HasOutline=>hover!=null;
 internal int PendingMouse=>mouse.Count;
 internal Surface CurrentSurface=>page;
 internal void LoseContact(){
#if FAULTS
  if(Faults.Is("lost pointer capture not handled"))return;
#endif
  mouseDown=false;mouse.Clear();Cancel(true);}
}
