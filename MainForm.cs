using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
using System.Diagnostics;
using System.Text.Json;
namespace VibeWallpaper;
internal sealed class MainForm : Form
{
    private readonly WebView2 browser = new() { Dock = DockStyle.Fill };
    public MainForm()
    {
        Text="VibeWallpaper"; Width=1120; Height=760; MinimumSize=new Size(860,600);
        StartPosition=FormStartPosition.CenterScreen; BackColor=Color.FromArgb(18,22,32);
        Controls.Add(browser); Shown += async (_,_) => await InitializeBrowser();
    }
    private async Task InitializeBrowser()
    {
        try {
            await browser.EnsureCoreWebView2Async();
            browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled=false;
            browser.CoreWebView2.Settings.AreDevToolsEnabled=false;
            browser.CoreWebView2.WebMessageReceived += OnWebMessage;
            browser.Source=new Uri(Path.Combine(AppContext.BaseDirectory,"wwwroot","index.html"));
        } catch(Exception ex) {
            MessageBox.Show("Не удалось запустить интерфейс. Установите Microsoft Edge WebView2 Runtime.\n\n"+ex.Message,"VibeWallpaper",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }
    }
    private async void OnWebMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try {
            using var json=JsonDocument.Parse(e.WebMessageAsJson); var root=json.RootElement;
            string action=root.GetProperty("action").GetString() ?? "";
            if(action=="select") {
                using var dialog=new OpenFileDialog { Title="Выберите видеообои", Filter="Видео (*.mp4;*.webm)|*.mp4;*.webm|Все файлы (*.*)|*.*", CheckFileExists=true };
                if(dialog.ShowDialog(this)==DialogResult.OK)
                    await browser.CoreWebView2.ExecuteScriptAsync($"window.setSelectedFile({JsonSerializer.Serialize(dialog.FileName)})");
            } else if(action=="apply") {
                string quality=root.TryGetProperty("quality",out var q)?q.GetString()??"High":"High";
                string? file=root.TryGetProperty("file",out var f)?f.GetString():null;
                bool scene=root.TryGetProperty("scene",out var s)&&s.GetBoolean();
                var start=new ProcessStartInfo(Application.ExecutablePath); start.ArgumentList.Add("--wallpaper");
                if(scene||string.IsNullOrWhiteSpace(file)) start.ArgumentList.Add("--scene");
                else { start.ArgumentList.Add("--file"); start.ArgumentList.Add(file); }
                start.ArgumentList.Add("--quality"); start.ArgumentList.Add(quality); Process.Start(start);
            }
        } catch(Exception ex) { MessageBox.Show(ex.Message,"VibeWallpaper",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
    }
}