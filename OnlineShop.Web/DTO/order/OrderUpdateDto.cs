using OnlineShop.DataLayer.Enums;

public class OrderUpdateDto
{
    public string Id { get; set; }
    public OrderStatus Status { get; set; }
    public string? AddressId { get; set; }
    public string? TransactionId { get; set; }
    public double? TotalPrice { get; set; }
}