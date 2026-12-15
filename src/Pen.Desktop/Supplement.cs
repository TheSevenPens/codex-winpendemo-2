using System.Text.Json.Nodes;
using SkiaSharp;

// Additional cases for PenShell.Bench. Keep all supplied resources and limits intact.
// Only the workload list and these derived synthetic input paths differ.
internal static class Supplement {
 public static readonly string[] Cases=["fastFit","fast200","withoutThumbsFit","withoutThumbs200","importFit","import200","pencilUpright","pencilLean65","longTaper","heldSpray"];
 public static string Prepare(){
  string source=Path.GetFullPath("vendor/painting-app-ui/shell-spec");
  string dir=Path.GetFullPath("scratch/variants");
  Directory.CreateDirectory(Path.Combine(dir,"strokes"));
  var spec=JsonNode.Parse(File.ReadAllText(Path.Combine(source,"benchmark.json")))!;
  var workloads=new JsonArray();
  foreach(var file in new[]{"fast-stroke.json","figure-eight.json"})
   File.Copy(Path.Combine(source,"strokes",file),Path.Combine(dir,"strokes",file),true);
  foreach(var id in Cases){
   var perBrush=id.EndsWith("Fit")||id.EndsWith("200");
   var rec=perBrush?"fast":"figureEight";
   if(id.StartsWith("pencil")||id=="heldSpray"){
    rec=id;
    var take=JsonNode.Parse(File.ReadAllText(Path.Combine(source,"strokes","figure-eight.json")))!;
    var rows=take["strokes"]![0]!["readings"]!.AsArray();
    if(id=="heldSpray"){
     rows.Clear();
     rows.Add(new JsonArray(0,500,500,1,0,0,0));
     rows.Add(new JsonArray(2000000,500,500,1,0,0,0));
    }else foreach(var row in rows){row![4]=id=="pencilLean65"?65:0;row[5]=90;}
    take["name"]=id;take["id"]=id;take["intent"]="Additional synthetic case "+id;
    File.WriteAllText(Path.Combine(dir,"strokes",id+".json"),take.ToJsonString());
    spec["recordings"]![id]=new JsonObject{["file"]=id+".json",["source"]="synthetic supplemental "+id};
   }
   var item=spec["workloads"]![0]!.DeepClone();
   item["id"]=id;item["label"]=id;item["recording"]=rec;item["repeat"]=1;
   item["brush"]=perBrush?"each":"current";item["size"]=perBrush?"default":"max";
   if(id.EndsWith("200"))item["zoom"]=2;
   workloads.Add(item);
  }
  spec["workloads"]=workloads;spec["version"]="1-supplement";
  File.WriteAllText(Path.Combine(dir,"benchmark.json"),spec.ToJsonString());
  return dir;
 }
}
public partial class Board{
 bool hideThumbs;
 internal void ConfigureVariant(string name){
  hideThumbs=name.StartsWith("withoutThumbs");
  if(name.StartsWith("import")){
   using var bmp=new SKBitmap(4000,3000);
   using(var c=new SKCanvas(bmp)){
    using var shader=SKShader.CreateLinearGradient(new(0,0),new(4000,3000),[SKColors.AliceBlue,SKColors.Thistle,SKColors.Wheat],null,SKShaderTileMode.Clamp);
    using var paint=new SKPaint{Shader=shader};c.DrawPaint(paint);c.Flush();
   }
   using var bytes=bmp.Encode(SKEncodedImageFormat.Png,100);using var stream=bytes.AsStream();
   Images.Import(Doc,"Imported gradient",stream);
   Doc.Add();Rebind();
  }
  if(name.StartsWith("pencil"))Choose("pencil");
  if(name=="longTaper"){Choose("round");stroke.Settings.Taper=500;stroke.Settings.EndTaper=true;}
  if(name=="heldSpray"){Choose("airbrush");stroke.Settings.Spray=true;}
 }
}
