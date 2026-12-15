using PenShell.Conformance;
using Avalonia.Headless.XUnit;
public class ShellCases{
 [AvaloniaTheory][InlineData("2B","dark")][InlineData("2B","light")][InlineData("2A","dark")][InlineData("2A","light")]
 public void Contract(string stage,string theme){
  var errors=new List<string>();
  foreach(var id in Checks.Ids){
   var o=Opened.Open(()=>new Board(stage),stage,theme);
   try{var problems=Checks.Run(o,id);Commands.CheckStructure(o,id,problems);foreach(var problem in problems)errors.Add(id+" "+problem);}
   finally{o.Window.Close();}
  }
  Assert.True(errors.Count==0,string.Join(Environment.NewLine,errors));
 }
}


