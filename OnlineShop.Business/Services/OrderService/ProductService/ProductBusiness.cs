using OnlineShop.Business.Services.OrderService.StockService;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Services.OrderService.ProductService;

public class ProductBusiness:StockBusiness
{
    public bool ConfirmAvailableProducts<T>(List<T> items,Func<T,bool> condition)
    {
        bool result = items.Any(condition);

        return result;
    }
    public bool IsAvailableProduct(Product product)
    {
        var res = product.Status switch
        {
            ProductStatus.Published => true,
            ProductStatus.Disabled => false,
            _=>false
        };

        return res;
    }
}