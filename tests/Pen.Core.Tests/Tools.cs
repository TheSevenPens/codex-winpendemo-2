using Ink;
public class Tools{
 [Fact]public void T1(){
  var p=new Surface(80,80);var pen=new Stroke(p){Settings=new(){Tip=Tip.Airbrush,FlowMode=true,Flow=.2,Rate=100}};
  int count=0;pen.Observe=_=>count++;pen.Push(new(40,40,1,0,Phase:Contact.Down));pen.Advance(.6);
  Assert.Equal(1,count);Assert.Equal(51u,p.Pixel(40,40)>>24);
  pen.Settings.Spray=true;pen.Advance(.5);Assert.Equal(51,count);Assert.True(p.Pixel(40,40)>>24>252);
 }
 [Fact]public void T2(){
  var b=new BrushSettings{Tip=Tip.Pencil};var s=new Sample(0,0,1,0,65,90);
  var d=Stroke.Shape(b,s);var u=Stroke.Shape(b,s with{Lean=0});
  Assert.True(d.Diameter/d.Minor>1.6);Assert.Equal(u.Diameter,u.Minor);
 }

  static int Partial(double width,double edge){
   var p=new Surface(64,64);var pen=new Stroke(p){Settings=new(){Tip=Tip.Round,Size=width,Edge=edge}};
   pen.Push(new(30.5,30.5,1,0,Phase:Contact.Down));
   if(width==1)Assert.Single(p.Blocks[0]!,x=>x!=0);
   return p.Blocks[0]!.Count(x=>x>>24 is >0 and <255);
  }
  [Fact]public void AA1(){Assert.Equal(0,Partial(1,0));Assert.Equal(0,Partial(7,0));
  }
 [Fact]public void AA2(){int last=-1;foreach(double edge in new[]{0,.5,1,2}){int n=Partial(20,edge);Assert.True(n>last);last=n;}
 }
}
