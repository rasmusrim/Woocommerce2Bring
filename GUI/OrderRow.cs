namespace GUI;

public class OrderRow
{
    public OrderRow(Order order)
    {
        Order = order;
    }

    public Order Order { get; }

    public bool IsSelected { get; set; }

    public string StatusText => Order.Status switch
    {
        "processing" => "Behandles",
        "on-hold" => "På vent",
        _ => Order.Status,
    };
}
