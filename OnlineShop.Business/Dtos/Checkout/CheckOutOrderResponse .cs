using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Dtos.Checkout;

public class CheckOutOrderResponse
{
    public Order Order { get; set; }
    public List<Stock> Stock { get; set; }
    public Transactions Transaction { get; set; }
    public bool Status { get; set; }
    public string Response { get; set; }
}