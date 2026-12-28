using BobaShop.ClientNetworkLogic.Theme;

namespace BobaShop.CustomerApp.Forms.Auth
{
    partial class RegisterForm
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
            nameFieldLabel = new Label();
            txtUsername = new AntdUI.Input();
            emailLabel = new Label();
            txtEmail = new AntdUI.Input();
            phoneLabel = new Label();
            txtPhone = new AntdUI.Input();
            passwordLabel = new Label();
            txtPassword = new AntdUI.Input();
            chkShowPassword = new AntdUI.Checkbox();
            lblError = new Label();
            btnRegister = new AntdUI.Button();
            lnkLogin = new LinkLabel();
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
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 512F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            content.Controls.Add(fields, 0, 1);

            fields.Name = "fields";
            fields.Dock = DockStyle.Fill;
            fields.Margin = Padding.Empty;
            fields.ColumnCount = 1;
            fields.RowCount = 13;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F)); // title
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); // name label
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // name input
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F)); // email label
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // email input
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F)); // phone label
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // phone input
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F)); // password label
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // password input
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F)); // show password
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F)); // error
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F)); // register button
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F)); // link back
            fields.Controls.Add(title, 0, 0);
            fields.Controls.Add(nameFieldLabel, 0, 1);
            fields.Controls.Add(txtUsername, 0, 2);
            fields.Controls.Add(emailLabel, 0, 3);
            fields.Controls.Add(txtEmail, 0, 4);
            fields.Controls.Add(phoneLabel, 0, 5);
            fields.Controls.Add(txtPhone, 0, 6);
            fields.Controls.Add(passwordLabel, 0, 7);
            fields.Controls.Add(txtPassword, 0, 8);
            fields.Controls.Add(chkShowPassword, 0, 9);
            fields.Controls.Add(lblError, 0, 10);
            fields.Controls.Add(btnRegister, 0, 11);
            fields.Controls.Add(lnkLogin, 0, 12);

            title.Name = "title";
            title.Dock = DockStyle.Fill;
            title.Margin = Padding.Empty;
            title.Text = "Đăng ký";
            title.Font = AppFonts.LoginTitle;
            title.ForeColor = PosTheme.TextPrimary;
            title.TextAlign = ContentAlignment.MiddleLeft;

            nameFieldLabel.Name = "nameFieldLabel";
            nameFieldLabel.Dock = DockStyle.Fill;
            nameFieldLabel.Margin = Padding.Empty;
            nameFieldLabel.Text = "Họ và tên";
            nameFieldLabel.Font = AppFonts.Create(10F, FontStyle.Bold);
            nameFieldLabel.TextAlign = ContentAlignment.BottomLeft;
            nameFieldLabel.Padding = new Padding(0, 0, 0, 4);

            emailLabel.Name = "emailLabel";
            emailLabel.Dock = DockStyle.Fill;
            emailLabel.Margin = Padding.Empty;
            emailLabel.Text = "Email";
            emailLabel.Font = AppFonts.Create(10F, FontStyle.Bold);
            emailLabel.TextAlign = ContentAlignment.BottomLeft;
            emailLabel.Padding = new Padding(0, 0, 0, 4);

            phoneLabel.Name = "phoneLabel";
            phoneLabel.Dock = DockStyle.Fill;
            phoneLabel.Margin = Padding.Empty;
            phoneLabel.Text = "Số điện thoại";
            phoneLabel.Font = AppFonts.Create(10F, FontStyle.Bold);
            phoneLabel.TextAlign = ContentAlignment.BottomLeft;
            phoneLabel.Padding = new Padding(0, 0, 0, 4);

            passwordLabel.Name = "passwordLabel";
            passwordLabel.Dock = DockStyle.Fill;
            passwordLabel.Margin = Padding.Empty;
            passwordLabel.Text = "Mật khẩu";
            passwordLabel.Font = AppFonts.Create(10F, FontStyle.Bold);
            passwordLabel.TextAlign = ContentAlignment.BottomLeft;
            passwordLabel.Padding = new Padding(0, 0, 0, 4);

            ConfigureInput(txtUsername, "txtUsername", "Nguyễn Văn A", 0);
            ConfigureInput(txtEmail, "txtEmail", "ten@example.com", 1);
            ConfigureInput(txtPhone, "txtPhone", "0901234567", 2);
            ConfigureInput(txtPassword, "txtPassword", "Nhập mật khẩu", 3);
            txtPassword.UseSystemPasswordChar = true;

            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Dock = DockStyle.Fill;
            chkShowPassword.Margin = Padding.Empty;
            chkShowPassword.Fill = PosTheme.Primary;
            chkShowPassword.ForeColor = PosTheme.TextPrimary;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.TabIndex = 4;

            lblError.Name = "lblError";
            lblError.Dock = DockStyle.Fill;
            lblError.Margin = Padding.Empty;
            lblError.ForeColor = Color.FromArgb(255, 162, 144);
            lblError.Font = AppFonts.Create(9F);
            lblError.TextAlign = ContentAlignment.MiddleLeft;

            btnRegister.Name = "btnRegister";
            btnRegister.Dock = DockStyle.Fill;
            btnRegister.Margin = Padding.Empty;
            btnRegister.Type = AntdUI.TTypeMini.Primary;
            btnRegister.BackColor = PosTheme.Primary;
            btnRegister.BackHover = Color.FromArgb(149, 101, 74);
            btnRegister.BackActive = PosTheme.PrimaryDark;
            btnRegister.ForeColor = PosTheme.OnPrimary;
            btnRegister.Font = AppFonts.Button;
            btnRegister.Radius = 8;
            btnRegister.Text = "Đăng ký";
            btnRegister.TabIndex = 5;
            btnRegister.Click += btnRegister_Click;

            lnkLogin.Name = "lnkLogin";
            lnkLogin.Dock = DockStyle.Fill;
            lnkLogin.Margin = Padding.Empty;
            lnkLogin.LinkColor = Color.FromArgb(229, 185, 141);
            lnkLogin.ActiveLinkColor = PosTheme.Highlight;
            lnkLogin.VisitedLinkColor = Color.FromArgb(229, 185, 141);
            lnkLogin.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkLogin.TextAlign = ContentAlignment.MiddleCenter;
            lnkLogin.Text = "Đã có tài khoản? Đăng nhập";
            lnkLogin.TabIndex = 6;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = PosTheme.Background;
            ForeColor = PosTheme.TextPrimary;
            Font = AppFonts.Create(10F);
            ClientSize = new Size(880, 568);
            MinimumSize = new Size(760, 540);
            Controls.Add(layout);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "RegisterForm";
            Text = "Đăng ký · Drink Management POS";
            Load += RegisterForm_Load;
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
        private Label nameFieldLabel = null!;
        private AntdUI.Input txtUsername = null!;
        private Label emailLabel = null!;
        private AntdUI.Input txtEmail = null!;
        private Label phoneLabel = null!;
        private AntdUI.Input txtPhone = null!;
        private Label passwordLabel = null!;
        private AntdUI.Input txtPassword = null!;
        private AntdUI.Checkbox chkShowPassword = null!;
        private Label lblError = null!;
        private AntdUI.Button btnRegister = null!;
        private LinkLabel lnkLogin = null!;
    }
}
