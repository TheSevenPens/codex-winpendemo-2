public partial class Board{
 void ConfigureStroke(){
  page.MeasureAlpha=Version=="1";
  if(Desktop.Stage=="1")stroke.Settings.Tip=Tester&&brushPicker.SelectedIndex>=0?(Tip)(1+brushPicker.SelectedIndex):Tip.Width;
 }
 readonly Queue<Sample> mouse=new();
 bool mouseDown;
 void MouseEvent(object? sender,PointerEventArgs e){
  if(panHeld||panning||blocked||e is PointerPressedEventArgs&&host!=null&&!host.Owns(e))return;
  if(e.Pointer.Type==PointerType.Touch){if(Tester)status.Text="Touch ignored";return;}
  if(e.Pointer.Type!=PointerType.Mouse||Version=="0"||route.Active&&!mouseDown)return;
  var p=e.GetCurrentPoint(this);
  if(e is PointerPressedEventArgs){
   if(!p.Properties.IsLeftButtonPressed)return;
   mouseDown=true;e.Pointer.Capture(this);
  }
  if(!mouseDown)return;
  bool up=e is PointerReleasedEventArgs||!p.Properties.IsLeftButtonPressed;
  mouse.Enqueue(new(p.Position.X*Scale,p.Position.Y*Scale,up?0:1,e.Timestamp*1000,Pointer:"mouse"));
  if(up){mouseDown=false;e.Pointer.Capture(null);}Wake();
 }
 internal void DrainMouse(){
  while(mouse.TryDequeue(out var m))Feed(m,default);
 }
 void AttachMouse(){
  PointerPressed+=MouseEvent;PointerMoved+=MouseEvent;PointerReleased+=MouseEvent;
  PointerCaptureLost+=(_,_)=>{if(mouseDown)LoseContact();};
 }
 void TestContacts(SelfTest t){
  var o=Origin();var start=Revision;
  Sample At(double x,double pressure)=>new(o.X+x,o.Y+90,pressure,0,Buttons:1);
  Feed(At(-30,1),o);Feed(At(55,1),o);Feed(At(55,0),o);
  bool ignored=Revision==start;
  Feed(At(55,1),o);Feed(At(-3,1),o);
  t.Check("WI4",ignored&&route.Active,"dock entry ignored, canvas exit retained");
  var initial=session!.Api;
  var other=AvaloniaPenApis.GetAvailable().FirstOrDefault(a=>a!=initial&&a!=InputApi.WintabSystem,InputApi.AvaloniaPointer);
  Switch(other);
  t.Check("I6/I7",!route.Active&&Revision==start&&page.Pixel(55,90)==0,"cancelled on switch");
  Feed(At(55,1),o);Feed(At(150,0),o);
  bool first=page.Pixel(55,90)!=0;
  t.Check("WI5",session!.Api==other&&first&&Revision==start+1,$"{initial} -> {session.Api}");
  t.Check("I9",first&&page.Pixel(149,90)==0,"no tail");
  Feed(At(200,1),o);Feed(At(200,0),o);t.Check("I8",Revision==start+2,"two contacts with barrel held");
  Switch(initial);ResetSurface();
 }
}
