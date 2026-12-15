namespace Ink;
public sealed class Workspace{
 public sealed record Entry(string Id,Document Document,View View);
 public readonly List<Entry> Documents=[];
 public Entry Front{get;private set;}=null!;
 public Entry New(int w=4000,int h=3000){
  var entry=new Entry(Guid.NewGuid().ToString("N"),new(w,h),new());
  Documents.Add(entry);return Front=entry;
 }
 public void Show(string id)=>Front=Documents.Single(x=>x.Id==id);
}
