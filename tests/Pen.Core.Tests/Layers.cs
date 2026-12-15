using Ink;
public class Layers{
 static Stroke InkPen(Document d,bool erase=false,double amount=1)=>new(d.Selected.Pixels){
  Commit=d.Commit, Settings=new(){Tip=Tip.Round,Size=20,Erase=erase,Color=0xff0000ff,Opacity=amount}};
 static void Draw(Stroke pen){
  pen.Push(new(40,40,1,0,Phase:Contact.Down));pen.Push(new(40,40,0,1,Phase:Contact.Up));
 }
 [Fact]public void L1(){
  var d=new Document(200,200);Draw(InkPen(d));d.PreviewOpacity(.5,true);
  Assert.Equal(0xff8080ff,d.ColorAt(40,40));d.Selected.Visible=false;Assert.Equal(uint.MaxValue,d.ColorAt(40,40));
 }
 [Fact]public void L2(){
  var d=new Document(200,200);d.Selected.Pixels.Edit(0)[40*64+40]=0xffff0000;d.Commit();d.Add();Draw(InkPen(d));
  Assert.Equal(0xff0000ff,d.ColorAt(40,40));Draw(InkPen(d,true));Assert.Equal(0xffff0000,d.ColorAt(40,40));
 }
 [Fact]public void L3(){
  var d=new Document(200,200);d.PreviewOpacity(.5,true);var pen=InkPen(d,false,.2);
  pen.Push(new(40,40,1,0,Phase:Contact.Down));pen.Push(new(80,40,1,1,Phase:Contact.Move));
  pen.Push(new(40,40,1,2,Phase:Contact.Move));d.Compose();
  var before=d.Flatten(false);Assert.InRange(before[8040]>>24,25u,26u);
  pen.Push(new(40,40,0,3,Phase:Contact.Up));Assert.Equal(before,d.Flatten(false));
 }
 [Fact]public void L4(){
  var d=new Document(200,200);Draw(InkPen(d));var pixels=d.Flatten(false);
  Assert.True(d.Undo());Assert.Equal(0u,d.ColorAt(40,40,false));Assert.True(d.Redo());Assert.Equal(pixels,d.Flatten(false));
 }
 [Fact]public void L5(){
  var d=new Document(4000,3000);Draw(InkPen(d));Assert.InRange(d.Bytes,1,65536);
 }
 [Fact]public void L6(){
  var d=new Document(200,200);d.PreviewOpacity(.6,false);d.PreviewOpacity(.3,true);
  d.Change(()=>d.Selected.Visible=false);Assert.Equal(2,d.Depth);
  d.Undo();Assert.True(d.Selected.Visible);d.Undo();Assert.Equal(1,d.Selected.Opacity);
 }
}
