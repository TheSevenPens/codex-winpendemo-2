namespace Ink;
public partial class BrushSettings{
 public double Low,High=1,Bend,PositionSmooth,PressureSmooth,Taper,MinWidth=1;
 public bool EndTaper;
 public double Curve(double p){
  #if FAULTS
  if(Faults.Is("ignore pressure curve"))return p;
  if(Faults.Is("no dead zone"))Low=0;
#endif
  if(p<=Low)return 0;if(p>=High)return 1;
  return Math.Pow((p-Low)/(High-Low),Math.Pow(4,-Bend));
 }
 public static double Filter(double old,double sample,double strength){
#if FAULTS
  if(Faults.Is("smoothing strength ignored"))return sample;
#endif
  return strength==0?sample:old+(sample-old)*(1-strength);
 }
 public static double Ramp(double position,double length){
  if(length<=0)return 1;var t=Math.Clamp(position/length,0,1);return t*t*(3-2*t);
 }
 public double Diameter(double pressure,double distance,double end)=>
  #if FAULTS
  Faults.Is("the dead zone still draws at the minimum width")&&pressure==0?MinWidth:
  Faults.Is("no minimum width")?Size*pressure*Ramp(distance,Taper):
#endif
  pressure<=0?0:Math.Max(MinWidth,Size*pressure*Ramp(distance,Taper)*(EndTaper?Ramp(end,Taper):1));
}
public partial class Stroke{
 double distance;
 Sample rawLast; internal Sample Smoothed=>last;
 readonly List<(Sample sample,double at)> history=[];
 HashSet<int>? clip;
 public int TailTiles{get;private set;}
 public bool FullTailOracle;
 bool Advanced=>Settings.Tip is Tip.Round or Tip.Eraser or Tip.Airbrush or Tip.Pencil;
 Sample Smooth(Sample s){
  rawLast=s;var b=Settings;
#if FAULTS
  if(Faults.Is("smoothing strength ignored (position)"))b.PositionSmooth=0;
#endif

  double p=b.Curve(s.Pressure);
  if(s.Phase==Contact.Down)return s with{Pressure=p};
  return s with{X=BrushSettings.Filter(last.X,s.X,b.PositionSmooth),Y=BrushSettings.Filter(last.Y,s.Y,b.PositionSmooth),
   Pressure=BrushSettings.Filter(last.Pressure,p,b.PressureSmooth)};
 }
 void FinishLine(){
#if FAULTS
  if(Faults.Is("no catch-up when the pen lifts"))return;
  if(Faults.Is("redraw whole taper"))FullTailOracle=true;
#endif
  if(last.X!=rawLast.X||last.Y!=rawLast.Y)Line(last with{X=rawLast.X,Y=rawLast.Y});
  if(!Settings.EndTaper||Settings.Taper<=0||history.Count==0)return;
  var tailStart=Math.Max(0,distance-Settings.Taper);
  var keys=new HashSet<int>();
  void Include(Sample sample){
   double r=Settings.Size*.5+2;
   for(int y=Math.Max(0,(int)(sample.Y-r))/64;y*64<Math.Min(page.Height,sample.Y+r);y++)
    for(int x=Math.Max(0,(int)(sample.X-r))/64;x*64<Math.Min(page.Width,sample.X+r);x++)keys.Add(y*page.Cols+x);
  }
  if(FullTailOracle||Settings.FlowMode)keys.UnionWith(masks.Keys);
  foreach(var (s,d) in history)if(d>=tailStart)Include(s);
  Include(last);
  TailTiles=keys.Count;
  foreach(int k in keys){
   if(!masks.TryGetValue(k,out var mask))continue;
   Array.Clear(mask);
   var block=page.Edit(k);
   if(page.Before[k] is {} old)old.CopyTo(block,0);else Array.Clear(block);
  }
  clip=keys;
  for(int i=0;i<history.Count;i++){
   var (p,d)=history[i];
#if FAULTS
  if(Faults.Is("only the end's own dabs redrawn, not the body passing through its tiles"))if(!FullTailOracle&&d<tailStart)continue;
#endif
  Stamp(p,d,distance-d);
   var (q,next)=i+1<history.Count?history[i+1]:(last,distance);
   if(next<tailStart)continue;

#if FAULTS
  if(Faults.Is("the tapered end redrawn with the dabs spaced for full width"))continue;
#endif
  for(double j=d+remaining;j<next-1e-8;j+=remaining){
    double t=(j-d)/(next-d);
    Stamp(q with{X=p.X+(q.X-p.X)*t,Y=p.Y+(q.Y-p.Y)*t,Pressure=p.Pressure+(q.Pressure-p.Pressure)*t},j,distance-j);
   }
  }

#if FAULTS
  if(Faults.Is("a tapered stroke stops short of where the pen lifted")){clip=null;return;}
#endif
  if(history[^1].at<distance)Stamp(last,distance,0);
  clip=null;
 }
}
