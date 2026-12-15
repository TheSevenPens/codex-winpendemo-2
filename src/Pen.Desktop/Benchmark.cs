using PenShell;
using PenShell.Bench;
using Avalonia.Media.Imaging;
using Avalonia.Controls.ApplicationLifetimes;
public partial class Desktop{
 async Task Measure(IClassicDesktopStyleApplicationLifetime life){
  int code=2;
  try{
   var name=Has("--renderer=angle")?"angle":"wgl";
   var path=After("--out")??$"bench-results/{Stage}-{DateTime.Now:yyyyMMdd-HHmmss}-{name}.json";
   var result=await Bench.RunAsync(new(){
    Trials=Has("--gate")?5:1,Stage=Stage,App="Pen.App.Stage"+Stage+" "+name,
    Workloads=After("--workloads")?.Split(','),
    Open=()=>{
     var b=new Board();var w=b.Create();w.Show();w.Activate();
     return new(w,(ShellView)w.Content!);
    }
   });
   Bench.Write(result,path);Console.WriteLine(path);code=Bench.Passed(result)?0:1;
  }catch(Exception e){Console.Error.WriteLine(e);}
  life.Shutdown(code);
 }
}
public partial class Board:IShellApp {
 IShell? shell;
 ICanvasHost? host;
 public void AttachCanvas(ICanvasHost h,IShell s){shell=s;host=h;h.Surface.Children.Add(this);}
 public Snapshot Snapshot()=>new(){
  Revision=Revision,View=new(Camera.Zoom,Camera.Angle,Camera.MirrorX,Camera.MirrorY),
  Brushes=Desktop.Stage=="1"?testBrushes:[new("round","Round","brush",false)],CurrentBrushId=Desktop.Stage=="1"?stroke.Settings.Tip.ToString():"round",
  Settings=[new("brush.size","Size","slider",stroke.Size,1,300)],
  DocumentSize=new(W,H),Status=["Stage "+Desktop.Stage]
 };
 public new CommandState IsEnabled(string id,object? args=null)=>id=="view.fit"?CommandState.On:CommandState.Off("Bench only");
 public void Run(string id,object? args=null){if(id=="view.fit")Fit();}
 public void SetValue(string path,object? value,Phase phase){
  if(path=="brush.current"&&Desktop.Stage=="1"&&Enum.TryParse<Tip>(value?.ToString(),out var tip))stroke.Settings.Tip=tip;
  if(path=="brush.size")stroke.Size=Convert.ToDouble(value);
  if(path=="view.zoom"){
   Camera.Zoom=Convert.ToDouble(value);
   Camera.X=Math.Round((Bounds.Width*Scale-W*Camera.Zoom)/2);
   Camera.Y=Math.Round((Bounds.Height*Scale-H*Camera.Zoom)/2);InvalidateVisual();
  }
 }
 public Bitmap? Thumbnail(string layerId,int width,int height)=>null;
 public void KeyHeld(string id,bool down){}
}


