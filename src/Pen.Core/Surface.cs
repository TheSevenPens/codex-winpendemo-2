namespace Ink;

// A missing block is transparent. The first write to a block retains its previous value.
public sealed class Surface(int width,int height){
 public const int Side=64;
 public readonly int Width=width,Height=height,Cols=(width+63)/64;
 public readonly uint[]?[] Blocks=new uint[((width+63)/64)*((height+63)/64)][];
 public readonly HashSet<int> Dirty=[];
 public Dictionary<int,uint[]?> Before=new();
 readonly Stack<uint[]> spare=[];
 // Stage 1 measures deposited alpha before display quantization. The painter
 // uses byte layers. A committed alpha block never changes during a stroke.
 public bool MeasureAlpha {get;set;}
 internal readonly Dictionary<int,float[]> Alpha=[];
 internal readonly Dictionary<int,float[]> LiveAlpha=[];
 readonly Stack<float[]> spareAlpha=[];
 internal float[] EditAlpha(int key,float[]? initial){
  if(LiveAlpha.TryGetValue(key,out var block))return block;
  if(!spareAlpha.TryPop(out block))block=new float[4096];
  if(initial==null)Array.Clear(block);else initial.CopyTo(block,0);
  return LiveAlpha[key]=block;
 }
 public double OpacityAt(int x,int y){
  int key=y/64*Cols+x/64;
  if(LiveAlpha.TryGetValue(key,out var b)||Alpha.TryGetValue(key,out b))return b[(y&63)*64+(x&63)];
  return (Pixel(x,y)>>24)/255d;
 }
 public uint[] Edit(int key){
  Dirty.Add(key);
  if(Before.TryAdd(key,Blocks[key])){
   if(!spare.TryPop(out var copy))copy=new uint[4096];
   if(Blocks[key] is {} old)old.CopyTo(copy,0);else Array.Clear(copy);
   Blocks[key]=copy;
  }
  return Blocks[key]!;
 }
 public uint Pixel(int x,int y)=>Blocks[y/64*Cols+x/64]?[(y&63)*64+(x&63)]??0;
 public void Finish(bool cancel){
#if FAULTS
  if(Faults.Is("a cancelled stroke is committed"))cancel=false;
#endif
  foreach(var (k,b) in Before){
   if(cancel){spare.Push(Blocks[k]!);Blocks[k]=b;Dirty.Add(k);}
   else if(b!=null)spare.Push(b);
  }
  foreach(var (key,block) in LiveAlpha){
#if FAULTS
   if(Faults.Is("allocate alpha on every stroke")){if(!cancel)Alpha[key]=block;continue;}
#endif
   if(cancel)spareAlpha.Push(block);
   else{
    if(Alpha.TryGetValue(key,out var previous))spareAlpha.Push(previous);
    Alpha[key]=block;
   }
  }
  LiveAlpha.Clear();Before.Clear();
 }
}
public partial class Stroke(Surface page){
 public double Size{get=>Settings.Size;set=>Settings.Size=value;}
 Sample last;
 public void Push(Sample s){
  if(Settings.Tip!=Tip.Fixed){Dynamic(s);return;}
  if(s.Phase is Contact.Cancel or Contact.Up){page.Finish(s.Phase==Contact.Cancel);return;}
  if(s.Phase==Contact.Hover)return;
  if(s.Phase==Contact.Down)last=s;
  double dx=s.X-last.X,dy=s.Y-last.Y;
  int count=Math.Max(1,(int)Math.Ceiling(Math.Sqrt(dx*dx+dy*dy)/Math.Max(.5,Size*.15)));
  for(int i=1;i<=count;i++)Dab(last.X+dx*i/count,last.Y+dy*i/count,Size*.5);
  last=s;
 }
 void Dab(double cx,double cy,double radius){
  int top=Math.Max(0,(int)(cy-radius)),bottom=Math.Min(page.Height,(int)Math.Ceiling(cy+radius));
  for(int y=top;y<bottom;y++){
   double dy=y+.5-cy,span=radius*radius-dy*dy;if(span<=0)continue;
   double dx=Math.Sqrt(span);
   int x=Math.Max(0,(int)Math.Ceiling(cx-dx-.5)),end=Math.Min(page.Width,(int)Math.Ceiling(cx+dx-.5));
   while(x<end){
    var block=page.Edit(y/64*page.Cols+x/64);int n=Math.Min(64-(x&63),end-x);
    block.AsSpan((y&63)*64+(x&63),n).Fill(0xff66351c);
    x+=n;
   }
  }
 }
}
