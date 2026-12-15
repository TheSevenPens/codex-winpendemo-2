namespace Ink;
public partial class BrushSettings{
 public double Edge=1,Rate=30,Grain=.5;
 public bool Spray;
}
public partial class Stroke{
 double sprayCarry;
 public bool Spraying=>Settings.Tip==Tip.Airbrush&&Settings.Spray&&Settings.Rate>0;
 public void Advance(double seconds){

#if FAULTS
  if(Faults.Is("the airbrush only adds dabs when samples arrive"))return;
  if(Faults.Is("the airbrush sprays while held still by default"))Settings.Spray=true;
#endif
  if(!Spraying)return;

#if FAULTS
  if(Faults.Is("airbrush rate ignored"))Settings.Rate=30;
#endif
  sprayCarry+=seconds*Settings.Rate;
  while(sprayCarry>=1){Stamp(last,distance);sprayCarry--;}
 }
 static double Grain(int x,int y){
  uint hash=unchecked((uint)x*374761393u+(uint)y*668265263u);
  hash=(hash^(hash>>13))*1274126177u;
  return ((hash^(hash>>16))&255)/255d;
 }
}
