using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using BobaShop.AdminApp.Services;
using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.AdminApp.Forms.Auth
{
    public partial class AdminLoginForm : Form
    {
        private readonly IAdminAuthService _authService;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AdminLoginResult? Result { get; private set; }

        public AdminLoginForm()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            pnlCard.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(AppColors.Divider);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
            };
            btnLogin.Resize += (_, _) => ApplyRoundRegion(btnLogin, 8);
            ApplyRoundRegion(btnLogin, 8);
        }

        // Constructor nhận IAdminAuthService từ Program.cs
        public AdminLoginForm(IAdminAuthService authService) : this()
        {
            _authService = authService;
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            var email = txtEmail.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "Vui lòng nhập đầy đủ email và mật khẩu.";
                if (string.IsNullOrWhiteSpace(email)) txtEmail.Focus();
                else txtPassword.Focus();
                return;
            }

            lblError.Text = string.Empty;
            btnLogin.Enabled = false;
            btnLogin.Text = "Đang đăng nhập...";
            txtEmail.Enabled = false;
            txtPassword.Enabled = false;

            try
            {
                Result = await _authService.LoginAsync(email, password);
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = $"Đăng nhập thất bại: {ex.Message}";
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                    btnLogin.Text = "Đăng nhập";
                    txtEmail.Enabled = true;
                    txtPassword.Enabled = true;
                }
            }
        }

        private void lblForgot_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Vui lòng liên hệ quản trị viên hệ thống Drink Management POS để đặt lại mật khẩu.",
                "Quên mật khẩu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static void ApplyRoundRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0) return;
            int d = radius * 2;
            using var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(control.Width - d, 0, d, d, 270, 90);
            path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
            path.AddArc(0, control.Height - d, d, d, 90, 90);
            path.CloseFigure();
            control.Region = new Region(path);
        }
    }
}
