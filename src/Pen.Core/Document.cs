namespace Ink;
public sealed class Layer(string name,Surface pixels){
 public string Name=name;
 public string Id=Guid.NewGuid().ToString("N");
 public Surface Pixels=pixels;
 public bool Visible=true,Locked,AlphaLocked;
 public double Opacity=1;
 public int Changed;
 public Layer Snapshot()=>(Layer)MemberwiseClone();
}
public partial class Document{
 public readonly int Width,Height;
 public readonly Surface Composite;
 public List<Layer> Layers=[];
 public Layer Selected=>Layers.First(l=>l.Id==Current);
 public string Current="";
 public uint Paper=0xffffffff;
 public bool PaperVisible=true;
 public long Budget=512_000_000,Bytes,Peak,Revision,Position,Saved;
 public bool Dirty=>Position!=Saved;
 public int Dropped;
 public int Depth=>cursor;
 int cursor,serial;
 readonly List<Edit> edits=[];
 record Edit(Action Undo,Action Redo,long Cost,long From,long To);
 record State(Layer[] Layers,string Current,uint Paper,bool Visible);
 State? preview;
 public Document(int width,int height,int count=3){
  Width=width;Height=height;Composite=new(width,height);
  for(int i=0;i<count;i++)Layers.Add(Blank());
  Current=Layers[count/2].Id;
 }
 Layer Blank()=>new($"Layer {++serial}",new(Width,Height));
 public bool CanRedo=>cursor<edits.Count;
 void Record(Action undo,Action redo,long cost){
  while(edits.Count>cursor){Bytes-=edits[^1].Cost;edits.RemoveAt(edits.Count-1);}
  var edit=new Edit(undo,redo,cost,Position,++Revision);Position=Revision;
  edits.Add(edit);Bytes+=cost;cursor++;
  #if FAULTS
  if(Faults.Is("unbounded history"))return;
#endif
  while(Bytes>Budget&&edits.Count>0){
   Bytes-=edits[0].Cost;edits.RemoveAt(0);cursor--;Dropped++;
  }
  Peak=Math.Max(Peak,Bytes);
 }
 public bool Undo()=>Apply(true);
 public bool Redo()=>Apply(false);
 State Capture()=>new(Layers.Select(l=>l.Snapshot()).ToArray(),Current,Paper,PaperVisible);
 void Restore(State state){
  Layers=state.Layers.Select(l=>l.Snapshot()).ToList();Current=state.Current;Paper=state.Paper;PaperVisible=state.Visible;foreach(var layer in Layers)Touch(layer);Refresh();
 }
 void RecordState(State old){
  var next=Capture();
  long cost=256L*(next.Layers.Length+old.Layers.Length);
  foreach(var p in old.Layers.Select(l=>l.Pixels).Except(next.Layers.Select(l=>l.Pixels))
   .Concat(next.Layers.Select(l=>l.Pixels).Except(old.Layers.Select(l=>l.Pixels))))
   cost+=p.Blocks.LongCount(b=>b!=null)*16384;
  Record(()=>Restore(old),()=>Restore(next),cost);
 }
 public void Change(Action mutate){
  var old=Capture();
  try{mutate();RecordState(old);Refresh();}catch{Restore(old);throw;}
 }
 public void PreviewOpacity(double value,bool end){
  preview??=Capture();Selected.Opacity=Math.Clamp(value,0,1);Refresh();
  if(end){if(preview.Layers.First(l=>l.Id==Current).Opacity!=Selected.Opacity)RecordState(preview);preview=null;}
 }
 public void CancelPreview(){if(preview is {} state){preview=null;Restore(state);}}
 public void Add(Layer? layer=null)=>Change(()=>{
  var l=layer??Blank();Layers.Insert(Layers.IndexOf(Selected)+1,l);Current=l.Id;
 });
 public void Delete(){
  if(Selected.Locked||Layers.Count<2)return;
  Change(()=>{int k=Layers.IndexOf(Selected);Layers.RemoveAt(k);Current=Layers[Math.Max(0,k-1)].Id;});
 }
 public void Commit(){
  var layer=Selected;var p=layer.Pixels;
  var blocks=p.Before;if(blocks.Count==0)return;
  p.Before=new();Touch(layer);
  var id=layer.Id;
  void Swap(){
#if FAULTS
   if(Faults.Is("undo without restoring tiles"))return;
#endif
   Current=id;
   var keys=blocks.Keys.ToArray();
   int done=0;
   void Exchange(int k){
    var tmp=blocks[k];blocks[k]=p.Blocks[k];p.Blocks[k]=tmp;
   }
   try{
    foreach(int k in keys){
     p.Dirty.Add(k);Exchange(k);done++;AfterExchange?.Invoke(done);
    }
    Touch(Selected);
   }catch{
#if FAULTS
    if(Faults.Is("a failed undo leaves the step half done"))throw;
#endif
    while(done>0)Exchange(keys[--done]);
    throw;
   }
  }
  Record(Swap,Swap,blocks.Count*16384L);
 }
 public void Refresh(){
  for(int k=0;k<Composite.Blocks.Length;k++){
   if(Composite.Blocks[k]!=null){Composite.Dirty.Add(k);continue;}
   foreach(var l in Layers)if(l.Pixels.Blocks[k]!=null){Composite.Dirty.Add(k);break;}
  }
 }
 public void Compose(){
  foreach(var l in Layers){
   Composite.Dirty.UnionWith(l.Pixels.Dirty);l.Pixels.Dirty.Clear();
  }
  foreach(int k in Composite.Dirty){
   uint[]? target=Composite.Blocks[k];bool any=false;
   foreach(var l in Layers){
    if(!l.Visible||l.Opacity<=0||l.Pixels.Blocks[k] is not {} src)continue;
    target??=new uint[4096];
    if(!any&&l.Opacity==1)src.CopyTo(target,0);
    else{
     var opacity=Pixels.Byte(l.Opacity);
     for(int i=0;i<4096;i++){
      var pixel=opacity==255?src[i]:Pixels.Scale(src[i],opacity);
      target[i]=any?Pixels.Over(pixel,target[i]):pixel;
     }
    }
    any=true;
   }
   Composite.Blocks[k]=any?target:null;
  }
 }
 public uint ColorAt(int x,int y,bool paper=true){
  uint result=paper&&PaperVisible?Paper:0;
  foreach(var l in Layers){
   if(!l.Visible)continue;
   var c=l.Pixels.Pixel(x,y);if(c==0)continue;
   if(l.Opacity==1)result=Pixels.Over(c,result);
   else result=Blend(c,result,l.Opacity);
  }
  return result;
 }
 public static uint Blend(uint src,uint dest,double opacity){
#if FAULTS
  if(Faults.Is("ignore layer opacity"))opacity=1;
#endif
  double inv=1-opacity*(src>>24)/255d;
  uint result=0;
  for(int n=0;n<32;n+=8)result|=(uint)Math.Floor(((src>>n)&255)*opacity+((dest>>n)&255)*inv+.5)<<n;
  return result;
 }
}




