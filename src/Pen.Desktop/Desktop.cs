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
 public static string Stage="0";
 public static string[] Args=[];
 public static bool Has(string option)=>Args.Contains(option);
 public static string? After(string option)=>Args.SkipWhile(x=>x!=option).Skip(1).FirstOrDefault(x=>!x.StartsWith("--"));
 public static int Start(string stage,string[] args){
  Stage=stage;Args=args;
  return AppBuilder.Configure<Desktop>().UseWin32().UseSkia().UseHarfBuzz()
    .With(new Win32PlatformOptions{RenderingMode=Has("--renderer=angle")?[Win32RenderingMode.AngleEgl]:[Win32RenderingMode.Wgl,Win32RenderingMode.AngleEgl,Win32RenderingMode.Software]})
    .With(new SkiaOptions{MaxGpuResourceSizeBytes=128L*1024*1024})
    .StartWithClassicDesktopLifetime(args);
 }
 public override void Initialize()=>Styles.Add(new FluentTheme{DensityStyle=DensityStyle.Compact});
 public override void OnFrameworkInitializationCompleted(){
  var life=(IClassicDesktopStyleApplicationLifetime)ApplicationLifetime!;
  var board=new Board();
  var w=board.Create();
  life.MainWindow=w;
  if(Has("--selftest")||Has("--replay")) w.Opened+=async(_,_)=>{
   try{await Task.Delay(450);life.Shutdown(await board.Check());}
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
 public static string[] Files=>Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"recordings"),"*.json");
 public double Scale=>Win.RenderScaling;
 public int W=4000,H=3000;
 public XY Origin(){
  var a=Win.PointToScreen(default);var b=this.TranslatePoint(default,Win)!.Value;
  return MappingMath.Origin(a.X,a.Y,b.X,b.Y,Scale);
 }
 public Window Create(){
  Win=new Window{Title="Pen · Stage "+Desktop.Stage,Width=960,Height=680,WindowStartupLocation=WindowStartupLocation.CenterScreen};
  ClipToBounds=true;Cursor=new(StandardCursorType.Cross);
  Win.Content=BenchPanel();
  Win32Properties.AddWndProcHookCallback(Win,TabletGestures.Hook);
  Win.Opened+=(_,_)=>Switch(InputApi.AvaloniaPointer);
  Win.Activated+=(_,_)=>session?.OnActivated();
  Win.Deactivated+=(_,_)=>Cancel(true);
  Win.Closed+=(_,_)=>Stop();
  Win.ScalingChanged+=(_,_)=>session?.RefreshMapping();
  SizeChanged+=(_,_)=>Fit();
  return Win;
 }
 public void Fit(){if(Bounds.Width>0){Camera.Fit(Bounds.Width*Scale,Bounds.Height*Scale,W,H);InvalidateVisual();}}
 readonly TextBlock info=new(){VerticalAlignment=Avalonia.Layout.VerticalAlignment.Center};
 Control BenchPanel(){
  var dock=new DockPanel();var row=new StackPanel{Orientation=Avalonia.Layout.Orientation.Horizontal,Spacing=8,Margin=new(6)};
  var select=new ComboBox{ItemsSource=Files.Select(f=>Path.GetFileName(f)).ToList(),SelectedIndex=0,Width=210};
  var play=new Button{Content="Replay"};var record=new Button{Content="Record"};
  play.Click+=async(_,_)=>{play.IsEnabled=false;try{await Play(Files[select.SelectedIndex]);}finally{play.IsEnabled=true;}};
  record.Click+=(_,_)=>{
   if(recording){var file=Path.Combine(AppContext.BaseDirectory,"recordings",$"take-{DateTime.Now:yyyyMMdd-HHmmss}.json");Recording.Save(file,capture);Message=file;record.Content="Record";}
   else {capture.Clear();record.Content="Stop";}
   recording=!recording;info.Text=Message;
  };
  row.Children.Add(select);row.Children.Add(play);row.Children.Add(record);row.Children.Add(info);
  DockPanel.SetDock(row,Dock.Top);dock.Children.Add(row);dock.Children.Add(this);return dock;
 }
 void Stop(){Cancel(true);poll?.Cancel();session?.Stop();session?.Dispose();session=null;}
 public void Switch(InputApi api){
  Stop();
  session=api==InputApi.AvaloniaPointer?new AvaloniaPointerSession(Win):PenSessionFactory.Create(api);
  string? error=session.Start(Win.TryGetPlatformHandle()!.Handle);
  if(error!=null){if(api!=InputApi.AvaloniaPointer)Switch(InputApi.AvaloniaPointer);Message=error;return;}
  poll=new();Watch(session,poll.Token);
 }
 async void Watch(IPenSession input,CancellationToken token){
  try{while(!token.IsCancellationRequested){
   if(input.HasNewData||route.Active)Wake();
   await Task.Delay(4,token);
  }}catch(OperationCanceledException){}
 }
 void Wake(){if(!queued){queued=true;Win.RequestAnimationFrame(Frame);}}
 void Frame(TimeSpan _){
  queued=false;var start=Stopwatch.GetTimestamp();
  if(session!=null&&session.HasNewData){
   var origin=Origin();int n;
   while((n=session.DrainPoints(buffer))>0)for(int i=0;i<n;i++){
    var pt=buffer[i];
    if(Win.IsActive)Feed(Recording.ConvertPoint(pt,session.MaxPressure,session.Capabilities,buttons),origin);
   }
  }
  if(route.Active&&Stopwatch.GetElapsedTime(last).TotalMilliseconds>500)Cancel(true);
  Present(start);
 }
 public void Feed(Sample raw,XY origin){
  last=Stopwatch.GetTimestamp();
  double x=raw.X-origin.X,y=raw.Y-origin.Y;
  var s=route.Map(raw,origin,Camera,x>=0&&y>=0&&x<Bounds.Width*Scale&&y<Bounds.Height*Scale);
  if(recording)capture.Add(s);
  Process(s);
 }
 void Process(Sample s){
  if(s.Phase==Contact.Up)Revision++;
 }
 void Present(long start){InvalidateVisual();}
 public void Cancel(bool reset=false){
  if(route.Active)Process(new(0,0,0,0,Phase:Contact.Cancel));
  route.Cancel(reset);buttons.Reset();
 }
 public override void Render(DrawingContext context)=>context.FillRectangle(Brushes.White,new Rect(Bounds.Size));
 public async Task<int> Play(string file){
  var samples=Recording.Load(file);Cancel(true);var clock=Stopwatch.StartNew();int i=0;
  while(i<samples.Length){
   var wait=(samples[i].Us-samples[0].Us)/1000-clock.Elapsed.TotalMilliseconds;
   if(wait>1)await Task.Delay((int)wait);
   var ready=new TaskCompletionSource();
   Win.RequestAnimationFrame(_=>{
    var start=Stopwatch.GetTimestamp();var origin=Origin();
    while(i<samples.Length&&samples[i].Us-samples[0].Us<=clock.Elapsed.TotalMicroseconds+500){
     var s=samples[i++];var v=Camera.Screen(s.X,s.Y);
     Feed(s with{X=v.X+origin.X,Y=v.Y+origin.Y},origin);
    }
    Present(start);ready.SetResult();
   });
   await ready.Task;
  }
  if(route.Active){var s=samples[^1];var p=Camera.Screen(s.X,s.Y);Feed(s with{X=p.X,Y=p.Y,Pressure=0},default);}
  info.Text=$"{i} samples · {clock.Elapsed.TotalMilliseconds:F1} ms · {Camera.Zoom:P1} · {Camera.Angle}° · {Camera.X:F1}, {Camera.Y:F1}";
  Console.WriteLine(info.Text);return i;
 }
 public async Task<int> Check(){
  var t=new SelfTest{AppName="Pen "+Desktop.Stage};var handle=Win.TryGetPlatformHandle()!.Handle;
  t.CheckDpiAwareness();t.CheckWindowPlacement(handle);t.CheckGestureQuery(handle);t.ReportScale(Scale);
  if(Desktop.Has("--replay")){
   var file=Desktop.After("--replay")??Files.First(f=>f.EndsWith("fast-stroke.json"));
   int n=await Play(file);t.Check("Replay",n>0&&Revision>0&&!route.Active,$"{n} samples, {Revision} commits");
  }else{
   var a=Origin();Feed(new(a.X+100,a.Y+100,1,0),a);var started=route.Active;Cancel(true);
   t.Check("Cancel",started&&!route.Active&&Revision==0,"discarded");
  }
  Console.WriteLine(t.Format());return t.AllPassed?0:1;
 }
}
