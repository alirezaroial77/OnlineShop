using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Repository;
using OnlineShop.Utility.Roles;

namespace OnlineShop.Web.Areas.Api.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.User)]
    public class OrderController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IOrderRepository _orderRepository;

        public OrderController(UserManager<IdentityUser> userManager, IOrderRepository orderRepository)
        {
            _userManager = userManager;
            _orderRepository = orderRepository;
        }
        [HttpGet("GetUserOrder")]
        public async Task<IActionResult> GetUserOrder()
        {
            var getuser = await _userManager.GetUserAsync(User);
            if (getuser == null)
            {
                return Unauthorized();
            }

            var getUserOrder =await _orderRepository.Where(c => c.UserId == getuser.Id).AsNoTracking().ToListAsync();
            
            return Ok(getUserOrder);
        }
    }
}
