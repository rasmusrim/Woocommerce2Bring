using Avalonia.Controls;
using Avalonia.Interactivity;
using Woocommerce2Bring;
using Woocommerce2Bring.Types;

namespace GUI;

public partial class PinWindow : Window
{
    public PinWindow()
    {
        InitializeComponent();
        Opened += (_, _) => PinTextBox.Focus();
    }

    public AppSettings Settings { get; private set; } = new();

    public string Pin { get; private set; } = "";

    public bool SettingsWereDeleted { get; private set; }

    private async void OpenButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var pin = PinTextBox.Text ?? "";
        OpenButton.IsEnabled = false;
        try
        {
            Settings = await Task.Run(() => SettingsStore.Load(pin));
            Pin = pin;
            Close(true);
        }
        catch (WrongPinException)
        {
            ErrorText.IsVisible = true;
            PinTextBox.Text = "";
            PinTextBox.Focus();
        }
        finally
        {
            OpenButton.IsEnabled = true;
        }
    }

    private void ForgotPinButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (!ForgotPinWarningText.IsVisible)
        {
            ForgotPinWarningText.IsVisible = true;
            ForgotPinButton.Content = "Slett innstillinger";
            return;
        }

        SettingsStore.Delete();
        SettingsWereDeleted = true;
        Close(false);
    }
}
