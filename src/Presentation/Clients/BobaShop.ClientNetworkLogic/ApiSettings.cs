namespace BobaShop.ClientNetworkLogic;

public static class ApiSettings
{
    public static string BaseUrl { get; private set; } = "http://localhost:5227/";

    public static string Configure(string[] args)
    {
        int index = Array.FindIndex(args, arg => arg.Equals("--api", StringComparison.OrdinalIgnoreCase));
        if (index >= 0 && index + 1 < args.Length)
            BaseUrl = new Uri(args[index + 1].TrimEnd('/') + "/", UriKind.Absolute).AbsoluteUri;
        return BaseUrl;
    }
}
