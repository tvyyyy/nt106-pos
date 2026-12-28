using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic;

namespace BobaShop.AdminApp.Forms.Reports
{
    public partial class AdminReportsForm : Form
    {
        private static readonly HttpClient SharedHttp = new()
        {
            BaseAddress = new Uri("http://localhost:5227")
        };

        private sealed record DailyRevenueRow(
            DateTime Date,
            int CompletedOrders,
            int CancelledOrders,
            decimal GrossRevenue,
            decimal DiscountAmount,
            decimal NetRevenue);

        private sealed record TopProductRow(
            int Rank,
            string ProductName,
            int QuantitySold,
            decimal Revenue);

        private sealed record RevenueReportResponse(
            decimal TotalNetRevenue,
            int TotalCompletedOrders,
            int TotalCancelledOrders,
            List<DailyRevenueRow> DailyBreakdown,
            List<TopProductRow> TopProducts);

        private readonly string _accessToken;
        private List<DailyRevenueRow> _dailyRows = new();
        private List<TopProductRow> _topProducts = new();
        private bool _suppressRangeEvent = false;

        public AdminReportsForm(string? accessToken = null)
        {
            _accessToken = accessToken ?? string.Empty;
            InitializeComponent();

            cboQuickRange.SelectedIndex = 0; // 7 ngày qua
            ApplyQuickRangeDates(0);

            SetupStyling();
            SetupGrids();
            SetupEvents();
        }

        private void SetupStyling()
        {
            pnlHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(228, 231, 236));
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };

            foreach (var header in new[] { lblChartHeader, lblTopProductsHeader, lblDailyTableHeader })
            {
                header.Paint += (_, e) =>
                {
                    using var pen = new Pen(Color.FromArgb(234, 237, 242));
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
                };
            }

            foreach (var card in new[] { pnlKpiRevenue, pnlKpiOrders, pnlKpiAov, pnlKpiCancel, pnlChartCard, pnlTopProductsCard, pnlDailyTableCard })
            {
                ApplyCardBorder(card, 12);
            }

            ApplyRoundRegion(btnApply, 8);
            ApplyRoundRegion(btnExportCsv, 8);
        }

        private void SetupGrids()
        {
            StyleGrid(dgvTopProducts);
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColRank",
                HeaderText = "#",
                Width = 52,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F, FontStyle.Bold) }
            });
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColName",
                HeaderText = "Tên thức uống",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColQty",
                HeaderText = "Đã bán",
                Width = 96,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColRev",
                HeaderText = "Doanh thu",
                Width = 148,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5F, FontStyle.Bold), ForeColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary }
            });

            StyleGrid(dgvDailyBreakdown);
            dgvDailyBreakdown.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColDate",
                HeaderText = "Ngày",
                Width = 170
            });
            dgvDailyBreakdown.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColDone",
                HeaderText = "Đơn hoàn thành",
                Width = 180,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvDailyBreakdown.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColCancel",
                HeaderText = "Đơn hủy",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(235, 87, 78) }
            });
            dgvDailyBreakdown.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColGross",
                HeaderText = "Tổng tiền hàng",
                Width = 240,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDailyBreakdown.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColDiscount",
                HeaderText = "Giảm giá / Voucher",
                Width = 230,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, ForeColor = Color.FromArgb(217, 119, 6) }
            });
            dgvDailyBreakdown.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColNet",
                HeaderText = "Doanh thu thuần",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10F, FontStyle.Bold), ForeColor = BobaShop.ClientNetworkLogic.Theme.AppColors.Primary }
            });
        }

        private static void StyleGrid(DataGridView dgv)
        {
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 249, 251),
                ForeColor = Color.FromArgb(88, 96, 105),
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.2F, FontStyle.Bold),
                Padding = new Padding(12, 0, 12, 0)
            };
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(28, 32, 36),
                Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.6F),
                SelectionBackColor = Color.FromArgb(241, 235, 228),
                SelectionForeColor = Color.FromArgb(28, 32, 36),
                Padding = new Padding(12, 0, 12, 0)
            };
        }

        private void SetupEvents()
        {
            cboQuickRange.SelectedIndexChanged += async (_, _) =>
            {
                if (_suppressRangeEvent) return;
                if (cboQuickRange.SelectedIndex < 4)
                {
                    ApplyQuickRangeDates(cboQuickRange.SelectedIndex);
                    await LoadReportAsync();
                }
            };

            dtpFrom.ValueChanged += (_, _) =>
            {
                if (_suppressRangeEvent) return;
                _suppressRangeEvent = true;
                cboQuickRange.SelectedIndex = 4; // Tùy chỉnh
                _suppressRangeEvent = false;
            };

            dtpTo.ValueChanged += (_, _) =>
            {
                if (_suppressRangeEvent) return;
                _suppressRangeEvent = true;
                cboQuickRange.SelectedIndex = 4;
                _suppressRangeEvent = false;
            };

            btnApply.Click += async (_, _) => await LoadReportAsync();
            btnExportCsv.Click += (_, _) => ExportCsv();

            picRevenueChart.Paint += PicRevenueChart_Paint;
            picRevenueChart.Resize += (_, _) => picRevenueChart.Invalidate();

            Load += async (_, _) =>
            {
                ApplyRoundRegion(btnApply, 8);
                ApplyRoundRegion(btnExportCsv, 8);
                await LoadReportAsync();
            };
        }

        private void ApplyQuickRangeDates(int index)
        {
            _suppressRangeEvent = true;
            var today = DateTime.Today;
            switch (index)
            {
                case 0: // 7 ngày qua
                    dtpFrom.Value = today.AddDays(-6);
                    dtpTo.Value = today;
                    break;
                case 1: // Hôm nay
                    dtpFrom.Value = today;
                    dtpTo.Value = today;
                    break;
                case 2: // 30 ngày qua
                    dtpFrom.Value = today.AddDays(-29);
                    dtpTo.Value = today;
                    break;
                case 3: // Tháng này
                    dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
                    dtpTo.Value = today;
                    break;
            }
            _suppressRangeEvent = false;
        }

        private async Task LoadReportAsync()
        {
            var from = dtpFrom.Value.Date;
            var to = dtpTo.Value.Date;
            if (from > to)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Khoảng ngày không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnApply.Enabled = false;
            try
            {
                string url = $"/api/manager/reports/revenue?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}";
                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                AttachAuthHeader(req);
                using var res = await SharedHttp.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    var body = await res.Content.ReadAsStringAsync();
                    var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var report = JsonSerializer.Deserialize<RevenueReportResponse>(body, opts);
                    if (report is not null)
                    {
                        BindReportData(report);
                        return;
                    }
                }
            }
            catch
            {
                // Fallback sang dữ liệu mô phỏng sát theo khoảng ngày được chọn khi chưa bật Backend
            }
            finally
            {
                btnApply.Enabled = true;
            }

            BindReportData(BuildMockReport(from, to));
        }

        private void BindReportData(RevenueReportResponse report)
        {
            _dailyRows = report.DailyBreakdown.OrderBy(x => x.Date).ToList();
            _topProducts = report.TopProducts.OrderBy(x => x.Rank).ToList();

            decimal net = report.TotalNetRevenue;
            int done = report.TotalCompletedOrders;
            int cancel = report.TotalCancelledOrders;
            int totalAll = done + cancel;
            decimal aov = done > 0 ? Math.Round(net / done, 0) : 0;
            double cancelRate = totalAll > 0 ? (double)cancel * 100.0 / totalAll : 0;

            lblRevValue.Text = FormatVnd(net);
            lblOrdValue.Text = $"{done:N0} đơn";
            lblAovValue.Text = FormatVnd(aov);
            lblCanValue.Text = $"{cancel:N0} đơn ({cancelRate:0.0}%)";

            dgvTopProducts.Rows.Clear();
            foreach (var p in _topProducts)
            {
                dgvTopProducts.Rows.Add(p.Rank, p.ProductName, $"{p.QuantitySold:N0} ly", FormatVnd(p.Revenue));
            }

            dgvDailyBreakdown.Rows.Clear();
            foreach (var d in _dailyRows.OrderByDescending(x => x.Date))
            {
                dgvDailyBreakdown.Rows.Add(
                    d.Date.ToString("dd/MM/yyyy"),
                    d.CompletedOrders,
                    d.CancelledOrders,
                    FormatVnd(d.GrossRevenue),
                    d.DiscountAmount > 0 ? $"-{FormatVnd(d.DiscountAmount)}" : "0 đ",
                    FormatVnd(d.NetRevenue));
            }

            picRevenueChart.Invalidate();
        }

        private void PicRevenueChart_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int w = picRevenueChart.ClientSize.Width;
            int h = picRevenueChart.ClientSize.Height;
            if (w < 120 || h < 120) return;

            if (_dailyRows.Count == 0)
            {
                using var emptyFont = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10.5F);
                using var emptyBrush = new SolidBrush(Color.FromArgb(130, 138, 148));
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Không có dữ liệu doanh thu trong khoảng thời gian đã chọn.", emptyFont, emptyBrush, new RectangleF(0, 0, w, h), sf);
                return;
            }

            // Hiển thị tối đa 14 cột gần nhất để chữ trên trục X luôn rõ ràng
            var series = _dailyRows.Count > 14 ? _dailyRows.Skip(_dailyRows.Count - 14).ToList() : _dailyRows;

            int padLeft = 88;
            int padRight = 28;
            int padTop = 30;
            int padBottom = 46;

            int plotW = w - padLeft - padRight;
            int plotH = h - padTop - padBottom;
            if (plotW <= 20 || plotH <= 20) return;

            decimal maxVal = Math.Max(100_000m, series.Max(x => x.NetRevenue));
            // Làm tròn trần trục Y đẹp mắt
            decimal stepUnit = maxVal <= 1_000_000m ? 250_000m : maxVal <= 5_000_000m ? 1_000_000m : 2_000_000m;
            decimal yMax = Math.Ceiling(maxVal / stepUnit) * stepUnit;

            using var gridPen = new Pen(Color.FromArgb(236, 239, 244), 1f);
            using var axisFont = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.5F);
            using var axisBrush = new SolidBrush(Color.FromArgb(115, 123, 133));

            int gridLines = 4;
            for (int i = 0; i <= gridLines; i++)
            {
                float y = padTop + plotH - (plotH * i / (float)gridLines);
                g.DrawLine(gridPen, padLeft, y, padLeft + plotW, y);

                decimal tickVal = yMax * i / gridLines;
                string label = tickVal >= 1_000_000m ? $"{tickVal / 1_000_000m:0.#}tr" : $"{tickVal / 1_000m:0}k";
                var sz = g.MeasureString(label, axisFont);
                g.DrawString(label, axisFont, axisBrush, padLeft - sz.Width - 10, y - sz.Height / 2f);
            }

            int count = series.Count;
            float slotW = plotW / (float)count;
            float barW = Math.Clamp(slotW * 0.52f, 18f, 54f);

            using var barBrush = new SolidBrush(BobaShop.ClientNetworkLogic.Theme.AppColors.Primary);
            using var valFont = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(8.2F, FontStyle.Bold);
            using var valBrush = new SolidBrush(BobaShop.ClientNetworkLogic.Theme.AppColors.Primary);

            for (int i = 0; i < count; i++)
            {
                var item = series[i];
                float ratio = (float)(item.NetRevenue / yMax);
                float barH = Math.Max(4f, plotH * ratio);
                float cx = padLeft + slotW * i + slotW / 2f;
                float bx = cx - barW / 2f;
                float by = padTop + plotH - barH;

                var barRect = new RectangleF(bx, by, barW, barH);
                using var path = CreateTopRoundRect(barRect, 6f);
                g.FillPath(barBrush, path);

                // Nhãn giá trị trên đỉnh cột
                string valLabel = item.NetRevenue >= 1_000_000m
                    ? $"{item.NetRevenue / 1_000_000m:0.##}tr"
                    : $"{item.NetRevenue / 1_000m:0}k";
                var vSz = g.MeasureString(valLabel, valFont);
                g.DrawString(valLabel, valFont, valBrush, cx - vSz.Width / 2f, by - vSz.Height - 3);

                // Nhãn ngày dưới trục X
                string dateLabel = item.Date.ToString("dd/MM");
                var dSz = g.MeasureString(dateLabel, axisFont);
                g.DrawString(dateLabel, axisFont, axisBrush, cx - dSz.Width / 2f, padTop + plotH + 10);
            }
        }

        private void ExportCsv()
        {
            if (_dailyRows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất file CSV.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"BaoCaoDoanhThu_{dtpFrom.Value:yyyyMMdd}_{dtpTo.Value:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine("Ngay,DonHoanThanh,DonHuy,TongTienHang,GiamGia,DoanhThuThuan");
            foreach (var r in _dailyRows)
            {
                sb.AppendLine($"{r.Date:yyyy-MM-dd},{r.CompletedOrders},{r.CancelledOrders},{r.GrossRevenue},{r.DiscountAmount},{r.NetRevenue}");
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show($"Đã xuất báo cáo thành công tới:\n{sfd.FileName}", "Xuất CSV hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static RevenueReportResponse BuildMockReport(DateTime from, DateTime to)
        {
            var days = new List<DailyRevenueRow>();
            int totalDays = (to - from).Days + 1;
            for (int i = 0; i < totalDays; i++)
            {
                var d = from.AddDays(i);
                int seed = d.DayOfYear + d.Day * 7;
                int done = 24 + (seed % 22);
                int cancel = seed % 4;
                decimal gross = done * 48_000m + (seed % 5) * 35_000m;
                decimal discount = (seed % 3) * 45_000m;
                days.Add(new DailyRevenueRow(d, done, cancel, gross, discount, gross - discount));
            }

            var top = new List<TopProductRow>
            {
                new(1, "Trà Sữa Trân Châu Đường Đen", 142, 6_390_000m),
                new(2, "Matcha Latte Kem Cheese", 118, 6_490_000m),
                new(3, "Trà Đào Cam Sả", 96, 4_032_000m),
                new(4, "Ô Long Nhài Sữa Tươi", 84, 3_696_000m),
                new(5, "Hồng Trà Sữa Khoai Môn", 71, 3_266_000m),
                new(6, "Trà Vải Hoa Hồng", 59, 2_596_000m)
            };

            return new RevenueReportResponse(
                days.Sum(x => x.NetRevenue),
                days.Sum(x => x.CompletedOrders),
                days.Sum(x => x.CancelledOrders),
                days,
                top);
        }

        private static string FormatVnd(decimal amount) =>
            string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đ", amount);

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

        private static GraphicsPath CreateTopRoundRect(RectangleF bounds, float radius)
        {
            float d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddLine(bounds.Right, bounds.Bottom, bounds.X, bounds.Bottom);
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