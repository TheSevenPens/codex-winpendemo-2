using Avalonia.Styling;
using PenShell;
public class PressureGraph:Control{
 readonly double[] samples=new double[180];
 public int Count{get;private set;}
 readonly Avalonia.Media.Pen line=new(new SolidColorBrush(Color.Parse("#19ac97")),1.8);
 readonly Avalonia.Media.Pen grid=new(new SolidColorBrush(Color.Parse("#40888888")),1);
 public void Add(double p){samples[Count++%samples.Length]=p;InvalidateVisual();}
 public override void Render(DrawingContext dc){
  var w=Bounds.Width;var h=Bounds.Height-4;
  for(int j=0;j<=4;j++)dc.DrawLine(grid,new(0,2+j*h/4),new(w,2+j*h/4));
  Point? prev=null;
  for(int i=Math.Max(0,Count-samples.Length);i<Count;i++){
   var cur=new Point(w*(1-(Count-1-i)/179d),2+h*(1-samples[i%samples.Length]));
   if(prev is Point p)dc.DrawLine(line,p,cur);prev=cur;
  }
 }
}
public partial class Board{
 readonly PressureGraph graph=new(){Height=96};
 static readonly BrushInfo[] testBrushes=new[]{"Width","Opacity","Direction","Amount","Rotation"}.Select(x=>new BrushInfo(x,x,"brush",false)).ToArray();
 Sample? hover;
 readonly Avalonia.Media.Pen light=new(Brushes.White,3),dark=new(Brushes.Black,1);
 void Outline(DrawingContext c){

#if FAULTS
  if(Faults.Is("missing hover outline"))return;
#endif
  if(hover is not Sample s||Version=="0")return;
  var b=stroke.Settings;
  if(Version=="1"&&b.Tip is not(Tip.Direction or Tip.Amount or Tip.Rotation))return;
  var d=Stroke.Shape(b,s with{Pressure=1});
  var p=Camera.Screen(s.X,s.Y);
  var a=d.Angle*Math.PI/180;
  var angle=Math.Atan2(Camera.B*Math.Cos(a)+Camera.D*Math.Sin(a),Camera.A*Math.Cos(a)+Camera.C*Math.Sin(a));
  double radius=Camera.Zoom/Scale*(Version=="1"?1.7:.5);
  using(c.PushTransform(Matrix.CreateRotation(angle)*Matrix.CreateTranslation(p.X/Scale,p.Y/Scale))){
   c.DrawEllipse(null,light,default,d.Diameter*radius,d.Minor*radius);
   c.DrawEllipse(null,dark,default,d.Diameter*radius,d.Minor*radius);
  }
 }
 async Task LayoutTest(SelfTest t){
  var o=Win.PointToScreen(default);var original=Win.RequestedThemeVariant;
  foreach(var theme in new[]{ThemeVariant.Light,ThemeVariant.Dark}){
   Win.RequestedThemeVariant=theme;
   await Task.Delay(140);
   var at=graph.TranslatePoint(default,Win)!.Value;
   bool ok=Bounds.Width>=695&&Bounds.Height>=639&&at.Y+graph.Bounds.Height<=Win.ClientSize.Height;
   t.Check("Layout",ok,$"{theme} canvas {Bounds} chart bottom {at.Y+graph.Bounds.Height:F1}");
   int w=(int)Math.Round(Win.ClientSize.Width*Scale),h=(int)Math.Round(Win.ClientSize.Height*Scale);
   var shot=await ScreenCheck.Stable(Win,o.X,o.Y,w,h);
   ScreenCheck.Save(Path.Combine(AppContext.BaseDirectory,$"tester-{theme}.png"),shot,w,h);
  }
  Win.RequestedThemeVariant=original;
 }
 void TestTester(SelfTest t){
  var o=Origin();int count=graph.Count;
  Feed(new(o.X+50,o.Y+60,1,0,Eraser:true),o);Feed(new(o.X+50,o.Y+60,0,1),o);
  var p=page.Pixel(50,60);
  t.Check("I13",p!=0&&(p&255)>((p>>16)&255),"eraser red");
  Feed(new(o.X+65,o.Y+72,.7,2),o);ResetSurface();Feed(new(o.X+77,o.Y+78,.7,3),o);Feed(new(o.X+99,o.Y+98,0,4),o);
  t.Check("I10",!route.Active&&page.Blocks.All(b=>b==null),"clear mid contact");
  t.Check("Graph",graph.Count-count==5,"one per sample");
  Feed(new(o.X+40,o.Y+40,0,5),o);bool visible=hover!=null;
  Feed(new(o.X-4,o.Y+40,0,6),o);t.Check("I11",visible&&hover==null,"exit hides outline");
 }
}
