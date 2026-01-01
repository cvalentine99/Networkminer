using Avalonia;
using Avalonia.ReactiveUI;
using System;

namespace NetworkMiner;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // Configure Logger based on command line arguments
        SharedUtils.Logger.ApplicationName = "NetworkMiner";
        SharedUtils.Logger.LogToConsole = true; // Default for CLI apps/Linux
        SharedUtils.Logger.RedirectStdOutToStdErr = true;

        foreach (string arg in args)
        {
            if (arg.Equals("--debug", StringComparison.OrdinalIgnoreCase))
            {
                SharedUtils.Logger.CurrentLogLevel = SharedUtils.Logger.LogLevel.Debug;
            }
            else if (arg.Equals("--filelog", StringComparison.OrdinalIgnoreCase))
            {
                SharedUtils.Logger.LogToFile = true;
            }
            else if (arg.Equals("--nolog", StringComparison.OrdinalIgnoreCase))
            {
                SharedUtils.Logger.CurrentLogLevel = SharedUtils.Logger.LogLevel.None;
            }
        }

        BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
}
