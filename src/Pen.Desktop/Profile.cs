namespace Diagnostics {
 internal sealed class RenderTimes{
  readonly double[] samples=new double[4096];
  int count;
  public void Add(double ms){
   int n=Volatile.Read(ref count);if(n>=samples.Length)return;
   samples[n]=ms;Volatile.Write(ref count,n+1);
  }
  public (int Count,double Median,double P95,double Max) Read(){
   var n=Volatile.Read(ref count);
   if(n==0)return(0,double.NaN,double.NaN,double.NaN);
   var copy=samples[..n];Array.Sort(copy);
   return(n,copy[n/2],copy[(int)(n*.95)],copy[^1]);
  }
 }
}
public partial class Board{
 List<long>? sampleFrames;
 async Task HoldSpray(SelfTest t){
  Choose("airbrush");var b=stroke.Settings;b.Spray=true;b.Flow=.025;
  var p=Camera.Screen(1000,750);var marks=sampleFrames=new List<long>();
  Feed(new(p.X,p.Y,1,0),default);var start=page.Pixel(1000,750)>>24;Wake();
  await Task.Delay(2000);sampleFrames=null;
  var end=page.Pixel(1000,750)>>24;
  Feed(new(p.X,p.Y,0,2000000),default);Wake();await Task.Delay(500);
  var stopped=frameNumber;await Task.Delay(1000);
  var gaps=marks.Zip(marks.Skip(1),(a,z)=>Stopwatch.GetElapsedTime(a,z).TotalMilliseconds).Order().ToArray();
  double p95=gaps.Length>0?gaps[(int)(.95*gaps.Length)]:double.PositiveInfinity;
  t.Check("WP6",start>0&&end>start&&marks.Count>=80&&p95<=25&&stopped==frameNumber,
   $"held 2 s, alpha {start} to {end}, frames={marks.Count}, p95={p95:F2} ms, max={gaps.LastOrDefault():F2} ms, idle callbacks={frameNumber-stopped}");
  b.Spray=false;b.Flow=.15;Choose("round");
 }
 async Task Profile(SelfTest t){
  // Capture GPU command submission on the actual render thread. Never trace a gate.
  foreach(bool fit in new[]{true,false}){
   if(fit)Fit();else SetValue("view.zoom",2d,PenShell.Phase.End);
   foreach(bool paint in new[]{true,false}){
    int changed=tiles.Total;
    var times=new Diagnostics.RenderTimes();
    for(int i=0;i<100;i++){
     var next=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
     Win.RequestAnimationFrame(_=>{
      if(i==10)tiles.Times=times;
      var start=Stopwatch.GetTimestamp();
      double x=PixelWidth*(.15+.7*i/100),y=PixelHeight*(.5+.22*Math.Sin(.12*i));
      Feed(new(x,y,paint&&i<99?.8:0,i*16667),default);
      Present(start);if(!paint&&i==99)Wake();next.SetResult();
     });
     await next.Task;
    }
    await Task.Delay(100);tiles.Times=null;
    var stat=times.Read();
    t.Check("WP8",stat.Count>0&&stat.Median<1,
     $"{(fit?"Fit":"200%")} {(paint?"contact":"hover")} n={stat.Count} median={stat.Median:F3} ms p95={stat.P95:F3} max={stat.Max:F3}, uploads={tiles.Total-changed}");
    t.Check("WP1",paint?tiles.Total>changed:tiles.Total==changed,"uploads follow contact");
   }
  }
  var marker=frameNumber;await Task.Delay(1100);
  t.Check("WP3",frameNumber==marker,$"{frameNumber-marker} application frame callbacks during 1100 ms idle after 100 ms settle");
 }
}
