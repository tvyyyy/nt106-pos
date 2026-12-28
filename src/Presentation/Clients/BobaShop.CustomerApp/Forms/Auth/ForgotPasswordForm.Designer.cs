using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.CustomerApp.Forms.Auth
{
    partial class ForgotPasswordForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layout = new TableLayoutPanel();
            brand = new TableLayoutPanel();
            logo = new PictureBox();
            nameLabel = new Label();
            photo = new PictureBox();
            content = new TableLayoutPanel();
            fields = new TableLayoutPanel();
            title = new Label();
            subtitle = new Label();
            emailLabel = new Label();
            emailRow = new TableLayoutPanel();
            txtEmail = new AntdUI.Input();
            btnSubmit = new AntdUI.Button();
            otpLabel = new Label();
            txtReset = new AntdUI.Input();
            passwordLabel = new Label();
            txtNewPassword = new AntdUI.Input();
            chkShowPassword = new AntdUI.Checkbox();
            lblMessage = new Label();
            btnResetPassword = new AntdUI.Button();
            lnkBackToLogin = new LinkLabel();
            SuspendLayout();

            layout.Name = "layout";
            layout.Dock = DockStyle.Fill;
            layout.Margin = Padding.Empty;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.Controls.Add(brand, 0, 0);
            layout.Controls.Add(content, 1, 0);

            brand.Name = "brand";
            brand.Dock = DockStyle.Fill;
            brand.Margin = Padding.Empty;
            brand.BackColor = PosTheme.Surface;
            brand.ColumnCount = 1;
            brand.RowCount = 3;
            brand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            brand.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            brand.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            brand.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            brand.Controls.Add(logo, 0, 0);
            brand.Controls.Add(nameLabel, 0, 1);
            brand.Controls.Add(photo, 0, 2);

            logo.Name = "logo";
            logo.Dock = DockStyle.Fill;
            logo.Margin = new Padding(0, 16, 0, 0);
            logo.SizeMode = PictureBoxSizeMode.Zoom;

            nameLabel.Name = "nameLabel";
            nameLabel.Dock = DockStyle.Fill;
            nameLabel.Margin = Padding.Empty;
            nameLabel.Text = "Drink Management\r\nPOS";
            nameLabel.Font = AppFonts.LoginBrand;
            nameLabel.TextAlign = ContentAlignment.MiddleCenter;
            nameLabel.ForeColor = PosTheme.TextPrimary;

            photo.Name = "photo";
            photo.Dock = DockStyle.Fill;
            photo.Margin = Padding.Empty;
            photo.SizeMode = PictureBoxSizeMode.Zoom;

            content.Name = "content";
            content.Dock = DockStyle.Fill;
            content.Margin = Padding.Empty;
            content.Padding = new Padding(48, 16, 48, 16);
            content.ColumnCount = 1;
            content.RowCount = 3;
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 476F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            content.Controls.Add(fields, 0, 1);

            fields.Name = "fields";
            fields.Dock = DockStyle.Fill;
            fields.Margin = Padding.Empty;
            fields.ColumnCount = 1;
            fields.RowCount = 12;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F)); // title
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F)); // subtitle
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F)); // email label
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F)); // email + send OTP
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F)); // otp label
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F)); // otp input
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F)); // password label
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F)); // password input
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F)); // show password
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F)); // error / status message
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F)); // reset button
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F)); // link back
            fields.Controls.Add(title, 0, 0);
            fields.Controls.Add(subtitle, 0, 1);
            fields.Controls.Add(emailLabel, 0, 2);
            fields.Controls.Add(emailRow, 0, 3);
            fields.Controls.Add(otpLabel, 0, 4);
            fields.Controls.Add(txtReset, 0, 5);
            fields.Controls.Add(passwordLabel, 0, 6);
            fields.Controls.Add(txtNewPassword, 0, 7);
            fields.Controls.Add(chkShowPassword, 0, 8);
            fields.Controls.Add(lblMessage, 0, 9);
            fields.Controls.Add(btnResetPassword, 0, 10);
            fields.Controls.Add(lnkBackToLogin, 0, 11);

            title.Name = "title";
            title.Dock = DockStyle.Fill;
            title.Margin = Padding.Empty;
            title.Text = "Quên mật khẩu";
            title.Font = AppFonts.LoginTitle;
            title.ForeColor = PosTheme.TextPrimary;
            title.TextAlign = ContentAlignment.MiddleLeft;

            subtitle.Name = "subtitle";
            subtitle.Dock = DockStyle.Fill;
            subtitle.Margin = Padding.Empty;
            subtitle.Text = "Nhập email để nhận mã OTP và đặt lại mật khẩu mới.";
            subtitle.Font = AppFonts.Create(9.5F);
            subtitle.ForeColor = PosTheme.TextSecondary;
            subtitle.TextAlign = ContentAlignment.TopLeft;

            emailLabel.Name = "emailLabel";
            emailLabel.Dock = DockStyle.Fill;
            emailLabel.Margin = Padding.Empty;
            emailLabel.Text = "Email";
            emailLabel.Font = AppFonts.Create(10F, FontStyle.Bold);
            emailLabel.TextAlign = ContentAlignment.BottomLeft;
            emailLabel.Padding = new Padding(0, 0, 0, 4);

            emailRow.Name = "emailRow";
            emailRow.Dock = DockStyle.Fill;
            emailRow.Margin = Padding.Empty;
            emailRow.ColumnCount = 2;
            emailRow.RowCount = 1;
            emailRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            emailRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            emailRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            emailRow.Controls.Add(txtEmail, 0, 0);
            emailRow.Controls.Add(btnSubmit, 1, 0);

            ConfigureInput(txtEmail, "txtEmail", "ten@example.com", 0);
            txtEmail.Margin = new Padding(0, 0, 8, 0);

            btnSubmit.Name = "btnSubmit";
            btnSubmit.Dock = DockStyle.Fill;
            btnSubmit.Margin = Padding.Empty;
            btnSubmit.Type = AntdUI.TTypeMini.Default;
            btnSubmit.BackColor = PosTheme.BrandDark;
            btnSubmit.BackHover = Color.FromArgb(62, 62, 62);
            btnSubmit.BackActive = PosTheme.PrimaryDark;
            btnSubmit.BorderWidth = 1F;
            btnSubmit.DefaultBorderColor = PosTheme.InputBorder;
            btnSubmit.ForeColor = PosTheme.TextPrimary;
            btnSubmit.Font = AppFonts.Button;
            btnSubmit.Radius = 8;
            btnSubmit.Text = "Gửi OTP";
            btnSubmit.TabIndex = 1;

            otpLabel.Name = "otpLabel";
            otpLabel.Dock = DockStyle.Fill;
            otpLabel.Margin = Padding.Empty;
            otpLabel.Text = "Mã OTP";
            otpLabel.Font = AppFonts.Create(10F, FontStyle.Bold);
            otpLabel.TextAlign = ContentAlignment.BottomLeft;
            otpLabel.Padding = new Padding(0, 0, 0, 4);

            ConfigureInput(txtReset, "txtReset", "Nhập mã OTP từ email", 2);

            passwordLabel.Name = "passwordLabel";
            passwordLabel.Dock = DockStyle.Fill;
            passwordLabel.Margin = Padding.Empty;
            passwordLabel.Text = "Mật khẩu mới";
            passwordLabel.Font = AppFonts.Create(10F, FontStyle.Bold);
            passwordLabel.TextAlign = ContentAlignment.BottomLeft;
            passwordLabel.Padding = new Padding(0, 0, 0, 4);

            ConfigureInput(txtNewPassword, "txtNewPassword", "Nhập mật khẩu mới", 3);
            txtNewPassword.UseSystemPasswordChar = true;

            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Dock = DockStyle.Fill;
            chkShowPassword.Margin = Padding.Empty;
            chkShowPassword.Fill = PosTheme.Primary;
            chkShowPassword.ForeColor = PosTheme.TextPrimary;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.TabIndex = 4;

            lblMessage.Name = "lblMessage";
            lblMessage.Dock = DockStyle.Fill;
            lblMessage.Margin = Padding.Empty;
            lblMessage.ForeColor = Color.FromArgb(255, 162, 144);
            lblMessage.Font = AppFonts.Create(9F);
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;

            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Dock = DockStyle.Fill;
            btnResetPassword.Margin = Padding.Empty;
            btnResetPassword.Type = AntdUI.TTypeMini.Primary;
            btnResetPassword.BackColor = PosTheme.Primary;
            btnResetPassword.BackHover = Color.FromArgb(149, 101, 74);
            btnResetPassword.BackActive = PosTheme.PrimaryDark;
            btnResetPassword.ForeColor = PosTheme.OnPrimary;
            btnResetPassword.Font = AppFonts.Button;
            btnResetPassword.Radius = 8;
            btnResetPassword.Text = "Đặt lại mật khẩu";
            btnResetPassword.TabIndex = 5;

            lnkBackToLogin.Name = "lnkBackToLogin";
            lnkBackToLogin.Dock = DockStyle.Fill;
            lnkBackToLogin.Margin = Padding.Empty;
            lnkBackToLogin.LinkColor = Color.FromArgb(229, 185, 141);
            lnkBackToLogin.ActiveLinkColor = PosTheme.Highlight;
            lnkBackToLogin.VisitedLinkColor = Color.FromArgb(229, 185, 141);
            lnkBackToLogin.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkBackToLogin.TextAlign = ContentAlignment.MiddleCenter;
            lnkBackToLogin.Text = "Quay lại đăng nhập";
            lnkBackToLogin.TabIndex = 6;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = PosTheme.Background;
            ForeColor = PosTheme.TextPrimary;
            Font = AppFonts.Create(10F);
            ClientSize = new Size(880, 548);
            MinimumSize = new Size(760, 520);
            Controls.Add(layout);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "ForgotPasswordForm";
            Text = "Quên mật khẩu · Drink Management POS";
            ResumeLayout(false);
        }

        private static void ConfigureInput(AntdUI.Input input, string name, string placeholder, int tabIndex)
        {
            input.Name = name;
            input.Dock = DockStyle.Fill;
            input.Margin = Padding.Empty;
            input.Radius = 8;
            input.BackColor = PosTheme.Surface;
            input.ForeColor = PosTheme.TextPrimary;
            input.BorderColor = PosTheme.InputBorder;
            input.BorderActive = PosTheme.Primary;
            input.BorderHover = PosTheme.Primary;
            input.PlaceholderColor = Color.FromArgb(138, 138, 138);
            input.PlaceholderText = placeholder;
            input.TabIndex = tabIndex;
        }

        private TableLayoutPanel layout = null!;
        private TableLayoutPanel brand = null!;
        private PictureBox logo = null!;
        private Label nameLabel = null!;
        private PictureBox photo = null!;
        private TableLayoutPanel content = null!;
        private TableLayoutPanel fields = null!;
        private Label title = null!;
        private Label subtitle = null!;
        private Label emailLabel = null!;
        private TableLayoutPanel emailRow = null!;
        private AntdUI.Input txtEmail = null!;
        private AntdUI.Button btnSubmit = null!;
        private Label otpLabel = null!;
        private AntdUI.Input txtReset = null!;
        private Label passwordLabel = null!;
        private AntdUI.Input txtNewPassword = null!;
        private AntdUI.Checkbox chkShowPassword = null!;
        private Label lblMessage = null!;
        private AntdUI.Button btnResetPassword = null!;
        private LinkLabel lnkBackToLogin = null!;
    }
}
