using OnlineShop.Business.Dtos.Checkout;
using OnlineShop.Business.Dtos.Ordert;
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
                Response = "product is not in stock."
            };
        }
        response = new CheckOutResponse();
        OrderBusiness orderService = new OrderBusiness();
        TransactionBusiness transactionService = new TransactionBusiness();

        OrderResponse GetOrderResponse = orderService.GetOrderItems(request.cartitems, request.cart);
        Transactions transaction = transactionService.CreateTransaction(request.TransactionRequest);


        response.Status = true;
        response.Order = GetOrderResponse.Order;
        response.OrderItems = GetOrderResponse.OrderItems;
        response.Transaction = transaction;

        return response;
    }

    public CheckOutResponse CheckoutOrder(CheckoutOrderRequest request)
    {
        CheckOutResponse response;
        ProductBusiness productservice = new ProductBusiness();

        bool ConfirmProduct = productservice.ConfirmAvailableProducts(request.OrderItems,state=>state.ProductVariant.Product.Status!=ProductStatus.Disabled);
        if (!ConfirmProduct)
        {
            return response = new CheckOutResponse()
            {
                Status = false,
                Response = "Product Not Available."
            };
        }

        bool ConfirmStock = productservice.ConfirmStock(request.OrderItems, item => item.Quantity, item => item.ProductVariant.Stock
        );
        if (!ConfirmStock)
        {
            return response = new CheckOutResponse()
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
        OrderResponse GetOrderConfirm = orderService.GetOrderConfirm(request.Order);
        
        response = new CheckOutResponse()
        {
            Status = true,
            Transaction =GetTransactionConfirm,
            Order = GetOrderConfirm.Order,
            OrderItems = GetOrderConfirm.OrderItems,
            Stock = GetStock
        };

        return response;
    }
}