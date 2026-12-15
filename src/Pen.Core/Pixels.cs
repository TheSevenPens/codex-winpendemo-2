namespace Ink;
public static class Pixels{
 public static double Area(int x,int y,double left,double top,double width,double height){
#if FAULTS
  if(Faults.Is("round rectangle origin"))left=Math.Round(left);
  if(Faults.Is("inclusive right edge"))width++;
#endif
  return Math.Max(0,Math.Min(x+1,left+width)-Math.Max(x,left))*Math.Max(0,Math.Min(y+1,top+height)-Math.Max(y,top));
 }
 public static double Disk(double squared,double radius){
#if FAULTS
  if(Faults.Is("binary disk"))return squared<=radius*radius?1:0;
#endif
  return Math.Clamp(radius+.5-Math.Sqrt(squared),0,1);
 }
 public static double Segment(int x,int y,XY a,XY b,double width){
  double dx=b.X-a.X,dy=b.Y-a.Y,px=x+.5-a.X,py=y+.5-a.Y;

#if FAULTS
  if(Faults.Is("snap line start"))px+=.5;
#endif
  double len=dx*dx+dy*dy,t=len==0?0:Math.Clamp((px*dx+py*dy)/len,0,1);
  px-=t*dx;py-=t*dy;return Disk(px*px+py*py,width/2);
 }
 public static int Byte(double a)=>Math.Clamp((int)(a*255+.5),0,255);
 public static uint Scale(uint rgba,int alpha){
  uint lo=(rgba&0x00ff00ff)*(uint)alpha+0x00800080;
  uint hi=((rgba>>8)&0x00ff00ff)*(uint)alpha+0x00800080;

#if FAULTS
  if(Faults.Is("divide by 256"))return (lo>>8&0x00ff00ff)|(hi&0xff00ff00);
#endif
  lo+=lo>>8&0x00ff00ff;hi+=hi>>8&0x00ff00ff;
  return (lo>>8&0x00ff00ff)|(hi&0xff00ff00);
 }
 public static uint Over(uint src,uint dst)=>src+Scale(dst,255-(int)(src>>24));
 public static Surface Grow(Surface old,int w,int h){
  #if FAULTS
  if(Faults.Is("document not grown when the canvas grows"))return old;
#endif
  if(w<=old.Width&&h<=old.Height)return old;
  var p=new Surface(Math.Max(w,old.Width),Math.Max(h,old.Height)){MeasureAlpha=old.MeasureAlpha};
  for(int i=0;i<old.Blocks.Length;i++)if(old.Blocks[i]!=null){
   int k=i/old.Cols*p.Cols+i%old.Cols;if(old.Alpha.TryGetValue(i,out var a))p.Alpha[k]=a;p.Blocks[k]=old.Blocks[i];p.Dirty.Add(k);
  }
  return p;
 }
}
