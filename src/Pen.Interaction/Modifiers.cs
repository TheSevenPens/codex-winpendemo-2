namespace Ink;
public sealed class Modifiers {
 readonly Dictionary<string,HashSet<string>> held=new();
 public bool Set(string action,string source,bool down){
  if(!held.TryGetValue(action,out var group))held[action]=group=[];
  var was=group.Count!=0;
  if(down)group.Add(source);else group.Remove(source);
#if FAULTS
  if(!down&&Faults.Is("a modifier held as one flag, so any source releasing it releases it for all"))group.Clear();
#endif
  return was!=(group.Count!=0);
 }
 public bool Active(string action)=>held.TryGetValue(action,out var group)&&group.Count!=0;
}
