using BobaShop.Application.Recommendations.Dtos;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Controls;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.CustomerApp.Controls;
using BobaShop.CustomerApp.Services;
using System.ComponentModel;

namespace BobaShop.CustomerApp.Forms.Home;

[DesignerCategory("Code")]
public class HomePage : Panel
{
    private const int PagePadding = 32;
    private const int BannerHeight = 304;
    private const int SectionGap = 32;

    private const int FeaturedLimit = 8;

    private readonly IMenuService _menuService;

    private readonly RecommendationApiClient _apiClient;
    private readonly RecommendationPanel _pnlPopular;
    private readonly RecommendationPanel _pnlTopRated;
    private readonly RecommendationPanel _pnlNew;
    private readonly RecommendationPanel _pnlForYou;

    private readonly Label _lblPopular;
    private readonly Label _lblTopRated;
    private readonly Label _lblNew;
    private readonly Label _lblForYou;

    private readonly ImageSlideshow _banner;
    private readonly Label _lblFeatured;
    private readonly LinkLabel _lnkViewAll;
    private readonly Label _lblFeaturedStatus;
    private readonly ProductGrid _grid;
    private readonly PageFooter _footer;

    private IReadOnlyDictionary<int, string?> _descriptions = new Dictionary<int, string?>();
    private bool _isLayingOut;
    private bool _scrollRefreshPending;

    private readonly Label _headline = new()
    {
        Text = "Hôm nay uống gì?", Font = CustomerFonts.Display, AutoSize = true,
        ForeColor = ShopPalette.TextPrimary, UseMnemonic = false
    };

    public HomePage(IMenuService menuService, IPromotionService promotionService)
    {
        _menuService = menuService;
        DoubleBuffered = true;
        _apiClient = new RecommendationApiClient(BobaShop.ClientNetworkLogic.ApiSettings.BaseUrl);

        AutoScroll = true;
        BackColor = ShopPalette.Background;

        _banner = new ImageSlideshow
        {
            BackColor = ShopPalette.BrandDark,
            ZoomAmount = 0F,
            ShowTriptych = true,
            ShowNavigation = true,
            TabStop = false,
        };
        _banner.SetImages(BrandAssets.Slides);

        _lblFeatured = CreateSectionTitle("Món nổi bật");
        _lblFeaturedStatus = CreateStatusLabel();

        _lblPopular = CreateSectionTitle("Bán chạy tuần này");
        _pnlPopular = new RecommendationPanel { BackColor = ShopPalette.Background };

        _lblTopRated = CreateSectionTitle("Đánh giá cao");
        _pnlTopRated = new RecommendationPanel { BackColor = ShopPalette.Background };

        _lblNew = CreateSectionTitle("Món mới ra mắt");
        _pnlNew = new RecommendationPanel { BackColor = ShopPalette.Background };

        _lblForYou = CreateSectionTitle("Dành cho bạn");
        _pnlForYou = new RecommendationPanel { BackColor = ShopPalette.Background };

        _pnlPopular.ProductClicked += (_, item) => ProductSelected?.Invoke(this, item.ProductID);
        _pnlTopRated.ProductClicked += (_, item) => ProductSelected?.Invoke(this, item.ProductID);
        _pnlNew.ProductClicked += (_, item) => ProductSelected?.Invoke(this, item.ProductID);
        _pnlForYou.ProductClicked += (_, item) => ProductSelected?.Invoke(this, item.ProductID);

        _lnkViewAll = new LinkLabel
        {
            AutoSize = false,
            Size = new Size(UiScale.Px(160), UiScale.Px(40)),
            BackColor = ShopPalette.Selected,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = CustomerFonts.BodyBold,
            Text = "Xem thực đơn  →",
            LinkColor = ShopPalette.TextPrimary,
            ActiveLinkColor = ShopPalette.OnPrimary,
            VisitedLinkColor = ShopPalette.TextPrimary,
            LinkBehavior = LinkBehavior.HoverUnderline,
            TabStop = true,
            UseMnemonic = false,
        };
        _lnkViewAll.LinkClicked += (_, _) => ViewAllRequested?.Invoke(this, EventArgs.Empty);

        _grid = new ProductGrid();
        _footer = new PageFooter();

        Controls.Add(_banner);
        Controls.Add(_headline);
        Controls.Add(_lblFeatured);
        Controls.Add(_lnkViewAll);
        Controls.Add(_lblFeaturedStatus);
        Controls.Add(_grid);

        Controls.Add(_lblPopular);
        Controls.Add(_pnlPopular);
        Controls.Add(_lblTopRated);
        Controls.Add(_pnlTopRated);
        Controls.Add(_lblNew);
        Controls.Add(_pnlNew);
        Controls.Add(_lblForYou);
        Controls.Add(_pnlForYou);

        Controls.Add(_footer);

        VisibleChanged += (_, _) => LayoutContent();
        SizeChanged += (_, _) =>
        {
            LayoutContent();
            // The parent may still be arranging docked controls. Recalculate the scroll
            // range after that layout completes, using the new card and footer widths.
            if (IsHandleCreated && !_scrollRefreshPending)
            {
                _scrollRefreshPending = true;
                BeginInvoke(() =>
                {
                    _scrollRefreshPending = false;
                    if (!IsDisposed) PerformLayout();
                });
            }
        };
        LayoutContent();
    }

    public event EventHandler? ViewAllRequested;
    public event EventHandler<int>? ProductSelected;

    public async Task LoadAsync()
    {
        var featuredTask = LoadFeaturedAsync();
        var session = SessionManager.Current;
        _apiClient.SetAccessToken(session.AccessToken);
        var popular = LoadSectionAsync(_apiClient.GetPopularAsync);
        var rated = LoadSectionAsync(_apiClient.GetTopRatedAsync);
        var arrivals = LoadSectionAsync(_apiClient.GetNewArrivalsAsync);
        var personal = session.IsAuthenticated && session.UserId is int id
            ? await LoadSectionAsync(() => _apiClient.GetForUserAsync(id))
            : [];
        bool personalized = personal.Count > 0;
        if (!personalized) personal = await LoadSectionAsync(_apiClient.GetSuggestionsAsync);
        await Task.WhenAll(popular, rated, arrivals, featuredTask);
        if (IsDisposed) return;

        _lblForYou.Text = personalized ? "Dành cho bạn" : "Gợi ý hôm nay";
        _pnlPopular.LoadData(await popular, _apiClient, _descriptions);
        _pnlTopRated.LoadData(await rated, _apiClient, _descriptions);
        _pnlNew.LoadData(await arrivals, _apiClient, _descriptions);
        _pnlForYou.LoadData(personal, _apiClient, _descriptions);
        LayoutContent();
    }

    private static async Task<List<RecommendedProductDto>> LoadSectionAsync(
        Func<Task<List<RecommendedProductDto>>> load)
    {
        try { return await load(); }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException
            or System.Text.Json.JsonException)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
            return [];
        }
    }

    private static Label CreateSectionTitle(string text)
    {
        return new Label
        {
            AutoSize = true,
            Font = CustomerFonts.Title,
            ForeColor = ShopPalette.TextPrimary,
            Text = text,
            UseMnemonic = false,
        };
    }

    private static Label CreateStatusLabel()
    {
        return new Label
        {
            AutoSize = true,
            Font = CustomerFonts.Body,
            ForeColor = ShopPalette.TextSecondary,
            UseMnemonic = false,
            Visible = false,
        };
    }

    private async Task LoadFeaturedAsync()
    {
        try
        {
            var products = await _menuService.GetFeaturedProductsAsync();
            if (IsDisposed) return;

            _descriptions = products.ToDictionary(p => p.ProductId, p => p.Description);
            _grid.SetProducts(products.Take(FeaturedLimit));
            SetStatus(_lblFeaturedStatus, products.Count == 0 ? "Hiện chưa có món nổi bật." : null);
        }
        catch (Exception)
        {
            if (!IsDisposed)
            {
                SetStatus(_lblFeaturedStatus, "Không tải được món nổi bật.");
            }
        }
    }

    private void SetStatus(Label label, string? text)
    {
        label.Text = text ?? string.Empty;
        label.Visible = text is not null;
        LayoutContent();
    }

    private void LayoutContent()
    {
        if (_isLayingOut) return;

        _isLayingOut = true;
        SuspendLayout();
        try
        {
            var padding = UiScale.Px(PagePadding);
            var width = Math.Max(UiScale.Px(400), ClientSize.Width - (padding * 2));

            var origin = AutoScrollPosition;
            var x = padding + origin.X;
            var y = padding + origin.Y;
            var titleInset = UiScale.Px(6);

            _headline.Location = new Point(x - titleInset, y);
            _lnkViewAll.Location = new Point(x + width - _lnkViewAll.Width,
                y + Math.Max(0, (_headline.PreferredHeight - _lnkViewAll.Height) / 2));
            y += Math.Max(_headline.PreferredHeight, _lnkViewAll.Height) + UiScale.Px(24);
            int bannerHeight = Math.Clamp(width / 3, UiScale.Px(200), UiScale.Px(BannerHeight));
            _banner.SetBounds(x, y, width, bannerHeight);
            y += bannerHeight + UiScale.Px(SectionGap);

            void PlaceRow(Label title, RecommendationPanel row)
            {
                title.Visible = row.Visible = row.HasItems;
                if (!row.HasItems) return;
                title.Location = new Point(x - titleInset, y);
                y += title.PreferredHeight + UiScale.Px(16);
                row.SetBounds(x, y, width, UiScale.Px(240));
                y += row.Height + UiScale.Px(SectionGap);
            }

            PlaceRow(_lblForYou, _pnlForYou);
            PlaceRow(_lblPopular, _pnlPopular);
            PlaceRow(_lblNew, _pnlNew);
            PlaceRow(_lblTopRated, _pnlTopRated);
            _lblFeatured.Location = new Point(x - titleInset, y);
            y += _lblFeatured.PreferredHeight + UiScale.Px(16);

            _lblFeaturedStatus.Location = new Point(x, y);
            if (_lblFeaturedStatus.Visible)
            {
                y += _lblFeaturedStatus.PreferredHeight + UiScale.Px(12);
            }

            _grid.Location = new Point(x - _grid.HorizontalInset, y);
            y += _grid.LayoutForWidth(width) + UiScale.Px(SectionGap);

            // Chân trang
            _footer.SetBounds(x, y, width, UiScale.Px(PageFooter.FooterHeight));
        }
        finally
        {
            ResumeLayout(true);
            _isLayingOut = false;
        }
    }
}