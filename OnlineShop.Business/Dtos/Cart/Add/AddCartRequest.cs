using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Cart.Add;

public class AddCartRequest
{
    public Carts? cart { get; set; }
    public List<Cart_items> CartItems { get; set; }
    public Product_Variant ProductVariant { get; set; }
    public int Quantity { get; set; }
}