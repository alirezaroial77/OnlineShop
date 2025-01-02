using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Cart.Update;

public class UpdateCartRequest
{
    public Carts? cart { get; set; }
    public Cart_items CartItems { get; set; }
    public int Quantity { get; set; }
}