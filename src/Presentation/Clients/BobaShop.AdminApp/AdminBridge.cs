using BobaShop.AdminApp.Forms.Main;
using BobaShop.AdminApp.Services;
using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.ClientNetworkLogic.Web;

namespace BobaShop.AdminApp;

internal sealed class AdminBridge(WebHostForm host, ApiClient api)
{
    public void Bind()
    {
        var auth = new AdminAuthService(api);
        host.Handle<LoginInput>("login", async input =>
        {
            if ((Validator.Email(input.Email) ?? Validator.Required(input.Password, "mật khẩu")) is string error)
                throw new InvalidOperationException(error);
            var result = await auth.LoginAsync(input.Email.Trim(), input.Password, host.Token);
            if (!result.Success) throw new InvalidOperationException(result.ErrorMessage);
            if (host.IsDisposed) return null;
            // Keep the existing management screens embedded until stage four.
            var panel = new AdminMainForm(result)
            {
                TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill
            };
            host.Controls.Add(panel);
            panel.FormClosed += (_, _) =>
            {
                if (!host.IsDisposed) host.Push("logout", new { });
            };
            panel.Show();
            panel.BringToFront();
            return new { result.FullName };
        });
    }
}
