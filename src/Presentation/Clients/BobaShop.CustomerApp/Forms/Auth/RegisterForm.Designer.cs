namespace BobaShop.CustomerApp.Forms.Auth
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            lightGlassPanel1 = new BobaShop.CustomerApp.Controls.LightGlassPanel();
            lnkLogin = new LinkLabel();
            btnRegister = new BobaShop.CustomerApp.Controls.RoundedButton();
            txtPassword = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            txtUsername = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            txtEmail = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            btnSĐT = new BobaShop.CustomerApp.Controls.RoundedTextBox();
            lightGlassPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lightGlassPanel1
            // 
            lightGlassPanel1.BackColor = Color.Transparent;
            lightGlassPanel1.BorderColor = Color.FromArgb(130, 255, 255, 255);
            lightGlassPanel1.Controls.Add(btnSĐT);
            lightGlassPanel1.Controls.Add(lnkLogin);
            lightGlassPanel1.Controls.Add(btnRegister);
            lightGlassPanel1.Controls.Add(txtPassword);
            lightGlassPanel1.Controls.Add(txtUsername);
            lightGlassPanel1.Controls.Add(txtEmail);
            lightGlassPanel1.Controls.Add(label1);
            lightGlassPanel1.GlassColor = Color.White;
            lightGlassPanel1.Location = new Point(634, 82);
            lightGlassPanel1.Name = "lightGlassPanel1";
            lightGlassPanel1.Opacity = 45;
            lightGlassPanel1.Size = new Size(399, 464);
            lightGlassPanel1.TabIndex = 0;
            lightGlassPanel1.Paint += lightGlassPanel1_Paint;
            // 
            // lnkLogin
            // 
            lnkLogin.AutoSize = true;
            lnkLogin.LinkColor = Color.White;
            lnkLogin.Location = new Point(80, 425);
            lnkLogin.Name = "lnkLogin";
            lnkLogin.Size = new Size(245, 25);
            lnkLogin.TabIndex = 5;
            lnkLogin.TabStop = true;
            lnkLogin.Text = "Đã có tài khoản? Đăng nhập?";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.White;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = Color.FromArgb(25, 35, 40);
            btnRegister.Location = new Point(111, 368);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(186, 43);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "ĐĂNG KÝ";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(52, 63, 68);
            txtPassword.BorderColor = Color.FromArgb(140, 255, 255, 255);
            txtPassword.FillColor = Color.FromArgb(52, 63, 68);
            txtPassword.Location = new Point(40, 295);
            txtPassword.Name = "txtPassword";
            txtPassword.Padding = new Padding(16, 9, 16, 9);
            txtPassword.PlaceholderText = "Mật khẩu";
            txtPassword.Size = new Size(316, 52);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(52, 63, 68);
            txtUsername.BorderColor = Color.FromArgb(140, 255, 255, 255);
            txtUsername.FillColor = Color.FromArgb(52, 63, 68);
            txtUsername.Location = new Point(40, 143);
            txtUsername.Name = "txtUsername";
            txtUsername.Padding = new Padding(16, 9, 16, 9);
            txtUsername.PlaceholderText = "Tên đăng nhập";
            txtUsername.Size = new Size(316, 48);
            txtUsername.TabIndex = 2;
            txtUsername.UseSystemPasswordChar = false;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(52, 63, 68);
            txtEmail.BorderColor = Color.FromArgb(140, 255, 255, 255);
            txtEmail.FillColor = Color.FromArgb(52, 63, 68);
            txtEmail.Location = new Point(40, 74);
            txtEmail.Name = "txtEmail";
            txtEmail.Padding = new Padding(16, 9, 16, 9);
            txtEmail.PlaceholderText = "Nhập Email";
            txtEmail.Size = new Size(316, 48);
            txtEmail.TabIndex = 1;
            txtEmail.UseSystemPasswordChar = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(145, 24);
            label1.Name = "label1";
            label1.Size = new Size(103, 32);
            label1.TabIndex = 0;
            label1.Text = "SIGN UP";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(164, 82);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(474, 464);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnSĐT
            // 
            btnSĐT.BackColor = Color.FromArgb(52, 63, 68);
            btnSĐT.BorderColor = Color.FromArgb(140, 255, 255, 255);
            btnSĐT.FillColor = Color.FromArgb(52, 63, 68);
            btnSĐT.Location = new Point(40, 216);
            btnSĐT.Name = "btnSĐT";
            btnSĐT.Padding = new Padding(16, 9, 16, 9);
            btnSĐT.PlaceholderText = "Số điện thoại";
            btnSĐT.Size = new Size(316, 53);
            btnSĐT.TabIndex = 6;
            btnSĐT.UseSystemPasswordChar = false;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1193, 633);
            Controls.Add(pictureBox1);
            Controls.Add(lightGlassPanel1);
            Name = "RegisterForm";
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            lightGlassPanel1.ResumeLayout(false);
            lightGlassPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Controls.LightGlassPanel lightGlassPanel1;
        private Label label1;
        private PictureBox pictureBox1;
        private LinkLabel lnkLogin;
        private Controls.RoundedButton btnRegister;
        private Controls.RoundedTextBox txtPassword;
        private Controls.RoundedTextBox txtUsername;
        private Controls.RoundedTextBox txtEmail;
        private Controls.RoundedTextBox btnSĐT;
    }
}