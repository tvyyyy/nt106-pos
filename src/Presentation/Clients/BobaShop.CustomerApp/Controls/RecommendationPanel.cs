using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BobaShop.Application.Recommendations.Dtos;
using BobaShop.ClientNetworkLogic.Services;
using BobaShop.ClientNetworkLogic.Theme;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp.Controls
{
    public class RecommendationPanel : UserControl
    {
        private readonly FlowLayoutPanel flpCards;

        public event EventHandler<RecommendedProductDto>? ProductClicked;

        public RecommendationPanel()
        {
            Size = new Size(800, 280);
            BackColor = AppColors.Background;

            flpCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = Padding.Empty
            };
            Controls.Add(flpCards);
        }

        public void LoadData(List<RecommendedProductDto> data, RecommendationApiClient apiClient)
        {
            flpCards.Controls.Clear();

            if (data == null || data.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = "Chưa có gợi ý nào",
                    Font = CustomerFonts.Create(10, FontStyle.Italic),
                    ForeColor = AppColors.TextSecondary,
                    AutoSize = true,
                    Margin = new Padding(20)
                };
                flpCards.Controls.Add(lblEmpty);
                return;
            }

            foreach (var item in data)
            {
                var card = new ProductMiniCard();
                var img = ProductImages.Find(item.Name, item.ImageURL) ?? apiClient.LoadImage(item.ImageURL);
                card.SetData(item.Name, item.Price, item.Reason, img);

                void OnCardClick(object? s, EventArgs e) => ProductClicked?.Invoke(this, item);
                card.Click += OnCardClick;
                foreach (Control child in card.Controls)
                {
                    child.Click += OnCardClick;
                }

                flpCards.Controls.Add(card);
            }
        }
    }
}