using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Shopify2Bring;
using Shopify2Bring.Types;

namespace GUI;

public partial class MainWindow : Window
{
    private AppSettings _settings = SettingsStore.Load();

    public MainWindow()
    {
        InitializeComponent();
        ShowTestMode();
    }

    private async void Window_OnOpened(object? sender, EventArgs e)
    {
        if (!SettingsStore.IsComplete(_settings) && !await EditSettings())
        {
            return;
        }

        await LoadOrders();
    }

    private async void RefreshButton_OnClick(object? sender, RoutedEventArgs e)
    {
        await LoadOrders();
    }

    private async void SettingsButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (await EditSettings())
        {
            await LoadOrders();
        }
    }

    private async void CreateLabelsButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (OrdersDataGrid.ItemsSource is not List<OrderRow> rows)
        {
            return;
        }

        var selectedOrders = new List<Order>();
        foreach (var row in rows)
        {
            if (row.IsSelected)
            {
                selectedOrders.Add(row.Order);
            }
        }

        StatusTextBox.Text = "";
        if (selectedOrders.Count == 0)
        {
            AppendStatus("Ingen ordre er valgt.");
            return;
        }

        SetBusy(true);
        try
        {
            var pdfFile = await new LabelBooker(_settings).BookLabels(selectedOrders, AppendStatus);
            if (pdfFile != null)
            {
                await Launcher.LaunchFileInfoAsync(new FileInfo(pdfFile));
            }
        }
        catch (Exception exception)
        {
            AppendStatus($"Kunne ikke lage etiketter: {exception.Message}");
        }
        finally
        {
            SetBusy(false);
        }

        await LoadOrders();
    }

    private async Task LoadOrders()
    {
        SetBusy(true);
        try
        {
            var orders = await new WooCommerceClient(_settings.WooCommerce).GetUnfulfilledOrders();
            var rows = new List<OrderRow>();
            foreach (var order in orders)
            {
                rows.Add(new OrderRow(order, _settings.Bring.DefaultProductId));
            }

            OrdersDataGrid.ItemsSource = rows;
        }
        catch (Exception exception)
        {
            AppendStatus($"Kunne ikke hente ordre: {exception.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task<bool> EditSettings()
    {
        var settingsWindow = new SettingsWindow(SettingsStore.Load());
        if (!await settingsWindow.ShowDialog<bool>(this))
        {
            return false;
        }

        _settings = SettingsStore.Load();
        ShowTestMode();
        return true;
    }

    private void ShowTestMode()
    {
        TestModeText.IsVisible = _settings.Bring.TestMode;
    }

    private void SetBusy(bool isBusy)
    {
        RefreshButton.IsEnabled = !isBusy;
        SettingsButton.IsEnabled = !isBusy;
        CreateLabelsButton.IsEnabled = !isBusy;
        OrdersDataGrid.IsEnabled = !isBusy;
    }

    private void AppendStatus(string message)
    {
        StatusTextBox.Text += message + Environment.NewLine;
        StatusTextBox.CaretIndex = StatusTextBox.Text.Length;
    }
}
