using System.Text;
using System.Text.Json;
using Woocommerce2Bring.Types;

namespace Woocommerce2Bring;

public class BringSdk
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly BringConfig _bringConfig;
    private readonly SenderSettings _sender;
    private readonly PackageSettings _package;

    public BringSdk(AppSettings settings)
    {
        _bringConfig = settings.Bring;
        _sender = settings.Sender;
        _package = settings.Package;
    }

    public BookingResponse.Consignment Book(Order order)
    {
        var request = new HttpRequestMessage();
        request.Headers.Add("X-Mybring-API-Uid", _bringConfig.ApiUid);
        request.Headers.Add("X-Mybring-API-Key", _bringConfig.ApiKey);
        request.Headers.Add("X-Bring-Client-Url", _bringConfig.ApiClientUrl);
        if (_bringConfig.TestMode)
        {
            request.Headers.Add("X-Bring-Test-Indicator", "true");
        }

        request.Headers.Add("Accept", "application/json");
        request.RequestUri = new Uri("https://api.bring.com/booking-api/api/booking");
        request.Method = HttpMethod.Post;

        var json = JsonSerializer.Serialize(CreateBody(order), JsonOptions);
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        using var httpClient = new HttpClient();
        var response = httpClient.Send(request);
        var responseString = response.Content.ReadAsStringAsync().Result;
        var isJson = response.Content.Headers.ContentType?.MediaType == "application/json";
        if (!isJson)
        {
            throw new InvalidOperationException($"Bring svarte {(int)response.StatusCode}: {responseString}");
        }

        var bookingResponse = JsonSerializer.Deserialize<BookingResponse>(responseString, JsonOptions);
        if (bookingResponse?.Consignments == null || bookingResponse.Consignments.Count == 0)
        {
            throw new InvalidOperationException($"Bring svarte {(int)response.StatusCode}: {responseString}");
        }

        return bookingResponse.Consignments[0];
    }

    private BookShippingBody CreateBody(Order order)
    {
        var recipientName = order.ShippingName;
        if (!string.IsNullOrWhiteSpace(order.ShippingCompany))
        {
            recipientName = order.ShippingCompany;
        }

        var countryCode = order.CountryCode;
        if (string.IsNullOrWhiteSpace(countryCode))
        {
            countryCode = _sender.CountryCode;
        }

        PickupPoint? pickupPoint = null;
        if (order.PickupPointId != "")
        {
            pickupPoint = new PickupPoint { Id = order.PickupPointId, CountryCode = countryCode };
        }

        var body = new BookShippingBody();
        body.SchemaVersion = 1;

        body.Consignments = new List<Consignment>();
        body.Consignments.Add(new Consignment
        {
            CorrelationId = Guid.NewGuid().ToString(),
            Parties = new Parties
            {
                Recipient = new Party
                {
                    AddressLine = (order.ShippingAddress1 + " " + order.ShippingAddress2).Trim(),
                    City = order.ShippingCity,
                    PostalCode = order.ShippingZip,
                    CountryCode = countryCode,
                    Name = recipientName,
                    Contact = new Contact
                    {
                        Name = order.ShippingName,
                        Email = order.Email,
                        PhoneNumber = order.ShippingPhone
                    }
                },
                Sender = new Party
                {
                    AddressLine = _sender.AddressLine,
                    City = _sender.City,
                    PostalCode = _sender.PostalCode,
                    CountryCode = _sender.CountryCode,
                    Name = _sender.Name,
                },
                PickupPoint = pickupPoint,
            },
            Packages = new List<Package>
            {
                new Package
                {
                    WeightInKg = _package.WeightInKg,
                    Dimensions = new Dimensions
                    {
                        HeightInCm = _package.HeightInCm,
                        LengthInCm = _package.LengthInCm,
                        WidthInCm = _package.WidthInCm
                    }
                }
            },
            Product = new Product
            {
                Id = order.BringProductIdOrDefault(_bringConfig.DefaultProductId),
                CustomerNumber = _bringConfig.CustomerNumber
            },
            ShippingDateTime = DateTime.Now.ToString("o")
        });

        return body;
    }
}
