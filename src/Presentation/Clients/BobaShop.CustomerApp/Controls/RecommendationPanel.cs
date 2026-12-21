using BobaShop.Application.Recommendations.Dtos;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.CustomerApp.Services;
using static BobaShop.ClientNetworkLogic.Helpers.UiScale;

namespace BobaShop.CustomerApp.Controls;

// HomePage owns vertical scrolling. A row only changes pages on an explicit click.
public class RecommendationPanel : Panel
{
    private readonly List<ProductMiniCard> _cards = new();
    private readonly Button _previous = Arrow("‹", "Nhóm món trước");
    private readonly Button _next = Arrow("›", "Nhóm món sau");
    private int _first;
    private int _columns = 1;

    public event EventHandler<RecommendedProductDto>? ProductClicked;
    public bool HasItems => _cards.Count > 0;

    public RecommendationPanel()
    {
        DoubleBuffered = true;
        AutoScroll = false;
        Controls.AddRange([_previous, _next]);
        _previous.Click += (_, _) => MovePage(-1);
        _next.Click += (_, _) => MovePage(1);
        SizeChanged += (_, _) => Arrange();
    }

    private static Button Arrow(string text, string name)
    {
        var button = new Button
        {
            Text = text, AccessibleName = name, FlatStyle = FlatStyle.Flat,
            Font = CustomerFonts.Title, ForeColor = ShopPalette.TextPrimary,
            BackColor = ShopPalette.Surface, Cursor = Cursors.Hand, Visible = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ShopPalette.Selected;
        return button;
    }

    private void MovePage(int direction)
    {
        _first += direction * _columns;
        Arrange();
    }

    private void Arrange()
    {
        if (Width <= 0 || _cards.Count == 0) return;
        int gap = Px(16);
        bool paged = _cards.Count * (Px(192) + gap) - gap > Width;
        int inset = paged ? Px(48) : 0;
        _columns = Math.Max(1, (Width - 2 * inset + gap) / (Px(192) + gap));
        int cardWidth = (Width - 2 * inset + gap) / _columns - gap;
        _first = Math.Clamp(_first / _columns, 0, (_cards.Count - 1) / _columns) * _columns;
        SuspendLayout();
        _previous.Visible = _next.Visible = paged;
        _previous.Enabled = _first > 0;
        _next.Enabled = _first + _columns < _cards.Count;
        _previous.SetBounds(0, (Height - Px(48)) / 2, Px(40), Px(48));
        _next.SetBounds(Width - Px(40), _previous.Top, Px(40), Px(48));
        for (int i = 0; i < _cards.Count; i++)
        {
            int slot = i - _first;
            bool show = slot >= 0 && slot < _columns;
            if (show) _cards[i].SetBounds(inset + slot * (cardWidth + gap), 0, cardWidth, Height);
            _cards[i].Visible = show;
        }
        ResumeLayout(false);
    }

    public void LoadData(List<RecommendedProductDto> data, RecommendationApiClient apiClient, IReadOnlyDictionary<int, string?>? descriptions = null)
    {
        foreach (var old in _cards) old.Dispose();
        _cards.Clear();
        _first = 0;
        foreach (var item in data)
        {
            var card = new ProductMiniCard();
            var img = ProductImages.Find(item.Name, item.ImageURL) ?? apiClient.LoadImage(item.ImageURL);
            card.SetData(item.Name, item.Price, descriptions?.GetValueOrDefault(item.ProductID) ?? item.Reason, img);
            void SelectDrink(object? sender, EventArgs args) => ProductClicked?.Invoke(this, item);
            card.Click += SelectDrink;
            foreach (Control child in card.Controls) child.Click += SelectDrink;
            _cards.Add(card);
            Controls.Add(card);
        }
        Arrange();
    }
}
