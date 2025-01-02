using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Cart.Remove;

public class RemoveCartItemRequest
{
    public Cart_items CartItem { get; set; }
    public int Quantity { get; set; }
}