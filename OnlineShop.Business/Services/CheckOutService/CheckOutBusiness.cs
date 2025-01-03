using OnlineShop.Business.Dtos.Checkout;
using OnlineShop.Business.Dtos.order;
using OnlineShop.Business.Services.CartService;
using OnlineShop.Business.Services.OrderService;
using OnlineShop.Business.Services.OrderService.ProductService;
using OnlineShop.Business.Services.TransactionService;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Services.CheckOutService;

public class CheckoutBusiness
{
    //TODO:CheckoutByPaymentgateway(2half),CheckoutByWallet(1)
    public CheckOutResponse CheckoutUserCart(CheckOutCartRequest request)
    {
        if (request.cart == null || request.cartitems.Count == 0)
        {
            throw new ArgumentException();
        }
        CheckOutResponse response;
        ProductBusiness productservice = new ProductBusiness();
        CartBusiness cartService = new CartBusiness();

        bool ConfirmProduct = productservice.ConfirmAvailableProducts(request.cartitems, state=>state.ProductVariant.Product.Status!=ProductStatus.Disabled);
        if (!ConfirmProduct)
        {
            return response = new CheckOutResponse()
            {
                Status = false,
                Response = "Product Not Available."
            };
        }

        bool ConfirmStock = productservice.ConfirmStock(request.cartitems, item=>item.Quantity, item=>item.ProductVariant.Stock
        );
        if (!ConfirmStock)
        {
            return response = new CheckOutResponse()
            {
                Status = false,
                Response = "Product is not in stock."
            };
        }

        bool IsAddressComplete = cartService.IsAddressComplete(request.cart);

        if (!IsAddressComplete)
        {
            response = new CheckOutResponse()
            {
                Status = false,
                Response = "Address Id Is Empty."
            };
            return response;
        }

        response = new CheckOutResponse();
        OrderBusiness orderService = new OrderBusiness();
        TransactionBusiness transactionService = new TransactionBusiness();

        OrderResponse GetOrderResponse = orderService.GetOrderItems(request.cartitems, request.cart);

        response.Status = true;
        response.Order = GetOrderResponse.Order;
        response.OrderItems = GetOrderResponse.OrderItems;

        return response;
    }

    public CheckOutOrderResponse CheckoutOrder(CheckoutOrderRequest request)
    {
        CheckOutOrderResponse response;
        ProductBusiness productservice = new ProductBusiness();

        bool ConfirmProduct = productservice.ConfirmAvailableProducts(request.OrderItems,state=>state.ProductVariant.Product.Status!=ProductStatus.Disabled);
        if (!ConfirmProduct)
        {
            return response = new ()
            {
                Status = false,
                Response = "Product Not Available."
            };
        }

        bool ConfirmStock = productservice.ConfirmStock(request.OrderItems, item => item.Quantity, item => item.ProductVariant.Stock
        );
        if (!ConfirmStock)
        {
            return response = new ()
            {
                Status = false,
                Response = "Product is Not in Stock."
            };
        }

        var GetStock = productservice.GetConfirmStock(request.OrderItems,
            item=>item.Quantity,
            item=>item.ProductVariant.Stock
        );

        TransactionBusiness transactionService = new TransactionBusiness();
        OrderBusiness orderService = new OrderBusiness();

        Transactions GetTransactionConfirm = transactionService.ChangeStatus(request.Transaction, TransactionStatus.Ok);
        OrderConfirmResponse GetOrderConfirm = orderService.GetOrderConfirm(request.Order);
        
        response = new ()
        {
            Status = true,
            Transaction =GetTransactionConfirm,
            Order = GetOrderConfirm.Order,
            Stock = GetStock
        };

        return response;
    }
}