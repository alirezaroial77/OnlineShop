using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Business.Dtos.Cart.Add;
using OnlineShop.Business.Dtos.Cart.Remove;
using OnlineShop.Business.Dtos.Cart.Update;
using OnlineShop.Business.Services.CartService;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;
using OnlineShop.DataLayer.ViewModels;
using OnlineShop.Web.DTO.Cart;

namespace OnlineShop.Web.Areas.Api.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAddressRepository _addressRepository;
        private readonly ICartsRepository _carts;
        private readonly ICartItemsRepository _cartItems;
        private readonly IProductVariantRepository _productVariantRepository;

        public CartController(UserManager<IdentityUser> userManager, IAddressRepository addressRepository, ICartsRepository carts, ICartItemsRepository cartItems, IProductVariantRepository productVariantRepository)
        {
            _userManager = userManager;
            _addressRepository = addressRepository;
            _carts = carts;
            _cartItems = cartItems;
            _productVariantRepository = productVariantRepository;
        }

        [HttpGet("GetCart")]
        public async Task<IActionResult> GetCart()
        {
            var GetUser = await _userManager.GetUserAsync(User);
            if (GetUser == null)
            {
                return Unauthorized("User is not authenticated.");
            }
            CartViewDTO dto;

            var GetCart = await _carts.Find(c => c.UserId == GetUser.Id);

            if (GetCart == null)
            {
                dto = new CartViewDTO()
                {
                    cart = new(),
                    CartItems = new(),
                };
                return Ok(dto);
            }

            var GetCartItems = await _cartItems.Where(c => c.CartId == GetCart.Id).ToListAsync();

            dto = new CartViewDTO()
            {
                cart = GetCart,
                CartItems = GetCartItems
            };

            return Ok(dto);
        }

        [HttpGet("GetCartCount")]
        public async Task<IActionResult> GetCartCount()
        {
            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getCart =await _carts.Find(c => c.UserId == getUser.Id);

            decimal getCartItems = await _cartItems.Sum(c => c.Quantity);

            return Ok(getCartItems);

        }
        [HttpPost("AddCart")]
        public async Task<IActionResult> Add(CartRequest? request)
        {
            if (request == null)
            {
                return BadRequest("Request is empty.");
            }

            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized("User is not authenticated.");
            }

            var getCart = await _carts.Find(c => c.UserId == getUser.Id);
            var getProduct = await _productVariantRepository.Find(c => c.Id == request.VarientId);

            if (getProduct == null)
            {
                return NotFound("Product variant not found.");
            }

            Carts cart = getCart ?? new Carts() { UserId = getUser.Id, CreateAt = DateTime.Now };
            List<Cart_items> cartItems = getCart != null
                ? await _cartItems.Where(c => c.CartId == getCart.Id).AsNoTracking().ToListAsync()
                : new List<Cart_items>();

            bool isExists = cartItems.Any(c => c.VariantId == request.VarientId);
            if (isExists)
            {
                return RedirectToAction("Update", "Cart", request);
            }

            var cartsServices = new CartBusiness();
            var response = cartsServices.AddToCart(new AddCartRequest
            {
                cart = cart,
                ProductVariant = getProduct,
                Quantity = (int)request.Quantity
            });

            if (!response.Status)
            {
                return BadRequest(new { response.Status, response.Response });
            }

            if (getCart == null)
            {
                await _carts.Add(cart);
            }

            await _cartItems.Add(response.CartItem);

            return Ok();
        }

        [HttpPut("UpdateCart")]
        public async Task<IActionResult> Update(CartRequest? request)
        {

            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            var getCart = await _carts.Find(c => c.UserId == getUser.Id);
            if (getCart == null)
            {
                return BadRequest("Cart is Null.");
            }

            var getCartitems = await _cartItems.Where(c => c.CartId == getCart.Id).AsNoTracking().ToListAsync();

            if (getCartitems.All(c => c.VariantId != request.VarientId))
            {
                return NotFound("item Not found.");
            }

            var getCartItem = getCartitems.Find(c => c.VariantId == request.VarientId);

            CartBusiness CartService = new CartBusiness();

            var getCartUpdate = CartService.Update(new UpdateCartRequest()
            {
                CartItems = getCartItem,
                Quantity = (int)request.Quantity,
                cartId = getCart.Id
            });

            if (!getCartUpdate.Status)
            {
                return BadRequest(new { getCartUpdate.Status, getCartUpdate.Response });
            }

            await _cartItems.Edit(getCartUpdate.CartItem);

            return Ok();
        }
        [HttpDelete("RemoveCart")]
        public async Task<IActionResult> Remove(CartRequest? request)
        {

            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            var getCart = await _carts.Find(c => c.UserId == getUser.Id);

            if (getCart == null)
            {
                return BadRequest("Cart is Null.");
            }

            var getCartItems = await _cartItems.Where(c => c.CartId == getCart.Id).AsNoTracking().ToListAsync();

            if (getCartItems.All(c => c.VariantId != request.VarientId))
            {
                return NotFound("Item Not Found.");
            }

            var getCartitem = getCartItems.Find(c => c.VariantId == request.VarientId);

            CartBusiness CartService = new CartBusiness();

            var GetCartRemove = CartService.Remove(new RemoveCartItemRequest()
            {
                VarientId = getCartitem.VariantId,
                CartItem = getCartItems,
                Quantity = (int)request.Quantity

            });

            if (!GetCartRemove.Status)
            {
                return BadRequest(new {GetCartRemove.Status,GetCartRemove.Response});
            }

            if (GetCartRemove.CartItems == null)
            {
                await _carts.Delete(getCart);

                return Ok();
            }

            await _cartItems.Edit(getCartitem);

            return Ok();
        }
        [HttpPatch("UpdateCartAddress")]
        public async Task<IActionResult> UpdateCartAddress(UpdateAddressRequest? request)
        {

            if (request == null)
            {
                return BadRequest("Request Is Null.");
            }

            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getAddress = await _addressRepository
                .Where(c=>c.UserId==getUser.Id)
                .Where(c=>c.Status==AddressStatus.Active)
                .FirstOrDefaultAsync(c => c.Id == request.AddressId);

            if (getAddress == null)
            {
                return NotFound("Address Not Found.");
            }

            var getCart =await _carts.Find(c => c.UserId == getUser.Id);
            
            if (getCart == null)
            {
                return NotFound("Cart Not Found.");
            }

            getCart.AddressId = getAddress.Id;

            await _carts.Edit(getCart);

            return Ok();
        }
        [HttpPatch("RemoveCartAddress")]
        public async Task<IActionResult> RemoveCartAddress()
        {
            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getCart = await _carts.Find(c => c.UserId == getUser.Id);

            if (getCart == null)
            {
                return NotFound("Cart Not Found.");
            }

            getCart.AddressId = null;

            await _carts.Edit(getCart);

            return Ok();
        }
    }
}
