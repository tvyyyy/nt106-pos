using BobaShop.ClientNetworkLogic;
using BobaShop.Application.Chat;
using BobaShop.Application.Common.Constants;
using System.Net;
using System.Drawing.Drawing2D;
using BobaShop.CustomerApp.Services;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;
using static BobaShop.CustomerApp.Controls.PosUi;

namespace BobaShop.CustomerApp.Controls;

internal sealed class MenuChat : Panel
{
    private readonly Button _toggle = ActionButton("\uE8BD");
    private readonly Panel _panel = new() { BackColor = ShopPalette.Surface, Visible = false };
    private readonly TextBox _input = new()
    {
        PlaceholderText = "Hỏi về món…", Font = Medium, BackColor = ShopPalette.BrandDark,
        ForeColor = ShopPalette.TextPrimary, BorderStyle = BorderStyle.None, MaxLength = 300, Multiline = true, AcceptsReturn = true
    };
    private readonly Panel _history = new() { AutoScroll = true };
    private readonly DarkScrollHost _scroll;
    private readonly Label _typing = Caption("");
    private readonly Guid _session = Guid.NewGuid();
    private readonly ApiClient? _api;
    private readonly Func<IEnumerable<MenuProduct>> _products;
    private bool _open;

    private readonly DrinkAdvisor _advisor;
    internal void SetCategories(IReadOnlyDictionary<int, string> categories) => _advisor.Categories = categories;

    public MenuChat(IMenuService service, Func<IEnumerable<MenuProduct>> products)
    {
        _products = products;
        if (service is MenuService { Server: Uri server })
            _api = new ApiClient(new HttpClient { BaseAddress = server, Timeout = TimeSpan.FromSeconds(30) }, true);
        _scroll = new DarkScrollHost(_history);
        _history.Resize += (_, _) => LayoutMessages();
        _advisor = new DrinkAdvisor(service);
        _toggle.Font = PosUi.Icon;
        _toggle.ForeColor = ShopPalette.TextPrimary;
        _toggle.AccessibleName = "Mở trợ lý thực đơn";
        _toggle.Click += (_, _) => Toggle();
        Controls.AddRange([_toggle, _panel]);
        var title = Caption("Trợ lý thực đơn", Medium, ShopPalette.Highlight);
        var close = ActionButton("×");
        close.AccessibleName = "Đóng trò chuyện";
        close.FlatAppearance.BorderSize = 0;
        close.Click += (_, _) => Toggle();
        var send = _send;
        send.Click += (_, _) => Send();
        _input.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter || e.Shift) return;
            e.SuppressKeyPress = true;
            Send();
        };
        _panel.Controls.AddRange([title, close, _scroll, _typing, _input, send]);
        _panel.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, _panel.ClientRectangle,
            ShopPalette.InputBorder, ButtonBorderStyle.Solid);
        _panel.Resize += (_, _) =>
        {
            int w = _panel.Width, h = _panel.Height;
            title.SetBounds(Px(16), Px(8), w - Px(64), Px(32));
            close.SetBounds(w - Px(40), Px(8), Px(32), Px(32));
            _scroll.SetBounds(Px(8), Px(48), w - Px(16), h - Px(144));
            _typing.SetBounds(Px(16), h - Px(96), w - Px(32), Px(24));
            _input.SetBounds(Px(16), h - Px(64), w - Px(104), Px(48));
            send.SetBounds(w - Px(80), h - Px(64), Px(64), Px(48));
        };
    }

    public void ArrangeIn(Size area)
    {
        int d = Px(40), gap = Px(16);
        int right = area.Width - gap;
        int bottom = area.Height - Px(72);
        int w = _open ? Math.Min(Px(360), right - gap) : d;
        int h = _open ? Math.Min(Px(496), bottom - gap) : d;
        SetBounds(right - w, Px(72), w, h);
        _toggle.SetBounds(w - d, 0, d, d);
        using var circle = new GraphicsPath();
        circle.AddEllipse(_toggle.Bounds);
        var shape = new Region(circle);
        if (_open)
        {
            _panel.SetBounds(0, d + Px(8), w, h - d - Px(8));
            shape.Union(_panel.Bounds);
        }
        Region = shape;
    }

    private void Toggle()
    {
        _open = !_open;
        _toggle.Text = _open ? "\uE70D" : "\uE8BD";
        _toggle.AccessibleName = _open ? "Thu gọn trò chuyện" : "Mở trợ lý thực đơn";
        ArrangeIn(Parent!.ClientSize);
        _panel.Visible = _open;
        if (_open && _history.Controls.Count == 0) AppendAnswer("Bạn thích vị gì? Mình có thể gợi ý món theo sở thích và ngân sách.");
        if (_open) _input.Focus();
        else _toggle.Focus();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!_open || keyData != Keys.Escape) return base.ProcessCmdKey(ref msg, keyData);
        Toggle();
        return true;
    }

    private readonly Button _send = ActionButton("Gửi", true);
    private CancellationTokenSource? _pending;

    private async void Send()
    {
        string query = _input.Text.Trim();
        if (query.Length == 0 || _pending != null) return;
        _input.Clear();
        AppendAnswer(query, true);
        _typing.Text = "Đang trả lời…";
        _send.Enabled = false;
        _send.Text = "…";
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        _pending = timeout;
        var timer = System.Diagnostics.Stopwatch.StartNew();
        string? failure = _api == null ? "offline" : null;
        bool usedFallback = false;
        try
        {
            string? answer = null;
            if (_api != null)
            {
                using var limit = CancellationTokenSource.CreateLinkedTokenSource(timeout.Token);
                limit.CancelAfter(TimeSpan.FromSeconds(27));
                try
                {
                    var result = await _api.PostAsync<ChatRequest, ChatReply>(ApiRoutes.Chat,
                        new(_session,query), SessionManager.Current.AccessToken, limit.Token);
                    if (!result.Success) failure = (int)result.StatusCode == 0 ? "transport" : $"HTTP_{(int)result.StatusCode}";
                    answer = result.StatusCode switch
                    {
                        HttpStatusCode.TooManyRequests => result.Message,
                        HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "Bạn đăng nhập lại để tiếp tục nhé.",
                        _ => result.Data?.Text
                    };
                }
                catch (OperationCanceledException) when (!timeout.IsCancellationRequested) { failure = "api_timeout"; }
            }
            timeout.Token.ThrowIfCancellationRequested();
            if (answer == null)
            {
                usedFallback = true;
                var term = BobaShop.ClientNetworkLogic.Helpers.SearchText.Normalize(query);
                answer = System.Text.RegularExpressions.Regex.IsMatch(term, @"thanh phan|di ung|caff?ein|lactose|co sua|khong sua")
                    ? "Mình chưa có dữ liệu xác nhận. Bạn hãy hỏi nhân viên trước khi chọn món."
                    : await _advisor.ReplyAsync(query, _products().ToArray(), timeout.Token);
                answer = "Tư vấn dự phòng · " + answer;
            }
            if (!IsDisposed) AppendAnswer(answer);
        }
        catch (Exception ex)
        {
            failure = timeout.IsCancellationRequested ? "client_timeout" : ex.GetType().Name;
            if (!IsDisposed) AppendAnswer("Chưa lấy được gợi ý. Bạn thử lại sau nhé.");
        }
        finally
        {
            if (usedFallback || failure != null)
                LogFailure(usedFallback, failure ?? "empty_reply", timer.ElapsedMilliseconds);
            _pending = null;
            if (!IsDisposed)
            {
                _typing.Text = "";
                _send.Text = "Gửi";
                _send.Enabled = true;
                if (_open && ContainsFocus) _input.Focus();
            }
        }
    }

    private static void LogFailure(bool fallback, string error, long elapsedMs)
    {
        try
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DrinkPOS", "Logs");
            Directory.CreateDirectory(folder);
            var record = new { time = DateTime.UtcNow, fallback, error, elapsedMs };
            File.AppendAllText(Path.Combine(folder,"chat-client.jsonl"),
                System.Text.Json.JsonSerializer.Serialize(record) + Environment.NewLine);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.WriteLine(e.GetType().Name);
        }
    }

    private void AppendAnswer(string answer, bool guest = false)
    {
        var label = Caption((guest ? "Bạn\n" : "Trợ lý\n") + answer, Medium, ShopPalette.TextPrimary);
        label.Tag = guest;
        label.BackColor = guest ? ShopPalette.Primary : ShopPalette.BrandDark;
        label.Padding = new Padding(Px(8));
        _history.Controls.Add(label);
        LayoutMessages();
        _history.ScrollControlIntoView(label);
        _scroll.Sync();
    }

    private void LayoutMessages()
    {
        int width = Math.Max(Px(96), _scroll.Width - Px(48));
        int y = _history.AutoScrollPosition.Y;
        foreach (Label label in _history.Controls)
        {
            int h = TextRenderer.MeasureText(label.Text,label.Font,new Size(width-Px(16),int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + Px(24);
            label.SetBounds(label.Tag is true ? Px(32) : Px(8),y,width,h);
            PosShape.Round(label,ShopPalette.CardRadius);
            y += h + Px(8);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _pending?.Cancel(); _api?.Dispose(); }
        base.Dispose(disposing);
    }
}
