using System.Security.Cryptography;
using System.Text.Json;
using Woocommerce2Bring.Types;

namespace Woocommerce2Bring;

public static class SettingsStore
{
    public const int MinimumPinLength = 4;

    private const int KeyDerivationIterations = 600_000;
    private const int KeySizeInBytes = 32;
    private const int SaltSizeInBytes = 16;
    private const int NonceSizeInBytes = 12;
    private const int TagSizeInBytes = 16;

    private static readonly string ApplicationDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    private static readonly string SettingsFolder = Path.Join(ApplicationDataFolder, "Woocommerce2Bring");
    private static readonly string SettingsFile = Path.Join(SettingsFolder, "settings.json");

    // The program was called Shopify2Bring and kept its settings in a folder with that name.
    static SettingsStore()
    {
        var oldSettingsFolder = Path.Join(ApplicationDataFolder, "Shopify2Bring");
        if (Directory.Exists(oldSettingsFolder) && !Directory.Exists(SettingsFolder))
        {
            Directory.Move(oldSettingsFolder, SettingsFolder);
        }
    }

    public static bool HasEncryptedSettings()
    {
        if (!File.Exists(SettingsFile))
        {
            return false;
        }

        using var document = JsonDocument.Parse(File.ReadAllText(SettingsFile));
        return document.RootElement.TryGetProperty(nameof(EncryptedSettingsFile.Ciphertext), out _);
    }

    // Versions before encryption saved plain JSON; it prefills the first setup so keys need not be typed again.
    public static AppSettings LoadUnencryptedOrDefault()
    {
        if (!File.Exists(SettingsFile) || HasEncryptedSettings())
        {
            return new AppSettings();
        }

        return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsFile)) ?? new AppSettings();
    }

    public static AppSettings Load(string pin)
    {
        var encryptedFile = JsonSerializer.Deserialize<EncryptedSettingsFile>(File.ReadAllText(SettingsFile))!;
        var key = DeriveKey(pin, encryptedFile.Salt);
        var plaintext = new byte[encryptedFile.Ciphertext.Length];

        using var aes = new AesGcm(key, TagSizeInBytes);
        try
        {
            aes.Decrypt(encryptedFile.Nonce, encryptedFile.Ciphertext, encryptedFile.Tag, plaintext);
        }
        catch (AuthenticationTagMismatchException)
        {
            throw new WrongPinException();
        }

        return JsonSerializer.Deserialize<AppSettings>(plaintext)!;
    }

    public static void Save(AppSettings settings, string pin)
    {
        var plaintext = JsonSerializer.SerializeToUtf8Bytes(settings);
        var encryptedFile = new EncryptedSettingsFile
        {
            Salt = RandomNumberGenerator.GetBytes(SaltSizeInBytes),
            Nonce = RandomNumberGenerator.GetBytes(NonceSizeInBytes),
            Tag = new byte[TagSizeInBytes],
            Ciphertext = new byte[plaintext.Length],
        };

        var key = DeriveKey(pin, encryptedFile.Salt);
        using var aes = new AesGcm(key, TagSizeInBytes);
        aes.Encrypt(encryptedFile.Nonce, plaintext, encryptedFile.Ciphertext, encryptedFile.Tag);

        Directory.CreateDirectory(SettingsFolder);
        File.WriteAllText(SettingsFile, JsonSerializer.Serialize(encryptedFile));
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(SettingsFile, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        }
    }

    public static void Delete()
    {
        File.Delete(SettingsFile);
    }

    public static bool IsValidPin(string pin)
    {
        return pin.Length >= MinimumPinLength;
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
            settings.Sender.CountryCode,
        ];

        foreach (var value in requiredValues)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
        }

        var package = settings.Package;
        return package.WeightInKg > 0 && package.LengthInCm > 0 && package.WidthInCm > 0 && package.HeightInCm > 0;
    }

    private static byte[] DeriveKey(string pin, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(pin, salt, KeyDerivationIterations, HashAlgorithmName.SHA256, KeySizeInBytes);
    }
}
