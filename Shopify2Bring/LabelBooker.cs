using Shopify2Bring.Types;

namespace Shopify2Bring;

public class LabelBooker
{
    private const int MillisecondsBetweenBookings = 3000;

    private readonly AppSettings _settings;

    public LabelBooker(AppSettings settings)
    {
        _settings = settings;
    }

    public async Task<string?> BookLabels(List<Order> orders, Action<string> reportProgress)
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
                    reportProgress($"{progress}: Bring returnerte feil: {DescribeErrors(consignment.Errors)}");
                    continue;
                }

                labelUrls.Add(consignment.Confirmation.Links.Labels);
                await wooCommerceClient.RegisterBookedLabel(order.Id, consignment.Confirmation.ConsignmentNumber,
                    consignment.Confirmation.Links.Tracking, DateTime.Now, _settings.Bring.TestMode);
                reportProgress($"{progress}: etikett bestilt");
            }
            catch (Exception exception)
            {
                reportProgress($"{progress}: feil: {exception.Message}");
            }
        }

        if (labelUrls.Count == 0)
        {
            reportProgress("Ingen etiketter ble laget.");
            return null;
        }

        var pdfFile = Path.Join(Path.GetTempPath(), $"bring-etiketter-{DateTime.Now:yyyyMMdd-HHmmss}.pdf");
        await PdfHelper.DownloadAndMergePdf(labelUrls, pdfFile);
        reportProgress($"Ferdig: {labelUrls.Count} etiketter i {pdfFile}");
        return pdfFile;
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
