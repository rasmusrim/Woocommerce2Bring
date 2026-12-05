namespace GUI;

public class OrderRow
{
    public OrderRow(Order order, string defaultProductId)
    {
        Order = order;
        BringProductId = order.BringProductIdOrDefault(defaultProductId);
    }

    public Order Order { get; }

    public string BringProductId { get; }

    public bool IsSelected { get; set; }
}
