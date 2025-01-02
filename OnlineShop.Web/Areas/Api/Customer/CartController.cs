using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Repository;
using OnlineShop.DataLayer.ViewModels;
using OnlineShop.Utility.Roles;
using OnlineShop.Web.Identity;

namespace OnlineShop.Web.Areas.Api.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.User)]
    public class CartController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ICartsRepository _carts;
        private readonly ICartItemsRepository _cartItems;

        public CartController(UserManager<IdentityUser> userManager, ICartsRepository carts, ICartItemsRepository cartItems)
        {
            _userManager = userManager;
            _carts = carts;
            _cartItems = cartItems;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var GetUser = await _userManager.GetUserAsync(User);
            CartViewDTO dto;

            var GetCart = await _carts.Find(c => c.UserId == GetUser.Id);

            if (GetCart == null)
            {
                dto = new CartViewDTO()
                {
                    cart = null,
                    CartItems = null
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
        [HttpPost]
        public async Task<IActionResult> Add()
        {

            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> Update()
        {

            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> Remove()
        {

            return Ok();
        }
    }
}
