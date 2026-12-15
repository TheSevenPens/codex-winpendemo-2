using Avalonia.Headless.XUnit;
using Ink;
using PenShell;
using PenShell.Conformance;
using Avalonia.Input;

public class Architecture{
 [AvaloniaFact]public void AR1(){
  (uint[],double,string) Draw(bool tablet){
   var o=Opened.Open(()=>new Board("2B"));
   try{
    var b=(Board)o.App;b.NewDocument(300,250);
    var origin=tablet?new XY(120,0):new XY(300,40);var z=tablet?2:1;
    b.Camera=new(){Zoom=z};
    void Stroke(params (double x,double y)[] path){
     foreach(var p in path)b.Feed(new(origin.X+p.x*z,origin.Y+p.y*z,1,0),origin);
     var q=path[^1];b.Feed(new(origin.X+q.x*z,origin.Y+q.y*z,0,1),origin);
    }
    for(int i=0;i<3;i++){if(tablet)b.Run("brush.larger");else o.Key(Key.OemCloseBrackets);}
    b.SetValue("color.fg","#d02020",Phase.End);Stroke((20,20),(60,30),(100,40));
    b.SetValue("color.fg","#2020d0",Phase.End);
    void Hold(string action,bool state){if(tablet)b.Hold(action,"button",state);else b.KeyHeld(action,state);}
    Hold("tool.eyedropperHeld",true);Stroke((60,30));Hold("tool.eyedropperHeld",false);
    Stroke((20,200),(120,210));
    Hold("tool.eraser",true);Stroke((100,40));Hold("tool.eraser",false);
    var data=b.Doc.Flatten(false);Assert.Equal(0u,data[40*300+100]);Assert.Equal(0xff2020d0u,data[200*300+20]);
    return(data,b.Snapshot().Settings![0].Value,b.Snapshot().CurrentBrushId!);
   }finally{o.Window.Close();}
  }
  var a=Draw(false);var b=Draw(true);Assert.Equal(a.Item1,b.Item1);Assert.Equal(a.Item2,b.Item2);Assert.Equal(a.Item3,b.Item3);
 }
 [AvaloniaFact]public void AR3(){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   var b=(Board)o.App;b.Fit();var p=b.Camera.Screen(2000,1500);
   void Tap(){b.Feed(new(p.X,p.Y,1,0),default);b.Feed(new(p.X,p.Y,0,1),default);}
   b.KeyHeld("tool.eyedropperHeld",true);b.Hold("tool.eyedropperHeld","button",true);b.KeyHeld("tool.eyedropperHeld",false);
   Tap();Assert.Equal(0,b.Doc.Depth);b.Hold("tool.eyedropperHeld","button",false);
   b.SetValue("color.fg","#123456",Phase.End);Tap();Assert.Equal(1,b.Doc.Depth);
   b.KeyHeld("tool.eraser",true);Tap();b.KeyHeld("tool.eraser",false);Assert.Equal("round",b.Snapshot().CurrentBrushId);
  }finally{o.Window.Close();}
 }
 [AvaloniaFact]public void AR4(){
  var o=Opened.Open(()=>new Board("2B"));
  try{
   var app=o.App;app.SetValue("brush.size",12,Phase.End);o.Settle();
   var control=o.All<Avalonia.Controls.Slider>(o.Shell.SettingsBox).First();
   o.Key(Key.OemCloseBrackets);Assert.Equal(13,control.Value);Assert.Equal(13,app.Snapshot().Settings![0].Value);
   app.SetValue("brush.size",40,Phase.End);o.Settle();Assert.Equal(40,control.Value);Assert.Equal(40,app.Snapshot().Settings![0].Value);
  }finally{o.Window.Close();}
 }
}
