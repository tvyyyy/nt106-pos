using System.Security.Cryptography;
using System.Text.Json;

namespace BobaShop.CustomerApp.Services;

internal sealed record RememberedLogin(string Email, string Password)
{
    private static readonly string FileName = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DrinkManagementPOS", "customer.bin");

    internal static RememberedLogin? Read()
    {
        if (!File.Exists(FileName)) return null;
        var data = ProtectedData.Unprotect(File.ReadAllBytes(FileName), null, DataProtectionScope.CurrentUser);
        try { return JsonSerializer.Deserialize<RememberedLogin>(data); }
        finally { CryptographicOperations.ZeroMemory(data); }
    }

    internal static void Clear() => File.Delete(FileName);

    internal void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FileName)!);
        var data = JsonSerializer.SerializeToUtf8Bytes(this);
        try
        {
            var encrypted = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(FileName, encrypted);
        }
        finally { CryptographicOperations.ZeroMemory(data); }
    }
}
