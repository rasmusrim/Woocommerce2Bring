using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Shopify2Bring.Types;

namespace Shopify2Bring;

public class WooCommerceClient
{
    private const string LabelBookedAtMetaKey = "bring_label_booked_at";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    private readonly HttpClient _httpClient;

    public WooCommerceClient(WooCommerceSettings settings)
    {
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings.ConsumerKey}:{settings.ConsumerSecret}"));
        _httpClient = new HttpClient { BaseAddress = new Uri(settings.StoreUrl.TrimEnd('/') + "/wp-json/wc/v3/") };
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
    }

    public async Task<List<Order>> GetUnfulfilledOrders()
    {
        var orders = new List<Order>();
        var page = 1;
        var totalPages = 1;

        while (page <= totalPages)
        {
            using var response = await _httpClient.GetAsync($"orders?status=processing,on-hold&per_page=100&page={page}");
            await EnsureSuccess(response);

            var wooCommerceOrders = await response.Content.ReadFromJsonAsync<List<WooCommerceOrder>>(JsonOptions);
            foreach (var wooCommerceOrder in wooCommerceOrders!)
            {
                orders.Add(ToOrder(wooCommerceOrder));
            }

            totalPages = int.Parse(response.Headers.GetValues("X-WP-TotalPages").First());
            page++;
        }

        return orders;
    }

    public async Task RegisterBookedLabel(int orderId, string consignmentNumber, string trackingUrl, DateTime bookedAt, bool isTest)
    {
        var note = $"Bring-etikett bestilt {bookedAt:dd.MM.yyyy HH:mm}. Sporingsnummer: {consignmentNumber}\n{trackingUrl}";
        if (isTest)
        {
            note = "TEST: " + note;
        }

        using var noteResponse = await _httpClient.PostAsync($"orders/{orderId}/notes", ToJsonContent(new { note, customer_note = false }));
        await EnsureSuccess(noteResponse);

        if (isTest)
        {
            return;
        }

        var metaData = new[] { new { key = LabelBookedAtMetaKey, value = bookedAt.ToString("o") } };
        using var orderResponse = await _httpClient.PutAsync($"orders/{orderId}", ToJsonContent(new { meta_data = metaData }));
        await EnsureSuccess(orderResponse);
    }

    private static Order ToOrder(WooCommerceOrder wooCommerceOrder)
    {
        var address = wooCommerceOrder.Shipping;
        if (string.IsNullOrWhiteSpace(address.Address1))
        {
            address = wooCommerceOrder.Billing;
        }

        var phone = wooCommerceOrder.Shipping.Phone;
        if (string.IsNullOrWhiteSpace(phone))
        {
            phone = wooCommerceOrder.Billing.Phone;
        }

        var shippingMethod = "";
        if (wooCommerceOrder.ShippingLines.Count > 0)
        {
            shippingMethod = wooCommerceOrder.ShippingLines[0].MethodTitle;
        }

        return new Order
        {
            Id = wooCommerceOrder.Id,
            Number = wooCommerceOrder.Number,
            DateCreated = wooCommerceOrder.DateCreated,
            Status = wooCommerceOrder.Status,
            ShippingMethod = shippingMethod,
            Email = wooCommerceOrder.Billing.Email,
            ShippingName = $"{address.FirstName} {address.LastName}".Trim(),
            ShippingCompany = address.Company,
            ShippingAddress1 = address.Address1,
            ShippingAddress2 = address.Address2,
            ShippingZip = address.Postcode,
            ShippingCity = address.City,
            ShippingPhone = phone,
            CountryCode = address.Country,
            LabelBookedAt = FindLabelBookedAt(wooCommerceOrder.MetaData),
        };
    }

    private static DateTime? FindLabelBookedAt(List<WooCommerceMetaData> metaData)
    {
        foreach (var entry in metaData)
        {
            if (entry.Key != LabelBookedAtMetaKey || entry.Value.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            return DateTime.Parse(entry.Value.GetString()!);
        }

        return null;
    }

    private static StringContent ToJsonContent(object body)
    {
        return new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException($"WooCommerce svarte {(int)response.StatusCode}: {body}");
    }
}
