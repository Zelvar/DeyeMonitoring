using System.Globalization;
using Avalonia;

namespace DeyeMonitor.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Decimal comma in the settings dialog too, whatever the computer is set to.
        CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("cs-CZ");
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    private static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect();
}
