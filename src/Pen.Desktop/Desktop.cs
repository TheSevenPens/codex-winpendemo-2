global using Avalonia;
global using Avalonia.Controls;
global using Avalonia.Media;
global using Avalonia.Input;
global using Avalonia.Threading;
global using System.Diagnostics;
global using Ink;
global using WinPenKit;
global using WinPenKit.Avalonia;
global using WinPenKit.Diagnostics;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Fluent;
using Avalonia.Skia;
public partial class Desktop:Application {
 [System.Runtime.InteropServices.DllImport("winmm")] static extern uint timeBeginPeriod(uint ms);
 [System.Runtime.InteropServices.DllImport("winmm")] static extern uint timeEndPeriod(uint ms);
 public static string Stage="0";
 public static string[] Args=[];
 public static bool Has(string option)=>Args.Contains(option);
 public static string? After(string option)=>Args.SkipWhile(x=>x!=option).Skip(1).FirstOrDefault(x=>!x.StartsWith("--"));
 public static int Start(string stage,string[] args){
  Stage=stage;Args=args;
  // Request fine waits for this process for the lifetime of the desktop loop.
  System.Runtime.GCSettings.LatencyMode=System.Runtime.GCLatencyMode.SustainedLowLatency;
  if(!Has("--normal-waits"))Scheduling.RequestFineWaits();
  var fine=timeBeginPeriod(1)==0;
  try {return AppBuilder.Configure<Desktop>().UseWin32().UseSkia().UseHarfBuzz()
    .With(new Win32PlatformOptions{CompositionMode=Has("--renderer=angle")?[Win32CompositionMode.LowLatencyDxgiSwapChain,Win32CompositionMode.DirectComposition,Win32CompositionMode.RedirectionSurface]:[Win32CompositionMode.RedirectionSurface],RenderingMode=Has("--renderer=angle")?[Win32RenderingMode.AngleEgl]:[Win32RenderingMode.Wgl,Win32RenderingMode.AngleEgl,Win32RenderingMode.Software]})
    .With(new SkiaOptions{MaxGpuResourceSizeBytes=128L*1024*1024})
    .StartWithClassicDesktopLifetime(args);}finally{if(fine)timeEndPeriod(1);}
 }
 public override void Initialize()=>Styles.Add(new FluentTheme{DensityStyle=DensityStyle.Compact});
 public override void OnFrameworkInitializationCompleted(){
  var life=(IClassicDesktopStyleApplicationLifetime)ApplicationLifetime!;
  if(Has("--bench")){
   life.ShutdownMode=ShutdownMode.OnExplicitShutdown;
   Dispatcher.UIThread.Post(async()=>await Measure(life));base.OnFrameworkInitializationCompleted();return;
  }
  var board=new Board();
  var w=board.Create();
  life.MainWindow=w;
  if(Has("--selftest")||Has("--replay")||Has("--inject")||Has("--profile")) w.Opened+=async(_,_)=>{
   try{await Task.Delay(300);w.Activate();ScreenCheck.SetForegroundWindow(w.TryGetPlatformHandle()!.Handle);await Task.Delay(450);
    if(Has("--wait")||Environment.GetEnvironmentVariable("PEN_WAIT")=="1")for(int j=0;j<200&&!ScreenCheck.InFront(w);j++)await Task.Delay(100);
    life.Shutdown(await board.Check());}
   catch(ScreenCheck.Covered){Console.WriteLine("SKIP covered window");life.Shutdown(2);}
   catch(Exception e){Console.Error.WriteLine(e);life.Shutdown(1);}
  };
  base.OnFrameworkInitializationCompleted();
 }
}
public partial class Board:Control {
 public Window Win=null!;
 public View Camera=new();
 readonly ContactRouter route=new();
 readonly PenButtonTracker buttons=new();
 IPenSession? session;
 readonly PenPoint[] buffer=new PenPoint[256];
 CancellationTokenSource? poll;
 readonly List<Sample> capture=[];
 bool recording,queued;
 long last;
 public long Revision;
 public string Message="";
 public static string[] Files=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"recordings")).Where(x=>x.EndsWith(".json")||x.EndsWith(".csv")).Order().ToArray();
 public double Scale=>Win.RenderScaling;
 public int W=4000,H=3000;
 public XY Origin(){
  var a=Win.PointToScreen(default);var b=this.TranslatePoint(default,Win)!.Value;
  return MappingMath.Origin(a.X,a.Y,b.X,b.Y,Scale);
 }
 public Window Create(){
  Win=new Window{Title="Pen · Stage "+Desktop.Stage,Width=960,Height=680,WindowStartupLocation=WindowStartupLocation.CenterScreen};
  PointerExited+=(_,_)=>{hover=null;InvalidateVisual();};ClipToBounds=true;Cursor=new(StandardCursorType.Cross);
  if(Painter||Desktop.Has("--bench")){
   Win.Width=1240;Win.Height=800;Win.Content=new PenShell.ShellView(this,new(){Stage=Painter?Version:"2A",Prefs=new PenShell.Prefs(Desktop.Args.Length==0?Path.Combine(AppContext.BaseDirectory,"prefs.json"):null)});
  }else Win.Content=Tester?TesterPanel():BenchPanel();
  if(Full&&!Desktop.Args.Any(x=>x is "--bench" or "--selftest" or "--profile" or "--replay" or "--inject"))GuardClose();
  Win32Properties.AddWndProcHookCallback(Win,TabletGestures.Hook);
  Win.Opened+=(_,_)=>StartInput();
  if(Painter)Win.AddHandler(KeyDownEvent,SelectPainterInput,Avalonia.Interactivity.RoutingStrategies.Tunnel);
  Win.AddHandler(PointerMovedEvent,Signal,Avalonia.Interactivity.RoutingStrategies.Tunnel,true);
  Win.AddHandler(PointerPressedEvent,Signal,Avalonia.Interactivity.RoutingStrategies.Tunnel,true);
  Win.AddHandler(PointerReleasedEvent,Signal,Avalonia.Interactivity.RoutingStrategies.Tunnel,true);
  Win.Activated+=(_,_)=>session?.OnActivated();
  Win.Deactivated+=(_,_)=>{panning=false;penContact=false;LoseContact();CancelBrushEdit();};
  PointerCaptureLost+=(_,e)=>{
   panning=false;
   if(e.Pointer.Type==PointerType.Pen&&penContact&&session?.Api==InputApi.AvaloniaPointer){
    penContact=false;
    while(session.DrainPoints(buffer)>0){}
    LoseContact();
   }
  };
  Win.Screens.Changed+=(_,_)=>session?.RefreshMapping();
  Win.Closed+=(_,_)=>{Stop();tiles.Dispose();};
  Win.ScalingChanged+=(_,_)=>session?.RefreshMapping();
  SizeChanged+=(_,_)=>{if(!Painter)Fit();};
  return Win;
 }
 public void Fit(){
  if(Tester){
   if(Bounds.Width<=0||Bounds.Height<=0)return;
   Cancel();
   var grown=page.Width==4000&&page.Height==3000&&Revision==0?new Surface(PixelWidth,PixelHeight):Pixels.Grow(page,PixelWidth,PixelHeight);
   if(!ReferenceEquals(page,grown)){page=grown;W=page.Width;H=page.Height;stroke=new(page);ConfigureStroke();tiles.Update(page);}
   Camera=new();InvalidateVisual();return;
  }
  if(Bounds.Width>0){Camera.Fit(Bounds.Width*Scale,Bounds.Height*Scale,W,H);InvalidateVisual();}}
 readonly TextBlock info=new(){VerticalAlignment=Avalonia.Layout.VerticalAlignment.Center};
 Control BenchPanel(){
  var dock=new DockPanel();var row=new StackPanel{Orientation=Avalonia.Layout.Orientation.Horizontal,Spacing=8,Margin=new(6)};
  var select=new ComboBox{ItemsSource=Files.Select(f=>Path.GetFileName(f)).ToList(),SelectedIndex=0,Width=210};
  var play=new Button{Content="Replay"};var record=new Button{Content="Record"};
  play.Click+=async(_,_)=>{play.IsEnabled=false;try{await Play(Files[select.SelectedIndex]);}finally{play.IsEnabled=true;}};
  record.Click+=(_,_)=>{
   if(recording){var file=Path.Combine(AppContext.BaseDirectory,"recordings",$"take-{DateTime.Now:yyyyMMdd-HHmmss}.json");Recording.Save(file,capture,new{Scale,Api=session?.Api.ToString(),Driver=session?.DebugInfo,Platform=Environment.OSVersion.ToString(),Width=W,Height=H});Message=Path.GetFileName(file);record.Content="Record";select.ItemsSource=Files.Select(Path.GetFileName).ToArray();select.SelectedIndex=Array.IndexOf(Files,file);}
   else {capture.Clear();record.Content="Stop";}
   recording=!recording;info.Text=Message;
  };
  row.Children.Add(select);row.Children.Add(play);row.Children.Add(record);row.Children.Add(info);
  DockPanel.SetDock(row,Dock.Top);dock.Children.Add(row);dock.Children.Add(this);return dock;
 }
 void Stop(){
  Cancel(true);ClearPending();poll?.Cancel();poll?.Dispose();poll=null;
  standby?.Dispose();standby=null;session?.Dispose();session=null;automaticFallback=false;
 }
 public void Switch(InputApi api){
  Stop();
  session=api==InputApi.AvaloniaPointer?new AvaloniaPointerSession(Win):PenSessionFactory.Create(api);
  string? error=session.Start(Win.TryGetPlatformHandle()!.Handle);
  if(error!=null){if(api!=InputApi.AvaloniaPointer)Switch(InputApi.AvaloniaPointer);Message=error;status.Text="Wintab: no driver · "+error;return;}
  if(Tester){values["API"].Text=ApiName(api);arrivals.Clear();twisted=false;}
  PreparePainterInput();poll=new();Watch(session,poll.Token);
 }
 async void Watch(IPenSession input,CancellationToken token){
  if(input.Api==InputApi.AvaloniaPointer)return;
  var heartbeat=Stopwatch.GetTimestamp();
  try{while(!token.IsCancellationRequested){
   // Wintab checks for a lost driver context in DrainPoints, even when
   // it has stopped reporting packets. Leave every pending sample queued.
   if(Win.IsActive&&Stopwatch.GetElapsedTime(heartbeat).TotalSeconds>=1){
    input.DrainPoints(Span<PenPoint>.Empty);heartbeat=Stopwatch.GetTimestamp();
   }
   if(input.HasNewData||route.Active)Wake();
   await Task.Delay(4,token);
  }}catch(OperationCanceledException){}
 }
 bool penContact;
 void Signal(object? sender,PointerEventArgs e){
  if(e.Pointer.Type!=PointerType.Pen)return;
  lastMotion=Stopwatch.GetTimestamp();
  if(e is PointerPressedEventArgs)penContact=true;
  if(e is PointerReleasedEventArgs)penContact=false;
  if(e is PointerPressedEventArgs&&shell is PenShell.ShellView s)blocked=s.OpenSurfaceKinds.Count>0;
  Wake();
 }
 void Wake(){if(!queued){queued=true;Win.RequestAnimationFrame(Frame);}}
 int frameNumber;
 long lastMotion,lastRelease;
 void Frame(TimeSpan _){
  frameNumber++;sampleFrames?.Add(Stopwatch.GetTimestamp());
  queued=false;if(session==null||!Win.IsVisible)return;var start=Stopwatch.GetTimestamp();
  DrainMouse();
  if(session.HasNewData){
   var origin=Origin();int n;
   while((n=session.DrainPoints(buffer))>0)for(int i=0;i<n;i++){
    var pt=buffer[i];near=pt.IsInProximity;
    if(Win.IsActive&&!mouseDown){
     if(standby!=null&&pt.Pressure>0)NativeContact();
     Feed(Recording.ConvertPoint(pt,session.MaxPressure,session.Capabilities,buttons),origin);
     if(!near&&session.Api!=InputApi.AvaloniaPointer)hover=null;
    }
   }
  }
  ConsiderPointer();Spray();
  if(route.Active&&!mouseDown&&!stroke.Spraying&&Stopwatch.GetElapsedTime(last).TotalMilliseconds>500)Cancel(true);
  Present(start);
  // A short grace period bridges uneven hover deliveries. Stop within a few
  // frames of the last motion. After lift allow time for the next stroke.
  if(route.Active||Stopwatch.GetElapsedTime(lastMotion).TotalMilliseconds<40||
     Stopwatch.GetElapsedTime(lastRelease).TotalMilliseconds<350)Wake();
 }
 public void Feed(Sample raw,XY origin){

#if FAULTS
  if(Faults.Is("a shell that converts screen to document ignoring its own canvas position"))origin=default;
#endif
  if(Tester)Read(raw,origin);if(injecting)delivered.Add(raw);last=Stopwatch.GetTimestamp();
  double x=raw.X-origin.X,y=raw.Y-origin.Y;
  var s=route.Map(raw,origin,Camera,!blocked&&!panning&&!panHeld&&x>=0&&y>=0&&x<Bounds.Width*Scale&&y<Bounds.Height*Scale);
  hover=x>=0&&y>=0&&x<PixelWidth&&y<PixelHeight?s:null;

#if FAULTS
  if(Faults.Is("pointerleave not handled"))hover=s;
#endif
  if(recording)capture.Add(s);
  Process(s);
 }
 void Process(Sample s){
  if(s.Phase==Contact.Hover)lastMotion=Stopwatch.GetTimestamp();
  if(s.Phase==Contact.Up)lastRelease=Stopwatch.GetTimestamp();
  if(Painter){Paint(s);return;}stroke.Push(s);if(s.Phase==Contact.Up)Revision++;
 }

 public void Cancel(bool reset=false){
  ClearPending();
  if(route.Active){
   var cancel=new Sample(0,0,0,capture.Count==0?0:capture[^1].Us,Phase:Contact.Cancel);
   if(recording)capture.Add(cancel);Process(cancel);Wake();
  }
  hover=null;route.Cancel(reset);buttons.Reset();
 }

 public async Task<int> Play(string file){
  var samples=Recording.Load(file);
  if(samples.Length==0)throw new InvalidDataException("No samples");
  if(!Path.GetFileName(file).StartsWith("take-")&&
     (samples.Any(p=>p.X<0||p.X>=W||p.Y<0||p.Y>=H)||Path.GetFileName(file).StartsWith("multi-stroke")))Recording.Place(samples,W,H);
  Cancel(true);var clock=Stopwatch.StartNew();int i=0;
  while(i<samples.Length){
   var wait=(samples[i].Us-samples[0].Us)/1000-clock.Elapsed.TotalMilliseconds;
   if(wait>1)await Task.Delay((int)wait);
   var ready=new TaskCompletionSource();
   Win.RequestAnimationFrame(_=>{
    var start=Stopwatch.GetTimestamp();var origin=Origin();
    while(i<samples.Length&&samples[i].Us-samples[0].Us<=clock.Elapsed.TotalMicroseconds+500){
     var s=samples[i++];if(s.Phase==Contact.Up)s=s with{Pressure=0};
     if(s.Phase==Contact.Cancel){Cancel(true);continue;}
     var v=Camera.Screen(s.X,s.Y);
     Feed(s with{X=v.X+origin.X,Y=v.Y+origin.Y},origin);
    }
    Present(start);ready.SetResult();
   });
   await ready.Task;
  }
  if(route.Active){var s=samples[^1];var p=Camera.Screen(s.X,s.Y);Feed(s with{X=p.X,Y=p.Y,Pressure=0},default);Present(Stopwatch.GetTimestamp());}
  info.Text=$"{i} samples · {clock.Elapsed.TotalMilliseconds:F1} ms · {Camera.Zoom:P1} · {Camera.Angle}° · {Camera.X:F1}, {Camera.Y:F1}";
  Console.WriteLine(info.Text);return i;
 }
 public async Task<int> Check(){
  var t=new SelfTest{AppName="Pen "+Desktop.Stage};var handle=Win.TryGetPlatformHandle()!.Handle;
  t.CheckDpiAwareness();t.CheckWindowPlacement(handle);t.CheckGestureQuery(handle);t.ReportScale(Scale);
  if(Tester&&Desktop.Has("--data")){
   var o=Origin();Feed(new(o.X+30.25,o.Y+50.75,.25,100,10,90),o);UpdatePanel();Cancel(true);
   t.Check("Layer0",values["Pressure"].Text==.25.ToString("0.0000")&&page.Blocks.All(b=>b==null),values["Canvas"].Text!);
   Console.WriteLine(t.Format());return t.AllPassed?0:1;
  }
  if(Desktop.Has("--replay")){
   var direct=new Surface(W,H);var pen=new Stroke(direct){Settings=stroke.Settings.Copy()};
   string[] set=Desktop.After("--replay") is {} single?[single]:Files.Where(path=>!Path.GetFileName(path).StartsWith("take-")).ToArray();
   if(set.Length==0)throw new InvalidDataException("Missing recordings");
   foreach(var file in set){
    capture.Clear();recording=true;var revision=Revision;
    int n=await Play(file);recording=false;
    var label=Path.GetFileName(file);
    t.Check("Replay",n>0&&Revision>revision&&!route.Active,$"{label} · {n} samples, {Revision-revision} commits");
    foreach(var p in capture)pen.Push(p);
    t.Check("WA3/I2",EqualPixels(page,direct)&&direct.Blocks.Any(b=>b!=null),label+" direct core vs frame loop");
   }
   Console.WriteLine($"Updated {tiles.Total} display tiles in replay");
   await CompareFull(t);
  }else{
   var a=Origin();Feed(new(a.X+100,a.Y+100,1,0),a);var started=route.Active;Cancel(true);
   t.Check("Cancel",started&&!route.Active&&Revision==0&&page.Blocks.All(b=>b==null),"discarded");
   await TestScreen(t);if(Painter&&!Desktop.Has("--inject"))await PainterChecks(t);if(Tester){TestContacts(t);TestTester(t);if(!Desktop.Has("--inject"))await LayoutTest(t);}if(Desktop.Has("--profile"))await Profile(t);if(Desktop.Has("--inject"))await Inject(t);
  }
  var report=t.Format();Console.WriteLine(report);
  var name=Desktop.Has("--profile")?"profile":Desktop.Has("--inject")?"inject":Desktop.Has("--replay")?"replay":"selftest";
  File.WriteAllText(Path.Combine(AppContext.BaseDirectory,name+".json"),System.Text.Json.JsonSerializer.Serialize(new{Stage=Desktop.Stage,Scale,Pass=t.AllPassed,Checks=report.Split('\n')}));
  return t.AllPassed?0:1;
 }
}
