using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("Pen.Core.Tests")]
[assembly: InternalsVisibleTo("Pen.App.Tests")]
namespace Ink;

public partial class Document {
 public string? LastError {get;private set;}
 // Simulates a backing store that cannot read the next tile. Throwing after
 // the first exchange must not leave a half-applied history entry.
 internal Action<int>? AfterExchange {get;set;}
 int generation;
 void Touch(Layer layer)=>layer.Changed=++generation;
 bool Apply(bool undo){
  LastError=null;
  int index=undo?cursor-1:cursor;
  if(index<0||index>=edits.Count)return false;
  var entry=edits[index];
  var previous=Capture();
  try{
   if(undo)entry.Undo();else entry.Redo();
   cursor+=undo?-1:1;Position=undo?entry.From:entry.To;
   return true;
  }catch(Exception ex) when(ex is not OutOfMemoryException){
   Restore(previous);
   // Later redos depend on the broken step. Quarantine it and its dependants.
   while(edits.Count>index){Bytes-=edits[^1].Cost;edits.RemoveAt(edits.Count-1);}
   cursor=index;
   LastError=$"{(undo?"Undo":"Redo")} failed. Earlier history is available. {ex.Message}";
   return false;
  }
 }
}
