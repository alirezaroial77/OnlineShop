using OnlineShop.DataLayer.Model;

namespace OnlineShop.DataLayer.ViewModels;

public class CartViewDTO
{
    public Carts cart { get; set; }
    public List<Cart_items> CartItems { get; set; }
}