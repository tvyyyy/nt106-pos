namespace BobaShop.CustomerApp.Forms
{
    partial class picProduct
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
            pictureBox1 = new PictureBox();
            lblProductName = new Label();
            lblBasePrice = new Label();
            rbSizeS = new RadioButton();
            rbSizeM = new RadioButton();
            rbSizeL = new RadioButton();
            rbSugar100 = new RadioButton();
            rbSugar70 = new RadioButton();
            rbSugar50 = new RadioButton();
            rbSugar0 = new RadioButton();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            rbIce0 = new RadioButton();
            rbIce50 = new RadioButton();
            rbIce70 = new RadioButton();
            rbIce100 = new RadioButton();
            chkTranChauDen = new CheckBox();
            chkTranChauTrang = new CheckBox();
            chkThachDua = new CheckBox();
            chkPudding = new CheckBox();
            chkKemCheese = new CheckBox();
            groupBox4 = new GroupBox();
            btnAddToCart = new BobaShop.CustomerApp.Controls.RoundedButton();
            roundedButton1 = new BobaShop.CustomerApp.Controls.RoundedButton();
            btnMinus = new BobaShop.CustomerApp.Controls.RoundedButton();
            btnPlus = new BobaShop.CustomerApp.Controls.RoundedButton();
            lblQuantity = new Label();
            groupBox5 = new GroupBox();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(50, 42);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(339, 284);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.ProductName;
            lblProductName.ForeColor = Color.FromArgb(101, 69, 43);
            lblProductName.Location = new Point(41, 358);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(63, 25);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "label1";
            // 
            // lblBasePrice
            // 
            lblBasePrice.AutoSize = true;
            lblBasePrice.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Price;
            lblBasePrice.ForeColor = Color.FromArgb(114, 134, 73);
            lblBasePrice.Location = new Point(41, 399);
            lblBasePrice.Name = "lblBasePrice";
            lblBasePrice.Size = new Size(63, 25);
            lblBasePrice.TabIndex = 2;
            lblBasePrice.Text = "label1";
            // 
            // rbSizeS
            // 
            rbSizeS.AutoSize = true;
            rbSizeS.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbSizeS.ForeColor = Color.FromArgb(82, 62, 46);
            rbSizeS.Location = new Point(93, 18);
            rbSizeS.Name = "rbSizeS";
            rbSizeS.Size = new Size(49, 34);
            rbSizeS.TabIndex = 3;
            rbSizeS.Text = "S";
            rbSizeS.UseVisualStyleBackColor = true;
            // 
            // rbSizeM
            // 
            rbSizeM.AutoSize = true;
            rbSizeM.Checked = true;
            rbSizeM.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbSizeM.ForeColor = Color.FromArgb(82, 62, 46);
            rbSizeM.Location = new Point(307, 18);
            rbSizeM.Name = "rbSizeM";
            rbSizeM.Size = new Size(57, 34);
            rbSizeM.TabIndex = 4;
            rbSizeM.TabStop = true;
            rbSizeM.Text = "M";
            rbSizeM.UseVisualStyleBackColor = true;
            // 
            // rbSizeL
            // 
            rbSizeL.AutoSize = true;
            rbSizeL.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbSizeL.ForeColor = Color.FromArgb(82, 62, 46);
            rbSizeL.Location = new Point(498, 19);
            rbSizeL.Name = "rbSizeL";
            rbSizeL.Size = new Size(49, 34);
            rbSizeL.TabIndex = 5;
            rbSizeL.Text = "L";
            rbSizeL.UseVisualStyleBackColor = true;
            // 
            // rbSugar100
            // 
            rbSugar100.AutoSize = true;
            rbSugar100.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbSugar100.Location = new Point(62, 46);
            rbSugar100.Name = "rbSugar100";
            rbSugar100.Size = new Size(92, 34);
            rbSugar100.TabIndex = 6;
            rbSugar100.Text = "100%";
            rbSugar100.UseVisualStyleBackColor = true;
            // 
            // rbSugar70
            // 
            rbSugar70.AutoSize = true;
            rbSugar70.Checked = true;
            rbSugar70.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbSugar70.Location = new Point(207, 46);
            rbSugar70.Name = "rbSugar70";
            rbSugar70.Size = new Size(81, 34);
            rbSugar70.TabIndex = 7;
            rbSugar70.TabStop = true;
            rbSugar70.Text = "70%";
            rbSugar70.UseVisualStyleBackColor = true;
            // 
            // rbSugar50
            // 
            rbSugar50.AutoSize = true;
            rbSugar50.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbSugar50.Location = new Point(362, 46);
            rbSugar50.Name = "rbSugar50";
            rbSugar50.Size = new Size(81, 34);
            rbSugar50.TabIndex = 8;
            rbSugar50.Text = "50%";
            rbSugar50.UseVisualStyleBackColor = true;
            // 
            // rbSugar0
            // 
            rbSugar0.AutoSize = true;
            rbSugar0.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbSugar0.Location = new Point(531, 46);
            rbSugar0.Name = "rbSugar0";
            rbSugar0.Size = new Size(70, 34);
            rbSugar0.TabIndex = 10;
            rbSugar0.Text = "0%";
            rbSugar0.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbSugar100);
            groupBox1.Controls.Add(rbSugar0);
            groupBox1.Controls.Add(rbSugar70);
            groupBox1.Controls.Add(rbSugar50);
            groupBox1.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold);
            groupBox1.ForeColor = Color.FromArgb(101, 69, 43);
            groupBox1.Location = new Point(502, 100);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(694, 103);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sugar Level";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbSizeS);
            groupBox2.Controls.Add(rbSizeM);
            groupBox2.Controls.Add(rbSizeL);
            groupBox2.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.FromArgb(101, 69, 43);
            groupBox2.Location = new Point(502, 24);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(694, 59);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            groupBox2.Text = "Size";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbIce0);
            groupBox3.Controls.Add(rbIce50);
            groupBox3.Controls.Add(rbIce70);
            groupBox3.Controls.Add(rbIce100);
            groupBox3.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.FromArgb(101, 69, 43);
            groupBox3.Location = new Point(502, 224);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(694, 88);
            groupBox3.TabIndex = 13;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ice Level";
            // 
            // rbIce0
            // 
            rbIce0.AutoSize = true;
            rbIce0.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbIce0.Location = new Point(531, 36);
            rbIce0.Name = "rbIce0";
            rbIce0.Size = new Size(70, 34);
            rbIce0.TabIndex = 3;
            rbIce0.Text = "0%";
            rbIce0.UseVisualStyleBackColor = true;
            // 
            // rbIce50
            // 
            rbIce50.AutoSize = true;
            rbIce50.Checked = true;
            rbIce50.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbIce50.Location = new Point(362, 36);
            rbIce50.Name = "rbIce50";
            rbIce50.Size = new Size(81, 34);
            rbIce50.TabIndex = 2;
            rbIce50.TabStop = true;
            rbIce50.Text = "50%";
            rbIce50.UseVisualStyleBackColor = true;
            // 
            // rbIce70
            // 
            rbIce70.AutoSize = true;
            rbIce70.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbIce70.Location = new Point(207, 36);
            rbIce70.Name = "rbIce70";
            rbIce70.Size = new Size(81, 34);
            rbIce70.TabIndex = 1;
            rbIce70.Text = "70%";
            rbIce70.UseVisualStyleBackColor = true;
            // 
            // rbIce100
            // 
            rbIce100.AutoSize = true;
            rbIce100.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            rbIce100.Location = new Point(62, 36);
            rbIce100.Name = "rbIce100";
            rbIce100.Size = new Size(92, 34);
            rbIce100.TabIndex = 0;
            rbIce100.Text = "100%";
            rbIce100.UseVisualStyleBackColor = true;
            // 
            // chkTranChauDen
            // 
            chkTranChauDen.AutoSize = true;
            chkTranChauDen.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkTranChauDen.Location = new Point(16, 36);
            chkTranChauDen.Name = "chkTranChauDen";
            chkTranChauDen.Size = new Size(180, 34);
            chkTranChauDen.TabIndex = 14;
            chkTranChauDen.Text = "Trân châu đen";
            chkTranChauDen.UseVisualStyleBackColor = true;
            // 
            // chkTranChauTrang
            // 
            chkTranChauTrang.AutoSize = true;
            chkTranChauTrang.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkTranChauTrang.Location = new Point(16, 74);
            chkTranChauTrang.Name = "chkTranChauTrang";
            chkTranChauTrang.Size = new Size(197, 34);
            chkTranChauTrang.TabIndex = 15;
            chkTranChauTrang.Text = "Trân châu trắng";
            chkTranChauTrang.UseVisualStyleBackColor = true;
            // 
            // chkThachDua
            // 
            chkThachDua.AutoSize = true;
            chkThachDua.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkThachDua.Location = new Point(272, 74);
            chkThachDua.Name = "chkThachDua";
            chkThachDua.Size = new Size(142, 34);
            chkThachDua.TabIndex = 16;
            chkThachDua.Text = "Thạch dừa";
            chkThachDua.UseVisualStyleBackColor = true;
            // 
            // chkPudding
            // 
            chkPudding.AutoSize = true;
            chkPudding.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkPudding.Location = new Point(272, 36);
            chkPudding.Name = "chkPudding";
            chkPudding.Size = new Size(120, 34);
            chkPudding.TabIndex = 17;
            chkPudding.Text = "Pudding";
            chkPudding.UseVisualStyleBackColor = true;
            // 
            // chkKemCheese
            // 
            chkKemCheese.AutoSize = true;
            chkKemCheese.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            chkKemCheese.Location = new Point(462, 36);
            chkKemCheese.Name = "chkKemCheese";
            chkKemCheese.Size = new Size(158, 34);
            chkKemCheese.TabIndex = 18;
            chkKemCheese.Text = "Kem Cheese";
            chkKemCheese.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(chkTranChauDen);
            groupBox4.Controls.Add(chkKemCheese);
            groupBox4.Controls.Add(chkTranChauTrang);
            groupBox4.Controls.Add(chkPudding);
            groupBox4.Controls.Add(chkThachDua);
            groupBox4.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = Color.FromArgb(101, 69, 43);
            groupBox4.Location = new Point(502, 333);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(694, 133);
            groupBox4.TabIndex = 19;
            groupBox4.TabStop = false;
            groupBox4.Text = "Toppings";
            // 
            // btnAddToCart
            // 
            btnAddToCart.BackColor = Color.White;
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnAddToCart.ForeColor = Color.FromArgb(25, 35, 40);
            btnAddToCart.Location = new Point(41, 549);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(312, 46);
            btnAddToCart.TabIndex = 24;
            btnAddToCart.Text = "\U0001f6d2  Thêm vào giỏ";
            btnAddToCart.UseVisualStyleBackColor = false;
            // 
            // roundedButton1
            // 
            roundedButton1.BackColor = Color.FromArgb(114, 134, 73);
            roundedButton1.BorderRadius = 22;
            roundedButton1.FlatAppearance.BorderSize = 0;
            roundedButton1.FlatStyle = FlatStyle.Flat;
            roundedButton1.ForeColor = Color.White;
            roundedButton1.Location = new Point(41, 477);
            roundedButton1.Name = "roundedButton1";
            roundedButton1.Size = new Size(188, 50);
            roundedButton1.TabIndex = 25;
            roundedButton1.UseVisualStyleBackColor = false;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.FromArgb(114, 134, 73);
            btnMinus.FlatAppearance.BorderSize = 0;
            btnMinus.FlatStyle = FlatStyle.Flat;
            btnMinus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnMinus.ForeColor = Color.White;
            btnMinus.Location = new Point(41, 477);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(63, 46);
            btnMinus.TabIndex = 26;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.FromArgb(114, 134, 73);
            btnPlus.FlatAppearance.BorderSize = 0;
            btnPlus.FlatStyle = FlatStyle.Flat;
            btnPlus.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Button;
            btnPlus.ForeColor = Color.White;
            btnPlus.Location = new Point(162, 477);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(67, 46);
            btnPlus.TabIndex = 27;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.BackColor = Color.FromArgb(114, 134, 73);
            lblQuantity.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantity.ForeColor = Color.White;
            lblQuantity.Location = new Point(119, 487);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(26, 30);
            lblQuantity.TabIndex = 28;
            lblQuantity.Text = "1";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(textBox1);
            groupBox5.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox5.ForeColor = Color.FromArgb(101, 69, 43);
            groupBox5.Location = new Point(502, 487);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(693, 95);
            groupBox5.TabIndex = 29;
            groupBox5.TabStop = false;
            groupBox5.Text = "Note";
            // 
            // textBox1
            // 
            textBox1.Font = BobaShop.ClientNetworkLogic.Theme.AppFonts.Create(11F, FontStyle.Italic, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(6, 36);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Ghi chú cho nhân viên";
            textBox1.Size = new Size(681, 37);
            textBox1.TabIndex = 0;
            // 
            // picProduct
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 237, 224);
            ClientSize = new Size(1244, 616);
            Controls.Add(groupBox5);
            Controls.Add(lblQuantity);
            Controls.Add(btnPlus);
            Controls.Add(btnMinus);
            Controls.Add(roundedButton1);
            Controls.Add(btnAddToCart);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblBasePrice);
            Controls.Add(lblProductName);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "picProduct";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ProductDetailForm";
            Load += picProduct_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblProductName;
        private Label lblBasePrice;
        private RadioButton rbSizeS;
        private RadioButton rbSizeM;
        private RadioButton rbSizeL;
        private RadioButton rbSugar100;
        private RadioButton rbSugar70;
        private RadioButton rbSugar50;
        private RadioButton rbSugar0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private RadioButton rbIce0;
        private RadioButton rbIce50;
        private RadioButton rbIce70;
        private RadioButton rbIce100;
        private CheckBox chkTranChauDen;
        private CheckBox chkTranChauTrang;
        private CheckBox chkThachDua;
        private CheckBox chkPudding;
        private CheckBox chkKemCheese;
        private GroupBox groupBox4;
        private Controls.RoundedButton btnAddToCart;
        private Controls.RoundedButton roundedButton1;
        private Controls.RoundedButton btnMinus;
        private Controls.RoundedButton btnPlus;
        private Label lblQuantity;
        private GroupBox groupBox5;
        private TextBox textBox1;
    }
}