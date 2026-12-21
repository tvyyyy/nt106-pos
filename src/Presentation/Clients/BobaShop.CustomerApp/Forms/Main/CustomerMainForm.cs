using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Controls;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Theme;
using BobaShop.CustomerApp.Controls;
using BobaShop.CustomerApp.Forms.Home;
using BobaShop.CustomerApp.Forms.Menu;
using BobaShop.CustomerApp.Forms.Profile;
using BobaShop.CustomerApp.Forms;
using BobaShop.CustomerApp.Services;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BobaShop.CustomerApp.Forms.Main;

[DesignerCategory("Code")]
public class CustomerMainForm : Form
{
    private readonly LoginResult _session;
    private readonly IMenuService _menuService;
    private readonly IProfileService _profileService;

    private readonly Panel _pnlHeader;
    private readonly BillPanel _bill;
    private readonly ToolTip _tips = new();
    private readonly LinkLabel _lnkHome;
    private readonly LinkLabel _lnkMenu;
    private readonly LinkLabel _lnkOrders;
    private readonly AntdUI.Input _txtSearch;
    private readonly UserChip _userChip;
    private readonly LinkLabel _lnkLogout;

    private readonly Panel _pnlPages;
    private readonly HomePage _homePage;
    private readonly MenuPage _menuPage;
    private readonly CartButton _btnCart;

    private Control _activePage;
    private LinkLabel _activeNavLink;

    public CustomerMainForm(
        LoginResult session,
        IMenuService menuService,
        IPromotionService promotionService,
        IProfileService profileService)
    {
        _session = session;
        _menuService = menuService;
        _profileService = profileService;

        SuspendLayout();

        Text = "Drink Management POS";
        Icon = BrandAssets.AppIcon;
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(UiScale.Px(1280), UiScale.Px(760));
        MinimumSize = new Size(UiScale.Px(944), UiScale.Px(584));
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = ShopPalette.Background;
        ForeColor = ShopPalette.TextPrimary;
        Font = CustomerFonts.Body;

        _pnlHeader = new Panel
        {
            Dock = DockStyle.Left, Width = UiScale.Px(80), BackColor = ShopPalette.Surface
        };
        var logo = new PictureBox { Image = BrandAssets.Logo, SizeMode = PictureBoxSizeMode.Zoom };
        _pnlHeader.Place(logo, 16, 16, 48, 48);
        _lnkMenu = CreateNavLink("Thực đơn", "\uE80F", 96);
        _lnkHome = CreateNavLink("Khám phá", "\uE734", 160);
        _lnkOrders = CreateNavLink("Đơn hàng", "\uE8A5", 224);
        _btnCart = new CartButton();
        _pnlHeader.Place(_btnCart, 16, 288, 48, 48);
        _tips.SetToolTip(_btnCart, "Giỏ hàng");
        _lnkLogout = CreateNavLink("Đăng xuất", "\uE8AC", 352);
        _pnlHeader.Resize += (_, _) => _lnkLogout.Top = _pnlHeader.Height - UiScale.Px(64);

        _userChip = new UserChip(_session.FullName);
        _bill = new BillPanel(_userChip, BtnCart_Click) { Dock = DockStyle.Right };
        var top = new Panel { Dock = DockStyle.Top, Height = UiScale.Px(80), BackColor = ShopPalette.Surface };
        var brand = PosUi.Caption("Drink Management POS", CustomerFonts.Wordmark, ShopPalette.TextPrimary);
        var subtitle = PosUi.Caption("Chọn đồ uống của bạn");
        top.Place(brand, 16, 8, 280, 36);
        top.Place(subtitle, 16, 44, 256, 24);
        _txtSearch = new AntdUI.Input
        {
            BackColor = ShopPalette.Background, ForeColor = ShopPalette.TextPrimary,
            PlaceholderColor = ShopPalette.TextSecondary, BorderColor = ShopPalette.Divider,
            BorderHover = ShopPalette.Primary, BorderActive = ShopPalette.Primary,
            Radius = 8, MaxLength = 100, PlaceholderText = "Tìm đồ uống", AllowClear = true,
            PrefixSvg = "SearchOutlined"
        };
        top.Controls.Add(_txtSearch);
        top.Resize += (_, _) =>
        {
            int width = Math.Min(UiScale.Px(336), top.Width / 2);
            _txtSearch.SetBounds(top.Width - width - UiScale.Px(16), UiScale.Px(16), width, UiScale.Px(48));
            brand.Width = subtitle.Width = Math.Max(1, _txtSearch.Left - UiScale.Px(24));
        };

        _pnlPages = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ShopPalette.Background,
        };

        _homePage = new HomePage(menuService, promotionService) { Dock = DockStyle.Fill, Visible = false };
        _menuPage = new MenuPage(menuService) { Dock = DockStyle.Fill };
        _pnlPages.Controls.Add(_homePage);
        _pnlPages.Controls.Add(_menuPage);

        _activePage = _menuPage;
        _activeNavLink = _lnkMenu;
        _activeNavLink.BackColor = ShopPalette.Selected;

        Controls.Add(_pnlPages);
        Controls.Add(top);
        Controls.Add(_bill);
        Controls.Add(_pnlHeader);
        Disposed += (_, _) => _tips.Dispose();

        ResumeLayout(true);


        _lnkHome.LinkClicked += (_, _) => ShowPage(_homePage, _lnkHome);
        _lnkMenu.LinkClicked += (_, _) => ShowPage(_menuPage, _lnkMenu);
        _lnkOrders.LinkClicked += (_, _) =>
        {
            using var historyForm = new OrderHistoryForm();
            historyForm.ShowDialog(this);
        };
        _btnCart.Click += BtnCart_Click;
        _lnkLogout.LinkClicked += LnkLogout_LinkClicked;
        _userChip.Click += UserChip_Click;
        _homePage.ViewAllRequested += (_, _) => ShowPage(_menuPage, _lnkMenu);
        _homePage.ProductSelected += HomePage_ProductSelected;
        _txtSearch.TextChanged += TxtSearch_TextChanged;
        Shown += CustomerMainForm_Shown;


        CartService.Current.CartChanged += UpdateCartCount;
        Disposed += (_, _) => CartService.Current.CartChanged -= UpdateCartCount;
        UpdateCartCount(this, EventArgs.Empty);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool LoggedOut { get; private set; }

    private LinkLabel CreateNavLink(string name, string icon, int y)
    {
        var link = new LinkLabel
        {
            AccessibleName = name, Text = icon, Font = PosUi.Icon, TextAlign = ContentAlignment.MiddleCenter,
            LinkColor = ShopPalette.TextPrimary, ActiveLinkColor = ShopPalette.Highlight,
            VisitedLinkColor = ShopPalette.TextPrimary, LinkBehavior = LinkBehavior.NeverUnderline,
            Cursor = Cursors.Hand, TabStop = true
        };
        _pnlHeader.Place(link, 16, y, 48, 48);
        _tips.SetToolTip(link, name);
        return link;
    }

    private async void CustomerMainForm_Shown(object? sender, EventArgs e)
    {
        var homeTask = _homePage.LoadAsync();
        var menuTask = _menuPage.LoadAsync();
        await homeTask;
        await menuTask;
    }

    private void ShowPage(Control page, LinkLabel navLink)
    {
        if (ReferenceEquals(_activePage, page))
        {
            return;
        }

        page.Visible = true;
        _activePage.Visible = false;
        _activePage = page;
        _activeNavLink.BackColor = ShopPalette.Surface;
        _activeNavLink = navLink;
        _activeNavLink.BackColor = ShopPalette.Selected;
        _pnlHeader.Invalidate();
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        _menuPage.SetSearchQuery(_txtSearch.Text);
        if (!string.IsNullOrWhiteSpace(_txtSearch.Text))
        {
            ShowPage(_menuPage, _lnkMenu);
        }
    }

    private async void HomePage_ProductSelected(object? sender, int productId)
    {
        try
        {
            var products = await _menuService.GetProductsAsync();
            var product = products.FirstOrDefault(p => p.ProductId == productId);

            if (product is null)
            {
                MessageBox.Show("Không tìm thấy thông tin chi tiết của món này trong thực đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var detailForm = new picProduct(product, ProductImages.Find(product));
            detailForm.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không mở được chi tiết món: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateCartCount(object? sender, EventArgs e)
    {
        _btnCart.Count = CartService.Current.TotalQuantity;
        _bill.RefreshBill();
    }

    private void BtnCart_Click(object? sender, EventArgs e)
    {
        using var cartForm = new CartForm();
        cartForm.ShowDialog(this);
    }

    private void UserChip_Click(object? sender, EventArgs e)
    {
        using var profileForm = new ProfileForm(_profileService, _session.FullName);
        profileForm.ShowDialog(this);
    }

    private void LnkLogout_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        SessionManager.Current.Clear();
        LoggedOut = true;
        Close();
    }
}