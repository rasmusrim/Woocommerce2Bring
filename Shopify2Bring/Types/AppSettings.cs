namespace Shopify2Bring.Types;

public class AppSettings
{
    public WooCommerceSettings WooCommerce { get; set; } = new();
    public BringConfig Bring { get; set; } = new();
    public SenderSettings Sender { get; set; } = new();
}

public class WooCommerceSettings
{
    public string StoreUrl { get; set; } = "https://betlehemforlag.no";
    public string ConsumerKey { get; set; } = "";
    public string ConsumerSecret { get; set; } = "";
}

public class SenderSettings
{
    public string Name { get; set; } = "Betlehem forlag AS";
    public string AddressLine { get; set; } = "Frydenbergveien 8";
    public string PostalCode { get; set; } = "3160";
    public string City { get; set; } = "Stokke";
}
