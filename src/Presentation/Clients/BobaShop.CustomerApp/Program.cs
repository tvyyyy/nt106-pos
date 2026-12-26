using BobaShop.ClientNetworkLogic;
using BobaShop.ClientNetworkLogic.Helpers;
using BobaShop.CustomerApp.Forms.Auth;
using BobaShop.CustomerApp.Forms.Main;
using BobaShop.CustomerApp.Services;

namespace BobaShop.CustomerApp;

static class Program
{



    [STAThread]
    static void Main(string[] args)
    {
        // https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        System.Windows.Forms.Application.SetDefaultFont(CustomerFonts.Body);

        try
        {
            Run(ApiSettings.Configure(args));
        }
        catch (Exception ex)
        {
            DialogHelper.ShowError(null, $"Ứng dụng gặp lỗi và cần đóng lại.\n\nChi tiết: {ex.Message}");
        }
    }

    private static void Run(string? apiBaseUrl)
    {
        IAuthService authService;
        IProfileService profileService;
        IMenuService menuService;
        IPromotionService promotionService;

        if (apiBaseUrl is null)
        {
            var fakeAccounts = new FakeAuthService();
            authService = fakeAccounts;
            profileService = fakeAccounts;
            menuService = new FakeMenuService();
            promotionService = new FakePromotionService();
        }
        else
        {
            var apiClient = new ApiClient(apiBaseUrl.TrimEnd('/') + "/");
            var realAccounts = new AuthService(apiClient);
            authService = realAccounts;
            profileService = realAccounts;
            menuService = new MenuService(apiClient);
            promotionService = new PromotionService(apiClient);
        }

        while (true)
        {
            LoginResult? session;
            using (var loginForm = new LoginForm(authService))
            {
                System.Windows.Forms.Application.Run(loginForm);
                session = loginForm.Result;
            }

            if (session is null)
            {
                return;
            }

            using var mainForm = new CustomerMainForm(
                session,
                menuService,
                promotionService,
                profileService);
            System.Windows.Forms.Application.Run(mainForm);
            if (!mainForm.LoggedOut)
            {
                return;
            }
        }
    }
}