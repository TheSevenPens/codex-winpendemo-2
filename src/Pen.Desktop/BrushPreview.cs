using PenShell;
using Avalonia.Automation;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
public partial class Board{
 static readonly Lazy<Sample[]> example=new(()=>{
  var readings=Recording.Load(Files.First(f=>f.EndsWith("171943.json")));
  int group=0;
  var data=readings.GroupBy(s=>s.Pressure==0?group++:group)
   .OrderByDescending(g=>g.Count()).First().ToArray();
  Recording.Place(data,400,100);return data;
 });
 public Surface Preview(){
  #if FAULTS
  if(Faults.Is("preview adds undo"))Doc.Add();
#endif
  var b=presets[current].Copy();b.Color=ParseHex(fg);b.AlphaLock=false;b.Size=Math.Min(90,b.Size);
  var area=new Surface(400,100);
  if(b.Erase){for(int i=0;i<area.Blocks.Length;i++)Array.Fill(area.Edit(i),0xff986444u);area.Finish(false);}
  var engine=new Stroke(area){Settings=b};bool down=false;
  foreach(var p in example.Value){
   if(!down&&p.Pressure==0)continue;
   engine.Push(p with{Phase=p.Pressure==0?Contact.Up:down?Contact.Move:Contact.Down});
   down=p.Pressure>0;
  }
  return area;
 }
 sealed class Curve(Board board):Control{
  bool? upper;
  protected override void OnPointerPressed(PointerPressedEventArgs e){
   upper=e.GetPosition(this).Y<Bounds.Height/2;e.Pointer.Capture(this);Update(e);e.Handled=true;
  }
  protected override void OnPointerMoved(PointerEventArgs e){if(e.Pointer.Captured==this)Update(e);}
  protected override void OnPointerReleased(PointerReleasedEventArgs e){upper=null;e.Pointer.Capture(null);}
  void Update(PointerEventArgs e){
   if(upper==null)return;
   board.ChangeBrush(upper.Value?"brush.high":"brush.low",100*(e.GetPosition(this).X-9)/(Bounds.Width-18));
  }
  public override void Render(DrawingContext dc){
   var b=board.presets[board.current];double s=Bounds.Width-18;
   Point At(double x,double y)=>new(9+s*x,9+s*(1-y));
   dc.FillRectangle(Brushes.White,new Rect(Bounds.Size));
   var grid=new Avalonia.Media.Pen(Brushes.LightGray);
   for(int i=0;i<=4;i++){double k=i/4d;dc.DrawLine(grid,At(k,0),At(k,1));dc.DrawLine(grid,At(0,k),At(1,k));}
   var ink=new Avalonia.Media.Pen(Brushes.Teal,2);
   Point Map(double x)=>At(x,b.Curve(x));
   for(int j=1;j<=128;j++)dc.DrawLine(ink,Map((j-1)/128d),Map(j/128d));
   dc.DrawEllipse(Brushes.Teal,null,At(b.Low,0),7,7);dc.DrawEllipse(Brushes.Teal,null,At(b.High,1),7,7);
  }
 }
 Action? updatePreview;
 void WatchSettings(ShellView view){
  var canvas=view.SurfaceLayer;
  Border? panel=null;Bitmap? bmp=null;
  void Sync(){
   var fly=canvas.Children.OfType<Border>().FirstOrDefault(c=>c.Classes.Contains("flyout")&&AutomationProperties.GetName(c)=="Brush settings");
   if(fly==null){
    if(panel!=null){canvas.Children.Remove(panel);panel=null;updatePreview=null;bmp?.Dispose();bmp=null;}
    return;
   }
   if(panel==null){
    var curve=new Curve(this){Width=200,Height=200};
    AutomationProperties.SetName(curve,"Drag the start and full pressure points");
    var preview=new Image{Width=200,Height=50};
    var reset=new Button{Content="Reset pressure curve"};
    reset.Click+=(_,_)=>{var b=presets[current];b.Low=0;b.High=1;ChangeBrush("brush.bend",0);};
    panel=new Border{Width=222,Padding=new Thickness(10),Background=fly.Background,BorderBrush=fly.BorderBrush,BorderThickness=new Thickness(1),
     Child=new ScrollViewer{HorizontalScrollBarVisibility=Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,Content=new StackPanel{Spacing=6,Children={new TextBlock{Text="Stroke · size capped at 90 px"},new Border{Background=Brushes.White,Child=preview},curve,reset}}}};
    canvas.Children.Add(panel);
    updatePreview=()=>{
     curve.InvalidateVisual();var p=Preview();var data=new uint[40000];
     for(int i=0;i<data.Length;i++)data[i]=p.Pixel(i%400,i/400);
     var old=bmp;
     unsafe{fixed(uint* ptr=data)bmp=new Bitmap(PixelFormat.Rgba8888,AlphaFormat.Premul,(nint)ptr,new(400,100),new(96,96),1600);}
     preview.Source=bmp;old?.Dispose();
    };
    updatePreview();
   }
   panel.MaxHeight=Math.Max(100,view.Bounds.Height-12);
   double x=Canvas.GetLeft(fly)+fly.Width+6;
   double left=Canvas.GetLeft(fly);
   var right=view.Bounds.Width-x;
   var room=Math.Max(left-6,right);
   panel.Width=Math.Min(222,Math.Max(room,120));
   if(panel.Child is ScrollViewer scroll&&scroll.Content is StackPanel stack){
    var size=panel.Width-22;
    foreach(var curve in stack.Children.OfType<Curve>())curve.Width=curve.Height=size;
    if(stack.Children[1] is Border{Child:Image img}){img.Width=size;img.Height=size/4;}
   }
   Canvas.SetLeft(panel,right>=222||right>=left?x:Math.Max(0,left-panel.Width-6));
   Canvas.SetTop(panel,Math.Max(0,Math.Min(Canvas.GetTop(fly),view.Bounds.Height-370)));
  }
  canvas.Children.CollectionChanged+=(_,_)=>Dispatcher.UIThread.Post(Sync);
  view.SizeChanged+=(_,_)=>Dispatcher.UIThread.Post(Sync);
 }
 internal void GuardClose(){
  bool confirmed=false,asking=false;
  var view=(ShellView)Win.Content!;
  view.CloseApp=()=>{confirmed=true;Win.Close();};
  Win.Closing+=async(_,e)=>{

#if FAULTS
  if(Faults.Is("skip dirty prompt"))return;
#endif
  if(confirmed||!Doc.Dirty&&!route.Active)return;
   e.Cancel=true;if(asking)return;asking=true;
   var answer=await view.Ask("Unsaved changes","Closing discards your layers. Export a PNG first to keep a flat copy.","Cancel","Discard");
   asking=false;if(answer=="Discard")Dispatcher.UIThread.Post(view.CloseApp);
  };
 }
}
