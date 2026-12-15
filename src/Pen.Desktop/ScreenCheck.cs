using System.Runtime.InteropServices;
using SkiaSharp;

// All coordinates here are physical screen pixels. Capture only the app's client area.
internal static class ScreenCheck {
 [DllImport("user32")] public static extern nint GetForegroundWindow();
 [DllImport("user32")] public static extern bool SetForegroundWindow(nint handle);
 [DllImport("user32")] static extern nint WindowFromPoint(PixelPoint point);
 [DllImport("user32")] static extern nint GetAncestor(nint hwnd,uint flag);
 public static nint OwnerAt(PixelPoint p)=>GetAncestor(WindowFromPoint(p),2);
 [DllImport("user32")] static extern nint GetDC(nint window);
 [DllImport("user32")] static extern int ReleaseDC(nint window,nint dc);
 [DllImport("gdi32")] static extern nint CreateCompatibleDC(nint dc);
 [DllImport("gdi32")] static extern nint CreateCompatibleBitmap(nint dc,int w,int h);
 [DllImport("gdi32")] static extern nint SelectObject(nint dc,nint obj);
 [DllImport("gdi32")] static extern bool DeleteObject(nint obj);
 [DllImport("gdi32")] static extern bool DeleteDC(nint dc);
 [DllImport("gdi32")] static extern bool BitBlt(nint dst,int dx,int dy,int w,int h,nint src,int x,int y,uint op);
 [DllImport("gdi32")] static extern int GetDIBits(nint dc,nint bmp,uint first,uint rows,[Out] uint[] bits,int[] info,uint mode);
 public sealed class Covered:Exception{}
 public static bool InFront(Window win)=>GetForegroundWindow()==win.TryGetPlatformHandle()?.Handle;
 public static uint[] Capture(Window win,int x,int y,int w,int h){
  if(!InFront(win)){Console.WriteLine($"No foreground {GetForegroundWindow()}, expected {win.TryGetPlatformHandle()?.Handle} active {win.IsActive}");throw new Covered();}
  var handle=win.TryGetPlatformHandle()!.Handle;
  for(int i=0;i<w;i+=64)for(int j=0;j<h;j+=64)
   if(OwnerAt(new(x+i,y+j))!=handle){Console.WriteLine($"Covered at {x+i},{y+j}");throw new Covered();}
  var dc=GetDC(0);var mem=CreateCompatibleDC(dc);var bmp=CreateCompatibleBitmap(dc,w,h);
  try{
   var prev=SelectObject(mem,bmp);
   bool ok=BitBlt(mem,0,0,w,h,dc,x,y,0x00cc0020);SelectObject(mem,prev);
   var pixels=new uint[w*h];
   if(!ok||GetDIBits(mem,bmp,0,(uint)h,pixels,[40,w,-h,1|(32<<16),0,0,0,0,0,0],0)!=h)throw new IOException("Screen capture failed");
   if(!InFront(win)){Console.WriteLine($"No foreground {GetForegroundWindow()}, expected {win.TryGetPlatformHandle()?.Handle} active {win.IsActive}");throw new Covered();}
   return pixels;
  }finally{DeleteObject(bmp);DeleteDC(mem);ReleaseDC(0,dc);}
 }
 public static async Task<uint[]> Stable(Window win,int x,int y,int w,int h){
  await Task.Delay(130);
  var a=Capture(win,x,y,w,h);
  for(int i=0;i<15;i++){
   await Task.Delay(65);var b=Capture(win,x,y,w,h);
   if(a.AsSpan().SequenceEqual(b))return b;a=b;
  }
  throw new IOException("Screen did not settle");
 }
 public static void Save(string name,uint[] pixels,int w,int h){
  Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(name))!);
  using var bmp=new SKBitmap(w,h,SKColorType.Bgra8888,SKAlphaType.Opaque);
  MemoryMarshal.AsBytes(pixels.AsSpan()).CopyTo(bmp.GetPixelSpan());
  using var stream=File.Create(name);using var data=bmp.Encode(SKEncodedImageFormat.Png,100);data.SaveTo(stream);
 }
}
public partial class Board{
 internal static int Physical(double width,double scale){
#if FAULTS
  if(Faults.Is("size backing in DIPs"))return (int)Math.Ceiling(width);
#endif
  return (int)Math.Ceiling(width*scale);
 }
 public int PixelWidth=>Physical(Bounds.Width,Scale);
 public int PixelHeight=>Physical(Bounds.Height,Scale);
 async Task<uint[]> CanvasShot(){
  var o=Origin();return await ScreenCheck.Stable(Win,(int)Math.Round(o.X),(int)Math.Round(o.Y),PixelWidth,PixelHeight);
 }
 async Task TestScreen(SelfTest t){
  var o=Origin();var hwnd=Win.TryGetPlatformHandle()!.Handle;
  int w=PixelWidth,h=PixelHeight;
  t.CheckSurfacePhysical(w,h,Bounds.Width,Bounds.Height,Scale);
  t.CheckSurfaceAlignment(o.X,o.Y);t.CheckPresentation1To1(w,h,Bounds.Width*Scale,Bounds.Height*Scale);
  Camera=new();
  (double,double) ConvertAt(double x,double y){
   var s=new ContactRouter().Map(new(x,y,0,0),Origin(),Camera,true);return(s.X,s.Y);
  }
  var curve=StrokeReplay.Load(Path.Combine(AppContext.BaseDirectory,"recordings","reference-curve.csv"));
  t.CheckReplay(curve.CenteredOn(o.X,o.Y,w,h),ConvertAt,1);
  t.CheckOriginTracksWindow(hwnd,ConvertAt,1);
  await Task.Delay(180);
  var probe=new PresentationProbe(Math.Min(W,w),Math.Min(H,h));
  void Put(int x,int y,uint rgba)=>page.Edit(y/64*page.Cols+x/64)[(y%64)*64+x%64]=rgba;
  probe.Draw(m=>{
   for(int y=m.Y;y<m.Y+m.Size;y++)for(int x=m.X;x<m.X+m.Size;x++)Put(x,y,0xff000000u|m.R|((uint)m.G<<8)|((uint)m.B<<16));
  });
  Present(Stopwatch.GetTimestamp());
  // The whole-window probe also counts magenta and cyan on the hue ring.
  var wheels=Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(Win).OfType<PenShell.HueTriangle>().Select(c=>(c,c.Opacity)).ToArray();
  foreach(var (wheel,_) in wheels)wheel.Opacity=0;
  string? temp=Environment.GetEnvironmentVariable("TEMP"),tmp=Environment.GetEnvironmentVariable("TMP");
  try{
   Environment.SetEnvironmentVariable("TEMP",AppContext.BaseDirectory);
   Environment.SetEnvironmentVariable("TMP",AppContext.BaseDirectory);
   await CanvasShot();
   await probe.MeasureAsync(t,hwnd,TimeSpan.FromSeconds(3));
  }finally{
   Environment.SetEnvironmentVariable("TEMP",temp);Environment.SetEnvironmentVariable("TMP",tmp);
   foreach(var (wheel,alpha) in wheels)wheel.Opacity=alpha;
  }
  for(int y=0;y<128;y++)for(int x=0;x<128;x++)Put(64+x,64+y,((x+y)&1)==0?0xff000000:0xffffffff);
  var random=new Random(148);var target=new uint[60000];
  for(int y=0;y<200;y++)for(int x=0;x<300;x++){
   uint bgra=target[y*300+x]=(uint)(x is 0 or 299||y is 0 or 199?0xff3109:random.Next(0x1000000));
   Put(x+350,y+20,0xff000000u|(bgra>>16)|(bgra&0xff00)|((bgra&255)<<16));
  }
  Present(Stopwatch.GetTimestamp());
  var shot=await CanvasShot();int errors=0;
  for(int i=0;i<60000;i++)if((shot[(20+i/300)*w+350+i%300]&0xffffff)!=target[i])errors++;
  bool exact=true;
  for(int y=0;y<128;y++)for(int x=0;x<128;x++)exact&=(shot[(64+y)*w+64+x]&0xffffff)==(((x+y)&1)==0?0:0xffffff);
  t.Check("D2",exact,"128 square checkerboard at one device pixel");
  t.Check("V9",errors==0,$"{errors} mismatches in 300 x 200 with one-pixel border");
  page.Finish(true);Present(Stopwatch.GetTimestamp());
  Fit();
 }
 async Task CompareFull(SelfTest t){
  var original=Camera;
  var turned=new View{Zoom=.35,Angle=21,MirrorX=true,X=PixelWidth*.93,Y=PixelHeight*.37};
  int k=0;
  foreach(var v in new[]{original,new View{X=-300,Y=-340},turned}){
   Camera=v;InvalidateVisual();
   var partial=await CanvasShot();
   if(k==0)ScreenCheck.Save(Path.Combine(AppContext.BaseDirectory,"replay.png"),partial,PixelWidth,PixelHeight);
   var old=tiles;tiles=new();if(Painter)Doc.Refresh();
   for(int i=0;i<page.Blocks.Length;i++)if(page.Blocks[i]!=null)page.Dirty.Add(i);
   Present(Stopwatch.GetTimestamp());var full=await CanvasShot();old.Dispose();
   t.Check("Partial"+(++k),partial.AsSpan().SequenceEqual(full),$"{v.Zoom:P1}, {v.Angle} degrees, mirror {v.MirrorX}");
  }
  Camera=original;InvalidateVisual();
 }
 static bool EqualPixels(Surface a,Surface b){
  for(int i=0;i<a.Blocks.Length;i++){
   if(a.Blocks[i]==null&&b.Blocks[i]==null)continue;
   if(!(a.Blocks[i]??new uint[4096]).AsSpan().SequenceEqual(b.Blocks[i]??new uint[4096]))return false;
  }
  return true;
 }
}
