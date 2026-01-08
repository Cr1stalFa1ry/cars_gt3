using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

using LabWindow;

class Program
{
    static void Main()
    {
        var gws = GameWindowSettings.Default;
        var nws = new NativeWindowSettings()
        {
            WindowState = WindowState.Maximized,
            Title = "cars_gt3",
            Flags = ContextFlags.ForwardCompatible
        };

        using (var w = new Lab6Window(gws, nws))
        {
            w.Run();
        }
    }
}
