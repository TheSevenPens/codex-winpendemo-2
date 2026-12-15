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
}
