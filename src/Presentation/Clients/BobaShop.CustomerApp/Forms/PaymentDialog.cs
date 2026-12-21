using BobaShop.Application.DTOs.Orders;
using BobaShop.ClientNetworkLogic.Helpers;
using QRCoder;
using static BobaShop.CustomerApp.Controls.PosUi;

namespace BobaShop.CustomerApp.Forms;

internal sealed class PaymentDialog : Form
{
    private PaymentDialog(string title)
    {
        Text = title;
        Icon = BrandAssets.AppIcon;
        BackColor = ShopPalette.Background;
        ForeColor = ShopPalette.TextPrimary;
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(UiScale.Px(384), UiScale.Px(504));
        StartPosition = FormStartPosition.CenterParent;
        OrderDialogLayout.Configure(this);
    }

    private static Label Center(string text, Font font, Color color)
    {
        var label = Caption(text, font, color);
        label.TextAlign = ContentAlignment.MiddleCenter;
        return label;
    }

    public static bool Simulate(Form owner, decimal amount)
    {
        using var form = new PaymentDialog("QR VNPay · Demo");
        form.Place(Center("QR VNPay · DEMO", CustomerFonts.Heading, ShopPalette.Highlight), 16, 8, 352, 40);
        form.Place(Center(Formatter.Currency(amount), CustomerFonts.Title, ShopPalette.TextPrimary), 16, 48, 352, 48);
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode($"POS-DEMO|NO-PAYMENT|{amount:0}VND|{Guid.NewGuid():N}", QRCodeGenerator.ECCLevel.M);
        using var code = new PngByteQRCode(data);
        using var stream = new MemoryStream(code.GetGraphic(8));
        using var image = Image.FromStream(stream);
        form.Place(new PictureBox { Image = image, SizeMode = PictureBoxSizeMode.Zoom }, 80, 104, 224, 224);
        form.Place(Center("Mã thử nghiệm, không chuyển tiền thật.\nXác nhận bên dưới sẽ tạo đơn tại quán.", Medium, ShopPalette.TextPrimary), 8, 336, 368, 56);
        var confirm = ActionButton("Mô phỏng chuyển khoản và đặt đơn", true);
        confirm.DialogResult = DialogResult.OK;
        form.Place(confirm, 24, 400, 336, 48);
        var back = ActionButton("Quay lại");
        form.Place(back, 24, 456, 336, 36);
        form.CancelButton = back;
        return form.ShowDialog(owner) == DialogResult.OK;
    }

    public static void Receipt(Form owner, OrderDto order)
    {
        using var form = new PaymentDialog("Mã hóa đơn · Drink Management POS");
        var ink = ShopPalette.Background;
        var brown = ShopPalette.PrimaryDark;
        bool demo = order.PaymentMethod == BobaShop.Domain.Enums.PaymentMethod.VNPayDemo;
        var notice = Center("Đã nhận đơn", Medium, ShopPalette.Highlight);
        form.Place(notice, 8, 4, 368, 48);
        form.Place(new Panel { BackColor = ShopPalette.Divider }, 16, 52, 352, 12);
        var slot = new Panel();
        form.Place(slot, 32, 60, 320, 368);
        var paper = new Panel { BackColor = ShopPalette.TextPrimary };
        slot.Place(paper, 0, -368, 320, 368);
        paper.Place(Center("DRINK MANAGEMENT POS", Medium, brown), 8, 12, 304, 28);
        paper.Place(Center($"#{order.OrderID:D6}", CustomerFonts.Title, ink), 8, 40, 304, 52);
        paper.Place(Center(order.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy   HH:mm"), Small, brown), 8, 92, 304, 20);
        var items = new Panel { AutoScroll = true };
        paper.Place(items, 16, 124, 288, 100);
        int y = 0;
        foreach (var item in order.Items)
        {
            items.Place(Caption($"{item.Quantity} × {item.ProductName} · {item.Size}", Medium, ink), 0, y, 264, 44);
            y += 44;
        }
        paper.Place(Center($"Giảm giá   {Formatter.Currency(order.DiscountAmount)}", Small, brown), 8, 232, 304, 24);
        paper.Place(Center($"Tổng   {Formatter.Currency(order.FinalAmount)}", CustomerFonts.Total, ink), 8, 260, 304, 36);
        paper.Place(Center(demo ? "VNPay demo · Chưa thanh toán thật" : "Thanh toán tiền mặt khi nhận món", Small, brown), 4, 304, 312, 32);
        paper.Paint += (_, e) =>
        {
            using var pen = new Pen(brown) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
            e.Graphics.DrawLine(pen, 16, UiScale.Px(228), paper.Width - 16, UiScale.Px(228));
            for (int x = 0; x <= paper.Width; x += UiScale.Px(16))
                e.Graphics.FillEllipse(Brushes.Black, x - UiScale.Px(5), paper.Height - UiScale.Px(5), UiScale.Px(10), UiScale.Px(10));
        };
        var done = ActionButton("Hoàn tất", true);
        done.DialogResult = DialogResult.OK;
        form.Place(done, 32, 440, 320, 48);
        form.AcceptButton = done;
        using var timer = new System.Windows.Forms.Timer { Interval = 16 };
        var watch = new System.Diagnostics.Stopwatch();
        form.Shown += (_, _) => { watch.Start(); timer.Start(); };
        timer.Tick += (_, _) =>
        {
            double remaining = Math.Max(0, 1 - watch.ElapsedMilliseconds / 850d);
            paper.Top = -(int)(paper.Height * remaining * remaining);
            if (remaining == 0)
            {
                timer.Stop();
                notice.Text = demo ? "Đã thanh toán thành công (mô phỏng)"
                    : order.PaymentStatus == BobaShop.Domain.Enums.PaymentStatus.Paid
                        ? "Đã thanh toán thành công" : "Đặt đơn thành công · Trả tiền khi nhận món";
            }
        };
        form.ShowDialog(owner);
    }
}
