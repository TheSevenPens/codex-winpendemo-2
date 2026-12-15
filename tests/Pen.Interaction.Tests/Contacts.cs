using Ink;
public class Contacts{
 [Fact]public void WI4_I8_I9(){
  var r=new ContactRouter();var v=new View();
  Contact Send(bool inside,double p)=>r.Map(new(20,30,p,0,Buttons:1),default,v,inside).Phase;
  Assert.Equal(Contact.Hover,Send(false,1));Assert.Equal(Contact.Hover,Send(true,1));
  Assert.Equal(Contact.Hover,Send(true,0));Assert.Equal(Contact.Down,Send(true,.2));
  Assert.Equal(Contact.Move,Send(false,.3));Assert.Equal(Contact.Up,Send(false,0));
  Assert.Equal(Contact.Down,Send(true,.5));r.Cancel();Assert.Equal(Contact.Hover,Send(true,.5));
 }
}
