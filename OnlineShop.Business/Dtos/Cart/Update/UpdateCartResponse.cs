using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Cart.Update;

public class UpdateCartResponse
{
    public Cart_items CartItem { get; set; }
    public bool Status { get; set; }
    public string Response { get; set; }
}