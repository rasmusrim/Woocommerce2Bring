using System.Text.Json;
using Shopify2Bring.Types;

namespace Shopify2Bring;

public static class SettingsStore
{
    private static readonly string SettingsFile = Path.Join(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Shopify2Bring", "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static AppSettings Load()
    {
        if (!File.Exists(SettingsFile))
        {
            return new AppSettings();
        }

        var json = File.ReadAllText(SettingsFile);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
        File.WriteAllText(SettingsFile, JsonSerializer.Serialize(settings, JsonOptions));
    }

    public static bool IsComplete(AppSettings settings)
    {
        string[] requiredValues =
        [
            settings.WooCommerce.StoreUrl,
            settings.WooCommerce.ConsumerKey,
            settings.WooCommerce.ConsumerSecret,
            settings.Bring.ApiUid,
            settings.Bring.ApiKey,
            settings.Bring.ApiClientUrl,
            settings.Bring.CustomerNumber,
            settings.Bring.DefaultProductId,
            settings.Sender.Name,
            settings.Sender.AddressLine,
            settings.Sender.PostalCode,
            settings.Sender.City,
        ];

        foreach (var value in requiredValues)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
        }

        return true;
    }
}
