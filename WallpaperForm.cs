using Microsoft.Web.WebView2.WinForms;
using System.Runtime.InteropServices;
namespace VibeWallpaper;
internal sealed class WallpaperForm : Form
{
    private readonly WebView2 browser=new() { Dock=DockStyle.Fill };
    private readonly WallpaperOptions options;
    public WallpaperForm(WallpaperOptions options)
    {
        this.options=options; FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false;
        StartPosition=FormStartPosition.Manual; Bounds=Screen.PrimaryScreen?.Bounds??new Rectangle(0,0,1920,1080);
        Controls.Add(browser); Shown+=async (_,_)=>await StartWallpaper();
    }
    private async Task StartWallpaper()
    {
        try {
            await browser.EnsureCoreWebView2Async();
            browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled=false;
            browser.CoreWebView2.Settings.AreDevToolsEnabled=false;
            string page=Path.Combine(AppContext.BaseDirectory,"wwwroot","wallpaper.html");
            string query=options.IsScene?$"?scene=1&quality={Uri.EscapeDataString(options.Quality)}":$"?file={Uri.EscapeDataString(options.FilePath??"")}&quality={Uri.EscapeDataString(options.Quality)}";
            browser.Source=new Uri(page+query); AttachToDesktop();
        } catch { Close(); }
    }
    private void AttachToDesktop()
    {
        IntPtr progman=FindWindow("Progman",null);
        if(progman!=IntPtr.Zero) SendMessageTimeout(progman,0x052C,IntPtr.Zero,IntPtr.Zero,0,1000,out _);
        IntPtr worker=IntPtr.Zero;
        EnumWindows((top,_)=>{
            IntPtr view=FindWindowEx(top,IntPtr.Zero,"SHELLDLL_DefView",null);
            if(view!=IntPtr.Zero){worker=FindWindowEx(IntPtr.Zero,top,"WorkerW",null);return false;}
            return true;
        },IntPtr.Zero);
        if(worker==IntPtr.Zero) worker=progman;
        if(worker==IntPtr.Zero)return;
        IntPtr hwnd=Handle; SetParent(hwnd,worker);
        long style=GetWindowLongPtr(hwnd,-16).ToInt64();
        style=(style|0x40000000L)&~0x80000000L;
        SetWindowLongPtr(hwnd,-16,new IntPtr(style));
        SetWindowPos(hwnd,IntPtr.Zero,0,0,Bounds.Width,Bounds.Height,0x0040|0x0010);
    }
    [DllImport("user32.dll",CharSet=CharSet.Auto)] private static extern IntPtr FindWindow(string cls,string? title);
    [DllImport("user32.dll",CharSet=CharSet.Auto)] private static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string cls,string? title);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc callback,IntPtr extra);
    private delegate bool EnumWindowsProc(IntPtr hwnd,IntPtr extra);
    [DllImport("user32.dll")] private static extern IntPtr SendMessageTimeout(IntPtr hwnd,uint msg,IntPtr wParam,IntPtr lParam,uint flags,uint timeout,out IntPtr result);
    [DllImport("user32.dll")] private static extern IntPtr SetParent(IntPtr child,IntPtr parent);
    [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtr(IntPtr hwnd,int index);
    [DllImport("user32.dll",EntryPoint="SetWindowLongPtrW")] private static extern IntPtr SetWindowLongPtr(IntPtr hwnd,int index,IntPtr value);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int width,int height,uint flags);
}