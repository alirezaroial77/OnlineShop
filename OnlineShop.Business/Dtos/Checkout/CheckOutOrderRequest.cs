using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Checkout;

public class CheckoutOrderRequest
{
    public Order Order { get; set; }
    public List<Order_Items> OrderItems { get; set; }
    public Transactions Transaction { get; set; }
}