using BobaShop.ClientNetworkLogic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BobaShop.AdminApp.Forms.Tables
{
    public partial class AdminTablesForm : Form
    {
        private static readonly HttpClient SharedHttp = new()
        {
            BaseAddress = new Uri("http://localhost:5227")
        };

        private sealed record CafeTableDto(
            int TableId,
            string TableName,
            string Area,
            int Capacity,
            string Status, // Available | Occupied | Reserved
            string? Note = null,
            int? ActiveOrderId = null,
            string? ActiveCustomerName = null);

        private readonly string _accessToken;
        private List<CafeTableDto> _tables = new();
        private CafeTableDto? _selectedTable;
        private bool _isCreatingNew = false;

        public AdminTablesForm(string? accessToken = null)
        {
            _accessToken = accessToken ?? string.Empty;
            InitializeComponent();

            cboAreaFilter.SelectedIndex = 0;
            cboStatusFilter.SelectedIndex = 0;
            cboArea.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;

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
            ApplyCardBorder(pnlCurrentOrderBox, 10);

            ApplyRoundRegion(btnRefresh, 8);
            ApplyRoundRegion(btnAddNew, 8);
            ApplyRoundRegion(btnSave, 10);
            ApplyRoundRegion(btnQuickToggle, 10);
            ApplyRoundRegion(btnDelete, 10);
        }

        private void SetupEvents()
        {
            btnRefresh.Click += async (_, _) => await LoadTablesAsync();
            btnAddNew.Click += (_, _) => EnterCreateNewMode();

            txtSearch.TextChanged += (_, _) => RenderTableGrid();
            cboAreaFilter.SelectedIndexChanged += (_, _) => RenderTableGrid();
            cboStatusFilter.SelectedIndexChanged += (_, _) => RenderTableGrid();

            btnSave.Click += async (_, _) => await SaveTableAsync();
            btnQuickToggle.Click += async (_, _) => await QuickToggleStatusAsync();
            btnDelete.Click += async (_, _) => await DeleteTableAsync();

            Load += async (_, _) =>
            {
                ApplyRoundRegion(btnRefresh, 8);
                ApplyRoundRegion(btnAddNew, 8);
                ApplyRoundRegion(btnSave, 10);
                ApplyRoundRegion(btnQuickToggle, 10);
                ApplyRoundRegion(btnDelete, 10);

                await LoadTablesAsync();
            };
        }

        private async Task LoadTablesAsync()
        {
            btnRefresh.Enabled = false;
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, "/api/manager/tables");
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    var body = await res.Content.ReadAsStringAsync();
                    var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var apiTables = JsonSerializer.Deserialize<List<CafeTableDto>>(body, opts) ?? new();
                    if (apiTables.Count > 0)
                    {
                        _tables = apiTables;
                        UpdateSummaryStats();
                        RenderTableGrid();
                        SelectTable(_selectedTable is not null
                            ? _tables.FirstOrDefault(x => x.TableId == _selectedTable.TableId) ?? _tables[0]
                            : _tables[0]);
                        return;
                    }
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

            if (_tables.Count == 0)
            {
                _tables = GetMockTables();
            }
            UpdateSummaryStats();
            RenderTableGrid();
            if (_tables.Count > 0)
            {
                SelectTable(_selectedTable is not null
                    ? _tables.FirstOrDefault(x => x.TableId == _selectedTable.TableId) ?? _tables[0]
                    : _tables[0]);
            }
        }

        private void UpdateSummaryStats()
        {
            int total = _tables.Count;
            int available = _tables.Count(t => t.Status.Equals("Available", StringComparison.OrdinalIgnoreCase));
            int occupied = _tables.Count(t => t.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase));
            int reserved = _tables.Count(t => t.Status.Equals("Reserved", StringComparison.OrdinalIgnoreCase));

            lblSummaryStats.Text = $"Tổng: {total} bàn   •   Trống: {available}   •   Đang phục vụ: {occupied}   •   Đặt trước: {reserved}";
        }

        private void RenderTableGrid()
        {
            flpTables.SuspendLayout();
            flpTables.Controls.Clear();

            string kw = txtSearch.Text.Trim();
            string? areaFilter = cboAreaFilter.SelectedIndex > 0 ? cboAreaFilter.SelectedItem?.ToString() : null;
            string? statusFilter = cboStatusFilter.SelectedIndex switch
            {
                1 => "Available",
                2 => "Occupied",
                3 => "Reserved",
                _ => null
            };

            var query = _tables.AsEnumerable();
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(t => t.TableName.Contains(kw, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(areaFilter))
            {
                query = query.Where(t => t.Area.Equals(areaFilter, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(t => t.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var table in query)
            {
                flpTables.Controls.Add(CreateTableTile(table));
            }

            flpTables.ResumeLayout(true);
        }

        private Panel CreateTableTile(CafeTableDto table)
        {
            bool isSelected = !_isCreatingNew && _selectedTable?.TableId == table.TableId;
            var (stText, stBg, stFg, cardTint) = GetTableStatusStyle(table.Status);

            var tile = new Panel
            {
                Size = new Size(226, 136),
                BackColor = isSelected ? Color.FromArgb(232, 245, 224) : cardTint,
                Margin = new Padding(8),
                Cursor = Cursors.Hand
            };

            ApplyRoundRegion(tile, 12);
            tile.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, tile.Width - 1, tile.Height - 1);
                using var path = CreateRoundRect(rect, 12);
                using var pen = new Pen(
                    isSelected ? BobaShop.ClientNetworkLogic.Theme.AppColors.Primary : Color.FromArgb(222, 226, 232),
                    isSelected ? 2f : 1.2f);
                e.Graphics.DrawPath(pen, path);
            };

            var lblName = new Label
            {
                AutoSize = true,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 32, 36),
                Text = table.TableName,
                Location = new Point(16, 14)
            };

            var lblBadge = new Label
            {
                AutoSize = false,
                Size = new Size(116, 24),
                BackColor = stBg,
                ForeColor = stFg,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.2F, FontStyle.Bold),
                Text = stText,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(16, 48)
            };
            ApplyRoundRegion(lblBadge, 12);

            var lblMeta = new Label
            {
                AutoSize = true,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.8F),
                ForeColor = Color.FromArgb(90, 96, 104),
                Text = $"{table.Capacity} ghế  •  {ShortAreaName(table.Area)}",
                Location = new Point(16, 84)
            };

            var lblOrderTag = new Label
            {
                AutoSize = true,
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.5F, FontStyle.Bold),
                ForeColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary,
                Text = table.ActiveOrderId is not null ? $"Đơn #{table.ActiveOrderId}" : string.Empty,
                Location = new Point(16, 106)
            };

            void Pick(object? _, EventArgs __) => SelectTable(table);
            tile.Click += Pick;
            foreach (Control c in new Control[] { lblName, lblBadge, lblMeta, lblOrderTag })
            {
                c.Click += Pick;
                tile.Controls.Add(c);
            }

            return tile;
        }

        private void SelectTable(CafeTableDto table)
        {
            _isCreatingNew = false;
            _selectedTable = table;
            RenderTableGrid();

            lblFormHeader.Text = $"Chỉnh sửa thông tin • {table.TableName}";
            txtTableName.Text = table.TableName;
            numCapacity.Value = Math.Clamp(table.Capacity, numCapacity.Minimum, numCapacity.Maximum);
            txtNote.Text = table.Note ?? string.Empty;

            int areaIdx = cboArea.FindStringExact(table.Area);
            cboArea.SelectedIndex = areaIdx >= 0 ? areaIdx : 0;

            cboStatus.SelectedIndex = table.Status.Trim().ToLowerInvariant() switch
            {
                "occupied" => 1,
                "reserved" => 2,
                _ => 0
            };

            if (table.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase))
            {
                lblCurrentOrderInfo.Text = table.ActiveOrderId is not null
                    ? $"Đang phục vụ đơn #{table.ActiveOrderId} ({table.ActiveCustomerName ?? "Khách tại quán"})."
                    : "Bàn đang có khách ngồi dùng tại quán.";
                btnQuickToggle.Text = "🔄   Dọn bàn / Trả trống";
                btnQuickToggle.BackColor = Color.FromArgb(25, 118, 210);
            }
            else if (table.Status.Equals("Reserved", StringComparison.OrdinalIgnoreCase))
            {
                lblCurrentOrderInfo.Text = "Bàn đã được khách đặt trước.";
                btnQuickToggle.Text = "✔   Khách nhận bàn";
                btnQuickToggle.BackColor = Color.FromArgb(237, 137, 54);
            }
            else
            {
                lblCurrentOrderInfo.Text = "Bàn hiện đang trống, sẵn sàng đón khách.";
                btnQuickToggle.Text = "🪑   Mở bàn đón khách";
                btnQuickToggle.BackColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary;
            }

            btnSave.Text = "✔   Lưu thay đổi";
            btnQuickToggle.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void EnterCreateNewMode()
        {
            _isCreatingNew = true;
            _selectedTable = null;
            RenderTableGrid();

            lblFormHeader.Text = "Thêm bàn mới vào sơ đồ quán";
            txtTableName.Clear();
            numCapacity.Value = 4;
            txtNote.Clear();
            cboArea.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            lblCurrentOrderInfo.Text = "Bàn mới tạo sẽ mặc định ở trạng thái sẵn sàng phục vụ.";

            btnSave.Text = "✔   Tạo bàn mới";
            btnQuickToggle.Enabled = false;
            btnDelete.Enabled = false;
            txtTableName.Focus();
        }

        private async Task SaveTableAsync()
        {
            string name = txtTableName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập tên hoặc số bàn!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTableName.Focus();
                return;
            }

            string statusCode = cboStatus.SelectedIndex switch
            {
                1 => "Occupied",
                2 => "Reserved",
                _ => "Available"
            };

            var payload = new
            {
                tableName = name,
                area = cboArea.SelectedItem?.ToString() ?? "Tầng 1 - Sảnh chính",
                capacity = (int)numCapacity.Value,
                status = statusCode,
                note = txtNote.Text.Trim()
            };

            var method = _isCreatingNew ? HttpMethod.Post : HttpMethod.Put;
            string url = _isCreatingNew ? "/api/manager/tables" : $"/api/manager/tables/{_selectedTable!.TableId}";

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
                    await LoadTablesAsync();
                    return;
                }
            }
            catch { }

            // Cập nhật trực tiếp trên dữ liệu local khi chạy UI độc lập
            if (_isCreatingNew)
            {
                int nextId = _tables.Count > 0 ? _tables.Max(x => x.TableId) + 1 : 1;
                var created = new CafeTableDto(nextId, name, payload.area, payload.capacity, statusCode, payload.note);
                _tables.Add(created);
                UpdateSummaryStats();
                SelectTable(created);
            }
            else if (_selectedTable is not null)
            {
                int idx = _tables.FindIndex(x => x.TableId == _selectedTable.TableId);
                if (idx >= 0)
                {
                    _tables[idx] = _tables[idx] with
                    {
                        TableName = name,
                        Area = payload.area,
                        Capacity = payload.capacity,
                        Status = statusCode,
                        Note = payload.note,
                        ActiveOrderId = statusCode == "Available" ? null : _tables[idx].ActiveOrderId
                    };
                    UpdateSummaryStats();
                    SelectTable(_tables[idx]);
                }
            }
        }

        private async Task QuickToggleStatusAsync()
        {
            if (_selectedTable is null) return;

            // Available -> Occupied | Reserved -> Occupied | Occupied -> Available
            cboStatus.SelectedIndex = _selectedTable.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
            await SaveTableAsync();
        }

        private async Task DeleteTableAsync()
        {
            if (_selectedTable is null) return;

            if (_selectedTable.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể xóa bàn đang phục vụ khách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn chắc chắn muốn xóa \"{_selectedTable.TableName}\" khỏi sơ đồ quán chứ?",
                "Xác nhận xóa bàn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Delete, $"/api/manager/tables/{_selectedTable.TableId}");
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    _selectedTable = null;
                    await LoadTablesAsync();
                    return;
                }
            }
            catch { }

            _tables.RemoveAll(x => x.TableId == _selectedTable.TableId);
            _selectedTable = null;
            UpdateSummaryStats();
            RenderTableGrid();
            if (_tables.Count > 0) SelectTable(_tables[0]);
            else EnterCreateNewMode();
        }

        private static string ShortAreaName(string area) =>
            area.Contains("Tầng 1") ? "Tầng 1"
            : area.Contains("Tầng 2") ? "Tầng 2"
            : "Ban công";

        private static (string Text, Color Bg, Color Fg, Color CardTint) GetTableStatusStyle(string status) =>
            status.Trim().ToLowerInvariant() switch
            {
                "occupied" => ("Đang phục vụ", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), Color.FromArgb(255, 250, 250)),
                "reserved" => ("Đã đặt trước", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14), Color.FromArgb(255, 252, 244)),
                _ => ("Trống", Color.FromArgb(220, 242, 212), Color.FromArgb(34, 104, 34), Color.White)
            };

        private static List<CafeTableDto> GetMockTables() => new()
        {
            new(1, "Bàn 01", "Tầng 1 - Sảnh chính", 2, "Available", "Gần quầy order"),
            new(2, "Bàn 02", "Tầng 1 - Sảnh chính", 4, "Occupied", "Gần cửa kính", 1049, "Phạm Gia Huy"),
            new(3, "Bàn 03", "Tầng 1 - Sảnh chính", 4, "Available", null),
            new(4, "Bàn 04", "Tầng 1 - Sảnh chính", 6, "Occupied", "Bàn nhóm lớn", 1048, "Nguyễn Minh Anh"),
            new(5, "Bàn 05", "Tầng 2 - Máy lạnh", 4, "Reserved", "Khách đặt lúc 19:00"),
            new(6, "Bàn 06", "Tầng 2 - Máy lạnh", 2, "Available", "Góc yên tĩnh"),
            new(7, "Bàn 07", "Tầng 2 - Máy lạnh", 6, "Available", null),
            new(8, "Bàn 08", "Ban công / Sân vườn", 4, "Available", "View đường phố"),
            new(9, "Bàn 09", "Ban công / Sân vườn", 2, "Occupied", null, 1050, "Đỗ Lan Phương")
        };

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