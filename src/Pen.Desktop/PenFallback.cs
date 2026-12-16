using WinPenKit.Avalonia;

public partial class Board{
 // Driver availability doesn't prove that the current tablet talks to Wintab.
 // Preserve the first Windows contact while waiting for a matching native packet.
 AvaloniaPointerSession? standby;
 readonly Queue<PenPoint> pendingPen=new();
 long pendingSince,lastNativeContact;
 bool nativeOwnsPointer;
 bool automaticFallback;

 void PreparePainterInput(){
  if(!Painter||session==null)return;
  if(session.Api!=InputApi.AvaloniaPointer){
   standby=new AvaloniaPointerSession(Win);
   standby.Start();
   if(Win.IsActive)session.OnActivated();
  }
  shell?.Changed("status");
 }
 void ClearPending(){
  pendingPen.Clear();pendingSince=lastNativeContact=0;nativeOwnsPointer=false;
 }
 void NativeContact(){
  lastNativeContact=Stopwatch.GetTimestamp();
  if(pendingPen.Count!=0){
   nativeOwnsPointer=pendingPen.Last().Pressure>0;
   pendingPen.Clear();
  }
 }
 void ConsiderPointer(){
  if(standby==null)return;
  int count;
  while(standby.HasNewData&&(count=standby.DrainPoints(buffer))>0){
   for(int i=0;i<count;i++){
    var pt=buffer[i];
    if(!Win.IsActive||mouseDown||blocked||panning||panHeld){nativeOwnsPointer=pt.Pressure>0;continue;}
    if(nativeOwnsPointer){nativeOwnsPointer=pt.Pressure>0;continue;}
    if(pendingPen.Count==0){
     if(pt.Pressure==0)continue;
     if(route.Active||Stopwatch.GetElapsedTime(lastNativeContact).TotalMilliseconds<40){
      nativeOwnsPointer=true;continue;
     }
     var o=Origin();
     if(pt.DesktopX<o.X||pt.DesktopY<o.Y||pt.DesktopX>=o.X+PixelWidth||pt.DesktopY>=o.Y+PixelHeight){nativeOwnsPointer=true;continue;}
     pendingSince=Stopwatch.GetTimestamp();
    }
    pendingPen.Enqueue(pt);
   }
  }
  if(pendingPen.Count==0)return;
  if(!Win.IsActive||blocked||mouseDown||panHeld||panning){ClearPending();return;}
  if(Stopwatch.GetElapsedTime(pendingSince).TotalMilliseconds<40){Wake();return;}
  // Promote the existing listener, keeping queued samples and disabling the
  // other source for this session. Never replay both sources for one stroke.
  poll?.Cancel();poll?.Dispose();poll=null;
  session!.Dispose();session=standby;standby=null;automaticFallback=true;
  route.Cancel(true);buttons.Reset();
  var origin=Origin();
  while(pendingPen.TryDequeue(out var pt))
   Feed(Recording.ConvertPoint(pt,session.MaxPressure,session.Capabilities,buttons),origin);
  shell?.Changed("status");
 }

 void SelectPainterInput(object? sender,KeyEventArgs e){
  if(e.Key!=Key.F8||e.KeyModifiers!=KeyModifiers.None||session==null||route.Active||mouseDown||penContact)return;
  var api=session.Api==InputApi.AvaloniaPointer?InputApi.WintabDigitizer:InputApi.AvaloniaPointer;
  if(!AvaloniaPenApis.GetAvailable().Contains(api)){shell?.Notice("Wintab unavailable");return;}
  Switch(api);e.Handled=true;
  if(Desktop.Args.Length==0){
   try{File.WriteAllText(ApiFile,session!.Api.ToString());}
   catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){shell?.Notice("Input preference could not be saved");}
  }
  shell?.Notice(ApiName(session!.Api));
 }
 string PainterInput=>session==null?"":ApiName(session.Api)+(automaticFallback?" (fallback)":"")+" · F8";
}
