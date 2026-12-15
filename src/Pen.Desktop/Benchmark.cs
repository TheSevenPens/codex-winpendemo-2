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
   var traces=new List<Cadence>();
   var first=new Board().Create();
   first.Show();first.Activate();
   if(Environment.GetEnvironmentVariable("PEN_WAIT")=="1"||Has("--wait")){
    for(int i=0;i<200&&!ScreenCheck.InFront(first);i++)await Task.Delay(100);
    if(!ScreenCheck.InFront(first)){Console.WriteLine("SKIP benchmark requires foreground");life.Shutdown(2);return;}
   }
   await Task.Delay(400);
   // Keep one owner while the runner creates fresh, independent workload windows.

   var lost=new List<string>();int index=0;
   var names=After("--workloads")?.Split(',');
   var variant=Has("--extras")?"supplemental":null;
   string? specDir=null;
   if(variant!=null){
    if(Stage!="2B"&&names!=null&&names.Any(n=>n!="fastFit"&&n!="fast200"))throw new ArgumentException("Other supplemental workloads require 2B");
    specDir=Supplement.Prepare();names??=Stage=="2B"?Supplement.Cases:["fastFit","fast200"];
   }

   var result=await Bench.RunAsync(new(){
    Trials=Has("--gate")?5:1,Stage=Stage,App="Pen.App.Stage"+Stage+" "+name,
    Workloads=names,SpecDir=specDir,Fault=After("--fault"),
    Open=()=>{
     var b=new Board();if(variant!=null)b.ConfigureVariant(names![index]);var w=b.Create();
     w.Show(first);w.Activate();
     var id=names?[index]??index.ToString();index++;
     bool closing=false;w.Closing+=(_,_)=>closing=true;
     w.RequestAnimationFrame(_=>{if(!ScreenCheck.InFront(w)&&!lost.Contains(id))lost.Add(id);});
     w.Deactivated+=(_,_)=>{if(!closing&&w.IsVisible&&!lost.Contains(id))lost.Add(id);};
     if(Has("--trace-frames")){var trace=new Cadence(w);traces.Add(trace);w.RequestAnimationFrame(trace.Observe);w.Closing+=(_,_)=>trace.Stop();}
     return new(w,(ShellView)w.Content!);
    }
   });
   result["observations"]=new System.Text.Json.Nodes.JsonObject{["primaryHz"]=Cadence.PrimaryHz(),["variant"]=variant,["notForegroundAtOpenOrDeactivated"]=string.Join(",",lost),["tracing"]=traces.Count>0};
   Bench.Write(result,path);
   if(traces.Count!=0){
    var list=new System.Text.Json.Nodes.JsonArray();
    foreach(var trace in traces)list.Add(trace.Read());
    Directory.CreateDirectory("reports/traces");File.WriteAllText("reports/traces/"+Path.GetFileName(path),list.ToJsonString());
   }Console.WriteLine(path);code=!Bench.Passed(result)?1:lost.Count>0?2:0;
   if(lost.Count>0)Console.WriteLine("Unqualified: foreground lost in "+string.Join(", ",lost));
  }catch(Exception e){Console.Error.WriteLine(e);}
  life.Shutdown(code);
 }
}
public partial class Board:IShellApp {
 IShell? shell;
 ICanvasHost? host;
}
