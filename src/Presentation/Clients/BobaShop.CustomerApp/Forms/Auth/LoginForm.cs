using System;
using System.ComponentModel;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms.Auth
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LoginResult? Result { get; private set; }

        // Constructor mặc định bắt buộc giữ lại để Visual Studio Designer mở được giao diện kéo thả
        public LoginForm()
        {
            InitializeComponent();
            _authService = null!;
        }

        // Constructor chính nhận IAuthService từ Program.cs
        public LoginForm(IAuthService authService) : this()
        {
            _authService = authService;

            Icon = BrandAssets.AppIcon;
            logo.Image = BrandAssets.Logo;
            photo.Image = BrandAssets.LoginPhoto;
            AcceptButton = btnLogin;
            try
            {
                if (RememberedLogin.Read() is { } saved)
                {
                    txtEmail.Text = saved.Email;
                    txtPassword.Text = saved.Password;
                    chkRemember.Checked = true;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                System.Security.Cryptography.CryptographicException or System.Text.Json.JsonException)
            {
                lblError.Text = "Không đọc được mật khẩu đã lưu. Hãy đăng nhập lại.";
            }
            chkRemember.CheckedChanged += (_, _) =>
            {
                if (!chkRemember.Checked) UpdateSavedLogin(null);
            };
            chkShowPassword.CheckedChanged += (_, _) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            btnLogin.Click += BtnLogin_Click;
            lnkRegister.LinkClicked += LnkRegister_LinkClicked;
            lnkForgotPassword.LinkClicked += LnkForgotPassword_LinkClicked;
        }

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            var email = txtEmail.Text.Trim();
            var password = txtPassword.Text;

            var emailError = Validator.Email(email);
            if (emailError is not null)
            {
                lblError.Text = emailError;
                txtEmail.Focus();
                return;
            }

            var passwordError = Validator.Required(password, "mật khẩu");
            if (passwordError is not null)
            {
                lblError.Text = passwordError;
                txtPassword.Focus();
                return;
            }

            lblError.Text = string.Empty;
            SetBusy(true);

            try
            {
                var result = await _authService.LoginAsync(email, password);
                if (IsDisposed) return;

                if (!result.Success)
                {
                    lblError.Text = result.ErrorMessage ?? "Đăng nhập thất bại. Vui lòng thử lại.";
                    txtPassword.Focus();
                    return;
                }

                if (chkRemember.Checked) UpdateSavedLogin(new RememberedLogin(email, password));
                Result = result;
                Close();
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    lblError.Text = "Không kết nối được máy chủ. Vui lòng thử lại.";
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    SetBusy(false);
                }
            }
        }

        private void LnkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            using var registerForm = new RegisterForm(_authService);
            if (ShowAuthDialog(registerForm) == DialogResult.OK && registerForm.RegisteredEmail is { } email)
            {
                PrefillEmail(email);
            }
        }

        private void LnkForgotPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            using var forgotForm = new ForgotPasswordForm(_authService, txtEmail.Text.Trim());
            if (ShowAuthDialog(forgotForm) == DialogResult.OK && forgotForm.ResetEmail is { } email)
            {
                PrefillEmail(email);
            }
        }

        private DialogResult ShowAuthDialog(Form dialog)
        {
            Hide();
            try
            {
                return dialog.ShowDialog();
            }
            finally
            {
                Show();
            }
        }

        private void PrefillEmail(string email)
        {
            chkRemember.Checked = false;
            txtEmail.Text = email;
            txtPassword.Text = string.Empty;
            lblError.Text = string.Empty;
            txtPassword.Focus();
        }

        private void SetBusy(bool busy)
        {
            btnLogin.Enabled = !busy;
            btnLogin.Text = busy ? "Đang đăng nhập..." : "Đăng nhập";
            txtEmail.Enabled = !busy;
            txtPassword.Enabled = !busy;
            chkShowPassword.Enabled = !busy;
            chkRemember.Enabled = !busy;
            lnkForgotPassword.Enabled = !busy;
            lnkRegister.Enabled = !busy;
            UseWaitCursor = busy;
        }

        private void UpdateSavedLogin(RememberedLogin? login)
        {
            try
            {
                if (login is null) RememberedLogin.Clear();
                else login.Save();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                System.Security.Cryptography.CryptographicException)
            {
                MessageBox.Show(this, login is null ? "Không xóa được mật khẩu đã lưu." :
                    "Không lưu được mật khẩu trên máy này.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
