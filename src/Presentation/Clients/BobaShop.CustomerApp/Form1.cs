using System;
using System.Drawing;
using System.Windows.Forms;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.ClientNetworkLogic.Theme;
using BobaShop.CustomerApp.Controls;

namespace BobaShop.CustomerApp
{
    public partial class Form1 : Form
    {
        private readonly RecommendationApiClient _apiClient = new RecommendationApiClient();

        private RecommendationPanel _pnlPopular;
        private RecommendationPanel _pnlTopRated;
        private RecommendationPanel _pnlNew;

        public Form1()
        {
            InitializeComponent();

            this.BackColor = AppColors.Background;
            this.Size = new Size(900, 850);
            this.Text = "Drink Management POS - Test Gợi ý";

            _pnlPopular = CreatePanel("🔥 Bán chạy tuần này", 20);
            _pnlTopRated = CreatePanel("⭐ Đánh giá cao", 310);
            _pnlNew = CreatePanel("✨ Món mới ra mắt", 600);
        }

        private RecommendationPanel CreatePanel(string title, int yPosition)
        {
            Label lblTitle = new Label
            {
                Text = title,
                Font = CustomerFonts.Create(12, FontStyle.Bold),
                ForeColor = AppColors.TextPrimary,
                Location = new Point(20, yPosition),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var panel = new RecommendationPanel
            {
                Location = new Point(20, yPosition + 30),
                Size = new Size(840, 250)
            };
            this.Controls.Add(panel);
            return panel;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                var popularData = await _apiClient.GetPopularMockAsync();
                var topRatedData = await _apiClient.GetTopRatedMockAsync();
                var newData = await _apiClient.GetNewArrivalsMockAsync();

                _pnlPopular.LoadData(popularData, _apiClient);
                _pnlTopRated.LoadData(topRatedData, _apiClient);
                _pnlNew.LoadData(newData, _apiClient);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
    }
}