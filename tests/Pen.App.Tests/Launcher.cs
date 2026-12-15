using System.Text.RegularExpressions;
public class Launcher{
 [Fact] public void Links(){
  var root=Path.GetFullPath("../../../../../",AppContext.BaseDirectory);
  int count=0;
  foreach(string page in new[]{"LAUNCHER.md","Reading.md"}){
   foreach(Match m in Regex.Matches(File.ReadAllText(Path.Combine(root,page)),@"\]\(([^)]+)\)")){
    var path=m.Groups[1].Value.Split('#')[0];
    if(path.StartsWith("https://")){
     Assert.True(Uri.TryCreate(path,UriKind.Absolute,out _));
     if(path.Contains("/devnotes/blob/")){
      Assert.Contains("e5c4a3aac508e6b1b28c1b0ab35508a032489a0f/docs/",path);
      string guide=Path.GetFullPath("../devnotes/docs",root);
      if(Directory.Exists(guide))Assert.True(File.Exists(Path.Combine(guide,path.Split("/docs/")[1])),path);
     }
    }else Assert.True(File.Exists(Path.Combine(root,path))||Directory.Exists(Path.Combine(root,path)),path);
    count++;
   }
  }
  Assert.True(count>=30);
 }
}
