using System.Runtime.InteropServices;
using System.Text.Json.Nodes;

// Only our process asks Windows to honor its outstanding timeBeginPeriod request.
// Does not set the machine's timer resolution, display mode or power policy.
internal static class Scheduling {
 [StructLayout(LayoutKind.Sequential)]
 struct Throttle {public uint Version,Control,State;}
 [DllImport("kernel32",SetLastError=true)]static extern bool SetProcessInformation(nint process,int kind,ref Throttle data,uint length);
 public static void RequestFineWaits(){
  var settings=new Throttle{Version=1,Control=4,State=0};
  if(!SetProcessInformation(-1,4,ref settings,12))Console.WriteLine("Timer request unavailable: "+Marshal.GetLastWin32Error());
 }
}
sealed class Cadence(Window w){
 readonly List<long> ticks=new(24576);
 readonly List<int> gc0=new(24576);
 bool done;
 public void Observe(TimeSpan frame){
  if(done)return;ticks.Add(Stopwatch.GetTimestamp());gc0.Add(GC.CollectionCount(0));w.RequestAnimationFrame(Observe);
 }
 public void Stop(){done=true;}
 [DllImport("user32",CharSet=CharSet.Unicode)]static extern bool EnumDisplaySettings(string? device,int mode,[In,Out]byte[] settings);
 public static int? PrimaryHz(){
  var dm=new byte[220];dm[68]=220;
  return EnumDisplaySettings(null,-1,dm)?BitConverter.ToInt32(dm,184):null;
 }
 public JsonNode Read(){
  var ms=ticks.Skip(1).Select((t,i)=>Math.Round(Stopwatch.GetElapsedTime(ticks[i],t).TotalMilliseconds,4)).ToArray();
  var hz=PrimaryHz();
  return System.Text.Json.JsonSerializer.SerializeToNode(new{hz,idleMs=ms.Take(89).Order().ElementAtOrDefault(44),frequency=Stopwatch.Frequency,
   ticks,gen0=gc0})!;
 }
}

