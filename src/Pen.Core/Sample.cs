namespace Ink;
public enum Contact { Hover, Down, Move, Up, Cancel }
public readonly record struct Sample(double X,double Y,double Pressure,double Us,double? Lean=null,double? Direction=null,double? Twist=null,int Buttons=0,bool Eraser=false,string Pointer="pen",Contact Phase=Contact.Hover,double? TiltX=null,double? TiltY=null);
public readonly record struct XY(double X,double Y);
