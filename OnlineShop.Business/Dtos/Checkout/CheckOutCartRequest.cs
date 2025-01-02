using OnlineShop.Business.Dtos.Transaction;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Checkout;

public class CheckOutCartRequest
{
    public Carts cart { get; set; }
    public List<Cart_items> cartitems { get; set; }
    public TransactionRequest TransactionRequest { get; set; }

}