public class Order
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public DateTime DateCreated { get; set; }
    public string Status { get; set; } = "";
    public string ShippingMethod { get; set; } = "";
    public string Email { get; set; } = "";
    public string ShippingName { get; set; } = "";
    public string ShippingCompany { get; set; } = "";
    public string ShippingAddress1 { get; set; } = "";
    public string ShippingAddress2 { get; set; } = "";
    public string ShippingZip { get; set; } = "";
    public string ShippingCity { get; set; } = "";
    public string ShippingPhone { get; set; } = "";
    public string CountryCode { get; set; } = "";
    public string BringProductId { get; set; } = "";
    public string PickupPointId { get; set; } = "";
    public DateTime? LabelBookedAt { get; set; }

    public const int BookedOrdersVisibleDays = 7;

    public bool IsBooked => LabelBookedAt != null;

    public bool IsVisible(bool showBooked)
    {
        if (!IsBooked)
        {
            return true;
        }

        if (!showBooked)
        {
            return false;
        }

        return DateCreated >= DateTime.Now.AddDays(-BookedOrdersVisibleDays);
    }

    public string BringProductIdOrDefault(string defaultProductId)
    {
        if (BringProductId == "")
        {
            return defaultProductId;
        }

        return BringProductId;
    }

    public string StatusText => Status switch
    {
        "processing" => "Behandles",
        "on-hold" => "På vent",
        _ => Status,
    };
}
