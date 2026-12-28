using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Forms.Auth
{
    public partial class ForgotPasswordForm : Form
    {
        private static readonly Color ErrorColor = Color.FromArgb(255, 162, 144);
        private readonly IAuthService _authService;
        private readonly System.Windows.Forms.Timer _otpCooldownTimer;
        private int _cooldownSeconds;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? ResetEmail { get; private set; }

        public ForgotPasswordForm()
        {
            InitializeComponent();
            _authService = null!;
            _otpCooldownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        }

        public ForgotPasswordForm(IAuthService authService, string? prefillEmail = null) : this()
        {
            _authService = authService;

            Icon = BrandAssets.AppIcon;
            logo.Image = BrandAssets.Logo;
            photo.Image = BrandAssets.LoginPhoto;

            if (!string.IsNullOrWhiteSpace(prefillEmail))
            {
                txtEmail.Text = prefillEmail.Trim();
            }

            AcceptButton = btnResetPassword;

            chkShowPassword.CheckedChanged += (_, _) =>
                txtNewPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            btnSubmit.Click += BtnSendOtp_Click;
            btnResetPassword.Click += BtnResetPassword_Click;

            lnkBackToLogin.LinkClicked += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            _otpCooldownTimer.Tick += (_, _) =>
            {
                _cooldownSeconds--;
                if (_cooldownSeconds <= 0)
                {
                    _otpCooldownTimer.Stop();
                    btnSubmit.Enabled = true;
                    btnSubmit.Text = "Gửi OTP";
                }
                else
                {
                    btnSubmit.Text = $"{_cooldownSeconds}s";
                }
            };
        }

        private void ShowStatus(string message, bool isError)
        {
            lblMessage.ForeColor = isError ? ErrorColor : ShopPalette.Highlight;
            lblMessage.Text = message;
        }

        private async void BtnSendOtp_Click(object? sender, EventArgs e)
        {
            if (_authService is null) return;

            var email = txtEmail.Text.Trim();
            var emailError = Validator.Email(email);
            if (emailError is not null)
            {
                ShowStatus(emailError, true);
                txtEmail.Focus();
                return;
            }

            lblMessage.Text = string.Empty;
            btnSubmit.Enabled = false;
            btnSubmit.Text = "Đang gửi...";

            try
            {
                var result = await _authService.SendPasswordResetCodeAsync(email);
                if (IsDisposed) return;

                if (!result.Success)
                {
                    ShowStatus(result.ErrorMessage ?? "Gửi mã OTP thất bại. Vui lòng thử lại.", true);
                    btnSubmit.Enabled = true;
                    btnSubmit.Text = "Gửi OTP";
                    return;
                }

                ShowStatus("Đã gửi mã OTP tới email của bạn (kiểm tra cả mục Spam).", false);
                txtReset.Focus();

                _cooldownSeconds = 60;
                _otpCooldownTimer.Start();
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    ShowStatus("Không kết nối được máy chủ. Vui lòng thử lại.", true);
                    btnSubmit.Enabled = true;
                    btnSubmit.Text = "Gửi OTP";
                }
            }
        }

        private async void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            if (_authService is null) return;

            var email = txtEmail.Text.Trim();
            var otp = txtReset.Text.Trim();
            var newPassword = txtNewPassword.Text;

            var emailError = Validator.Email(email);
            if (emailError is not null)
            {
                ShowStatus(emailError, true);
                txtEmail.Focus();
                return;
            }

            var otpError = Validator.Required(otp, "mã OTP");
            if (otpError is not null)
            {
                ShowStatus(otpError, true);
                txtReset.Focus();
                return;
            }

            var passError = Validator.Required(newPassword, "mật khẩu mới");
            if (passError is not null)
            {
                ShowStatus(passError, true);
                txtNewPassword.Focus();
                return;
            }

            lblMessage.Text = string.Empty;
            SetBusy(true);

            try
            {
                var result = await _authService.ResetPasswordAsync(email, otp, newPassword);
                if (IsDisposed) return;

                if (!result.Success)
                {
                    ShowStatus(result.ErrorMessage ?? "Mã OTP không hợp lệ hoặc đã hết hạn.", true);
                    return;
                }

                ResetEmail = email;
                MessageBox.Show(this, "Đặt lại mật khẩu thành công! Vui lòng đăng nhập bằng mật khẩu mới.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    ShowStatus("Không kết nối được máy chủ. Vui lòng thử lại.", true);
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
            btnResetPassword.Enabled = !busy;
            btnResetPassword.Text = busy ? "Đang xử lý..." : "Đặt lại mật khẩu";
            txtEmail.Enabled = !busy;
            txtReset.Enabled = !busy;
            txtNewPassword.Enabled = !busy;
            chkShowPassword.Enabled = !busy;
            lnkBackToLogin.Enabled = !busy;
            UseWaitCursor = busy;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _otpCooldownTimer.Stop();
            _otpCooldownTimer.Dispose();
            base.OnFormClosed(e);
        }
    }
}
