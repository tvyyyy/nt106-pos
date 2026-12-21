using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Controls;
using BobaShop.CustomerApp.Services;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;
using static BobaShop.CustomerApp.Controls.PosUi;

namespace BobaShop.CustomerApp.Forms.Menu;

public class MenuPage : Panel
{
    private readonly IMenuService _service;
    private readonly FlowLayoutPanel _tabs = new() { WrapContents = true };
    private readonly Label _heading = Caption("Thực đơn", CustomerFonts.Heading, ShopPalette.TextPrimary);
    private readonly Label _count = Caption("Đang tải…");
    private readonly Panel _list = new() { AutoScroll = true };
    private readonly List<DrinkTile> _tiles = new();
    private int? _category;
    private string _query = "";
    private DrinkTile? _selected;
    private bool _arranging;
    private readonly MenuChat _chat;

    public MenuPage(IMenuService menuService)
    {
        _service = menuService;
        DoubleBuffered = true;
        BackColor = ShopPalette.Background;
        _count.TextAlign = ContentAlignment.MiddleRight;
        _chat = new MenuChat(menuService, () => _tiles.Select(t => t.Product));
        Controls.AddRange([_chat, _tabs, _heading, _count, _list]);
        SizeChanged += (_, _) => Arrange();
        VisibleChanged += (_, _) => Arrange();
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
                    _selected = tile;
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
        tab.Tag = id;
        tab.Size = new Size(Math.Max(Px(88), TextRenderer.MeasureText(text, Small).Width + Px(24)), Px(36));
        tab.Margin = new Padding(0, 0, Px(8), Px(8));
        tab.Click += (_, _) => { _category = id; Filter(); };
        _tabs.Controls.Add(tab);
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
            int pad = Px(16), width = ClientSize.Width - 2 * pad;
            int columnsForTabs = width >= Px(8 * 152) ? 8 : width >= Px(4 * 152) ? 4 : 3;
            _tabs.SuspendLayout();
            foreach (Button tab in _tabs.Controls)
            {
                tab.Width = width / columnsForTabs - Px(8);
                tab.Height = width / columnsForTabs < Px(144) ? Px(48) : Px(36);
            }
            _tabs.ResumeLayout(true);
            int tabsHeight = _tabs.GetPreferredSize(new Size(width, 0)).Height;
            _tabs.SetBounds(pad, pad, width, tabsHeight);
            int y = pad + tabsHeight;
            _heading.SetBounds(pad, y, width / 2, Px(40));
            _count.SetBounds(pad + width / 2, y, width / 2, Px(40));
            y += Px(48);
            _list.SetBounds(0, y, Width, Math.Max(0, Height - y));
            _chat.ArrangeIn(ClientSize);
            _list.AutoScrollMargin = new Size(0, Px(64));
            int usable = width - SystemInformation.VerticalScrollBarWidth;
            int columns = usable >= Px(592) ? 2 : 1;
            int cell = (usable - (columns - 1) * pad) / columns;
            int[] heights = [0, 0];
            int i = 0;
            foreach (var tile in _tiles.Where(t => t.Matches))
            {
                int col = i++ % columns;
                bool expanded = tile == _selected;
                int height = Px(expanded ? 324 : 124);
                tile.SetBounds(pad + col * (cell + pad), heights[col] + _list.AutoScrollPosition.Y, cell, height);
                tile.Expand(expanded);
                heights[col] += height + pad;
            }
        }
        finally
        {
            _list.ResumeLayout(true);
            _arranging = false;
        }
    }
}
