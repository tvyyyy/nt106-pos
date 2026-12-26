using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace BobaShop.ClientNetworkLogic.Web;

public sealed record LoginInput(string Email, string Password, bool Remember);
public sealed record EmptyInput;

public sealed class WebHostForm : Form
{
    private const string Host = "pos.boba.example";
    private const string Page = "https://" + Host + "/index.html";
    private readonly WebView2 view = new() { Dock = DockStyle.Fill, AllowExternalDrop = false };
    private readonly Dictionary<string, Func<JsonElement, Task<object?>>> routes = new();
    private readonly CancellationTokenSource lifetime = new();
    private readonly SemaphoreSlim queue = new(1);
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        NumberHandling = JsonNumberHandling.Strict,
        MaxDepth = 8
    };
    private record Request(int Id, string Type, JsonElement Payload);
    public CancellationToken Token => lifetime.Token;

    public WebHostForm(string title)
    {
        Text = title;
        Icon = Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(680, 420);
        ClientSize = new Size(1240, 760);
        BackColor = Color.FromArgb(25, 22, 19);
        Controls.Add(view);
        FormClosing += (_, _) => lifetime.Cancel();
        Shown += Start;
    }

    public void Handle<T>(string type, Func<T, Task<object?>> action) where T : class =>
        routes.Add(type, payload => action(payload.Deserialize<T>(Json) ?? throw new JsonException()));

    public void Push(string type, object data)
    {
        if (!lifetime.IsCancellationRequested && view.CoreWebView2?.Source == Page)
            view.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(new { id = 0, type, payload = data }, Json));
    }

    private async void Start(object? sender, EventArgs e)
    {
        try
        {
            var profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BobaShop", AppDomain.CurrentDomain.FriendlyName, "WebView2");
            var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: profile);
            if (IsDisposed) return;
            await view.EnsureCoreWebView2Async(environment);
            if (IsDisposed) return;
            var core = view.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.AreBrowserAcceleratorKeysEnabled = false;
            core.Settings.IsPasswordAutosaveEnabled = false;
            core.Settings.IsGeneralAutofillEnabled = false;
            core.Settings.AreHostObjectsAllowed = false;
            core.SetVirtualHostNameToFolderMapping(Host, Path.Combine(AppContext.BaseDirectory, "wwwroot"),
                CoreWebView2HostResourceAccessKind.Deny);
            core.NavigationStarting += (_, args) => args.Cancel = args.Uri != Page;
            core.NewWindowRequested += (_, args) => args.Handled = true;
            core.PermissionRequested += (_, args) => args.State = CoreWebView2PermissionState.Deny;
            core.WebMessageReceived += Receive;
            core.Navigate(Page);
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            MessageBox.Show(this, ex is WebView2RuntimeNotFoundException
                ? "Hãy cài Microsoft Edge WebView2 Runtime (Evergreen) từ developer.microsoft.com/microsoft-edge/webview2 rồi mở lại ứng dụng."
                : $"Không thể mở giao diện WebView2. {ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private async void Receive(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        if (e.Source != Page || view.CoreWebView2.Source != Page || lifetime.IsCancellationRequested) return;
        var raw = e.WebMessageAsJson;
        if (raw.Length > 16384) return;
        int id = 0;
        object? data = null;
        string? error = null;
        await queue.WaitAsync();
        try
        {
            if (lifetime.IsCancellationRequested) return;
            var request = JsonSerializer.Deserialize<Request>(raw, Json) ?? throw new JsonException();
            id = request.Id;
            if (id <= 0 || request.Payload.ValueKind != JsonValueKind.Object ||
                !routes.TryGetValue(request.Type, out var handler)) throw new JsonException();
            data = await handler(request.Payload);
        }
        catch (JsonException) { error = "Yêu cầu không hợp lệ."; }
        catch (InvalidOperationException ex) { error = ex.Message; }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.GetType().Name);
            error = "Không thể hoàn tất thao tác. Vui lòng thử lại.";
        }
        finally { queue.Release(); }
        if (!lifetime.IsCancellationRequested && view.CoreWebView2?.Source == Page)
            view.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(new { id, ok = error == null, data, error }, Json));
    }
}
