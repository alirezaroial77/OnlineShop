using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Services.OrderService.StockService;

public class StockBusiness
{
    //TODO:ConfirmStock(if Unavailable return.)
    public bool ConfirmStock<T>(IList<T> items,Func<T,int> getquantity,Func<T,Stock?> getstock)
    {
        if (items.Count == 0) throw new ArgumentException();
        foreach (var item in items)
        {
            var stock = getstock(item);
            if (stock != null)
            {
                if (!IsAvailable(stock, getquantity(item)))
                {
                    return false;
                }
            }
        }

        return true;
    }


    public bool IsAvailable(Stock? stock, int Count)
    {
        if (Count == 0) throw new ArgumentException();

        if (stock?.Quantity - Count < 0)
        {
            return false;
        }

        return true;
    }
}