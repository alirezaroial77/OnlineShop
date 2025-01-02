using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Cart.Remove;

public class RemoveCartItemResponse
{
    public List<Cart_items>? CartItems { get; set; }
    public bool Status { get; set; }
    public string Response { get; set; }

}