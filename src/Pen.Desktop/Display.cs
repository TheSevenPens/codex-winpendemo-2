using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;

public sealed class Tiles:IDisposable{
 readonly Dictionary<int,SKBitmap> cache=[];
 readonly HashSet<int> touched=[];
 readonly Dictionary<int,SKImage> images=[];
 public int Copies=>touched.Count;
 public double DrawMs;
 internal volatile Diagnostics.RenderTimes? Times;
 public int Total;
 public void Update(Surface page){
  lock(cache){
   touched.Clear();
#if FAULTS
   if(Faults.Is("drop dirty uploads"))return;
#endif
   foreach(int k in page.Dirty){
    int x=k%page.Cols*64,y=k/page.Cols*64;
    int id=y/256*65536+x/256;
    if(!cache.TryGetValue(id,out var bitmap)){
     bitmap=new SKBitmap(256,256,SKColorType.Rgba8888,SKAlphaType.Premul);
     bitmap.Erase(SKColors.Transparent);cache[id]=bitmap;
    }
    var block=page.Blocks[k];var dst=bitmap.GetPixelSpan();
    for(int row=0;row<64;row++){
     var line=dst.Slice(((y%256+row)*256+x%256)*4,256);
     if(block==null)line.Clear();else System.Runtime.InteropServices.MemoryMarshal.AsBytes(block.AsSpan(64*row,64)).CopyTo(line);
    }
    touched.Add(id);
   }
   foreach(var id in touched){
    cache[id].NotifyPixelsChanged();
    if(images.Remove(id,out var previous))previous.Dispose();
   }
   Total+=Copies;page.Dirty.Clear();
  }
 }
 public void Dispose(){lock(cache){foreach(var b in cache.Values)b.Dispose();cache.Clear();foreach(var i in images.Values)i.Dispose();images.Clear();}}
 public sealed class Draw(Tiles owner,Rect bounds,View v,double scale,int w,int h):ICustomDrawOperation{
  public Rect Bounds=>bounds;
  readonly SKMatrix matrix=new((float)(v.A/scale),(float)(v.C/scale),(float)(v.X/scale),(float)(v.B/scale),(float)(v.D/scale),(float)(v.Y/scale),0,0,1);
  readonly bool smooth=v.Zoom<1||v.Angle%90!=0;
  public bool Equals(ICustomDrawOperation? other)=>false;
  public bool HitTest(Point p)=>bounds.Contains(p);
  public void Dispose(){}
  public void Render(ImmediateDrawingContext context){
   var start=Stopwatch.GetTimestamp();
   using var lease=context.TryGetFeature<ISkiaSharpApiLeaseFeature>()!.Lease();
   var c=lease.SkCanvas;c.Save();var m=matrix;c.Concat(in m);
   c.ClipRect(SKRect.Create(w,h));c.DrawColor(SKColors.White);
   lock(owner.cache){
    var sampling=new SKSamplingOptions(smooth?SKFilterMode.Linear:SKFilterMode.Nearest);
    foreach(var (id,b) in owner.cache){
     int x=(id&65535)*256,y=id/65536*256;
     if(c.QuickReject(SKRect.Create(x,y,256,256)))continue;
     if(!owner.images.TryGetValue(id,out var image))owner.images[id]=image=SKImage.FromBitmap(b);
     c.DrawImage(image,x,y,sampling);
    }
   }
   c.Restore();owner.DrawMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;owner.Times?.Add(owner.DrawMs);
  }
 }
}
public partial class Board{
 Surface page=new(4000,3000);
 Stroke stroke;
 Tiles tiles=new();
 public Board(string? version=null){Version=version??Desktop.Stage;PrepareTools();stroke=new(page);ConfigureStroke();if(Painter){Manager.New();Camera=Manager.Front.View;Rebind();}}
 public override void Render(DrawingContext context){
  var bounds=new Rect(Bounds.Size);
  context.FillRectangle(Brushes.DimGray,bounds);
  context.Custom(new Tiles.Draw(tiles,bounds,Camera,Scale,W,H));Outline(context);
 }
 void Present(long start){
  if(Painter){Doc.Compose();tiles.Update(Doc.Composite);}else tiles.Update(page);UpdatePanel();InvalidateVisual();
  shell?.FrameWork(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
 }
}









