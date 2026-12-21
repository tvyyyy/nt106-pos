using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BobaShop.AdminApp
{
    public partial class OrdersForm : Form
    {
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public OrdersForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            dgvOrders.Rows.Clear();
            dgvOrders.Rows.Add(false, "#1047", "25/10/2025 14:32", "95.000đ", "Đang pha chế", "Hủy đơn");
            dgvOrders.Rows.Add(false, "#1046", "24/10/2025 18:20", "72.000đ", "Đang giao", "-");
            dgvOrders.Rows.Add(false, "#1045", "23/10/2025 20:15", "110.000đ", "Đã giao", "-");
            dgvOrders.Rows.Add(false, "#1044", "22/10/2025 16:40", "65.000đ", "Đang pha chế", "Hủy đơn");
            dgvOrders.Rows.Add(false, "#1043", "21/10/2025 19:10", "85.000đ", "Đã hủy", "-");
            dgvOrders.ClearSelection();
        }

        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void pnlBanner_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush brush = new LinearGradientBrush(pnlBanner.ClientRectangle,
                Color.FromArgb(72, 102, 42), Color.FromArgb(124, 153, 76), 15f))
            {
                g.FillRectangle(brush, pnlBanner.ClientRectangle);
            }

            Rectangle paperRect = new Rectangle((pnlBanner.Width - 380) / 2, 18, 380, 148);
            using (GraphicsPath path = GetRoundedRect(paperRect, 18))
            using (SolidBrush paperBrush = new SolidBrush(Color.FromArgb(247, 238, 219)))
            using (Pen borderPen = new Pen(Color.FromArgb(216, 199, 168), 2) { DashStyle = DashStyle.Dash })
            {
                g.FillPath(paperBrush, path);
                g.DrawPath(borderPen, path);
            }

            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (Font titleFont = new Font(BobaShop.ClientNetworkLogic.Theme.AppFonts.Brand.FontFamily, 22, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(54, 83, 20)))
            {
                g.DrawString("Đơn hàng\ncủa tôi", titleFont, textBrush, new Rectangle(paperRect.X, paperRect.Y + 5, paperRect.Width, 105), sf);
            }

            using (Font subFont = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(10, FontStyle.Italic | FontStyle.Bold))
            using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(41, 56, 24)))
            {
                g.DrawString("Theo dõi đơn hàng - Nhận ngay niềm vui!", subFont, subBrush, new Rectangle(paperRect.X, paperRect.Y + 112, paperRect.Width, 30), sf);
            }
        }

        private void dgvOrders_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == 4 && e.Value != null)
            {
                e.PaintBackground(e.CellBounds, true);
                string status = e.Value.ToString();

                Color bgColor = Color.LightGray;
                Color textColor = Color.Black;
                string icon = "";

                switch (status)
                {
                    case "Đang pha chế":
                        bgColor = Color.FromArgb(252, 224, 166);
                        textColor = Color.FromArgb(124, 74, 3);
                        icon = "🕒 ";
                        break;
                    case "Đang giao":
                        bgColor = Color.FromArgb(203, 229, 250);
                        textColor = Color.FromArgb(22, 82, 130);
                        icon = "🛵 ";
                        break;
                    case "Đã giao":
                        bgColor = Color.FromArgb(207, 232, 185);
                        textColor = Color.FromArgb(39, 89, 20);
                        icon = "✔ ";
                        break;
                    case "Đã hủy":
                        bgColor = Color.FromArgb(249, 198, 198);
                        textColor = Color.FromArgb(143, 29, 30);
                        icon = "✖ ";
                        break;
                }

                Rectangle pillRect = new Rectangle(e.CellBounds.X + 25, e.CellBounds.Y + 10, e.CellBounds.Width - 50, e.CellBounds.Height - 20);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = GetRoundedRect(pillRect, 16))
                using (SolidBrush brush = new SolidBrush(bgColor))
                using (SolidBrush txtBrush = new SolidBrush(textColor))
                using (Font font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5f, FontStyle.Bold))
                {
                    e.Graphics.FillPath(brush, path);
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString(icon + status, font, txtBrush, pillRect, sf);
                }
                e.Handled = true;
            }

            if (e.ColumnIndex == 5 && e.Value != null && e.Value.ToString() == "Hủy đơn")
            {
                e.PaintBackground(e.CellBounds, true);
                Rectangle btnRect = new Rectangle(e.CellBounds.X + 28, e.CellBounds.Y + 10, e.CellBounds.Width - 56, e.CellBounds.Height - 20);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath path = GetRoundedRect(btnRect, 16))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(201, 48, 44)))
                using (SolidBrush txtBrush = new SolidBrush(Color.White))
                using (Font font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(9.5f, FontStyle.Bold))
                {
                    e.Graphics.FillPath(brush, path);
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString("✕  Hủy đơn", font, txtBrush, btnRect, sf);
                }
                e.Handled = true;
            }
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 5)
            {
                string action = dgvOrders.Rows[e.RowIndex].Cells[5].Value?.ToString();
                if (action == "Hủy đơn")
                {
                    string maDon = dgvOrders.Rows[e.RowIndex].Cells[1].Value?.ToString();
                    DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn hủy đơn hàng {maDon} không?",
                        "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        dgvOrders.Rows[e.RowIndex].Cells[4].Value = "Đã hủy";
                        dgvOrders.Rows[e.RowIndex].Cells[5].Value = "-";
                        lblNotify.Text = $"🔔  Đơn hàng {maDon} đã được hủy thành công!";
                        dgvOrders.InvalidateRow(e.RowIndex);
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadSampleData();
            lblNotify.Text = "🔔  Dữ liệu đơn hàng đã được làm mới lúc " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void pnlNotify_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, pnlNotify.Width - 1, pnlNotify.Height - 1);
            using (GraphicsPath path = GetRoundedRect(rect, 22))
            using (Pen pen = new Pen(Color.FromArgb(213, 200, 176), 1.5f))
            {
                pnlNotify.Region = new Region(path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void DrawRoundedButton(Button btn, PaintEventArgs e, Color bgColor, Color borderColor)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
            using (GraphicsPath path = GetRoundedRect(rect, 24))
            using (SolidBrush brush = new SolidBrush(bgColor))
            using (Pen pen = new Pen(borderColor, 1.5f))
            using (SolidBrush textBrush = new SolidBrush(btn.ForeColor))
            {
                btn.Region = new Region(path);
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);

                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(btn.Text, btn.Font, textBrush, rect, sf);
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}