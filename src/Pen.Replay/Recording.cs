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
 public static void Save(string file,IEnumerable<Sample> samples)=>File.WriteAllText(file,JsonSerializer.Serialize(samples));
 public static Sample[] Load(string file){
  if(file.EndsWith(".csv",StringComparison.OrdinalIgnoreCase)){
   var lines=File.ReadAllLines(file);
   var max=double.Parse(lines.FirstOrDefault(l=>l.Contains("MaxPressure:"))?.Split(':')[1]??"1",CultureInfo.InvariantCulture);
   return lines.Where(l=>l.Length>0&&(char.IsDigit(l[0])||l[0]=='-')).Select(l=>{
    var v=l.Split(',');double N(int i)=>double.Parse(v[i],CultureInfo.InvariantCulture);
    return new Sample(N(0),N(1),N(2)/max,N(3));
   }).ToArray();
  }
  using var json=JsonDocument.Parse(File.ReadAllText(file)); var root=json.RootElement;
  if(root.ValueKind==JsonValueKind.Array)return root.Deserialize<Sample[]>()!;
  var cols=root.GetProperty("columns").Deserialize<string[]>()!;
  var scale=root.GetProperty("device").GetProperty("fullScalePressure").GetDouble();
  var data=new List<Sample>();
  foreach(var stroke in root.TryGetProperty("strokes",out var strokes)?strokes.EnumerateArray().ToArray():[root]){
   foreach(var row in stroke.GetProperty("readings").EnumerateArray()){
    double? Field(string name){var i=Array.IndexOf(cols,name);return i<0||row[i].ValueKind==JsonValueKind.Null?null:row[i].GetDouble();}
    var lean=Field("lean");
    data.Add(new(Field("x")!.Value,Field("y")!.Value,(Field("pressure")??0)/scale,Field("arrived")??Field("at")??0,lean,lean>.5?(Field("azimuth")+90)%360:null,Field("twist")));
   }
   if(data.Count>0&&data[^1].Pressure>0)data.Add(data[^1] with{Pressure=0});
  }
  return data.ToArray();
 }
}
