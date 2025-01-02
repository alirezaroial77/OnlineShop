using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Cart.Remove;

public class RemoveCartItemRequest
{
    public string VarientId { get; set; }
    public List<Cart_items> CartItem { get; set; }
    public int Quantity { get; set; }
}