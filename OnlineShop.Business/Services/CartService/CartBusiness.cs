using OnlineShop.Business.Dtos.Cart.Add;
using OnlineShop.Business.Dtos.Cart.Remove;
using OnlineShop.Business.Dtos.Cart.Update;
using OnlineShop.Business.Services.OrderService.ProductService;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.Business.Services.CartService;

public class CartBusiness
{
    public AddCartResponse AddToCart(AddCartRequest request)
    {
        AddCartResponse response;

        ProductBusiness productservice = new ProductBusiness();

        if (!productservice.IsAvailableProduct(request.ProductVariant.Product))
        {
            return response = new AddCartResponse()
            {
                Status = false,
                Response = "Product Not Available."
            };
        }

        if (!productservice.IsAvailable(request.ProductVariant.Stock, request.Quantity))
        {
            return response = new AddCartResponse()
            {
                Status = false,
                Response = "product is not in stock."
            };
        }

        response = new();

        response.Status = true;
        response.CartItem = new Cart_items()
        {
            CartId = request.cart.Id,
            ProductVariant = request.ProductVariant,
            VariantId = request.ProductVariant.Id,
            Carts = request.cart,
            Quantity = request.Quantity
        };

        response.Cart = request.cart;

        return response;
    }
    public UpdateCartResponse Update(UpdateCartRequest request)
    {
        UpdateCartResponse response;

        ProductBusiness productservice = new ProductBusiness();

        if (!productservice.IsAvailableProduct(request.CartItems.ProductVariant.Product))
        {
            return response = new()
            {
                Status = false,
                Response = "Product Not Available."
            };
        }

        if (!productservice.IsAvailable(request.CartItems.ProductVariant.Stock, request.CartItems.Quantity + request.Quantity))
        {
            return response = new()
            {
                Status = false,
                Response = "product is not in stock."
            };
        }

        response = new();

        response.Status = true;
        response.CartItem = new Cart_items()
        {
            Id = request.CartItems.Id,
            CartId = request.cartId,
            ProductVariant = request.CartItems.ProductVariant,
            VariantId = request.CartItems.ProductVariant.Id,
            Quantity = request.CartItems.Quantity + request.Quantity
        };

        return response;
    }

    public RemoveCartItemResponse Remove(RemoveCartItemRequest request)
    {
        RemoveCartItemResponse response = new();

        var GetCartItem = request.CartItem.Find(c => c.VariantId == request.VarientId);

        if (GetCartItem == null)
        {
            response.Status = false;
            response.Response = "Item Not Found.";
            return response;
        }

        GetCartItem.Quantity -= request.Quantity;

        if (GetCartItem.Quantity <= 0)
        {
            request.CartItem.Remove(GetCartItem);

            if (request.CartItem.Count <= 0)
            {
                response.Status = true;
                response.CartItems = null;

                return response;
            }
        }

        response.Status = true;
        response.CartItems = request.CartItem;


        return response;
    }

    public bool IsAddressComplete(Carts cart) => cart.AddressId != null;

}