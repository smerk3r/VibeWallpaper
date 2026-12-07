using System.Windows.Forms;
namespace VibeWallpaper;
internal static class Program
{
    [STAThread] private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length > 0 && args[0].Equals("--wallpaper", StringComparison.OrdinalIgnoreCase))
        {
            Application.Run(new WallpaperForm(WallpaperOptions.Parse(args.Skip(1).ToArray())));
            return;
        }
        using var mutex = new Mutex(true, "VibeWallpaper.ControlPanel", out bool created);
        if (!created) return;
        Application.Run(new MainForm());
    }
}
internal sealed record WallpaperOptions(bool IsScene, string? FilePath, string Quality)
{
    public static WallpaperOptions Parse(string[] args)
    {
        bool scene = false; string? file = null; string quality = "High";
        for (int i=0;i<args.Length;i++)
        {
            if(args[i]=="--scene") scene=true;
            else if(args[i]=="--file" && i+1<args.Length) file=args[++i];
            else if(args[i]=="--quality" && i+1<args.Length) quality=args[++i];
        }
        return new(scene || string.IsNullOrWhiteSpace(file),file,quality);
    }
}