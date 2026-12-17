using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace AlbumPersonajesEXE;

public sealed class MainForm : Form
{
    private readonly WebView2 browser = new() { Dock = DockStyle.Fill };

    public MainForm()
    {
        Text = "Álbum de Personajes";
        Width = 1280;
        Height = 850;
        MinimumSize = new Size(800, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(browser);
        Shown += async (_, _) => await StartBrowser();
    }

    private async Task StartBrowser()
    {
        try
        {
            // Perfil persistente junto al perfil de usuario de Windows:
            // conserva álbumes y personajes entre ejecuciones.
            var profile = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AlbumPersonajesEXE", "WebView2");
            Directory.CreateDirectory(profile);

            var env = await CoreWebView2Environment.CreateAsync(null, profile);
            await browser.EnsureCoreWebView2Async(env);

            var appDir = Path.Combine(AppContext.BaseDirectory, "wwwroot");
            browser.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "album.local", appDir, CoreWebView2HostResourceAccessKind.Allow);
            browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
            browser.CoreWebView2.Settings.IsZoomControlEnabled = true;
            browser.Source = new Uri("https://album.local/index.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "No se pudo iniciar el visor web. Comprueba que Microsoft Edge WebView2 Runtime esté instalado.\n\n" + ex.Message,
                "Álbum de Personajes", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
