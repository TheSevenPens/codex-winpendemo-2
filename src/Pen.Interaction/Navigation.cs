namespace Ink;
public partial class View{
 public static readonly double[] Ladder=[.03125,.0625,1d/12,.125,1d/6,.25,1d/3,.5,2d/3,1,1.5,2,3,4,6,8,12,16,24,32,64];
 public double Next(bool up)=>
#if FAULTS
  Faults.Is("a zoom ladder without exactly 100%")&&Zoom==2d/3?1.5:
#endif
  up?Ladder.FirstOrDefault(z=>z>Zoom+1e-9,64):Ladder.LastOrDefault(z=>z<Zoom-1e-9,Ladder[0]);
 public void Anchor(double x,double y,double? zoom=null,double? angle=null,bool flipX=false,bool flipY=false){
  #if FAULTS
  if(Faults.Is("zoom and rotate about the cursor without moving the pan")){x=0;y=0;}
#endif
  var fixedPoint=Document(x,y);
  Zoom=Math.Clamp(zoom??Zoom,Ladder[0],64);
  Angle=(((angle??Angle)+180)%360+360)%360-180;
#if FAULTS
  if(Faults.Is("rotation angle not kept between -180° and 180°"))Angle=angle??Angle;
  if(Faults.Is("top-to-bottom mirroring ignored when mapping"))flipY=false;
#endif
  MirrorX^=flipX;MirrorY^=flipY;
  var result=Screen(fixedPoint.X,fixedPoint.Y);
  Pan(x-result.X,y-result.Y);
 }
 public void Pan(double dx,double dy){
  X+=dx;Y+=dy;
#if FAULTS
  if(Faults.Is("pan not rounded and smoothing on at 100%")||Faults.Is("pan not rounded and smoothing on at 100% (seen on screen)"))return;
#endif
  if(Zoom%1==0&&Angle%90==0){X=Math.Round(X);Y=Math.Round(Y);}
 }
 public bool Smooth=>
#if FAULTS
  Faults.Is("pan not rounded and smoothing on at 100% (seen on screen)")||
  Faults.Is("smoothing always on, even zoomed in")||
#endif
  Zoom<1||Angle%90!=0;
}
