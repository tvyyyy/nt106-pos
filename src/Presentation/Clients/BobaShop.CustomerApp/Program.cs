using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Web;

namespace BobaShop.CustomerApp;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        System.Windows.Forms.Application.SetDefaultFont(CustomerFonts.Body);
        try
        {
            using var api = new ApiClient(ApiSettings.Configure(args));
            using var host = new WebHostForm("Drink Management POS · Khách hàng");
            new CustomerBridge(host, api).Bind();
            System.Windows.Forms.Application.Run(host);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể mở Drink Management POS", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
