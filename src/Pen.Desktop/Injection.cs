using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Globalization;

public partial class Board{
 // POINTER_TYPE_INFO is a discriminated union. Its largest member is TOUCH_INFO.
 [StructLayout(LayoutKind.Explicit,Size=152)]
 struct PointerPacket {
  [FieldOffset(0)] public uint Kind;
  [FieldOffset(8)] public uint PointerKind;
  [FieldOffset(12)] public uint Id;
  [FieldOffset(20)] public uint Flags;
  [FieldOffset(40)] public int X;
  [FieldOffset(44)] public int Y;
  [FieldOffset(108)] public uint Mask;
  [FieldOffset(112)] public uint Pressure;
  [FieldOffset(120)] public int TiltX;
 }
 [DllImport("user32",SetLastError=true)] static extern nint CreateSyntheticPointerDevice(uint type,uint count,uint feedback);
 [DllImport("user32",SetLastError=true)] static extern bool InjectSyntheticPointerInput(nint device,ref PointerPacket packet,uint count);
 [DllImport("user32")] static extern void DestroySyntheticPointerDevice(nint device);
 [DllImport("user32")] static extern int GetSystemMetrics(int id);
 readonly List<Sample> delivered=[];
 bool injecting;
 async Task Inject(SelfTest t){
  if(!Desktop.Has("--inject")||IntPtr.Size!=8)throw new InvalidOperationException("Explicit --inject on Windows x64 required");
  Console.WriteLine("--inject: synthetic pen on this canvas only. Changing foreground stops the test.");
  await Task.Delay(800);
  if(!ScreenCheck.InFront(Win))throw new ScreenCheck.Covered();
  if(!Desktop.Has("--auto-input"))Switch(InputApi.AvaloniaPointer);
  var initialApi=session!.Api;
  var origin=Origin();var bounds=Bounds;
  var hwnd=Win.TryGetPlatformHandle()!.Handle;
  int left=GetSystemMetrics(76),top=GetSystemMetrics(77);
  var device=CreateSyntheticPointerDevice(3,1,3);
  if(device==0)throw new Win32Exception();
  var combined=new List<Sample>();
  var rows=new List<string>{"run,index,aimX,aimY,desktopX,desktopY,docX,docY,aimError,mappingError"};
  string path=Path.Combine(AppContext.BaseDirectory,"injection.csv");
  const uint Range=2,ContactFlag=4,Down=0x10000,Update=0x20000,Up=0x40000;
  async Task Send(PixelPoint at,uint flags){
   if(!ScreenCheck.InFront(Win)||origin!=Origin()||Bounds!=bounds||ScreenCheck.OwnerAt(at)!=hwnd||
      at.X<=origin.X||at.X>=origin.X+PixelWidth||at.Y<=origin.Y||at.Y>=origin.Y+PixelHeight)
    throw new ScreenCheck.Covered();
   var packet=new PointerPacket{Kind=3,PointerKind=3,Id=1,Flags=flags|0x2000,
    X=at.X-left,Y=at.Y-top,Mask=5,Pressure=(flags&ContactFlag)!=0?650u:0,TiltX=17};
   if(!InjectSyntheticPointerInput(device,ref packet,1))throw new Win32Exception();
   await Task.Delay(9);
  }
  var mid=new PixelPoint((int)origin.X+PixelWidth/2,(int)origin.Y+PixelHeight/2);
  async Task Trial(string label,PixelPoint[] targets,bool require){
   var before=Revision;
   await Send(targets[0],Range|Update);await Task.Delay(90);
   delivered.Clear();capture.Clear();
   for(int i=0;i<targets.Length;i++)await Send(targets[i],Range|ContactFlag|(i==0?Down:Update));
   await Send(targets[^1],Range|Up);await Task.Delay(150);
   combined.AddRange(capture);
   var hit=delivered.Where(s=>s.Pressure>0).ToArray();
   var marks=capture.Where(s=>s.Phase is Contact.Down or Contact.Move).ToArray();
   double worst=0,app=0;
   for(int i=0;i<Math.Min(targets.Length,Math.Min(marks.Length,hit.Length));i++){
    var a=targets[i];var d=hit[i];var m=marks[i];
    double Miss(double x,double y){
     var p=Camera.Document(x-origin.X,y-origin.Y);
     return Math.Sqrt((p.X-m.X)*(p.X-m.X)+(p.Y-m.Y)*(p.Y-m.Y));
    }
    var e=Miss(a.X,a.Y);var f=Miss(d.X,d.Y);
    worst=Math.Max(worst,e);app=Math.Max(app,f);
    rows.Add(FormattableString.Invariant($"{label},{i},{a.X},{a.Y},{d.X},{d.Y},{m.X},{m.Y},{e},{f}"));
   }
   t.Check("I1."+label,hit.Length==110&&marks.Length==110&&Revision==before+1&&app<.01&&(!require||worst<.01),
    $"{hit.Length} delivered, {marks.Length} mapped. Max aim error {worst:F6}, mapping {app:F8}, commits {Revision-before}");
  }
  try{
   injecting=recording=true;
   await Trial("arbitrary",Enumerable.Range(0,110).Select(i=>new PixelPoint(mid.X-330+i*6,mid.Y-220+i*3)).ToArray(),false);
   if(Painter&&Desktop.Has("--auto-input"))t.Check("LiveInput",session!.Api==InputApi.AvaloniaPointer&&
    (initialApi==InputApi.AvaloniaPointer||automaticFallback),$"{initialApi} -> {session.Api}, fallback={automaticFallback}");
   if(Painter){
    // Inspect actual displayed pixels well away from the end-of-stroke outline.
    await Send(new PixelPoint(mid.X,mid.Y-360),Range|Update);
    await Task.Delay(200);
    var shot=await CanvasShot();int matches=0,stored=0;
    for(int i=15;i<95;i++){
     int x=mid.X-330+i*6-(int)Math.Round(origin.X),y=mid.Y-220+i*3-(int)Math.Round(origin.Y);
     var doc=Camera.Document(x+.5,y+.5);
     if(page.Pixel((int)doc.X,(int)doc.Y)==0xff66351c)stored++;
     if((shot[y*PixelWidth+x]&0xffffff)==0x1c3566)matches++;
     else Console.WriteLine($"Ink mismatch {i} host {x},{y} doc {Camera.Document(x+.5,y+.5)} RGB {shot[y*PixelWidth+x]&0xffffff:x6}");
    }
    t.Check("VisibleInk",matches==80&&stored==80,$"brush color at {matches}/80 screen locations and {stored}/80 layer pixels");
   }
   var xs=new List<int>();var ys=new List<int>();
   for(int i=0;i<150;i++){
    var a=new PixelPoint(mid.X-300+4*i,mid.Y-225+3*i);
    delivered.Clear();await Send(a,Range|Update);
    for(int j=0;delivered.Count==0&&j<10;j++)await Task.Delay(6);
    if(delivered.Count==0)continue;
    var p=delivered[^1];
    if(Math.Abs(a.X-p.X)<.006*Camera.Zoom)xs.Add(a.X);
    if(Math.Abs(a.Y-p.Y)<.006*Camera.Zoom)ys.Add(a.Y);
   }
   t.Check("I1.calibration",xs.Count>=2&&ys.Count>=2,$"{xs.Count} horizontal, {ys.Count} vertical");
   if(xs.Count>=2&&ys.Count>=2){
    var points=Enumerable.Range(0,110).Select(i=>new PixelPoint(xs[i%xs.Count],ys[i%ys.Count])).ToArray();
    await Trial("calibrated",points,true);
    await Send(points[^1],Update);
    var independent=new Surface(W,H);var painter=new Stroke(independent){Settings=stroke.Settings.Copy()};
    foreach(var s in combined)painter.Push(s);
    t.Check("I2.inject",EqualPixels(page,independent)&&combined.Any(s=>s.Phase==Contact.Down),"mapped contact pixels vs core");
    if(Full&&shell is PenShell.ShellView view){
     int depth=Doc.Depth;view.OpenSurface("brushSettings");await Task.Delay(200);
     var point=new PixelPoint((int)origin.X+PixelWidth-120,mid.Y);
     await Send(point,Range|Update);await Send(point,Range|ContactFlag|Down);
     var nearby=new PixelPoint(point.X-6,point.Y+7);
     await Send(nearby,Range|ContactFlag|Update);await Send(nearby,Range|Up);await Send(nearby,Update);
     await Task.Delay(180);
     t.Check("DismissPen",view.OpenSurfaceKinds.Count==0&&!route.Active&&depth==Doc.Depth&&EqualPixels(page,independent),"outside pen drag closes settings without paint or undo");
    }
   }
  }finally{
   injecting=recording=false;DestroySyntheticPointerDevice(device);File.WriteAllLines(path,rows);
  }
 }
}
