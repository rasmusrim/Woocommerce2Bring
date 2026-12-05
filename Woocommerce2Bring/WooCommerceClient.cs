using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Woocommerce2Bring.Types;

namespace Woocommerce2Bring;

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
        var bringProductId = "";
        var pickupPointId = "";
        if (wooCommerceOrder.ShippingLines.Count > 0)
        {
            var shippingLine = wooCommerceOrder.ShippingLines[0];
            shippingMethod = shippingLine.MethodTitle;
            bringProductId = FindMetaText(shippingLine.MetaData, "bring_product");
            pickupPointId = FindMetaText(shippingLine.MetaData, "pickup_point_id");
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
            BringProductId = bringProductId,
            PickupPointId = pickupPointId,
            LabelBookedAt = FindLabelBookedAt(wooCommerceOrder.MetaData),
        };
    }

    private static DateTime? FindLabelBookedAt(List<WooCommerceMetaData> metaData)
    {
        var labelBookedAt = FindMetaText(metaData, LabelBookedAtMetaKey);
        if (labelBookedAt == "")
        {
            return null;
        }

        return DateTime.Parse(labelBookedAt);
    }

    private static string FindMetaText(List<WooCommerceMetaData> metaData, string key)
    {
        foreach (var entry in metaData)
        {
            if (entry.Key == key)
            {
                return ToText(entry.Value);
            }
        }

        return "";
    }

    // Fraktguiden has stored pickup_point_id both as a plain id and as an object with an "id" property.
    private static string ToText(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.String)
        {
            return value.GetString()!;
        }

        if (value.ValueKind == JsonValueKind.Number)
        {
            return value.GetRawText();
        }

        if (value.ValueKind == JsonValueKind.Object && value.TryGetProperty("id", out var id))
        {
            return ToText(id);
        }

        return "";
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
