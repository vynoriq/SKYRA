using Skyra.Shell;

namespace Skyra.Shell;

public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--render-sounds")
        {
            Directory.CreateDirectory(args[1]); foreach (var n in Skyra.Core.Sound.Synth.Names) Skyra.Core.Sound.Synth.WriteWav(Path.Combine(args[1], n + ".wav"), Skyra.Core.Sound.Synth.Render(n));
            return 0;
        }
        try { return args.Contains("--preview") || args.Contains("--core") ? Preview.Run(args) : App.Run(args); }
        catch (Exception e) { Log.Error("fatal", e); return 1; }
    }
}
