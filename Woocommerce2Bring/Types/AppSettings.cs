namespace Woocommerce2Bring.Types;

public class AppSettings
{
    public WooCommerceSettings WooCommerce { get; set; } = new();
    public BringConfig Bring { get; set; } = new();
    public SenderSettings Sender { get; set; } = new();
    public PackageSettings Package { get; set; } = new();
}

public class WooCommerceSettings
{
    public string StoreUrl { get; set; } = "";
    public string ConsumerKey { get; set; } = "";
    public string ConsumerSecret { get; set; } = "";
}

public class SenderSettings
{
    public string Name { get; set; } = "";
    public string AddressLine { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string City { get; set; } = "";
    public string CountryCode { get; set; } = "";
}

public class PackageSettings
{
    public double WeightInKg { get; set; }
    public int LengthInCm { get; set; } = 9;
    public int WidthInCm { get; set; } = 14;
    public int HeightInCm { get; set; } = 1;
}
