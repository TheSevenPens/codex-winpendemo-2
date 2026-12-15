using Ink;
public class Boundary{
 [Fact] public void WA2(){
 foreach(var f in Directory.GetFiles(Path.GetFullPath("../../../../../src/Pen.Core",AppContext.BaseDirectory),"*.cs"))
 Assert.DoesNotMatch(@"DateTime\.(Utc)?Now|Stopwatch|Environment\.TickCount",File.ReadAllText(f));
 }
}
