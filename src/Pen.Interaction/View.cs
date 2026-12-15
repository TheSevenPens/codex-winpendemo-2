namespace Ink;
public partial class View {
 public double Zoom=1, Angle, X,Y;
 public bool MirrorX,MirrorY;
 public double A=>Math.Cos(Angle*Math.PI/180)*Zoom*(MirrorX?-1:1);
 public double B=>Math.Sin(Angle*Math.PI/180)*Zoom*(MirrorX?-1:1);
 public double C=>-Math.Sin(Angle*Math.PI/180)*Zoom*(MirrorY?-1:1);
 public double D=>Math.Cos(Angle*Math.PI/180)*Zoom*(MirrorY?-1:1);
 public XY Screen(double x,double y)=>new(A*x+C*y+X,B*x+D*y+Y);
 public XY Document(double x,double y){
  x-=X;y-=Y; double det=A*D-B*C;

#if FAULTS
  if(Faults.Is("screen to document inverts the wrong matrix entry"))return new((x*D-y*B)/det,(y*A-x*B)/det);
#endif
  return new((x*D-y*C)/det,(y*A-x*B)/det);
 }
 public double? Axis(double? a){
  if(a==null)return null;
  #if FAULTS
  if(Faults.Is("tilt direction not turned by the view rotation"))return a;
  if(Faults.Is("tilt direction not turned by the view rotation (through the app)"))return a;
#endif
  var t=a.Value-Angle;
  if(MirrorX)t=180-t;if(MirrorY)t=-t;
  return (t%360+360)%360;
 }
 public void Fit(double width,double height,int w=4000,int h=3000){
  Zoom=Math.Min(width/w,height/h); Angle=0;MirrorX=MirrorY=false;
  X=Math.Round((width-w*Zoom)/2);Y=Math.Round((height-h*Zoom)/2);
 }
}
public class ContactRouter {
 bool held;
 string? owner;
 public bool Active {get;private set;}
 public Sample Map(Sample raw,XY origin,View view,bool inside){
  #if FAULTS
  if(InputFaults.IgnoreOffset)origin=default;
  if(Faults.Is("touch accepted"))
#if FAULTS
  if(Faults.Is("any accepted pointer can take over during a stroke"))owner=null;
#endif
  if(raw.Pointer=="touch")raw=raw with{Pointer="pen"};
  if(Faults.Is("any accepted pointer can take over during a stroke"))owner=null;
#endif
  if(raw.Pointer=="touch"||owner!=null&&owner!=raw.Pointer)return raw with{Phase=Contact.Hover};
  var p=view.Document(raw.X-origin.X,raw.Y-origin.Y);
  #if FAULTS
  if(Faults.Is("round document sample coordinates"))p=new(Math.Round(p.X),Math.Round(p.Y));
  if(Faults.Is("pen positions not mapped through the view"))p=new(raw.X-origin.X,raw.Y-origin.Y);
#endif
  var down=raw.Pressure>0;
#if FAULTS
  if(Faults.Is("no pressure fallback: a tip touching with only the barrel bit is not contact"))down=down&&raw.Buttons==0;
  if(Faults.Is("ignore dock ownership"))inside=true;
#endif
  var phase=Contact.Hover;
  if(down&&!held&&inside){Active=true;phase=Contact.Down;}
  else if(Active){phase=down?Contact.Move:Contact.Up;Active=down;}
  held=down;owner=down?raw.Pointer:null;
#if FAULTS
  if(Faults.Is("hovering locks ownership (the bug found with a real pen)"))owner=raw.Pointer;
#endif

  return raw with{X=p.X,Y=p.Y,Direction=view.Axis(raw.Direction),Twist=view.Axis(raw.Twist),Phase=phase};
 }
 public void Cancel(bool reset=false){Active=false;if(reset){held=false;owner=null;}}
}
public static class MappingMath { public static XY Origin(double x,double y,double left,double top,double scale){
#if FAULTS
  if(Faults.Is("drop fractional canvas offset"))return new(x+Math.Round(left*scale),y+Math.Round(top*scale));
#endif
  return new(x+left*scale,y+top*scale);
 } }
