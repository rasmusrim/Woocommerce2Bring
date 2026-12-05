using System.Windows;
using Shopify2Bring;
using Shopify2Bring.Types;

namespace GUI;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;

        StoreUrlTextBox.Text = settings.WooCommerce.StoreUrl;
        ConsumerKeyBox.Password = settings.WooCommerce.ConsumerKey;
        ConsumerSecretBox.Password = settings.WooCommerce.ConsumerSecret;

        BringApiUidTextBox.Text = settings.Bring.ApiUid;
        BringApiKeyBox.Password = settings.Bring.ApiKey;
        BringClientUrlTextBox.Text = settings.Bring.ApiClientUrl;
        BringCustomerNumberTextBox.Text = settings.Bring.CustomerNumber;
        BringProductIdTextBox.Text = settings.Bring.ProductId;
        TestModeCheckBox.IsChecked = settings.Bring.TestMode;

        SenderNameTextBox.Text = settings.Sender.Name;
        SenderAddressTextBox.Text = settings.Sender.AddressLine;
        SenderPostalCodeTextBox.Text = settings.Sender.PostalCode;
        SenderCityTextBox.Text = settings.Sender.City;
    }

    private void SaveButton_OnClick(object sender, RoutedEventArgs e)
    {
        _settings.WooCommerce.StoreUrl = StoreUrlTextBox.Text.Trim();
        _settings.WooCommerce.ConsumerKey = ConsumerKeyBox.Password.Trim();
        _settings.WooCommerce.ConsumerSecret = ConsumerSecretBox.Password.Trim();

        _settings.Bring.ApiUid = BringApiUidTextBox.Text.Trim();
        _settings.Bring.ApiKey = BringApiKeyBox.Password.Trim();
        _settings.Bring.ApiClientUrl = BringClientUrlTextBox.Text.Trim();
        _settings.Bring.CustomerNumber = BringCustomerNumberTextBox.Text.Trim();
        _settings.Bring.ProductId = BringProductIdTextBox.Text.Trim();
        _settings.Bring.TestMode = TestModeCheckBox.IsChecked == true;

        _settings.Sender.Name = SenderNameTextBox.Text.Trim();
        _settings.Sender.AddressLine = SenderAddressTextBox.Text.Trim();
        _settings.Sender.PostalCode = SenderPostalCodeTextBox.Text.Trim();
        _settings.Sender.City = SenderCityTextBox.Text.Trim();

        if (!SettingsStore.IsComplete(_settings))
        {
            MessageBox.Show(this, "Alle feltene må fylles ut.", "Innstillinger", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        SettingsStore.Save(_settings);
        DialogResult = true;
    }
}
