using Avalonia.Controls;
using Avalonia.Interactivity;
using Shopify2Bring;
using Shopify2Bring.Types;

namespace GUI;

public partial class SettingsWindow : Window
{
    private readonly string _currentPin;

    public SettingsWindow() : this(new AppSettings(), "")
    {
    }

    public SettingsWindow(AppSettings settings, string currentPin)
    {
        InitializeComponent();
        _currentPin = currentPin;

        StoreUrlTextBox.Text = settings.WooCommerce.StoreUrl;
        ConsumerKeyTextBox.Text = settings.WooCommerce.ConsumerKey;
        ConsumerSecretTextBox.Text = settings.WooCommerce.ConsumerSecret;

        BringApiUidTextBox.Text = settings.Bring.ApiUid;
        BringApiKeyTextBox.Text = settings.Bring.ApiKey;
        BringClientUrlTextBox.Text = settings.Bring.ApiClientUrl;
        BringCustomerNumberTextBox.Text = settings.Bring.CustomerNumber;
        BringDefaultProductIdTextBox.Text = settings.Bring.DefaultProductId;
        TestModeCheckBox.IsChecked = settings.Bring.TestMode;

        SenderNameTextBox.Text = settings.Sender.Name;
        SenderAddressTextBox.Text = settings.Sender.AddressLine;
        SenderPostalCodeTextBox.Text = settings.Sender.PostalCode;
        SenderCityTextBox.Text = settings.Sender.City;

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
            ShowError("Alle feltene må fylles ut.");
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
                ConsumerKey = ReadText(ConsumerKeyTextBox),
                ConsumerSecret = ReadText(ConsumerSecretTextBox),
            },
            Bring = new BringConfig
            {
                ApiUid = ReadText(BringApiUidTextBox),
                ApiKey = ReadText(BringApiKeyTextBox),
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
            },
        };
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.IsVisible = true;
    }

    private static string ReadText(TextBox textBox)
    {
        return (textBox.Text ?? "").Trim();
    }
}
