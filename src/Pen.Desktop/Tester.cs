using Avalonia.Layout;
using Avalonia.Controls.Primitives;

public partial class Board{
 bool Tester=>Desktop.Stage=="1"&&!Desktop.Has("--bench");
 static readonly string ApiFile=Path.Combine(AppContext.BaseDirectory,"preferred-api.txt");
 IReadOnlyList<InputApi> apis=[];
 readonly Dictionary<string,TextBlock> values=[];
 readonly StackPanel readouts=new(){Margin=new Thickness(10)};
 readonly ComboBox picker=new(){Width=186};
 readonly ComboBox brushPicker=new(){Width=135};
 readonly Queue<long> arrivals=new();
 readonly TextBlock status=new(){Text="No input yet",VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
 static string ApiName(InputApi api)=>api switch{InputApi.WintabDigitizer=>"Wintab (high-res)",InputApi.WintabSystem=>"Wintab",_=>"Avalonia Pointer"};
 InputApi DefaultApi(){
  if(Desktop.Stage=="0"||Desktop.Has("--bench")||(Desktop.Has("--inject")&&!Desktop.Has("--auto-input"))||Desktop.Has("--replay"))return InputApi.AvaloniaPointer;
  apis=AvaloniaPenApis.GetAvailable();
  if(File.Exists(ApiFile)&&Enum.TryParse<InputApi>(File.ReadAllText(ApiFile),out var a)&&apis.Contains(a))return a;
  return apis.Contains(InputApi.WintabDigitizer)?InputApi.WintabDigitizer:InputApi.AvaloniaPointer;
 }
 Control TesterPanel(){
  var initial=DefaultApi();apis=AvaloniaPenApis.GetAvailable();
  picker.ItemsSource=apis.Select(ApiName).ToArray();picker.SelectedItem=ApiName(initial);
  picker.SelectionChanged+=(_,_)=>{
   if(picker.SelectedIndex<0||!Win.IsVisible)return;
   var api=apis[picker.SelectedIndex];Switch(api);
   try{File.WriteAllText(ApiFile,session!.Api.ToString());}catch(IOException){status.Text="API preference not saved";}catch(UnauthorizedAccessException){status.Text="API preference not saved";}
  };
  brushPicker.ItemsSource=new[]{"Width","Opacity","Tilt direction","Tilt amount","Rotation"};brushPicker.SelectedIndex=0;
  brushPicker.SelectionChanged+=(_,_)=>{Cancel();ConfigureStroke();};
  var clear=new Button{Content="Clear",Height=30};clear.Click+=(_,_)=>ResetSurface();
  var row=new StackPanel{Orientation=Orientation.Horizontal,Spacing=10,Height=40,Margin=new(10,0)};
  TextBlock Label(string s)=>new(){Text=s,VerticalAlignment=VerticalAlignment.Center};
  row.Children.Add(new TextBlock{Text="Pen tester",FontWeight=FontWeight.Bold,FontSize=16,VerticalAlignment=VerticalAlignment.Center});
  row.Children.Add(picker);row.Children.Add(Label("Brush"));row.Children.Add(brushPicker);row.Children.Add(clear);
  var header=new DockPanel{Height=40};DockPanel.SetDock(row,Dock.Left);header.Children.Add(row);header.Children.Add(status);
  var root=new DockPanel();DockPanel.SetDock(header,Dock.Top);root.Children.Add(header);
  readouts.Children.Add(new TextBlock{Text="PEN DATA",Height=28,FontWeight=FontWeight.SemiBold});
  foreach(string name in new[]{"API","Pointer","Desktop","Canvas","Pressure","Raw / max","Tilt X, Y","Direction","Altitude","Twist","Buttons","Barrels","Cursor","Proximity","Samples/s"}){
   var line=new DockPanel{Height=27};var title=Label(name);title.Width=86;title.Opacity=.76;
   line.Children.Add(title);var value=values[name]=Label("—");value.FontWeight=FontWeight.Medium;value.FontSize=12;
   line.Children.Add(value);readouts.Children.Add(line);
  }
  var note=new TextBlock{Text="Test only · no save, layers, zoom or undo. Eraser draws red. Touch is ignored.",TextWrapping=TextWrapping.Wrap,FontSize=12,Opacity=.72,Margin=new(0,8,0,0)};
  readouts.Children.Add(new TextBlock{Text="RECENT PRESSURE",FontWeight=FontWeight.SemiBold,Height=24});
  readouts.Children.Add(graph);readouts.Children.Add(note);
  var side=new ScrollViewer{Content=readouts,Width=260,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
  DockPanel.SetDock(side,Dock.Right);root.Children.Add(side);root.Children.Add(this);
  Win.MinWidth=760;Win.MinHeight=460;
  return root;
 }
 internal void ResetSurface(){
  mouse.Clear();mouseDown=false;Cancel();
#if FAULTS
  if(Faults.Is("Clear does not cancel the stroke in progress"))route.Cancel(true);
#endif
  tiles.Dispose();tiles=new();page=new(W,H);stroke=new(page);ConfigureStroke();InvalidateVisual();
 }
 Sample latest;XY local;
 bool changed,twisted;
 void Read(Sample raw,XY origin){
  graph.Add(raw.Pressure);latest=raw;local=new(raw.X-origin.X,raw.Y-origin.Y);changed=true;
  twisted|=raw.Twist is not null and not 0;
  arrivals.Enqueue(Stopwatch.GetTimestamp());
 }
 void UpdatePanel(){
  if(!Tester||!changed||session==null)return;changed=false;
  while(arrivals.Count>0&&Stopwatch.GetElapsedTime(arrivals.Peek()).TotalSeconds>=1)arrivals.Dequeue();
  void Set(string key,string text)=>values[key].Text=text;
  var s=latest;bool pointer=session?.Api==InputApi.AvaloniaPointer;
  string Angle(double? a)=>a==null?"not reported":$"{a:F1}°";
  Set("API",ApiName(session!.Api));Set("Pointer",s.Pointer);Set("Desktop",$"{s.X:F2}, {s.Y:F2}");Set("Canvas",$"{local.X:F2}, {local.Y:F2}");
  Set("Pressure",s.Pressure.ToString("0.0000"));Set("Raw / max",$"{s.Pressure*session.MaxPressure:F0} / {session.MaxPressure}");
  Set("Tilt X, Y",Angle(s.TiltX)+"  "+Angle(s.TiltY));Set("Direction",s.Lean<=.5?"upright":Angle(s.Direction));Set("Altitude",Angle(90-s.Lean));
  Set("Twist",Angle(s.Twist)+(twisted?" · seen":" · none yet"));
  Set("Buttons",$"{(s.Buttons<<1)|(s.Pressure>0?1:0)|(s.Eraser?32:0)} · {(s.Pressure>0?"tip":"up")}{(s.Eraser?" · eraser":"")}");
  string State(int n)=>(s.Buttons&n)!=0?"down":"up";
  Set("Barrels",pointer?State(1)+" / — / —":$"{State(1)} / {State(2)} / {State(4)}");
  Set("Cursor",s.Eraser?"Eraser":"Pen");Set("Proximity",pointer?"not reported":near?"in":"out");
  Set("Samples/s",arrivals.Count.ToString());
  status.Text=Desktop.Has("--replay")?"Recorded pen":s.Pointer=="mouse"?"Mouse: no pressure":brushPicker.SelectedIndex==4&&!twisted?"No rotation received":"Pen detected";
 }
 bool near;
 async void MonitorRate(){
  while(Win.IsVisible){
   await Task.Delay(250);
   if(arrivals.Count==0)continue;
   while(arrivals.Count>0&&Stopwatch.GetElapsedTime(arrivals.Peek()).TotalSeconds>=1)arrivals.Dequeue();
   values["Samples/s"].Text=arrivals.Count.ToString();
   if(arrivals.Count==0)status.Text="No new samples";
  }
 }
 void StartInput(){
  Switch(DefaultApi());
  if(Tester){
   values["API"].Text=ApiName(session!.Api);
   if(!apis.Contains(InputApi.WintabDigitizer))status.Text="Wintab: no driver · No input yet";
   MonitorRate();
  }
 }
}
