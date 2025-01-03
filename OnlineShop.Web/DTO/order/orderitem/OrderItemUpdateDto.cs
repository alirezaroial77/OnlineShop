using OnlineShop.DataLayer.Enums;

public class OrderItemUpdateDto
{
    public string Id { get; set; }
    public OrderItemStatus Status { get; set; }
    public int? Quantity { get; set; }
    public double? UnitPrice { get; set; }
}