using System.Runtime.InteropServices;
using Avalonia;

namespace AVAPHIScanner;

class Program
{
    /// <summary>"1.1.0", from AVAPHIScanner.csproj's Version.</summary>
    public static string Version =>
        typeof(Program).Assembly.GetName().Version is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : "?";

    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static int Main(string[] args)
    {
        // --version (or -v): the name and version, and no window. A WinExe has no console of its own on
        // Windows, so it borrows the one it was started from to print.
        if (args is ["--version" or "-v"])
        {
            if (OperatingSystem.IsWindows())
                AttachConsole(-1);
            Console.WriteLine($"AVAPHIScanner {Version}");
            return 0;
        }
        // AVAPHIScanner install-desktop / uninstall-desktop: Linux's app launcher entry, with the icon; no window (DesktopEntry).
        if (DesktopEntry.IsCommand(args)) return DesktopEntry.Run(args[0].ToLowerInvariant(), Console.Out, Console.Error);
        // AVAPHIScanner --mcp: the MCP server for AI agents, with no window (see Agents/AgentMain).
        if (Agents.Mcp.McpCommandLine.Wanted(args)) return Agents.AgentMain.Run(args);
        // AVAPHIScanner --scan … / --deidentify … / --verify …: the command line, with no window (Core/CommandLine).
        if (CommandLine.Wanted(args)) return CommandLine.Run(args, Console.Out, Console.Error);
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    [DllImport("kernel32.dll")]
    private static extern bool AttachConsole(int processId);
}
