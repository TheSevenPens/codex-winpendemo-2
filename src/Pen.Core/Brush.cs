namespace Ink;
public enum Tip { Fixed, Width, Opacity, Direction, Amount, Rotation, Round, Eraser, Airbrush, Pencil }
public partial class BrushSettings{
 public Tip Tip;
 public double Size=32,Spacing=.15,Minimum=.1,Opacity=1,Flow=1,Hardness=1;
 public bool Erase,AlphaLock,FlowMode;
 public uint Color=0xff66351c;
 public BrushSettings Copy()=>(BrushSettings)MemberwiseClone();
}
public readonly record struct Dab(double X,double Y,double Diameter,double Minor,double Angle,double Alpha);
public partial class Stroke{
 public BrushSettings Settings=new();
 public Action<Dab>? Observe;
 public Action? Commit;
 readonly Dictionary<int,float[]> masks=[];
 readonly Stack<float[]> pool=[];
 double remaining;
 public static double Deposit(double previous,double value,bool flow)=>flow?previous+(1-previous)*value:Math.Max(previous,value);
 public static Dab Shape(BrushSettings b,Sample p){

#if FAULTS
  if(Faults.Is("no width floor"))b.Minimum=0;
#endif
  double d=b.Size;
  if(b.Tip is Tip.Width or Tip.Round or Tip.Eraser or Tip.Pencil)d*=b.Minimum+(1-b.Minimum)*p.Pressure;
  double minor=d,angle=0;

#if FAULTS
  if(Faults.Is("the pencil ignores how far the pen leans"))p=p with{Lean=0};
#endif
  switch(b.Tip){
   case Tip.Direction: case Tip.Rotation:minor=d*.28;angle=(b.Tip==Tip.Direction?p.Direction:p.Twist)??0;break;
   case Tip.Amount:case Tip.Pencil:angle=p.Direction??0;minor=d*.32;d=minor+(d-minor)*Math.Clamp((p.Lean??0)/70,0,1);break;
  }
  return new(p.X,p.Y,d,minor,angle,b.Opacity*(b.Tip==Tip.Opacity?p.Pressure:1));
 }
 void Dynamic(Sample s){
  if(s.Phase==Contact.Hover)return;
  if(s.Phase is Contact.Cancel or Contact.Up){
#if FAULTS
   if(Faults.Is("the release sample is always drawn")&&s.Phase==Contact.Up)Stamp(s);
#endif
   if(Advanced&&s.Phase==Contact.Up)FinishLine();
   foreach(var m in masks.Values)pool.Push(m);
   masks.Clear();
   if(s.Phase==Contact.Up&&Commit!=null)Commit();else page.Finish(s.Phase==Contact.Cancel);return;
  }
  if(Advanced)s=Smooth(s);
  if(s.Phase==Contact.Down){sprayCarry=0;distance=0;history.Clear();Stamp(s,0);last=s;return;}
  Line(s);
 }
 void Line(Sample s){
  double dx=s.X-last.X,dy=s.Y-last.Y,len=Math.Sqrt(dx*dx+dy*dy);

#if FAULTS
  if(Faults.Is("a long input gap stamps an extra, larger dab"))if(s.Us-last.Us>25000)Stamp(last with{Pressure=1});
  if(Faults.Is("repeat stationary dabs"))if(len==0)Stamp(s);
  if(Faults.Is("spacing in whole pixels"))remaining=Math.Round(remaining);
  if(Faults.Is("forget distance between reports"))remaining=Settings.Spacing*Settings.Size;
#endif
  double at=remaining;
#if FAULTS
  if(Faults.Is("reset spacing"))at=.5;
#endif
  while(at<=len+1e-10&&len>0){
   double t=Math.Min(1,at/len);
   var pressure=last.Pressure+(s.Pressure-last.Pressure)*t;
#if FAULTS
   if(Faults.Is("pressure not interpolated between samples"))pressure=last.Pressure;
#endif
   Stamp(s with{X=last.X+dx*t,Y=last.Y+dy*t,Pressure=pressure},distance+at);
   at+=remaining;
  }
  distance+=len;remaining=Math.Max(1e-9,at-len);last=s;
 }
 void Stamp(Sample s,double at=0,double end=double.PositiveInfinity){
  if(Settings.EndTaper&&Settings.Taper>0&&clip==null)history.Add((s,at));
  var dab=Shape(Settings,s);
  if(Advanced){
   var d=Settings.Diameter(s.Pressure,at,end);
   if(Settings.Tip==Tip.Pencil){double factor=d/Math.Max(dab.Diameter,1e-12);dab=dab with{Diameter=d,Minor=dab.Minor*factor};}
   else dab=dab with{Diameter=d,Minor=d};
  }
  Observe?.Invoke(dab);
  remaining=Math.Max(.5,dab.Minor*Settings.Spacing);

#if FAULTS
  if(Faults.Is("dabs spaced three diameters apart"))remaining=Math.Max(.5,dab.Diameter*3);
  if(Faults.Is("dabs at the start spaced for full width, ignoring the taper"))if(clip==null)remaining=Settings.Size*Settings.Spacing;
#endif
  var b=Settings;
#if FAULTS
  if(Faults.Is("the eraser paints instead of removing paint"))b.Erase=false;
#endif

  double rx=dab.Diameter*.5,ry=dab.Minor*.5;if(rx<=0||ry<=0)return;
  double angle=dab.Angle*Math.PI/180,c=Math.Cos(angle),sn=Math.Sin(angle);
  double halfW=Math.Sqrt(rx*rx*c*c+ry*ry*sn*sn)+1,halfH=Math.Sqrt(rx*rx*sn*sn+ry*ry*c*c)+1;
  int left=Math.Max(0,(int)(s.X-halfW)),right=Math.Min(page.Width,(int)Math.Ceiling(s.X+halfW));
  int top=Math.Max(0,(int)(s.Y-halfH)),bottom=Math.Min(page.Height,(int)Math.Ceiling(s.Y+halfH));
  // A captured pointer can cross the page while still over its padded last tile.
  // Keep spacing above, but never allocate or clamp an empty intersection.
#if FAULTS
  if(!Faults.Is("clamp outside final tile"))
#endif
  if(left>=right||top>=bottom)return;

#if FAULTS
  if(Faults.Is("eraser bit ignored"))s=s with{Eraser=false};
#endif
  uint color=s.Eraser&&!b.Erase?0xff2020e5:b.Color;
  double invX=1/(rx*rx),invY=1/(ry*ry);
  bool round=rx==ry,hard=b.Hardness>=1;

#if FAULTS
  if(Faults.Is("anti-aliasing None treated as the default soft edge"))if(b.Edge==0)b.Edge=1;
  if(Faults.Is("every anti-aliasing level gives the same edge"))b.Edge=1;
#endif
  double edge=b.Edge,inner=Math.Max(0,rx-edge/2),inner2=inner*inner,outer2=(rx+edge/2)*(rx+edge/2);
  for(int by=top/64;by*64<bottom;by++)for(int bx=left/64;bx*64<right;bx++){
   int x0=Math.Max(left,bx*64),x1=Math.Min(right,bx*64+64);
   int y0=Math.Max(top,by*64),y1=Math.Min(bottom,by*64+64);
   int key=by*page.Cols+bx;
   if(clip!=null&&!clip.Contains(key))continue;
   if(round){
    double l=Math.Clamp(s.X,x0,x1)-s.X,h=Math.Clamp(s.Y,y0,y1)-s.Y;
    if(l*l+h*h>=outer2)continue;
   }
   var dest=page.Edit(key);var source=page.Before[key];
   if(!masks.TryGetValue(key,out var mask)){
    if(!pool.TryPop(out mask))mask=new float[4096];else Array.Clear(mask);
    masks.Add(key,mask);
   }
   float[]? precise=null,initial=null;
   if(page.MeasureAlpha){
    page.Alpha.TryGetValue(key,out initial);
    precise=page.EditAlpha(key,initial);

   }
   for(int y=y0;y<y1;y++){
    double dy=y+.5-s.Y,dy2=dy*dy;
    int index=(y&63)*64+(x0&63);
    for(int x=x0;x<x1;x++,index++){
     if(mask[index]>=1)continue;
     double dx=x+.5-s.X,a;
     if(round){
      var dist=dx*dx+dy2;if(dist>=outer2)continue;
      a=dist<=inner2||edge==0?1:Math.Clamp(.5+(rx-Math.Sqrt(dist))/edge,0,1);
      if(!hard)a=Math.Min(a,Math.Clamp((1-Math.Sqrt(dist)/rx)/(1-b.Hardness),0,1));
     }else{
      double u=dx*c+dy*sn,v=dy*c-dx*sn;
      double gu=u*invX,gv=v*invY;
      double q=u*gu+v*gv;
      if(q>1+2/ry)continue;
      a=q<.000001?1:Math.Clamp(.5+(1-q)/(2*Math.Sqrt(gu*gu+gv*gv)),0,1);
      if(!hard)a*=Math.Clamp((1-Math.Sqrt(q))/(1-b.Hardness),0,1);
     }
     if(b.Tip==Tip.Pencil)a*=1-b.Grain*Grain(x,y);
     if(a<=0)continue;
     #if FAULTS
     if(Faults.Is("stroke blend adds dabs source-over instead of keeping the maximum"))mask[index]=(float)Deposit(mask[index],a*dab.Alpha,true);
  if(Faults.Is("ignore flow"))b.FlowMode=false;
  if(Faults.Is("opaque opacity brush"))dab=dab with{Alpha=1};
#endif
  var alpha=Deposit(mask[index],a*(b.FlowMode?b.Flow:dab.Alpha),b.FlowMode);
     if(alpha<=mask[index])continue;
     mask[index]=(float)alpha;
     var deposited=alpha*(b.FlowMode?dab.Alpha:1);
     int amount=Pixels.Byte(deposited);
     if(precise!=null)precise[index]=(float)((b.Erase?0:deposited)+(1-deposited)*(initial?[index]??0));
     uint old=source?[index]??0;
     dest[index]=b.Erase?Pixels.Scale(old,255-amount):b.AlphaLock?
       Pixels.Scale(Pixels.Scale(color,(int)(old>>24)),amount)+Pixels.Scale(old,255-amount):
       Pixels.Over(Pixels.Scale(color,amount),old);
    }
   }
  }
 }
}
