namespace BobaShop.CustomerApp.Forms.Auth
{
    partial class ForgotPasswordForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForgotPasswordForm));
            label1 = new Label();
            lightGlassPanel1 = new BobaShop.CustomerApp.Controls.LightGlassPanel();
            imageSlideshow1 = new BobaShop.ClientNetworkLogic.Controls.ImageSlideshow();
            btnResetPassword = new BobaShop.CustomerApp.Controls.RoundedButton();
            txtReset = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            txtNewPassword = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            lnkBackToLogin = new LinkLabel();
            txtOtp = new BobaShop.CustomerApp.Controls.RoundedButton();
            label2 = new Label();
            btnSubmit = new BobaShop.CustomerApp.Controls.RoundedButton();
            txtEmail = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            lblMessage = new Label();
            lightGlassPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(15F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(222, 36);
            label1.Name = "label1";
            label1.Size = new Size(293, 41);
            label1.TabIndex = 0;
            label1.Text = "FORGOT PASSWORK";
            // 
            // lightGlassPanel1
            // 
            lightGlassPanel1.BackColor = Color.Transparent;
            lightGlassPanel1.BorderColor = Color.FromArgb(130, 255, 255, 255);
            lightGlassPanel1.Controls.Add(imageSlideshow1);
            lightGlassPanel1.Controls.Add(btnResetPassword);
            lightGlassPanel1.Controls.Add(txtReset);
            lightGlassPanel1.Controls.Add(txtNewPassword);
            lightGlassPanel1.Controls.Add(label1);
            lightGlassPanel1.Controls.Add(lnkBackToLogin);
            lightGlassPanel1.Controls.Add(txtOtp);
            lightGlassPanel1.Controls.Add(label2);
            lightGlassPanel1.Controls.Add(btnSubmit);
            lightGlassPanel1.Controls.Add(txtEmail);
            lightGlassPanel1.GlassColor = Color.White;
            lightGlassPanel1.Location = new Point(254, 64);
            lightGlassPanel1.Name = "lightGlassPanel1";
            lightGlassPanel1.Opacity = 45;
            lightGlassPanel1.Size = new Size(693, 516);
            lightGlassPanel1.TabIndex = 1;
            lightGlassPanel1.Paint += lightGlassPanel1_Paint;
            // 
            // imageSlideshow1
            // 
            imageSlideshow1.Location = new Point(631, 362);
            imageSlideshow1.Name = "imageSlideshow1";
            imageSlideshow1.Size = new Size(8, 8);
            imageSlideshow1.TabIndex = 11;
            imageSlideshow1.Text = "imageSlideshow1";
            // 
            // btnResetPassword
            // 
            btnResetPassword.BackColor = Color.White;
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.ForeColor = Color.FromArgb(25, 35, 40);
            btnResetPassword.Location = new Point(143, 378);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(388, 49);
            btnResetPassword.TabIndex = 10;
            btnResetPassword.Text = "ĐẶT LẠI MẬT KHẨU";
            btnResetPassword.UseVisualStyleBackColor = false;
            // 
            // txtReset
            // 
            txtReset.BackColor = Color.FromArgb(52, 63, 68);
            txtReset.BorderColor = Color.FromArgb(140, 255, 255, 255);
            txtReset.FillColor = Color.FromArgb(52, 63, 68);
            txtReset.Location = new Point(52, 191);
            txtReset.Name = "txtReset";
            txtReset.Padding = new Padding(16, 9, 16, 9);
            txtReset.PlaceholderText = "Nhập OTP";
            txtReset.Size = new Size(422, 57);
            txtReset.TabIndex = 9;
            txtReset.UseSystemPasswordChar = false;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.FromArgb(52, 63, 68);
            txtNewPassword.BorderColor = Color.FromArgb(140, 255, 255, 255);
            txtNewPassword.FillColor = Color.FromArgb(52, 63, 68);
            txtNewPassword.Location = new Point(52, 278);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Padding = new Padding(16, 9, 16, 9);
            txtNewPassword.PlaceholderText = "Mật khẩu mới";
            txtNewPassword.Size = new Size(422, 57);
            txtNewPassword.TabIndex = 8;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lnkBackToLogin
            // 
            lnkBackToLogin.AutoSize = true;
            lnkBackToLogin.BackColor = Color.Transparent;
            lnkBackToLogin.LinkColor = Color.Black;
            lnkBackToLogin.Location = new Point(277, 473);
            lnkBackToLogin.Name = "lnkBackToLogin";
            lnkBackToLogin.Size = new Size(169, 25);
            lnkBackToLogin.TabIndex = 6;
            lnkBackToLogin.TabStop = true;
            lnkBackToLogin.Text = "Quay lại Đăng nhập";
            // 
            // txtOtp
            // 
            txtOtp.BackColor = Color.White;
            txtOtp.FlatAppearance.BorderSize = 0;
            txtOtp.FlatStyle = FlatStyle.Flat;
            txtOtp.ForeColor = Color.FromArgb(25, 35, 40);
            txtOtp.Location = new Point(502, 191);
            txtOtp.Name = "txtOtp";
            txtOtp.Size = new Size(146, 60);
            txtOtp.TabIndex = 7;
            txtOtp.Text = "Gửi OTP";
            txtOtp.UseVisualStyleBackColor = false;
            txtOtp.Click += txtOtp_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(12F);
            label2.ForeColor = Color.Gainsboro;
            label2.Location = new Point(52, 89);
            label2.Name = "label2";
            label2.Size = new Size(0, 32);
            label2.TabIndex = 2;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.White;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.ForeColor = Color.FromArgb(25, 35, 40);
            btnSubmit.Location = new Point(502, 102);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(146, 57);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "GỬI YÊU CẦU";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(52, 63, 68);
            txtEmail.BorderColor = Color.FromArgb(140, 255, 255, 255);
            txtEmail.FillColor = Color.FromArgb(52, 63, 68);
            txtEmail.Location = new Point(52, 102);
            txtEmail.Name = "txtEmail";
            txtEmail.Padding = new Padding(16, 9, 16, 9);
            txtEmail.PlaceholderText = "Nhập email để nhận mã OTP";
            txtEmail.Size = new Size(422, 57);
            txtEmail.TabIndex = 3;
            txtEmail.UseSystemPasswordChar = false;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.BackColor = Color.Transparent;
            lblMessage.ForeColor = Color.Salmon;
            lblMessage.Location = new Point(57, 263);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 25);
            lblMessage.TabIndex = 4;
            // 
            // ForgotPasswordForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1193, 633);
            Controls.Add(lblMessage);
            Controls.Add(lightGlassPanel1);
            Name = "ForgotPasswordForm";
            Text = "ForgotPasswordForm";
            lightGlassPanel1.ResumeLayout(false);
            lightGlassPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Controls.LightGlassPanel lightGlassPanel1;
        private Label label2;
        private Controls.RoundedTextBox txtEmail;
        private Label lblMessage;
        private Controls.RoundedButton btnSubmit;
        private LinkLabel lnkBackToLogin;
        private Controls.RoundedButton txtOtp;
        private Controls.RoundedTextBox txtReset;
        private Controls.RoundedTextBox txtNewPassword;
        private Controls.RoundedButton btnResetPassword;
        private ClientNetworkLogic.Controls.ImageSlideshow imageSlideshow1;
    }
}