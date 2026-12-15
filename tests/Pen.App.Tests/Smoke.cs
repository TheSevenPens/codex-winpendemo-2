using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
[assembly:AvaloniaTestApplication(typeof(Smoke))]
public class Smoke {
 public static AppBuilder BuildAvaloniaApp()=>AppBuilder.Configure<Application>().UseSkia().UseHeadless(new(){UseHeadlessDrawing=false});
 [AvaloniaFact] public void WindowOpens(){var w=new Window(); w.Show(); Assert.True(w.IsVisible);w.Close();}
}

