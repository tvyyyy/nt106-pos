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
    private const int HeaderHeight = 96;
    private const int LogoSize = 72;
    private const int ActiveIndicatorHeight = 3;

    private readonly LoginResult _session;
    private readonly IMenuService _menuService;
    private readonly IProfileService _profileService;

    private readonly Panel _pnlHeader;
    private readonly Label _lblBrand;
    private readonly LinkLabel _lnkHome;
    private readonly LinkLabel _lnkMenu;
    private readonly LinkLabel _lnkOrders;
    private readonly SearchBox _txtSearch;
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
        ClientSize = new Size(UiScale.Px(1200), UiScale.Px(720));
        MinimumSize = new Size(UiScale.Px(888), UiScale.Px(568));
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = AppColors.Background;
        ForeColor = AppColors.TextPrimary;
        Font = CustomerFonts.Body;

        _pnlHeader = new Panel
        {
            Dock = DockStyle.Left,
            Width = UiScale.Px(240),
            AutoScroll = true,
            BackColor = AppColors.Surface,
        };
        _pnlHeader.Paint += PnlHeader_Paint;

        var picLogo = new PictureBox
        {
            Image = BrandAssets.Logo,
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(UiScale.Px(LogoSize), UiScale.Px(LogoSize)),
            Location = new Point(UiScale.Px(84), UiScale.Px((HeaderHeight - LogoSize) / 2)),
            TabStop = false,
        };

        _lblBrand = new Label
        {
            AutoSize = true,
            Font = CustomerFonts.Heading,
            ForeColor = AppColors.Primary,
            Text = "Drink Management\nPOS",
            TextAlign = ContentAlignment.MiddleCenter,
            UseMnemonic = false,
        };

        _lnkHome = CreateNavLink("Trang chủ");
        _lnkMenu = CreateNavLink("Thực đơn");
        _lnkOrders = CreateNavLink("Đơn hàng");

        _txtSearch = new SearchBox
        {
            Size = new Size(UiScale.Px(192), UiScale.Px(40)),
            PlaceholderText = "Tìm đồ uống",
        };

        _userChip = new UserChip(_session.FullName);
        _lnkLogout = CreateNavLink("Đăng xuất");

        _pnlHeader.Controls.Add(picLogo);
        _pnlHeader.Controls.Add(_lblBrand);
        _pnlHeader.Controls.Add(_lnkHome);
        _pnlHeader.Controls.Add(_lnkMenu);
        _pnlHeader.Controls.Add(_lnkOrders);
        _pnlHeader.Controls.Add(_txtSearch);
        _btnCart = new CartButton();

        _pnlHeader.Controls.Add(_btnCart);
        _pnlHeader.Controls.Add(_userChip);
        _pnlHeader.Controls.Add(_lnkLogout);

        _pnlPages = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppColors.Background,
        };

        _homePage = new HomePage(menuService, promotionService) { Dock = DockStyle.Fill };
        _menuPage = new MenuPage(menuService) { Dock = DockStyle.Fill, Visible = false };
        _pnlPages.Controls.Add(_homePage);
        _pnlPages.Controls.Add(_menuPage);

        _activePage = _homePage;
        _activeNavLink = _lnkHome;

        Controls.Add(_pnlPages);
        Controls.Add(_pnlHeader);

        ResumeLayout(false);

        _pnlHeader.Resize += (_, _) => LayoutHeader();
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

        LayoutHeader();
        CartService.Current.CartChanged += UpdateCartCount;
        Disposed += (_, _) => CartService.Current.CartChanged -= UpdateCartCount;
        UpdateCartCount(this, EventArgs.Empty);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool LoggedOut { get; private set; }

    private static LinkLabel CreateNavLink(string text)
    {
        return new LinkLabel
        {
            AutoSize = true,
            Font = CustomerFonts.BodyBold,
            Text = text,
            LinkColor = AppColors.Primary,
            ActiveLinkColor = AppColors.PrimaryDark,
            VisitedLinkColor = AppColors.Primary,
            LinkBehavior = LinkBehavior.HoverUnderline,
            TabStop = true,
            UseMnemonic = false,
        };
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
        _activeNavLink = navLink;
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

    private void LayoutHeader()
    {
        int x = UiScale.Px(24);
        _lblBrand.Location = new Point((_pnlHeader.Width - _lblBrand.PreferredSize.Width) / 2, UiScale.Px(96));
        _txtSearch.Location = new Point(x, UiScale.Px(168));
        int y = UiScale.Px(240);
        foreach (var link in new[] { _lnkHome, _lnkMenu, _lnkOrders })
        {
            link.Location = new Point(x, y);
            y += UiScale.Px(48);
        }

        _btnCart.Location = new Point(x, y);
        int bottom = Math.Max(UiScale.Px(440), _pnlHeader.ClientSize.Height - UiScale.Px(112));
        _userChip.Location = new Point(x, bottom);
        _lnkLogout.Location = new Point(x, bottom + UiScale.Px(56));
        _pnlHeader.Invalidate();
    }

    private void PnlHeader_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.Divider);
        int right = _pnlHeader.ClientSize.Width - 1;
        e.Graphics.DrawLine(pen, right, 0, right, _pnlHeader.Height);
        using var indicator = new SolidBrush(AppColors.Primary);
        e.Graphics.FillRectangle(indicator, 0, _activeNavLink.Top,
            UiScale.Px(ActiveIndicatorHeight), _activeNavLink.Height);
    }

    private void UpdateCartCount(object? sender, EventArgs e)
    {
        _btnCart.Count = CartService.Current.TotalQuantity;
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