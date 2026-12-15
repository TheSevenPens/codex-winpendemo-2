using Ink;
using SkiaSharp;
public class ImageTests{
 [Fact]public void T4_LM10(){
  var d=new Document(260,3);var ramp=Enumerable.Range(0,256).Select(i=>(uint)i*0x01000001).ToArray();
  d.Import("Sketch",256,1,ramp);d.PaperVisible=false;
  var bytes=Images.Export(d,false);using var bmp=SKBitmap.Decode(bytes);
  Assert.Equal(260,bmp.Width);Assert.Equal(3,bmp.Height);Assert.Equal(new SKColor(255,0,0,128),bmp.GetPixel(130,1));
  var a=new Document(260,3);Images.Import(a,"soft",new MemoryStream(bytes));
  for(int i=0;i<256;i++)Assert.Equal(ramp[i],a.Selected.Pixels.Pixel(i+2,1));
  a.PreviewOpacity(.35,true);var sketch=a.Selected;sketch.Locked=true;a.Add();
  a.Selected.Pixels.Edit(0)[0]=0xffffffff;a.Selected.Pixels.Edit(0)[1]=0x66000000;a.Commit();sketch.Visible=false;
  using var ink=SKBitmap.Decode(Images.Export(a,false));Assert.Equal(SKColors.White,ink.GetPixel(0,0));Assert.Equal(102,ink.GetPixel(1,0).Alpha);Assert.Equal(0,ink.GetPixel(2,2).Alpha);
  a.PaperVisible=false;using var flat=SKBitmap.Decode(Images.Export(a,true));Assert.Equal(SKColors.White,flat.GetPixel(2,2));
 }
 [Fact]public void LM1_LM2_LM3_LM4(){
  var d=new Document(200,200);var a=d.Selected;a.Pixels.Edit(0)[0]=0x80000080;d.Commit();
  var start=LongSession.Hash(d);d.Duplicate();Assert.NotSame(a.Pixels,d.Selected.Pixels);string copy=d.Current;d.Move(copy,a.Id,false);
  Assert.True(d.Layers.IndexOf(d.Selected)<d.Layers.IndexOf(a));d.Clear();Assert.Equal(0x80000080u,a.Pixels.Pixel(0,0));
  var final=LongSession.Hash(d);for(int i=0;i<3;i++)d.Undo();Assert.Equal(start,LongSession.Hash(d));
  for(int i=0;i<3;i++)d.Redo();Assert.Equal(final,LongSession.Hash(d));
  d.Selected.Locked=true;int depth=d.Depth;Assert.False(d.Clear());Assert.Equal(depth,d.Depth);
  d.Selected.Locked=false;d.Selected.AlphaLocked=true;Assert.False(d.Clear());
  var p=new Stroke(a.Pixels){Settings=new(){Tip=Tip.Round,AlphaLock=true,Color=0xff00ff00}};
  p.Push(new(1,1,1,0,Phase:Contact.Down));Assert.Equal(0x80008000u,a.Pixels.Pixel(0,0));Assert.Equal(0u,a.Pixels.Pixel(1,0));
 }
}

