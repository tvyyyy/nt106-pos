using System;
using System.ComponentModel;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms.Auth
{
    public partial class RegisterForm : Form
    {
        private readonly IAuthService _authService;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? RegisteredEmail { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
            _authService = null!;
        }

        public RegisterForm(IAuthService authService) : this()
        {
            _authService = authService;

            Icon = BrandAssets.AppIcon;
            logo.Image = BrandAssets.Logo;
            photo.Image = BrandAssets.LoginPhoto;
            AcceptButton = btnRegister;

            chkShowPassword.CheckedChanged += (_, _) =>
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            lnkLogin.LinkClicked += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
        }

        private void RegisterForm_Load(object? sender, EventArgs e) { }

        private async void btnRegister_Click(object? sender, EventArgs e)
        {
            if (_authService is null) return;

            var username = txtUsername.Text.Trim();
            var email = txtEmail.Text.Trim();
            var phone = txtPhone.Text.Trim();
            var password = txtPassword.Text;

            var usernameError = Validator.Required(username, "họ và tên");
            if (usernameError is not null)
            {
                lblError.Text = usernameError;
                txtUsername.Focus();
                return;
            }

            var emailError = Validator.Email(email);
            if (emailError is not null)
            {
                lblError.Text = emailError;
                txtEmail.Focus();
                return;
            }

            var phoneError = Validator.Required(phone, "số điện thoại");
            if (phoneError is not null)
            {
                lblError.Text = phoneError;
                txtPhone.Focus();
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
                // Đúng thứ tự của IAuthService: (fullName, email, phone, password)
                var result = await _authService.RegisterAsync(username, email, phone, password);
                if (IsDisposed) return;

                if (!result.Success)
                {
                    lblError.Text = result.ErrorMessage ?? "Đăng ký thất bại. Vui lòng thử lại.";
                    return;
                }

                RegisteredEmail = email;
                MessageBox.Show(this, "Đăng ký tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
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

        private void SetBusy(bool busy)
        {
            btnRegister.Enabled = !busy;
            btnRegister.Text = busy ? "Đang đăng ký..." : "Đăng ký";
            txtEmail.Enabled = !busy;
            txtUsername.Enabled = !busy;
            txtPhone.Enabled = !busy;
            txtPassword.Enabled = !busy;
            chkShowPassword.Enabled = !busy;
            lnkLogin.Enabled = !busy;
            UseWaitCursor = busy;
        }
    }
}
