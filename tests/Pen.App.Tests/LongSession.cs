using Ink;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
public class LongSession(ITestOutputHelper log){
 public static string Hash(Document d){
  using var h=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
  h.AppendData(System.Text.Encoding.UTF8.GetBytes(d.Current));
  foreach(var l in d.Layers){
   h.AppendData(System.Text.Encoding.UTF8.GetBytes($"{l.Id}/{l.Name}/{l.Opacity}/{l.Visible}/{l.Locked}/{l.AlphaLocked}"));
   for(int k=0;k<l.Pixels.Blocks.Length;k++)if(l.Pixels.Blocks[k] is {} block){
    h.AppendData(BitConverter.GetBytes(k));h.AppendData(MemoryMarshal.AsBytes(block.AsSpan()));
   }
  }
  return Convert.ToHexString(h.GetHashAndReset());
 }
 [Theory][InlineData(512000000)][InlineData(65000000)]
 public void Edits(long budget){
  var d=new Document(4000,3000){Budget=budget};
  var seq=Recording.Load(Path.Combine(AppContext.BaseDirectory,"recordings","fast-stroke.json"));
  string checkpoint="";int count=0;
  var stroke=new Stroke(d.Selected.Pixels){Commit=d.Commit};stroke.Settings.Tip=Tip.Width;stroke.Size=12;
  var v=new View();var route=new ContactRouter();
  for(int round=0;round<4;round++){
   for(int i=0;i<50;i++){
    double scale=i%5==0?1:.25+.07*(i%7);
    foreach(var s in seq){
     var p=s with{X=(s.X-500)*scale+175+i*29%800,Y=(s.Y-500)*scale+125+i*61%700};
     stroke.Push(route.Map(p,default,v,true));
    }
    count++;if(count==153)checkpoint=Hash(d);
   }
   if(round<3){d.PreviewOpacity(.65+.1*round,true);count++;if(count==153)checkpoint=Hash(d);}
  }
  log.WriteLine($"budget {budget} peak {d.Peak} steps {d.Depth} dropped {d.Dropped}");
  Assert.Equal(203,d.Revision);Assert.True(d.Depth>=50);Assert.True(d.Peak<=budget);
  if(budget<512000000)Assert.True(d.Dropped>0);
  var final=Hash(d);Assert.NotEqual(checkpoint,final);
  for(int i=0;i<50;i++)Assert.True(d.Undo());Assert.Equal(checkpoint,Hash(d));
  for(int i=0;i<50;i++)Assert.True(d.Redo());Assert.Equal(final,Hash(d));
 }
}
