using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Web;
using BobaShop.CustomerApp.Controls;
using BobaShop.CustomerApp.Forms;
using BobaShop.CustomerApp.Forms.Home;
using BobaShop.CustomerApp.Forms.Profile;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp;

internal sealed class CustomerBridge(WebHostForm host, ApiClient api)
{
    private readonly AuthService auth = new(api);
    private readonly MenuService menu = new(api);
    private readonly CartService cart = CartService.Current;
    private readonly SessionManager session = SessionManager.Current;
    private IReadOnlyList<MenuProduct> products = [];
    private IReadOnlyList<MenuCategory> categories = [];
    private MenuChat? chat;

    private record Registration(string Name, string Email, string Phone, string Password);
    private record EmailInput(string Email);
    private record Reset(string Email, string Otp, string Password);
    private record Selection(int Id, string Size, string Sugar, string Ice, int Quantity);
    private record Change(int Index, string Action);
    private record Filter(string Query, int Category);

    private static void Check(string? error)
    {
        if (error != null) throw new InvalidOperationException(error);
    }

    private static object Done(AuthActionResult result)
    {
        if (!result.Success) throw new InvalidOperationException(result.ErrorMessage);
        return new { };
    }

    public void Bind()
    {
        host.Handle<EmptyInput>("remembered", _ => Task.FromResult<object?>(new { email = RememberedLogin.Read()?.Email }));
        host.Handle<EmptyInput>("forget", _ =>
        {
            RememberedLogin.Clear();
            return Task.FromResult<object?>(null);
        });
        host.Handle<LoginInput>("login", Login);
        host.Handle<Registration>("register", async x =>
        {
            Check(Validator.FullName(x.Name) ?? Validator.Email(x.Email) ?? Validator.Phone(x.Phone) ?? Validator.NewPassword(x.Password));
            return Done(await auth.RegisterAsync(x.Name.Trim(), x.Email.Trim(), x.Phone.Replace(" ", ""), x.Password, host.Token));
        });
        host.Handle<EmailInput>("forgot", async x =>
        {
            Check(Validator.Email(x.Email));
            return Done(await auth.SendPasswordResetCodeAsync(x.Email.Trim(), host.Token));
        });
        host.Handle<Reset>("reset", async x =>
        {
            Check(Validator.Email(x.Email) ?? Validator.OtpCode(x.Otp) ?? Validator.NewPassword(x.Password));
            var result = Done(await auth.ResetPasswordAsync(x.Email.Trim(), x.Otp.Trim(), x.Password, host.Token));
            if (RememberedLogin.Read()?.Email.Equals(x.Email.Trim(), StringComparison.OrdinalIgnoreCase) == true)
                RememberedLogin.Clear();
            return result;
        });

        host.Handle<EmptyInput>("menu", LoadMenu);
        host.Handle<Filter>("filter", x =>
        {
            RequireLogin();
            if (x.Query.Length > 100 || x.Category < 0) throw new InvalidOperationException("Bộ lọc không hợp lệ.");
            var query = SearchText.Normalize(x.Query);
            return Task.FromResult<object?>(products.Where(p => (x.Category == 0 || p.CategoryId == x.Category)
                && SearchText.Contains(p.ProductName, query)).Select(p => p.ProductId).ToArray());
        });
        foreach (var type in new[] { "details", "add" })
            host.Handle<Selection>(type, x => Task.FromResult(Select(x, type)));
        host.Handle<Change>("change", x =>
        {
            RequireLogin();
            if (x.Index < 0 || x.Index >= cart.Items.Count) throw new InvalidOperationException("Món đã thay đổi.");
            var item = cart.Items[x.Index];
            switch (x.Action)
            {
                case "plus" when item.Quantity < 99: item.Quantity++; break;
                case "minus" when item.Quantity == 1: cart.RemoveItem(item); return Task.FromResult<object?>(Bill());
                case "minus": item.Quantity--; break;
                case "toggle": item.IsSelected = !item.IsSelected; break;
                default: throw new InvalidOperationException("Số lượng không hợp lệ.");
            }
            cart.NotifyChanged();
            return Task.FromResult<object?>(Bill());
        });
        foreach (var type in new[] { "cart", "checkout", "profile", "history", "discover", "chat", "logout" })
            host.Handle<EmptyInput>(type, _ => Task.FromResult<object?>(Open(type)));
        host.Resize += (_, _) => chat?.ArrangeIn(host.ClientSize);
    }

    private async Task<object?> Login(LoginInput input)
    {
        Check(Validator.Email(input.Email));
        var email = input.Email.Trim();
        var password = input.Password;
        if (password.Length == 0 && input.Remember && RememberedLogin.Read() is { } saved &&
            saved.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
            password = saved.Password;
        Check(Validator.Required(password, "mật khẩu"));
        var result = await auth.LoginAsync(email, password, host.Token);
        if (!result.Success) throw new InvalidOperationException(result.ErrorMessage);
        try
        {
            if (input.Remember) new RememberedLogin(email, password).Save();
            else RememberedLogin.Clear();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.Cryptography.CryptographicException)
        {
            MessageBox.Show(host, "Không thể cập nhật thông tin ghi nhớ trên máy.");
        }
        return new { result.FullName };
    }

    private void RequireLogin()
    {
        if (!session.IsAuthenticated) throw new InvalidOperationException("Vui lòng đăng nhập.");
    }

    private async Task<object?> LoadMenu(EmptyInput _)
    {
        RequireLogin();
        var groups = menu.GetCategoriesAsync(host.Token);
        var drinks = menu.GetProductsAsync(host.Token);
        await Task.WhenAll(groups, drinks);
        categories = await groups;
        products = await drinks;
        var items = await Task.Run(() => products.Select(p => new
        {
            p.ProductId, p.ProductName, p.CategoryId, p.Description, p.Price,
            image = ProductImages.Find(p)?.Tag as string
        }).ToArray(), host.Token);
        return new { categories, items, bill = Bill() };
    }

    private object Bill() => new
    {
        cart.TotalQuantity, cart.SelectedSubtotal,
        items = cart.Items.Select(i => new
        {
            i.ProductID, i.ProductName, i.Size, i.SugarLevel, i.IceLevel, i.Quantity, i.IsSelected, i.TotalPrice
        }).ToArray()
    };

    private object? Select(Selection x, string type)
    {
        RequireLogin();
        var product = products.FirstOrDefault(p => p.ProductId == x.Id);
        static bool Percent(string value) => value is "0%" or "50%" or "70%" or "100%";
        if (product == null || x.Quantity is < 1 or > 99 || x.Size is not ("S" or "M" or "L")
            || !Percent(x.Ice) || !Percent(x.Sugar)) throw new InvalidOperationException("Lựa chọn không hợp lệ.");
        if (type == "details")
        {
            using var form = new picProduct(product, ProductImages.Find(product));
            form.SetOptions(x.Size, x.Sugar, x.Ice, x.Quantity);
            form.ShowDialog(host);
        }
        else
        {
            cart.AddItem(new CartItem
            {
                ProductID = x.Id, ProductName = product.ProductName, ProductImage = ProductImages.Find(product),
                BasePrice = product.Price + MenuProduct.SizeExtra(x.Size), Size = x.Size, SugarLevel = x.Sugar,
                IceLevel = x.Ice, Quantity = x.Quantity
            });
        }
        return Bill();
    }

    // Native screens stay reachable during the staged migration.
    private object? Open(string type)
    {
        RequireLogin();
        void Show(Form form)
        {
            using (form) form.ShowDialog(host);
        }
        switch (type)
        {
            case "cart": Show(new CartForm()); break;
            case "profile": Show(new ProfileForm(auth, session.FullName)); break;
            case "history": Show(new OrderHistoryForm()); break;
            case "checkout":
                var selected = cart.Items.Where(x => x.IsSelected).ToArray();
                if (selected.Length == 0) throw new InvalidOperationException("Hãy chọn món để thanh toán.");
                using (var form = new CheckoutForm(selected, null, 0, ""))
                    if (form.ShowDialog(host) == DialogResult.OK) cart.ClearSelected();
                break;
            case "discover":
                using (var form = new Form { Text = "Khám phá", Size = host.Size, StartPosition = FormStartPosition.CenterParent })
                {
                    var home = new HomePage(menu, new PromotionService(api)) { Dock = DockStyle.Fill };
                    form.Controls.Add(home);
                    form.Shown += async (_, _) =>
                    {
                        try { await home.LoadAsync(); }
                        catch (Exception ex) { if (!form.IsDisposed) MessageBox.Show(form, ex.Message); }
                    };
                    home.ViewAllRequested += (_, _) => form.Close();
                    home.ProductSelected += (_, id) =>
                    {
                        if (products.FirstOrDefault(x => x.ProductId == id) is { } p)
                        {
                            using var detail = new picProduct(p, ProductImages.Find(p));
                            detail.ShowDialog(form);
                        }
                        else MessageBox.Show(form, "Món này không có trong thực đơn.");
                    };
                    form.ShowDialog(host);
                }
                break;
            case "chat":
                if (chat == null)
                {
                    chat = new MenuChat(menu, () => products);
                    host.Controls.Add(chat);
                    chat.BringToFront();
                }
                chat.SetCategories(categories.ToDictionary(c => c.CategoryId, c => c.CategoryName));
                chat.Toggle();
                break;
            case "logout":
                chat?.Dispose();
                chat = null;
                products = [];
                categories = [];
                session.Clear();
                cart.ClearAll();
                return null;
        }
        return Bill();
    }
}
