using System.Diagnostics;
using System.IO;
using System.Windows;
using GUI.Helpers;
using Shopify2Bring;
using Shopify2Bring.Types;

namespace GUI;

public partial class MainWindow : Window
{
    private const int MillisecondsBetweenBookings = 3000;

    private AppSettings _settings = SettingsStore.Load();

    public MainWindow()
    {
        InitializeComponent();
        ShowTestMode();
    }

    private async void Window_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (!SettingsStore.IsComplete(_settings) && !EditSettings())
        {
            return;
        }

        await LoadOrders();
    }

    private async void RefreshButton_OnClick(object sender, RoutedEventArgs e)
    {
        await LoadOrders();
    }

    private async void SettingsButton_OnClick(object sender, RoutedEventArgs e)
    {
        if (EditSettings())
        {
            await LoadOrders();
        }
    }

    private async void CreateLabelsButton_OnClick(object sender, RoutedEventArgs e)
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

        if (selectedOrders.Count == 0)
        {
            MessageBox.Show(this, "Ingen ordre er valgt.", "Lag etiketter");
            return;
        }

        SetBusy(true);
        StatusTextBox.Clear();
        try
        {
            await CreateLabels(selectedOrders);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Kunne ikke lage etiketter", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            SetBusy(false);
        }

        await LoadOrders();
    }

    private async Task CreateLabels(List<Order> orders)
    {
        var bringSdk = new BringSdk(_settings.Bring, _settings.Sender);
        var wooCommerceClient = new WooCommerceClient(_settings.WooCommerce);
        var labelUrls = new List<string>();

        for (var index = 0; index < orders.Count; index++)
        {
            var order = orders[index];
            var progress = $"{index + 1}/{orders.Count} Ordre {order.Number} ({order.ShippingName})";

            if (index > 0)
            {
                await Task.Delay(MillisecondsBetweenBookings);
            }

            try
            {
                var consignment = await Task.Run(() => bringSdk.Book(order));
                if (consignment.Confirmation == null)
                {
                    AppendStatus($"{progress}: Bring returnerte feil: {DescribeErrors(consignment.Errors)}");
                    continue;
                }

                labelUrls.Add(consignment.Confirmation.Links.Labels);
                await wooCommerceClient.RegisterBookedLabel(order.Id, consignment.Confirmation.ConsignmentNumber,
                    consignment.Confirmation.Links.Tracking, DateTime.Now, _settings.Bring.TestMode);
                AppendStatus($"{progress}: etikett bestilt");
            }
            catch (Exception exception)
            {
                AppendStatus($"{progress}: feil: {exception.Message}");
            }
        }

        if (labelUrls.Count == 0)
        {
            AppendStatus("Ingen etiketter ble laget.");
            return;
        }

        var pdfFile = Path.Join(Path.GetTempPath(), $"bring-etiketter-{DateTime.Now:yyyyMMdd-HHmmss}.pdf");
        await new PdfHelper().DownloadAndMergePdf(labelUrls, pdfFile);
        Process.Start(new ProcessStartInfo(pdfFile) { UseShellExecute = true });
        AppendStatus($"Ferdig: {labelUrls.Count} etiketter i {pdfFile}");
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
                rows.Add(new OrderRow(order));
            }

            OrdersDataGrid.ItemsSource = rows;
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Kunne ikke hente ordre", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private bool EditSettings()
    {
        var settingsWindow = new SettingsWindow(SettingsStore.Load()) { Owner = this };
        if (settingsWindow.ShowDialog() != true)
        {
            return false;
        }

        _settings = SettingsStore.Load();
        ShowTestMode();
        return true;
    }

    private void ShowTestMode()
    {
        TestModeText.Visibility = _settings.Bring.TestMode ? Visibility.Visible : Visibility.Collapsed;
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
        StatusTextBox.AppendText(message + Environment.NewLine);
        StatusTextBox.ScrollToEnd();
    }

    private static string DescribeErrors(List<BookingResponse.BookingError>? errors)
    {
        var messages = new List<string>();
        foreach (var error in errors ?? [])
        {
            foreach (var errorMessage in error.Messages)
            {
                messages.Add(errorMessage.Message);
            }
        }

        return string.Join("; ", messages);
    }
}
