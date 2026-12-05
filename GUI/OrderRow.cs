namespace GUI;

public class OrderRow
{
    public OrderRow(Order order, string defaultProductId)
    {
        Order = order;
        BringProductId = order.BringProductIdOrDefault(defaultProductId);
        IsSelected = !order.IsBooked;
        if (order.IsBooked)
        {
            BookedText = $"Allerede bestilt {order.LabelBookedAt:dd.MM.yyyy HH:mm}";
        }
    }

    public Order Order { get; }

    public string BringProductId { get; }

    public string BookedText { get; } = "";

    public bool IsSelected { get; set; }
}
