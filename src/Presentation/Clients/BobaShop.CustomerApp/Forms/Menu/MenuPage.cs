using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Controls;
using BobaShop.CustomerApp.Services;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;
using static BobaShop.CustomerApp.Controls.PosUi;

namespace BobaShop.CustomerApp.Forms.Menu;

public class MenuPage : Panel
{
    private readonly IMenuService _service;
    private readonly FlowLayoutPanel _tabs = new() { WrapContents = false };
    private readonly Label _heading = Caption("Thực đơn", CustomerFonts.Heading, ShopPalette.TextPrimary);
    private readonly Label _count = Caption("Đang tải…");
    private readonly Panel _list = new() { AutoScroll = true };
    private readonly List<DrinkTile> _tiles = new();
    private int? _category;
    private string _query = "";
    private DrinkTile? _selected;
    private bool _arranging;
    private readonly Panel _strip = new();
    private readonly Button _prev = ActionButton("‹"), _next = ActionButton("›");
    private readonly DarkScrollHost _viewport;
    private readonly System.Windows.Forms.Timer _motion = new() { Interval = 16 };
    private readonly System.Diagnostics.Stopwatch _watch = new();
    private DrinkTile? _previous;
    private readonly MenuChat _chat;

    public MenuPage(IMenuService menuService)
    {
        _service = menuService;
        DoubleBuffered = true;
        BackColor = ShopPalette.Background;
        _count.TextAlign = ContentAlignment.MiddleRight;
        _chat = new MenuChat(menuService, () => _tiles.Select(t => t.Product));
        _viewport = new DarkScrollHost(_list);
        _strip.Controls.Add(_tabs);
        Controls.AddRange([_chat, _strip, _prev, _next, _heading, _count, _viewport]);
        _prev.Click += (_, _) => Slide(_strip.Width / 2);
        _next.Click += (_, _) => Slide(-_strip.Width / 2);
        _motion.Tick += (_, _) => {
            if (_watch.ElapsedMilliseconds >= ShopPalette.Duration) _motion.Stop();
            Arrange();
        };
        Disposed += (_, _) => _motion.Dispose();
        SizeChanged += (_, _) => Arrange();
        VisibleChanged += (_, _) => Arrange();
    }

    private void Slide(int dx)
    {
        _tabs.Left = Math.Clamp(_tabs.Left + dx, Math.Min(0, _strip.Width - _tabs.Width), 0);
    }

    public async Task LoadAsync()
    {
        try
        {
            var categories = _service.GetCategoriesAsync();
            var products = _service.GetProductsAsync();
            await Task.WhenAll(categories, products);
            if (IsDisposed) return;
            AddTab("Tất cả", null);
            var groups = (await categories).ToDictionary(c => c.CategoryId, c => c.CategoryName);
            _chat.SetCategories(groups);
            foreach (var group in groups) AddTab(group.Value, group.Key);
            foreach (var product in await products)
            {
                var tile = new DrinkTile(product, groups.GetValueOrDefault(product.CategoryId, "Đồ uống"));
                tile.Selected += () =>
                {
                    if (_selected == tile) return;
                    _previous = _selected;
                    _selected = tile;
                    _watch.Restart();
                    _motion.Start();
                    Arrange();
                    _list.ScrollControlIntoView(tile);
                };
                _tiles.Add(tile);
                _list.Controls.Add(tile);
            }
            Filter();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            if (!IsDisposed) _count.Text = "Không tải được thực đơn";
        }
    }

    private void AddTab(string text, int? id)
    {
        var tab = ActionButton(text);
        tab.Font = Small;
        tab.Tag = id;
        tab.Size = new Size(Math.Max(Px(88), TextRenderer.MeasureText(text, tab.Font).Width + Px(32)), Px(40));
        tab.Margin = new Padding(0, 0, Px(8), Px(8));
        tab.Click += (_, _) => { _category = id; Filter(); };
        _tabs.Controls.Add(tab);
        PosShape.Round(tab, 32);
    }

    public void SetSearchQuery(string? query)
    {
        _query = SearchText.Normalize(query);
        Filter();
    }

    private void Filter()
    {
        foreach (Button tab in _tabs.Controls)
        {
            bool active = (int?)tab.Tag == _category;
            tab.BackColor = active ? ShopPalette.Selected : ShopPalette.Surface;
            tab.FlatAppearance.BorderColor = active ? ShopPalette.Primary : ShopPalette.Divider;
            if (active) _heading.Text = _category == null ? "Thực đơn" : tab.Text;
        }
        foreach (var tile in _tiles)
        {
            tile.Matches = (_category == null || tile.Product.CategoryId == _category)
                && SearchText.Contains(tile.Product.ProductName, _query);
            tile.Visible = tile.Matches;
        }
        _motion.Stop();
        _selected = _tiles.FirstOrDefault(t => t.Matches);
        int count = _tiles.Count(t => t.Matches);
        _count.Text = count == 0 ? "Không tìm thấy món" : $"{count} món";
        _list.AutoScrollPosition = Point.Empty;
        Arrange();
    }

    private void Arrange()
    {
        if (_arranging || Width < Px(200)) return;
        _arranging = true;
        _list.SuspendLayout();
        try
        {
            int pad = Px(ShopPalette.Padding), width = ClientSize.Width - 2 * pad;
            int total = _tabs.Controls.Cast<Button>().Sum(b => b.Width + b.Margin.Right);
            bool overflow = total > width;
            _prev.Visible = _next.Visible = overflow;
            _prev.SetBounds(pad, pad, Px(32), Px(40));
            _next.SetBounds(Width-pad-Px(32), pad, Px(32), Px(40));
            int inset = overflow ? Px(40) : 0;
            _strip.SetBounds(pad+inset, pad, width-2*inset, Px(40));
            _tabs.Size = new Size(total, Px(48));
            Slide(0);
            int y = Px(72);
            _heading.SetBounds(pad, y, width / 2, Px(40));
            _count.SetBounds(pad + width / 2, y, width / 2 - Px(56), Px(40));
            y += Px(56);
            _viewport.SetBounds(0, y, Width, Math.Max(0, Height - y));
            _chat.ArrangeIn(ClientSize);
            int usable = width;
            double progress = _motion.Enabled ? Math.Min(1, _watch.Elapsed.TotalMilliseconds / ShopPalette.Duration) : 1;
            int delta = (int)(Px(200) * Math.Pow(1-progress, 2));
            int columns = usable >= Px(592) ? 2 : 1;
            int cell = (usable - (columns - 1) * pad) / columns;
            int[] heights = [0, 0];
            int i = 0;
            foreach (var tile in _tiles.Where(t => t.Matches))
            {
                int col = i++ % columns;
                bool expanded = tile == _selected;
                int height = Px(128) + (expanded ? Px(200) - delta : tile == _previous ? delta : 0);
                tile.SetBounds(pad + col * (cell + pad), heights[col] + _list.AutoScrollPosition.Y, cell, height);
                tile.Expand(expanded || (tile == _previous && delta > 0));
                heights[col] += height + pad;
            }
        }
        finally
        {
            _list.ResumeLayout(true);
            _viewport.Sync();
            _arranging = false;
        }
    }
}
