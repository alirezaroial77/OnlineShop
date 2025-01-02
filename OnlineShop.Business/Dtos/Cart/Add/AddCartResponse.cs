using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Cart.Add;

public class AddCartResponse
{
    public Carts Cart { get; set; }
    public List<Cart_items> CartItems { get; set; }
    public bool Status { get; set; }
    public string Response { get; set; }
}