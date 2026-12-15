using PenShell;
public partial class Board{
 async Task PainterChecks(SelfTest t){
  var app=(ShellView)shell!;
  await VerifyView(t);
  void Tap(double x,double y,bool eraser=false){
   var p=Camera.Screen(x,y);
   Feed(new(p.X,p.Y,1,10,Eraser:eraser),default);
   Feed(new(p.X,p.Y,0,11,Eraser:eraser),default);
  }
  var o=Win.PointToScreen(default);var mid=Camera.Document(PixelWidth/2,PixelHeight/2);
  int a=(int)mid.X,b=(int)mid.Y;
  foreach(string theme in new[]{"Light","Dark"}){
   app.Run("view.theme"+theme);
   await Task.Delay(120);
   int w=(int)Math.Round(Win.ClientSize.Width*Scale),h=(int)Math.Round(Win.ClientSize.Height*Scale);
   var shot=await ScreenCheck.Stable(Win,o.X,o.Y,w,h);
   ScreenCheck.Save(Path.Combine(AppContext.BaseDirectory,$"{Version}-{theme}.png"),shot,w,h);
   t.Check("Shell."+theme,Bounds.Width>=759&&Bounds.Height>=699,Bounds.ToString());
  }
  fg="#0000ff";Tap(a,b);Run("layer.new");fg="#ff0000";Tap(a,b);
  t.Check("UpperLayer",Doc.ColorAt(a,b)==0xff0000ff,"red over blue");
  Camera.Anchor(PixelWidth/2,PixelHeight/2,2.5,37,true);Tap(a,b,true);
  t.Check("T5",Doc.ColorAt(a,b)==0xffff0000&&current=="round","eraser through rotated mirror");
  Run("edit.undo");KeyHeld("tool.eraser",true);Tap(a,b);KeyHeld("tool.eraser",false);
  t.Check("HoldE",Doc.ColorAt(a,b)==0xffff0000&&current=="round","temporary eraser");
  Fit();hover=null;fg="#1c3566";if(Full)await HoldSpray(t);
 }
}
