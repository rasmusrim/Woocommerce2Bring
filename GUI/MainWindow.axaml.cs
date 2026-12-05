using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Woocommerce2Bring;
using Woocommerce2Bring.Types;

namespace GUI;

public partial class MainWindow : Window
{
    private AppSettings _settings = new();
    private List<OrderRow> _allRows = [];
    private string _pin = "";

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Window_OnOpened(object? sender, EventArgs e)
    {
        var isUnlocked = await Unlock();
        if (!isUnlocked)
        {
            Close();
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

            _allRows = rows;
            ShowVisibleRows();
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

    private void ShowBookedCheckBox_OnIsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        ShowVisibleRows();
    }

    private void OrdersDataGrid_OnLoadingRow(object? sender, DataGridRowEventArgs e)
    {
        var row = (OrderRow)e.Row.DataContext!;
        e.Row.Classes.Set("booked", row.Order.IsBooked);
    }

    private void ShowVisibleRows()
    {
        var showBooked = ShowBookedCheckBox.IsChecked == true;
        var visibleRows = new List<OrderRow>();
        foreach (var row in _allRows)
        {
            if (row.Order.IsVisible(showBooked))
            {
                visibleRows.Add(row);
            }
        }

        OrdersDataGrid.ItemsSource = visibleRows;
    }

    private async Task<bool> Unlock()
    {
        if (SettingsStore.HasEncryptedSettings())
        {
            var pinWindow = new PinWindow();
            if (await pinWindow.ShowDialog<bool>(this))
            {
                _settings = pinWindow.Settings;
                _pin = pinWindow.Pin;
                ShowTestMode();
                return true;
            }

            if (!pinWindow.SettingsWereDeleted)
            {
                return false;
            }
        }

        _settings = SettingsStore.LoadUnencryptedOrDefault();
        return await EditSettings();
    }

    private async Task<bool> EditSettings()
    {
        var settingsWindow = new SettingsWindow(_settings, _pin);
        if (!await settingsWindow.ShowDialog<bool>(this))
        {
            return false;
        }

        _settings = settingsWindow.Settings;
        _pin = settingsWindow.Pin;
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
