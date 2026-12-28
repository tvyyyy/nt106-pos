using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.AdminApp.Forms.Auth
{
    partial class AdminLoginForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            lblBrand = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkRemember = new CheckBox();
            lblForgot = new Label();
            lblError = new Label();
            btnLogin = new Button();
            pnlCard.SuspendLayout();
            SuspendLayout();

            // pnlCard
            pnlCard.BackColor = AppColors.Surface;
            pnlCard.Controls.Add(lblBrand);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(txtEmail);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(chkRemember);
            pnlCard.Controls.Add(lblForgot);
            pnlCard.Controls.Add(lblError);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Location = new Point(40, 36);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(420, 496);
            pnlCard.TabIndex = 0;

            // lblBrand
            lblBrand.AutoSize = false;
            lblBrand.Font = AppFonts.Wordmark;
            lblBrand.ForeColor = AppColors.Primary;
            lblBrand.Location = new Point(36, 32);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(348, 32);
            lblBrand.Text = "Drink Management POS";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;

            // lblTitle
            lblTitle.AutoSize = false;
            lblTitle.Font = AppFonts.Title;
            lblTitle.ForeColor = AppColors.TextPrimary;
            lblTitle.Location = new Point(36, 68);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(348, 44);
            lblTitle.Text = "Đăng nhập quản trị";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // lblSubtitle
            lblSubtitle.AutoSize = false;
            lblSubtitle.Font = AppFonts.Body;
            lblSubtitle.ForeColor = AppColors.TextSecondary;
            lblSubtitle.Location = new Point(36, 112);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(348, 28);
            lblSubtitle.Text = "Sử dụng tài khoản quản lý để truy cập hệ thống.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;

            // lblEmail
            lblEmail.AutoSize = false;
            lblEmail.Font = AppFonts.BodyBold;
            lblEmail.ForeColor = AppColors.TextPrimary;
            lblEmail.Location = new Point(36, 158);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(348, 24);
            lblEmail.Text = "Email";

            // txtEmail
            txtEmail.BackColor = AppColors.Surface;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = AppFonts.Body;
            txtEmail.ForeColor = AppColors.TextPrimary;
            txtEmail.Location = new Point(36, 184);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "admin@example.com";
            txtEmail.Size = new Size(348, 32);
            txtEmail.TabIndex = 0;

            // lblPassword
            lblPassword.AutoSize = false;
            lblPassword.Font = AppFonts.BodyBold;
            lblPassword.ForeColor = AppColors.TextPrimary;
            lblPassword.Location = new Point(36, 232);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(348, 24);
            lblPassword.Text = "Mật khẩu";

            // txtPassword
            txtPassword.BackColor = AppColors.Surface;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = AppFonts.Body;
            txtPassword.ForeColor = AppColors.TextPrimary;
            txtPassword.Location = new Point(36, 258);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Nhập mật khẩu";
            txtPassword.Size = new Size(348, 32);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;

            // chkRemember
            chkRemember.AutoSize = true;
            chkRemember.Checked = true;
            chkRemember.CheckState = CheckState.Checked;
            chkRemember.Cursor = Cursors.Hand;
            chkRemember.Font = AppFonts.Body;
            chkRemember.ForeColor = AppColors.TextPrimary;
            chkRemember.Location = new Point(36, 308);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(160, 26);
            chkRemember.TabIndex = 2;
            chkRemember.Text = "Ghi nhớ đăng nhập";

            // lblForgot
            lblForgot.AutoSize = false;
            lblForgot.Cursor = Cursors.Hand;
            lblForgot.Font = AppFonts.Body;
            lblForgot.ForeColor = AppColors.Primary;
            lblForgot.Location = new Point(236, 308);
            lblForgot.Name = "lblForgot";
            lblForgot.Size = new Size(148, 26);
            lblForgot.TabIndex = 3;
            lblForgot.Text = "Quên mật khẩu?";
            lblForgot.TextAlign = ContentAlignment.MiddleRight;
            lblForgot.Click += lblForgot_Click;

            // lblError
            lblError.AutoSize = false;
            lblError.Font = AppFonts.Caption;
            lblError.ForeColor = AppColors.Error;
            lblError.Location = new Point(36, 344);
            lblError.Name = "lblError";
            lblError.Size = new Size(348, 44);
            lblError.TextAlign = ContentAlignment.MiddleLeft;

            // btnLogin
            btnLogin.BackColor = AppColors.Primary;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = AppColors.PrimaryDark;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(149, 101, 74);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = AppFonts.Button;
            btnLogin.ForeColor = AppColors.OnPrimary;
            btnLogin.Location = new Point(36, 404);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(348, 48);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            // AdminLoginForm
            AutoScaleMode = AutoScaleMode.None;
            BackColor = AppColors.Background;
            ClientSize = new Size(500, 568);
            Controls.Add(pnlCard);
            ForeColor = AppColors.TextPrimary;
            Font = AppFonts.Body;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập quản trị · Drink Management POS";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlCard = null!;
        private Label lblBrand = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkRemember = null!;
        private Label lblForgot = null!;
        private Label lblError = null!;
        private Button btnLogin = null!;
    }
}
