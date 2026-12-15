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
      Present(start);next.SetResult();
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
  t.Check("WP3",frameNumber==marker,"no application frame callbacks in idle second");
 }
}
