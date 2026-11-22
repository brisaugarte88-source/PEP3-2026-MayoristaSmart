using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace MayoristaSmart;

public class MainForm : Form
{
    private readonly WebView2 web = new WebView2 { Dock = DockStyle.Fill };

    public MainForm()
    {
        Text = "Mayorista Smart - Smart Solutions";
        Width = 1200;
        Height = 800;
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(web);
        Load += async (s, e) => await IniciarAsync();
    }

    private async Task IniciarAsync()
    {
        // Carpeta donde WebView2 guarda los datos (productos y ventas)
        string datos = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MayoristaSmart");
        var env = await CoreWebView2Environment.CreateAsync(null, datos);
        await web.EnsureCoreWebView2Async(env);

        string www = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        web.CoreWebView2.SetVirtualHostNameToFolderMapping(
            "app.local", www, CoreWebView2HostResourceAccessKind.Allow);
        web.CoreWebView2.Navigate("https://app.local/index.html");
    }
}
