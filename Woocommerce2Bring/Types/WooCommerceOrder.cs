using System.Text.Json;
using System.Text.Json.Serialization;

namespace Woocommerce2Bring.Types;

public class WooCommerceOrder
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime DateCreated { get; set; }
    public WooCommerceAddress Billing { get; set; } = new();
    public WooCommerceAddress Shipping { get; set; } = new();
    public List<WooCommerceShippingLine> ShippingLines { get; set; } = [];
    public List<WooCommerceMetaData> MetaData { get; set; } = [];
}

public class WooCommerceAddress
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Company { get; set; } = "";
    [JsonPropertyName("address_1")]
    public string Address1 { get; set; } = "";
    [JsonPropertyName("address_2")]
    public string Address2 { get; set; } = "";
    public string City { get; set; } = "";
    public string Postcode { get; set; } = "";
    public string Country { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
}

public class WooCommerceShippingLine
{
    public string MethodTitle { get; set; } = "";
    public List<WooCommerceMetaData> MetaData { get; set; } = [];
}

public class WooCommerceMetaData
{
    public string Key { get; set; } = "";
    public JsonElement Value { get; set; }
}
