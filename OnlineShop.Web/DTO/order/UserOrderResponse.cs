using OnlineShop.DataLayer.Model;

namespace OnlineShop.Web.DTO.order;

public class UserOrderResponse
{
    public Order order { get; set; }
    public List<Order_Items> OrderItems { get; set; }
}