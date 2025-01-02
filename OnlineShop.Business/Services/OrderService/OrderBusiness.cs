using OnlineShop.Business.Dtos.Ordert;
using OnlineShop.Business.Services.OrderService.ProductService;
using OnlineShop.Business.Services.OrderService.StockService;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;
using OnlineShop.Utility.Price;

namespace OnlineShop.Business.Services.OrderService;

public class OrderBusiness
//TODO:GetOrderItems,GetConfirmOrder
{
    public OrderResponse GetOrderItems(List<Cart_items> cartItems, Carts cart)
    {
        if (cartItems.Count == 0) throw new ArgumentException();
        Order Order = new Order();
        List<Order_Items> orderItems = new List<Order_Items>();

        foreach (var item in cartItems)
        {
            orderItems.Add(new Order_Items()
            {
                VarientId = item.VariantId,
                OrderId = Order.Id,
                ProductVariant = item.ProductVariant,
                Order = Order,
                UnitPrice = PriceCalculator.GetTotalPrice(item.ProductVariant.Product.Price, item.ProductVariant.ProductPercent),
                Quantity = item.Quantity,
                Status = OrderItemStatus.Pending
            });
        }

        Order.UserId = cart.UserId;
        Order.AddressId = cart.AddressId;
        Order.TotalPrice = GetSumAmount(orderItems);
        Order.Status = OrderStatus.Pending;
        Order.OrderDate=DateTime.Now;

        OrderResponse response = new OrderResponse();
        response.Order = Order;
        response.OrderItems = orderItems;

        return response;
    }

    public OrderResponse GetOrderConfirm(Order order)
    {
        if (order == null) throw new ArgumentException();

        OrderResponse response = new OrderResponse();
        
        order.Status = OrderStatus.Processing;
        order.LastUpdate = DateTime.Now;

        response.Order = order;

        return response;
    }

    private double GetSumAmount(List<Order_Items> items)
    {
        double TotalPrice = 0;
        foreach (Order_Items item in items)
        {
            TotalPrice += item.UnitPrice * item.Quantity;
        }

        return TotalPrice;
    }
}