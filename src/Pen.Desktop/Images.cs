using SkiaSharp;
using Avalonia.VisualTree;
using System.Runtime.InteropServices;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
public static class Images{
 public static byte[] Export(Document d,bool paper){
  #if FAULTS
  if(Faults.Is("flatten transparency"))paper=true;
#endif
  using var bitmap=new SKBitmap(d.Width,d.Height,SKColorType.Rgba8888,SKAlphaType.Premul);
  d.Flatten(paper).AsSpan().CopyTo(MemoryMarshal.Cast<byte,uint>(bitmap.GetPixelSpan()));
  using var bytes=bitmap.Encode(SKEncodedImageFormat.Png,100);return bytes.ToArray();
 }
 public static void Import(Document doc,string name,Stream stream){
  using var source=SKBitmap.Decode(stream)??throw new InvalidDataException("Unsupported or damaged image");
  double k=Math.Min(1,Math.Min(doc.Width/(double)source.Width,doc.Height/(double)source.Height));
  int w=Math.Max(1,(int)Math.Round(source.Width*k)),h=Math.Max(1,(int)Math.Round(source.Height*k));
  using var bitmap=new SKBitmap(w,h,SKColorType.Rgba8888,SKAlphaType.Premul);
  using(var canvas=new SKCanvas(bitmap)){
   canvas.Clear(SKColors.Transparent);using var image=SKImage.FromBitmap(source);
   canvas.DrawImage(image,SKRect.Create(w,h),new SKSamplingOptions(SKFilterMode.Linear));canvas.Flush();
  }
  doc.Import(name,w,h,MemoryMarshal.Cast<byte,uint>(bitmap.GetPixelSpan()));
 }
}
public partial class Board{
 readonly Dictionary<string,WeakReference<WriteableBitmap>> miniature=new();
 void UpdateThumbnail(){
  if(!Full||shell is not PenShell.ShellView view||!miniature.TryGetValue(Doc.Current,out var weak)||!weak.TryGetTarget(out var live))return;
  // The layer model hasn't changed. Paint into the existing preview instead of
  // rebuilding every row, grip and toggle when the stylus lifts.
  FillThumbnail(live,Doc.Selected.Pixels);
  foreach(var img in view.GetVisualDescendants().OfType<Image>())if(ReferenceEquals(img.Source,live))img.InvalidateVisual();
 }
 public Bitmap? Thumbnail(string layerId,int width,int height){
  if(!Full||hideThumbs||Desktop.Has("--no-thumbs")||Doc.Layers.FirstOrDefault(x=>x.Id==layerId) is not {} layer)return null;
  var image=new WriteableBitmap(new(width,height),new(96,96),PixelFormat.Rgba8888,AlphaFormat.Premul);
  FillThumbnail(image,layer.Pixels);
  miniature[layerId]=new(image);
  return image;
 }
 static unsafe void FillThumbnail(WriteableBitmap image,Surface p){
  using var frame=image.Lock();
  int width=frame.Size.Width,height=frame.Size.Height,W=p.Width,H=p.Height;
  var dst=new Span<uint>((void*)frame.Address,frame.RowBytes*height/4);
  for(int y=0;y<height;y++)for(int x=0;x<width;x++){
   uint best=0;
   for(int j=0;j<8;j++)for(int i=0;i<8;i++){
    uint c=p.Pixel((x*8+i)*W/(width*8),(y*8+j)*H/(height*8));
    if((c>>24)>(best>>24))best=c;
   }
   dst[y*frame.RowBytes/4+x]=best;
  }

 }
 async void ImageCommand(string id){
  Cancel();var doc=Doc;
  try{
   if(id=="file.import"){
    var file=await shell!.PickFile(false,["image/png","image/jpeg","image/jpg"]);
    if(file==null)return;await using var stream=await file.OpenRead();
    Images.Import(doc,Path.GetFileNameWithoutExtension(file.Name),stream);Rebind();
   }else{
    bool paper=id=="file.exportOnPaper";
    var file=await shell!.PickFile(true,["image/png"],paper?"Painting.png":"Ink.png");
    if(file==null)return;
    var bytes=Images.Export(doc,paper);
    await using var stream=await file.OpenWrite();
    if(stream.CanSeek)stream.SetLength(0);await stream.WriteAsync(bytes);await stream.FlushAsync();
    shell.Notice("Exported "+file.Name);
   }
  }catch(Exception e){await shell!.Error("Image operation failed",e.Message);}
 }
}



