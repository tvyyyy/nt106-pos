using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using BobaShop.AdminApp.Services;

namespace BobaShop.AdminApp.Forms.Auth
{
    public partial class AdminLoginForm : Form
    {
        private readonly IAdminAuthService _authService;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AdminLoginResult? Result { get; private set; }

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public AdminLoginForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        // Constructor nhận IAdminAuthService từ Program.cs
        public AdminLoginForm(IAdminAuthService authService) : this()
        {
            _authService = authService;
        }

        private void AdminLoginForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        // Ép lại kích thước chuẩn sau khi form load để chống lệch DPI Windows
        private void AdminLoginForm_Load(object sender, EventArgs e)
        {
            this.ClientSize = new Size(820, 720);
            this.CenterToScreen();

            txtEmail.SetBounds(278, 294, 320, 26);
            txtPassword.SetBounds(278, 376, 320, 26);
            btnLogin.SetBounds(205, 505, 410, 58);
            btnClose.SetBounds(768, 12, 40, 40);
        }

        private void AdminLoginForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Nền Gradient xanh rêu đậm mờ ảo
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(this.ClientRectangle,
                Color.FromArgb(46, 61, 31), Color.FromArgb(24, 34, 15), 45f))
            {
                g.FillRectangle(bgBrush, this.ClientRectangle);
            }

            // Đốm sáng mờ ở góc trên bên trái
            using (GraphicsPath lightPath = new GraphicsPath())
            {
                lightPath.AddEllipse(-80, -60, 580, 520);
                using (PathGradientBrush pgb = new PathGradientBrush(lightPath))
                {
                    pgb.CenterColor = Color.FromArgb(95, 118, 72, 34);
                    pgb.SurroundColors = new Color[] { Color.Transparent };
                    g.FillPath(pgb, lightPath);
                }
            }

            // 2. Bóng đổ cho khung kính lớn (500 x 455)
            Rectangle cardRect = new Rectangle(160, 165, 500, 455);
            Rectangle shadowRect = new Rectangle(150, 178, 520, 462);
            using (GraphicsPath shadowPath = GetRoundedRect(shadowRect, 28))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(80, 10, 15, 8)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            // 3. Thẻ kính mờ (Glass Card)
            using (GraphicsPath cardPath = GetRoundedRect(cardRect, 24))
            {
                using (LinearGradientBrush glassBrush = new LinearGradientBrush(cardRect,
                    Color.FromArgb(85, 225, 232, 220), Color.FromArgb(45, 180, 190, 175), 135f))
                {
                    g.FillPath(glassBrush, cardPath);
                }

                // Vệt phản chiếu ánh sáng chéo
                g.SetClip(cardPath);
                Point[] reflectionPoints = {
                    new Point(cardRect.X, cardRect.Y),
                    new Point(cardRect.X + 340, cardRect.Y),
                    new Point(cardRect.X + 130, cardRect.Bottom),
                    new Point(cardRect.X, cardRect.Bottom)
                };
                using (SolidBrush reflectBrush = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
                {
                    g.FillPolygon(reflectBrush, reflectionPoints);
                }
                g.ResetClip();

                // Viền sáng bao quanh thẻ kính
                using (Pen borderPen = new Pen(Color.FromArgb(210, 240, 245, 238), 2.2f))
                {
                    g.DrawPath(borderPen, cardPath);
                }
            }

            // 4. Hình tròn Avatar lớn đè lên cạnh trên thẻ kính (140 x 140)
            Rectangle avatarRect = new Rectangle(340, 95, 140, 140);
            using (SolidBrush avatarBg = new SolidBrush(Color.FromArgb(30, 44, 20)))
            {
                g.FillEllipse(avatarBg, avatarRect);
            }
            using (Pen iconPen = new Pen(Color.White, 2.8f))
            {
                g.DrawEllipse(iconPen, 390, 125, 40, 40);
                GraphicsPath bodyPath = new GraphicsPath();
                bodyPath.AddArc(374, 170, 72, 46, 180, 180);
                bodyPath.CloseFigure();
                g.DrawPath(iconPen, bodyPath);
            }

            // 5. Vẽ khung 2 ô nhập liệu lớn (410 x 56)
            DrawInputBox(g, new Rectangle(205, 278, 410, 56), isPassword: false);
            DrawInputBox(g, new Rectangle(205, 360, 410, 56), isPassword: true);
        }

        private void DrawInputBox(Graphics g, Rectangle rect, bool isPassword)
        {
            Rectangle leftBox = new Rectangle(rect.X, rect.Y, 58, rect.Height);
            Rectangle rightBox = new Rectangle(rect.X + 58, rect.Y, rect.Width - 58, rect.Height);

            using (SolidBrush leftBrush = new SolidBrush(Color.FromArgb(225, 227, 223)))
            using (SolidBrush rightBrush = new SolidBrush(Color.FromArgb(196, 198, 193)))
            using (SolidBrush iconBrush = new SolidBrush(Color.FromArgb(45, 58, 36)))
            {
                g.FillRectangle(leftBrush, leftBox);
                g.FillRectangle(rightBrush, rightBox);

                if (!isPassword)
                {
                    g.FillEllipse(iconBrush, leftBox.X + 20, leftBox.Y + 14, 18, 18);
                    g.FillPie(iconBrush, leftBox.X + 14, leftBox.Y + 31, 30, 24, 180, 180);
                }
                else
                {
                    using (Pen lockPen = new Pen(Color.FromArgb(45, 58, 36), 2.8f))
                    {
                        g.DrawArc(lockPen, leftBox.X + 20, leftBox.Y + 13, 18, 18, 180, 180);
                    }
                    g.FillRectangle(iconBrush, leftBox.X + 18, leftBox.Y + 23, 22, 18);
                    using (SolidBrush keyhole = new SolidBrush(Color.FromArgb(225, 227, 223)))
                    {
                        g.FillEllipse(keyhole, leftBox.X + 26, leftBox.Y + 29, 6, 6);
                    }
                }
            }
        }


        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Email ID")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.FromArgb(25, 35, 18);
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.Text = "Email ID";
                txtEmail.ForeColor = Color.FromArgb(80, 84, 78);
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.FromArgb(25, 35, 18);
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.Text = "Password";
                txtPassword.ForeColor = Color.FromArgb(80, 84, 78);
            }
        }

        // Gọi API đăng nhập qua IAdminAuthService
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Email ID" || string.IsNullOrWhiteSpace(txtEmail.Text) ||
                txtPassword.Text == "Password" || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email ID và Password!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "ĐANG ĐĂNG NHẬP...";

            try
            {
                // Gọi phương thức LoginAsync của IAdminAuthService
                Result = await _authService.LoginAsync(txtEmail.Text.Trim(), txtPassword.Text);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đăng nhập thất bại:\n{ex.Message}", "Lỗi đăng nhập",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "L O G I N";
            }
        }

        private void lblForgot_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Vui lòng liên hệ quản trị viên hệ thống Drink Management POS để đặt lại mật khẩu.",
                "Quên mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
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


