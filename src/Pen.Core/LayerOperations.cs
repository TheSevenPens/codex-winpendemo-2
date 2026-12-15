namespace Ink;
public partial class Document{
 public void Duplicate(){
  var l=Selected.Snapshot();l.Id=Guid.NewGuid().ToString("N");l.Name+=" copy";l.Pixels=new(Width,Height);
  for(int i=0;i<l.Pixels.Blocks.Length;i++)l.Pixels.Blocks[i]=Selected.Pixels.Blocks[i]?.ToArray();
#if FAULTS
  if(Faults.Is("duplicate shares pixels"))l.Pixels=Selected.Pixels;
#endif
  Add(l);
 }
 public void Move(string id,string target,bool above){
  if(id==target)return;
  var a=Layers.Single(l=>l.Id==id);var b=Layers.Single(l=>l.Id==target);
  Change(()=>{Layers.Remove(a);Layers.Insert(Layers.IndexOf(b)+(above?1:0),a);Current=id;});
 }
 public bool Clear(){
  if(Selected.Locked||!Selected.Visible||Selected.AlphaLocked)return false;
  Change(()=>{Selected.Pixels=new(Width,Height);Touch(Selected);});return true;
 }
 public void Import(string name,int w,int h,ReadOnlySpan<uint> rgba){
  var l=new Layer(name,new(Width,Height));var p=l.Pixels;
  int dx=(Width-w)/2,dy=(Height-h)/2;
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   var c=rgba[y*w+x];if(c==0)continue;
   int X=x+dx,Y=y+dy,k=Y/64*p.Cols+X/64;
   (p.Blocks[k]??=new uint[4096])[(Y&63)*64+(X&63)]=c;
  }
#if FAULTS
  if(Faults.Is("duplicate shares pixels"))l.Pixels=Selected.Pixels;
#endif
  Add(l);
 }
 public uint[] Flatten(bool onPaper){
  var data=new uint[Width*Height];if(onPaper)Array.Fill(data,Paper);
  foreach(var layer in Layers){

#if FAULTS
  if(Faults.Is("export without bringing the document canvas up to date"))if(layer==Selected)continue;
#endif
  if(!layer.Visible||layer.Opacity==0)continue;var p=layer.Pixels;
   for(int k=0;k<p.Blocks.Length;k++){
    if(p.Blocks[k] is not {} block)continue;
    int left=k%p.Cols*64,top=k/p.Cols*64;
    for(int i=0;i<4096;i++){
     int x=left+(i&63),y=top+i/64;
     if(x>=Width||y>=Height||block[i]==0)continue;
     ref var dst=ref data[y*Width+x];dst=layer.Opacity==1?Pixels.Over(block[i],dst):Blend(block[i],dst,layer.Opacity);
    }
   }
  }
  return data;
 }
}
