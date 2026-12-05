using Avalonia.Controls;
using Avalonia.Interactivity;
using Shopify2Bring;
using Shopify2Bring.Types;

namespace GUI;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;

    public SettingsWindow() : this(new AppSettings())
    {
    }

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;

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
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }

    private void SaveButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _settings.WooCommerce.StoreUrl = ReadText(StoreUrlTextBox);
        _settings.WooCommerce.ConsumerKey = ReadText(ConsumerKeyTextBox);
        _settings.WooCommerce.ConsumerSecret = ReadText(ConsumerSecretTextBox);

        _settings.Bring.ApiUid = ReadText(BringApiUidTextBox);
        _settings.Bring.ApiKey = ReadText(BringApiKeyTextBox);
        _settings.Bring.ApiClientUrl = ReadText(BringClientUrlTextBox);
        _settings.Bring.CustomerNumber = ReadText(BringCustomerNumberTextBox);
        _settings.Bring.DefaultProductId = ReadText(BringDefaultProductIdTextBox);
        _settings.Bring.TestMode = TestModeCheckBox.IsChecked == true;

        _settings.Sender.Name = ReadText(SenderNameTextBox);
        _settings.Sender.AddressLine = ReadText(SenderAddressTextBox);
        _settings.Sender.PostalCode = ReadText(SenderPostalCodeTextBox);
        _settings.Sender.City = ReadText(SenderCityTextBox);

        if (!SettingsStore.IsComplete(_settings))
        {
            ErrorText.IsVisible = true;
            return;
        }

        SettingsStore.Save(_settings);
        Close(true);
    }

    private static string ReadText(TextBox textBox)
    {
        return (textBox.Text ?? "").Trim();
    }
}
