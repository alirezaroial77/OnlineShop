using OnlineShop.DataLayer.Model;
namespace OnlineShop.Business.Dtos.order;

public class OrderResponse
{
    public Order Order { get; set; }
    public List<Order_Items> OrderItems { get; set; }
}