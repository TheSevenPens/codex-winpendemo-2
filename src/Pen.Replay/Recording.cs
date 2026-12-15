using System.Text.Json;
using System.Globalization;
using WinPenKit;
namespace Ink;
public static class Recording {
 public static Sample ConvertPoint(PenPoint p,int max,PenCapabilities caps,PenButtonTracker buttons){
  buttons.Update(p);
  double? lean=(caps & PenCapabilities.Tilt)!=0?90-Math.Abs(p.Altitude):null;
  return new(p.DesktopX,p.DesktopY,buttons.IsTipDown?Math.Clamp(p.Pressure/(double)Math.Max(1,max),0,1):0,p.TimestampMicroseconds,
    lean,lean>.5?(p.Azimuth+90)%360:null,(caps & PenCapabilities.Twist)!=0?p.Twist:null,
    (buttons.IsBarrelDown(1)?1:0)|(buttons.IsBarrelDown(2)?2:0)|(buttons.IsBarrelDown(3)?4:0),buttons.IsEraser,TiltX:lean!=null?p.TiltX:null,TiltY:lean!=null?p.TiltY:null);
 }
 public static void Save(string file,IEnumerable<Sample> samples,object? metadata=null){
#if FAULTS
  if(Faults.Is("timestamps rounded on save"))samples=samples.Select(s=>s with{Us=Math.Round(s.Us)});
#endif
  File.WriteAllText(file,JsonSerializer.Serialize(new{format="Pen/1",metadata,samples}));
 }
 public static void Place(Sample[] data,double width,double height){
  if(data.Length==0)throw new InvalidDataException("No samples");
  double xmin=data.Min(s=>s.X),xmax=data.Max(s=>s.X),ymin=data.Min(s=>s.Y),ymax=data.Max(s=>s.Y);
  double factor=.8*Math.Min(width/Math.Max(1e-9,xmax-xmin),height/Math.Max(1e-9,ymax-ymin));
  for(int i=0;i<data.Length;i++)data[i]=data[i] with{
   X=width/2+(data[i].X-(xmin+xmax)/2)*factor,Y=height/2+(data[i].Y-(ymin+ymax)/2)*factor};
 }
 public static Sample[] Load(string file){
  if(file.EndsWith(".csv",StringComparison.OrdinalIgnoreCase)){
   var lines=File.ReadAllLines(file);
   var max=double.Parse(lines.FirstOrDefault(l=>l.Contains("MaxPressure:"))?.Split(':')[1]??(lines.Any(l=>l.StartsWith("desktopX"))?"1024":"1"),CultureInfo.InvariantCulture);
   #if FAULTS
   if(Faults.Is("pressure maximum ignored"))max=1;
#endif
   return lines.Where(l=>l.Length>0&&(char.IsDigit(l[0])||l[0]=='-')).Select((l,index)=>{
    var v=l.Split(',');double N(int i)=>double.Parse(v[i],CultureInfo.InvariantCulture);
    double? Opt(int i)=>i<v.Length&&v[i]!=""?N(i):null;
    var tx=Opt(4);var ty=Opt(5);int mask=(int)(Opt(7)??0);
    double? lean=null,dir=null;
    if(tx.HasValue&&ty.HasValue){
     var pair=PenTilt.ToSpherical(tx.Value,ty.Value);
     lean=90-pair.Item2;if(lean>.5)dir=(pair.Item1+90)%360;
    }
    // The web fixtures include the tip in bit 0. The app stores only barrels.
    int barrels=(mask>>1)&7;
#if FAULTS
    if(Faults.Is("tip interpreted as barrel"))barrels=mask;
#endif
    return new Sample(N(0),N(1),N(2)/max,Opt(3)??index*5000,lean,dir,Opt(6),barrels,(mask&32)!=0,v.Length>9?v[9]:"pen",v.Length>8?v[8] switch{"d"=>Contact.Down,"u"=>Contact.Up,"m"=>Contact.Move,_=>Contact.Hover}:Contact.Hover,tx,ty);
   }).ToArray();
  }
  using var json=JsonDocument.Parse(File.ReadAllText(file)); var root=json.RootElement;
  if(root.ValueKind==JsonValueKind.Array)return root.Deserialize<Sample[]>()!;
  if(root.TryGetProperty("samples",out var saved))return saved.Deserialize<Sample[]>()!;
  var cols=root.GetProperty("columns").Deserialize<string[]>()!;
  var scale=root.GetProperty("device").GetProperty("fullScalePressure").GetDouble();
  double mx=1,my=1;
  if(root.TryGetProperty("coordinates",out var c)&&c.GetProperty("space").GetString()=="tablet"){
   mx=c.GetProperty("widthMm").GetDouble()/c.GetProperty("maxX").GetDouble();
   my=c.GetProperty("heightMm").GetDouble()/c.GetProperty("maxY").GetDouble();
  }
  var data=new List<Sample>();
  foreach(var stroke in root.TryGetProperty("strokes",out var strokes)?strokes.EnumerateArray().ToArray():[root]){
   foreach(var row in stroke.GetProperty("readings").EnumerateArray()){
    double? Field(string name){var i=Array.IndexOf(cols,name);return i<0||row[i].ValueKind==JsonValueKind.Null?null:row[i].GetDouble();}
    var lean=Field("lean");
    // Corpus compass bearings start at north. WinPenKit's planar conversion starts elsewhere.
    double? direction=lean>.5?(Field("azimuth")+270)%360:null;
    double? tiltX=null,tiltY=null;
    if(lean is double tilt && Field("azimuth") is double heading){
     double radians=heading*Math.PI/180, r=tilt*Math.PI/180;
     tiltX=Math.Atan2(Math.Sin(r)*Math.Sin(radians),Math.Cos(r))*180/Math.PI;
     tiltY=Math.Atan2(-Math.Sin(r)*Math.Cos(radians),Math.Cos(r))*180/Math.PI;
    }
    data.Add(new(Field("x")!.Value*mx,Field("y")!.Value*my,Math.Clamp((Field("pressure")??0)/scale,0,1),Field("arrived")??Field("at")??0,lean,direction,Field("twist"),TiltX:tiltX,TiltY:tiltY));
   }
   if(data.Count>0&&data[^1].Pressure>0)data.Add(data[^1] with{Pressure=0});
  }
  return data.ToArray();
 }
}
