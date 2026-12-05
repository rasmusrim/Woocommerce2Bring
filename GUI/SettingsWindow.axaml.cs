using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Woocommerce2Bring;
using Woocommerce2Bring.Types;

namespace GUI;

public partial class SettingsWindow : Window
{
    private const string SavedSecretPlaceholder = "Lagret – skriv ny for å erstatte";

    private readonly AppSettings _currentSettings;
    private readonly string _currentPin;

    public SettingsWindow() : this(new AppSettings(), "")
    {
    }

    public SettingsWindow(AppSettings settings, string currentPin)
    {
        InitializeComponent();
        _currentSettings = settings;
        _currentPin = currentPin;

        StoreUrlTextBox.Text = settings.WooCommerce.StoreUrl;
        ShowSecretAsSaved(ConsumerKeyTextBox, settings.WooCommerce.ConsumerKey);
        ShowSecretAsSaved(ConsumerSecretTextBox, settings.WooCommerce.ConsumerSecret);

        BringApiUidTextBox.Text = settings.Bring.ApiUid;
        ShowSecretAsSaved(BringApiKeyTextBox, settings.Bring.ApiKey);
        BringClientUrlTextBox.Text = settings.Bring.ApiClientUrl;
        BringCustomerNumberTextBox.Text = settings.Bring.CustomerNumber;
        BringDefaultProductIdTextBox.Text = settings.Bring.DefaultProductId;
        TestModeCheckBox.IsChecked = settings.Bring.TestMode;

        SenderNameTextBox.Text = settings.Sender.Name;
        SenderAddressTextBox.Text = settings.Sender.AddressLine;
        SenderPostalCodeTextBox.Text = settings.Sender.PostalCode;
        SenderCityTextBox.Text = settings.Sender.City;
        SenderCountryCodeTextBox.Text = settings.Sender.CountryCode;

        PackageWeightTextBox.Text = ShowNumber(settings.Package.WeightInKg);
        PackageLengthTextBox.Text = ShowNumber(settings.Package.LengthInCm);
        PackageWidthTextBox.Text = ShowNumber(settings.Package.WidthInCm);
        PackageHeightTextBox.Text = ShowNumber(settings.Package.HeightInCm);

        if (currentPin != "")
        {
            PinHintText.Text = "La feltene stå tomme for å beholde PIN-koden.";
        }
    }

    public AppSettings Settings { get; private set; } = new();

    public string Pin { get; private set; } = "";

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }

    private async void SaveButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var settings = ReadSettings();
        if (!SettingsStore.IsComplete(settings))
        {
            ShowError("Alle feltene må fylles ut. Vekt og mål må være tall større enn 0.");
            return;
        }

        var pin = PinTextBox.Text ?? "";
        var repeatedPin = RepeatPinTextBox.Text ?? "";
        var keepsCurrentPin = pin == "" && repeatedPin == "" && _currentPin != "";
        if (keepsCurrentPin)
        {
            pin = _currentPin;
        }
        else if (!SettingsStore.IsValidPin(pin))
        {
            ShowError($"PIN-koden må ha minst {SettingsStore.MinimumPinLength} tegn.");
            return;
        }
        else if (pin != repeatedPin)
        {
            ShowError("PIN-kodene er ikke like.");
            return;
        }

        IsEnabled = false;
        await Task.Run(() => SettingsStore.Save(settings, pin));
        Settings = settings;
        Pin = pin;
        Close(true);
    }

    private AppSettings ReadSettings()
    {
        return new AppSettings
        {
            WooCommerce = new WooCommerceSettings
            {
                StoreUrl = ReadText(StoreUrlTextBox),
                ConsumerKey = ReadSecret(ConsumerKeyTextBox, _currentSettings.WooCommerce.ConsumerKey),
                ConsumerSecret = ReadSecret(ConsumerSecretTextBox, _currentSettings.WooCommerce.ConsumerSecret),
            },
            Bring = new BringConfig
            {
                ApiUid = ReadText(BringApiUidTextBox),
                ApiKey = ReadSecret(BringApiKeyTextBox, _currentSettings.Bring.ApiKey),
                ApiClientUrl = ReadText(BringClientUrlTextBox),
                CustomerNumber = ReadText(BringCustomerNumberTextBox),
                DefaultProductId = ReadText(BringDefaultProductIdTextBox),
                TestMode = TestModeCheckBox.IsChecked == true,
            },
            Sender = new SenderSettings
            {
                Name = ReadText(SenderNameTextBox),
                AddressLine = ReadText(SenderAddressTextBox),
                PostalCode = ReadText(SenderPostalCodeTextBox),
                City = ReadText(SenderCityTextBox),
                CountryCode = ReadText(SenderCountryCodeTextBox).ToUpperInvariant(),
            },
            Package = new PackageSettings
            {
                WeightInKg = ReadNumber(PackageWeightTextBox),
                LengthInCm = (int)ReadNumber(PackageLengthTextBox),
                WidthInCm = (int)ReadNumber(PackageWidthTextBox),
                HeightInCm = (int)ReadNumber(PackageHeightTextBox),
            },
        };
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.IsVisible = true;
    }

    private static void ShowSecretAsSaved(TextBox textBox, string savedValue)
    {
        if (savedValue != "")
        {
            textBox.PlaceholderText = SavedSecretPlaceholder;
        }
    }

    private static string ReadSecret(TextBox textBox, string savedValue)
    {
        var newValue = ReadText(textBox);
        if (newValue == "")
        {
            return savedValue;
        }

        return newValue;
    }

    private static string ShowNumber(double value)
    {
        if (value == 0)
        {
            return "";
        }

        return value.ToString(CultureInfo.InvariantCulture);
    }

    private static double ReadNumber(TextBox textBox)
    {
        var text = ReadText(textBox).Replace(',', '.');
        if (!double.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            return 0;
        }

        return value;
    }

    private static string ReadText(TextBox textBox)
    {
        return (textBox.Text ?? "").Trim();
    }
}
