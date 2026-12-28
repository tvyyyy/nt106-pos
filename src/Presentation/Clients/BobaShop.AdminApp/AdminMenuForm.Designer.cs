using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;

namespace BobaShop.AdminApp.Forms.Menu
{
    public partial class AdminMenuForm : Form
    {
        private static readonly HttpClient SharedHttp = new()
        {
            BaseAddress = new Uri("http://localhost:5227")
        };

        private sealed record MenuItemDto(
            int Id,
            string Name,
            string CategoryName,
            decimal BasePrice,
            string Description,
            bool IsAvailable,
            string? ImagePath = null);

        private readonly string _accessToken;
        private bool _isToppingMode = false;
        private bool _isCreatingNew = false;

        private List<MenuItemDto> _products = new();
        private List<MenuItemDto> _toppings = new();
        private MenuItemDto? _selectedItem;
        private string? _pickedImagePath;

        public AdminMenuForm(string? accessToken = null)
        {
            _accessToken = accessToken ?? string.Empty;
            InitializeComponent();

            cboCategoryFilter.SelectedIndex = 0;
            cboStatusFilter.SelectedIndex = 0;
            cboCategory.SelectedIndex = 0;

            SetupStyling();
            SetupEvents();
        }

        private void SetupStyling()
        {
            pnlHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(228, 231, 236));
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };

            pnlLeftTop.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(235, 237, 242));
                e.Graphics.DrawLine(pen, 0, pnlLeftTop.Height - 1, pnlLeftTop.Width, pnlLeftTop.Height - 1);
            };

            lblFormHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(232, 235, 240));
                e.Graphics.DrawLine(pen, 0, lblFormHeader.Height - 1, lblFormHeader.Width, lblFormHeader.Height - 1);
            };

            ApplyCardBorder(pnlLeftCard, 12);
            ApplyCardBorder(pnlRightCard, 12);
            flpItems.Padding = new Padding(0, 2, 0, 14);

            ApplyRoundRegion(btnTabProducts, 8);
            ApplyRoundRegion(btnTabToppings, 8);
            ApplyRoundRegion(btnRefresh, 8);
            ApplyRoundRegion(btnAddNew, 8);
            ApplyRoundRegion(picProductImage, 12);
            ApplyRoundRegion(btnChooseImage, 8);
            ApplyRoundRegion(btnSave, 10);
            ApplyRoundRegion(btnToggleStatus, 10);
            ApplyRoundRegion(btnDelete, 10);

            picProductImage.Paint += (_, e) =>
            {
                if (picProductImage.Image is null)
                {
                    DrawCupPlaceholder(e.Graphics, picProductImage.ClientRectangle);
                }
            };
        }

        private void SetupEvents()
        {
            btnTabProducts.Click += async (_, _) => await SwitchModeAsync(false);
            btnTabToppings.Click += async (_, _) => await SwitchModeAsync(true);

            btnRefresh.Click += async (_, _) => await LoadDataAsync();
            btnAddNew.Click += (_, _) => EnterCreateNewMode();

            txtSearch.TextChanged += (_, _) => RenderItemList();
            cboCategoryFilter.SelectedIndexChanged += (_, _) => RenderItemList();
            cboStatusFilter.SelectedIndexChanged += (_, _) => RenderItemList();

            btnChooseImage.Click += (_, _) => PickImageFile();
            btnSave.Click += async (_, _) => await SaveCurrentItemAsync();
            btnToggleStatus.Click += async (_, _) => await ToggleAvailabilityAsync();
            btnDelete.Click += async (_, _) => await DeleteCurrentItemAsync();

            flpItems.Resize += (_, _) =>
            {
                int targetW = Math.Max(220, flpItems.ClientSize.Width - 20);
                foreach (Control c in flpItems.Controls)
                    c.Width = targetW;
            };

            Load += async (_, _) =>
            {
                ApplyRoundRegion(btnTabProducts, 8);
                ApplyRoundRegion(btnTabToppings, 8);
                ApplyRoundRegion(btnRefresh, 8);
                ApplyRoundRegion(btnAddNew, 8);
                ApplyRoundRegion(picProductImage, 12);
                ApplyRoundRegion(btnSave, 10);
                ApplyRoundRegion(btnToggleStatus, 10);
                ApplyRoundRegion(btnDelete, 10);

                await LoadDataAsync();
            };
        }

        private async Task SwitchModeAsync(bool toppingMode)
        {
            if (_isToppingMode == toppingMode) return;
            _isToppingMode = toppingMode;
            _selectedItem = null;
            _isCreatingNew = false;

            // Đổi màu tab active
            btnTabProducts.BackColor = !_isToppingMode ? BobaShop.ClientNetworkLogic.Theme.AppColors.Primary : Color.FromArgb(236, 239, 244);
            btnTabProducts.ForeColor = !_isToppingMode ? Color.White : Color.FromArgb(55, 62, 70);

            btnTabToppings.BackColor = _isToppingMode ? BobaShop.ClientNetworkLogic.Theme.AppColors.Primary : Color.FromArgb(236, 239, 244);
            btnTabToppings.ForeColor = _isToppingMode ? Color.White : Color.FromArgb(55, 62, 70);

            // Ẩn/hiện phần danh mục tùy theo Đồ uống hay Topping
            cboCategoryFilter.Visible = !_isToppingMode;
            lblCategory.Visible = !_isToppingMode;
            cboCategory.Visible = !_isToppingMode;

            lblName.Text = _isToppingMode ? "Tên topping *" : "Tên đồ uống *";
            lblFormHeader.Text = _isToppingMode ? "Thông tin chi tiết topping" : "Thông tin chi tiết đồ uống";

            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            btnRefresh.Enabled = false;
            string endpoint = _isToppingMode ? "/api/manager/toppings" : "/api/manager/products";

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, endpoint);
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    var body = await res.Content.ReadAsStringAsync();
                    var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var items = JsonSerializer.Deserialize<List<MenuItemDto>>(body, opts) ?? new();

                    if (_isToppingMode) _toppings = items;
                    else _products = items;

                    RenderItemList();
                    if (items.Count > 0)
                    {
                        SelectItem(_selectedItem is not null
                            ? items.FirstOrDefault(x => x.Id == _selectedItem.Id) ?? items[0]
                            : items[0]);
                    }
                    else
                    {
                        EnterCreateNewMode();
                    }
                    return;
                }
            }
            catch
            {
                // Fallback sang dữ liệu mẫu khi chưa bật Backend
            }
            finally
            {
                btnRefresh.Enabled = true;
            }

            if (!_isToppingMode && _products.Count == 0) _products = GetMockProducts();
            if (_isToppingMode && _toppings.Count == 0) _toppings = GetMockToppings();

            var currentList = _isToppingMode ? _toppings : _products;
            RenderItemList();
            if (currentList.Count > 0)
            {
                SelectItem(_selectedItem is not null
                    ? currentList.FirstOrDefault(x => x.Id == _selectedItem.Id) ?? currentList[0]
                    : currentList[0]);
            }
        }

        private void RenderItemList()
        {
            flpItems.SuspendLayout();
            flpItems.Controls.Clear();

            var source = _isToppingMode ? _toppings : _products;
            string kw = txtSearch.Text.Trim();
            string? catFilter = !_isToppingMode && cboCategoryFilter.SelectedIndex > 0
                ? cboCategoryFilter.SelectedItem?.ToString()
                : null;
            int statusFilter = cboStatusFilter.SelectedIndex; // 0: Tất cả, 1: Đang bán, 2: Ngừng bán

            var query = source.AsEnumerable();
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(x => x.Name.Contains(kw, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(catFilter))
            {
                query = query.Where(x => x.CategoryName.Equals(catFilter, StringComparison.OrdinalIgnoreCase));
            }
            if (statusFilter == 1) query = query.Where(x => x.IsAvailable);
            else if (statusFilter == 2) query = query.Where(x => !x.IsAvailable);

            int width = flpItems.ClientSize.Width;
            foreach (var item in query)
            {
                flpItems.Controls.Add(CreateItemCard(item, width));
            }

            flpItems.ResumeLayout(true);
        }

        private Panel CreateItemCard(MenuItemDto item, int width)
        {
            bool isSelected = !_isCreatingNew && _selectedItem?.Id == item.Id;

            var card = new Panel
            {
                Size = new Size(Math.Max(220, width - 20), 84),
                BackColor = isSelected ? Color.FromArgb(232, 245, 224) : Color.White,
                Margin = new Padding(10, 12, 10, 0),
                Cursor = Cursors.Hand
            };

            ApplyRoundRegion(card, 8);
            card.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path = CreateRoundRect(rect, 8);
                using var pen = new Pen(isSelected ? Color.FromArgb(168, 208, 148) : Color.FromArgb(230, 233, 238), 1.2f);
                e.Graphics.DrawPath(pen, path);
            };

            var pic = new PictureBox
            {
                Size = new Size(56, 56),
                Location = new Point(14, 14),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 240, 232)
            };
            ApplyRoundRegion(pic, 8);
            if (!string.IsNullOrWhiteSpace(item.ImagePath) && File.Exists(item.ImagePath))
            {
                try { pic.Image = Image.FromFile(item.ImagePath); } catch { }
            }
            else
            {
                pic.Paint += (_, e) => DrawCupPlaceholder(e.Graphics, pic.ClientRectangle);
            }

            var lblItemName = new Label
            {
                AutoSize = true,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = item.Name,
                Location = new Point(82, 14)
            };

            var lblSub = new Label
            {
                AutoSize = true,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9F),
                ForeColor = Color.FromArgb(95, 100, 108),
                Text = _isToppingMode ? "Topping thêm" : item.CategoryName,
                Location = new Point(82, 46)
            };

            var lblBadge = new Label
            {
                AutoSize = false,
                Size = new Size(110, 24),
                BackColor = item.IsAvailable ? Color.FromArgb(220, 242, 212) : Color.FromArgb(254, 226, 226),
                ForeColor = item.IsAvailable ? Color.FromArgb(34, 104, 34) : Color.FromArgb(185, 28, 28),
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.5F, FontStyle.Bold),
                Text = item.IsAvailable ? "Đang bán" : "Hết hàng",
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(card.Width - 122, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            ApplyRoundRegion(lblBadge, 12);

            var lblPrice = new Label
            {
                AutoSize = false,
                Size = new Size(120, 22),
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = Formatter.Currency(item.BasePrice),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(card.Width - 132, 45),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            void Pick(object? _, EventArgs __) => SelectItem(item);
            card.Click += Pick;
            foreach (Control c in new Control[] { pic, lblItemName, lblSub, lblBadge, lblPrice })
            {
                c.Click += Pick;
                card.Controls.Add(c);
            }

            return card;
        }

        private void SelectItem(MenuItemDto item)
        {
            _isCreatingNew = false;
            _selectedItem = item;
            _pickedImagePath = item.ImagePath;
            RenderItemList();

            lblFormHeader.Text = _isToppingMode
                ? $"Chỉnh sửa topping #{item.Id}"
                : $"Chỉnh sửa đồ uống #{item.Id}";

            txtName.Text = item.Name;
            numBasePrice.Value = Math.Clamp(item.BasePrice, numBasePrice.Minimum, numBasePrice.Maximum);
            txtDescription.Text = item.Description;
            chkIsAvailable.Checked = item.IsAvailable;

            if (!_isToppingMode)
            {
                int catIdx = cboCategory.FindStringExact(item.CategoryName);
                cboCategory.SelectedIndex = catIdx >= 0 ? catIdx : 0;
            }

            picProductImage.Image = (!string.IsNullOrWhiteSpace(item.ImagePath) && File.Exists(item.ImagePath))
                ? Image.FromFile(item.ImagePath)
                : null;
            picProductImage.Invalidate();

            btnSave.Text = "✔   Lưu thay đổi";
            btnToggleStatus.Enabled = true;
            btnToggleStatus.Text = item.IsAvailable ? "⏸   Tạm hết hàng" : "▶   Mở bán lại";
            btnDelete.Enabled = true;
        }

        private void EnterCreateNewMode()
        {
            _isCreatingNew = true;
            _selectedItem = null;
            _pickedImagePath = null;
            RenderItemList();

            lblFormHeader.Text = _isToppingMode ? "Thêm topping mới" : "Thêm đồ uống mới";
            txtName.Clear();
            numBasePrice.Value = _isToppingMode ? 10000 : 35000;
            txtDescription.Clear();
            chkIsAvailable.Checked = true;
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;

            picProductImage.Image = null;
            picProductImage.Invalidate();

            btnSave.Text = _isToppingMode ? "✔   Thêm topping" : "✔   Thêm vào thực đơn";
            btnToggleStatus.Enabled = false;
            btnDelete.Enabled = false;
            txtName.Focus();
        }

        private void PickImageFile()
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh minh họa",
                Filter = "Ảnh (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                _pickedImagePath = ofd.FileName;
                picProductImage.Image = Image.FromFile(_pickedImagePath);
            }
        }

        private async Task SaveCurrentItemAsync()
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập tên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            var payload = new
            {
                name,
                categoryName = _isToppingMode ? "Topping" : (cboCategory.SelectedItem?.ToString() ?? "Trà sữa"),
                basePrice = numBasePrice.Value,
                description = txtDescription.Text.Trim(),
                isAvailable = chkIsAvailable.Checked,
                imagePath = _pickedImagePath
            };

            string baseRoute = _isToppingMode ? "/api/manager/toppings" : "/api/manager/products";
            var method = _isCreatingNew ? HttpMethod.Post : HttpMethod.Put;
            string url = _isCreatingNew ? baseRoute : $"{baseRoute}/{_selectedItem!.Id}";

            try
            {
                using var req = new HttpRequestMessage(method, url)
                {
                    Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
                };
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    await LoadDataAsync();
                    return;
                }
            }
            catch { }

            // Cập nhật trực tiếp trên danh sách local khi chạy UI độc lập
            var list = _isToppingMode ? _toppings : _products;
            if (_isCreatingNew)
            {
                int nextId = list.Count > 0 ? list.Max(x => x.Id) + 1 : 1;
                var created = new MenuItemDto(nextId, name, payload.categoryName, payload.basePrice, payload.description, payload.isAvailable, _pickedImagePath);
                list.Insert(0, created);
                SelectItem(created);
            }
            else if (_selectedItem is not null)
            {
                int idx = list.FindIndex(x => x.Id == _selectedItem.Id);
                if (idx >= 0)
                {
                    list[idx] = list[idx] with
                    {
                        Name = name,
                        CategoryName = payload.categoryName,
                        BasePrice = payload.basePrice,
                        Description = payload.description,
                        IsAvailable = payload.isAvailable,
                        ImagePath = _pickedImagePath
                    };
                    SelectItem(list[idx]);
                }
            }
        }

        private async Task ToggleAvailabilityAsync()
        {
            if (_selectedItem is null) return;
            chkIsAvailable.Checked = !chkIsAvailable.Checked;
            await SaveCurrentItemAsync();
        }

        private async Task DeleteCurrentItemAsync()
        {
            if (_selectedItem is null) return;

            var confirm = MessageBox.Show(
                $"Bạn chắc chắn muốn xóa \"{_selectedItem.Name}\" khỏi thực đơn chứ?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            string baseRoute = _isToppingMode ? "/api/manager/toppings" : "/api/manager/products";
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Delete, $"{baseRoute}/{_selectedItem.Id}");
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    _selectedItem = null;
                    await LoadDataAsync();
                    return;
                }
            }
            catch { }

            var list = _isToppingMode ? _toppings : _products;
            list.RemoveAll(x => x.Id == _selectedItem.Id);
            _selectedItem = null;
            RenderItemList();
            if (list.Count > 0) SelectItem(list[0]);
            else EnterCreateNewMode();
        }

        private static List<MenuItemDto> GetMockProducts() => new()
        {
            new(1, "Trà Sữa Trân Châu Đường Đen", "Trà sữa", 45000m, "Sữa tươi thanh trùng kết hợp đường đen nấu thủ công và trân châu dẻo.", true),
            new(2, "Trà Đào Cam Sả", "Trà trái cây", 40000m, "Hồng trà ủ lạnh thơm vị sả tươi, cam vàng và đào miếng giòn.", true),
            new(3, "Trà Ô Long Nhài Sữa", "Trà sữa", 42000m, "Trà Ô Long rang nhẹ ướp hoa nhài thanh mát, béo dịu.", true),
            new(4, "Matcha Đá Xay Kem Cheese", "Đá xay", 55000m, "Bột Matcha Uji Nhật Bản xay mịn phủ lớp kem phô mai mặn.", false)
        };

        private static List<MenuItemDto> GetMockToppings() => new()
        {
            new(101, "Trân Châu Đường Đen", "Topping", 10000m, "Trân châu dẻo mềm nấu mật đường đen.", true),
            new(102, "Pudding Trứng", "Topping", 12000m, "Bánh pudding trứng béo mịn tan trong miệng.", true),
            new(103, "Kem Cheese Phô Mai", "Topping", 15000m, "Lớp kem sữa phô mai đánh bông mặn ngọt hài hòa.", true),
            new(104, "Thạch Đào Giòn", "Topping", 10000m, "Thạch vị đào tươi mát.", false)
        };

        private static void DrawCupPlaceholder(Graphics g, Rectangle rect)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var tea = new SolidBrush(Color.FromArgb(206, 168, 122));
            using var lid = new SolidBrush(Color.FromArgb(248, 245, 238));
            using var straw = new SolidBrush(Color.FromArgb(55, 55, 55));

            int cx = rect.Width / 2;
            g.FillRectangle(straw, cx - 2, 6, 4, Math.Max(10, rect.Height / 4));
            g.FillPolygon(tea, new[]
            {
                new Point(rect.Width / 4, rect.Height / 3),
                new Point(rect.Width * 3 / 4, rect.Height / 3),
                new Point(rect.Width * 3 / 4 - 4, rect.Height - 8),
                new Point(rect.Width / 4 + 4, rect.Height - 8)
            });
            g.FillRectangle(lid, rect.Width / 4 - 3, rect.Height / 3 - 4, rect.Width / 2 + 6, 5);
        }

        private static void ApplyCardBorder(Panel panel, int radius)
        {
            panel.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using var path = CreateRoundRect(rect, radius);
                using var pen = new Pen(Color.FromArgb(226, 229, 235), 1.2f);
                g.DrawPath(pen, path);
            };
        }

        private static void ApplyRoundRegion(Control control, int radius)
        {
            void Update()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                using var path = CreateRoundRect(new Rectangle(0, 0, control.Width, control.Height), radius);
                control.Region = new Region(path);
            }
            Update();
            control.Resize += (_, _) => Update();
        }

        private static GraphicsPath CreateRoundRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void AttachAuthHeader(HttpRequestMessage request)
        {
            var token = _accessToken;
            if (string.IsNullOrWhiteSpace(token))
            {
                var current = SessionManager.Current;
                token = current.GetType().GetProperty("Token")?.GetValue(current) as string
                     ?? current.GetType().GetProperty("AccessToken")?.GetValue(current) as string;
            }

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}