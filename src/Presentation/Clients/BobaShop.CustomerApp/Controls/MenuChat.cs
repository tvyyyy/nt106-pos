using System.Drawing.Drawing2D;
using BobaShop.CustomerApp.Services;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;
using static BobaShop.CustomerApp.Controls.PosUi;

namespace BobaShop.CustomerApp.Controls;

internal sealed class MenuChat : Panel
{
    private readonly Button _toggle = ActionButton("\uE8BD", true);
    private readonly Panel _panel = new() { BackColor = ShopPalette.Surface, Visible = false };
    private readonly TextBox _input = new()
    {
        PlaceholderText = "Hỏi về món…", Font = Medium, BackColor = ShopPalette.BrandDark,
        ForeColor = ShopPalette.TextPrimary, BorderStyle = BorderStyle.None, MaxLength = 100
    };
    private readonly RichTextBox _history = new()
    {
        ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = ShopPalette.Surface,
        Font = Medium, ForeColor = ShopPalette.TextPrimary, DetectUrls = false, TabStop = false,
        ScrollBars = RichTextBoxScrollBars.Vertical, Text = "Bạn thích vị gì? Thử hỏi “Món nào giống Latte?” hoặc “Trà sữa dưới 40k”."
    };
    private readonly Func<IEnumerable<MenuProduct>> _products;
    private bool _open;

    private readonly DrinkAdvisor _advisor;
    internal void SetCategories(IReadOnlyDictionary<int, string> categories) => _advisor.Categories = categories;

    public MenuChat(IMenuService service, Func<IEnumerable<MenuProduct>> products)
    {
        _products = products;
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
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            Send();
        };
        _panel.Controls.AddRange([title, close, _history, _input, send]);
        _panel.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, _panel.ClientRectangle,
            ShopPalette.InputBorder, ButtonBorderStyle.Solid);
        _panel.Resize += (_, _) =>
        {
            int w = _panel.Width, h = _panel.Height;
            title.SetBounds(Px(16), Px(8), w - Px(64), Px(32));
            close.SetBounds(w - Px(40), Px(8), Px(32), Px(32));
            _history.SetBounds(Px(16), Px(48), w - Px(32), h - Px(112));
            _input.SetBounds(Px(16), h - Px(40), w - Px(104), Px(24));
            send.SetBounds(w - Px(80), h - Px(48), Px(64), Px(36));
        };
    }

    public void ArrangeIn(Size area)
    {
        int d = Px(48), gap = Px(16);
        int right = area.Width - gap - SystemInformation.VerticalScrollBarWidth;
        int bottom = area.Height - gap;
        int w = _open ? Math.Min(Px(312), right - gap) : d;
        int h = _open ? Math.Min(Px(400), bottom - gap) : d;
        SetBounds(right - w, bottom - h, w, h);
        _toggle.SetBounds(w - d, h - d, d, d);
        using var circle = new GraphicsPath();
        circle.AddEllipse(_toggle.Bounds);
        var shape = new Region(circle);
        if (_open)
        {
            _panel.SetBounds(0, 0, w, h - d - Px(8));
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
        _history.SelectionStart = _history.TextLength;
        _history.SelectionLength = 0;
        _history.SelectionColor = ShopPalette.Highlight;
        _history.AppendText($"\n\nBạn · {query}\n");
        _history.ScrollToCaret();
        _send.Enabled = false;
        _send.Text = "…";
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        _pending = timeout;
        try
        {
            var answer = await _advisor.ReplyAsync(query, _products().ToArray(), timeout.Token);
            if (!IsDisposed) AppendAnswer(answer);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            if (!IsDisposed) AppendAnswer("Chưa lấy được gợi ý. Bạn thử lại sau nhé.");
        }
        finally
        {
            _pending = null;
            if (!IsDisposed)
            {
                _send.Text = "Gửi";
                _send.Enabled = true;
                if (_open && ContainsFocus) _input.Focus();
            }
        }
    }

    private void AppendAnswer(string answer)
    {
        _history.Select(_history.TextLength, 0);
        _history.SelectionColor = ShopPalette.TextPrimary;
        _history.AppendText(answer);
        _history.ScrollToCaret();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _pending?.Cancel();
        base.Dispose(disposing);
    }
}
