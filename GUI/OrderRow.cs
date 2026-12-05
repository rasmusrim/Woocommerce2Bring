namespace GUI;

public class OrderRow
{
    public OrderRow(Order order)
    {
        Order = order;
    }

    public Order Order { get; }

    public bool IsSelected { get; set; }
}
