using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Business.Dtos.Checkout;
using OnlineShop.Business.Services.CheckOutService;
using OnlineShop.Business.Services.TransactionService;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;
using OnlineShop.Utility.Roles;
using OnlineShop.Web.DTO.Checkout;

namespace OnlineShop.Web.Areas.Api.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CheckoutController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private object _locker = new();
        private readonly IProductStockRepository _productStockRepository;
        private readonly ICartsRepository _cartsRepository;
        private readonly ICartItemsRepository _cartItemsRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemsRepository _orderItemsRepository;
        private readonly ITransactionRepository _transactionRepository;

        public CheckoutController(UserManager<IdentityUser> userManager, IProductStockRepository productStockRepository, ICartsRepository cartsRepository, ICartItemsRepository cartItemsRepository, IOrderRepository orderRepository, IOrderItemsRepository orderItemsRepository, ITransactionRepository transactionRepository)
        {
            _userManager = userManager;
            _productStockRepository = productStockRepository;
            _cartsRepository = cartsRepository;
            _cartItemsRepository = cartItemsRepository;
            _orderRepository = orderRepository;
            _orderItemsRepository = orderItemsRepository;
            _transactionRepository = transactionRepository;
        }

        [HttpGet("CheckoutCart")]
        public async Task<IActionResult> CheckoutCart()
        {
            var getuser = await _userManager.GetUserAsync(User);
            if (getuser == null)
            {
                return Unauthorized();
            }

            var getCart = await _cartsRepository.Find(c => c.UserId == getuser.Id);

            if (getCart == null)
            {
                return NotFound("Cart Is empty.");
            }

            var getCartItems = await _cartItemsRepository.Where(c => c.CartId == getCart.Id).AsNoTracking().ToListAsync();

            if (getCartItems.Count == 0)
            {
                return BadRequest("Cart Items is empty.");
            }

            CheckoutBusiness checkoutService = new CheckoutBusiness();

            var getCheckout = checkoutService.CheckoutUserCart(new()
            {
                cart = getCart,
                cartitems = getCartItems
            });

            if (!getCheckout.Status)
            {
                return BadRequest(getCheckout.Response);
            }

            //TODO:UsePaymentGateWay.
            TransactionBusiness transactionservice = new TransactionBusiness();

            Transactions transaction= transactionservice.CreateTransaction(new()
            {
                UserId = getuser.Id,
                Authority = Guid.NewGuid().ToString(),
                TransactionDate = DateTime.Now,
                Amount = getCheckout.Order.TotalPrice
            });

            getCheckout.Order.TransactionId = transaction.Id;

            await _transactionRepository.Add(transaction);
            await _orderRepository.Add(getCheckout.Order);
            await _orderItemsRepository.AddRange(getCheckout.OrderItems);
            await _cartsRepository.Delete(getCart);


            return Ok();
        }

        [HttpPost("CheckoutOrder")]

        public async Task<IActionResult> CheckoutOrder(CheckoutRequest? request)
        {
            Monitor.Enter(_locker);
            if (request == null)
            {
                return BadRequest("Request Is empty.");
            }

            var getUser = await _userManager.GetUserAsync(User);
            
            if (getUser == null)
            {
                return Unauthorized();
            }

            var getOrder =await _orderRepository
                .Where(c => c.UserId == getUser.Id)
                .Where(c => c.Status == OrderStatus.Pending)
                .AsNoTracking()
                .FirstOrDefaultAsync(c=>c.Id == request.OrderId);

            if (getOrder == null)
            {
                return NotFound();
            }

            var getOrderItems =await _orderItemsRepository.Where(c => c.OrderId == getOrder.Id).AsNoTracking().ToListAsync();

            CheckoutBusiness checkoutService = new();
            var getCheckoutRequest = checkoutService.CheckoutOrder(new()
            {
                Order = getOrder,
                OrderItems = getOrderItems,
                Transaction = getOrder.Transaction,
            });

            if (!getCheckoutRequest.Status)
            {
                return BadRequest(new {getCheckoutRequest.Status,getCheckoutRequest.Response});
            }

            await _orderRepository.Edit(getCheckoutRequest.Order);
            await _transactionRepository.Edit(getCheckoutRequest.Transaction);

            if (getCheckoutRequest.Stock.Count > 0)
            {
                await _productStockRepository.EditRange(getCheckoutRequest.Stock);
            }

            if (Monitor.IsEntered(_locker))
            {
                Monitor.Exit(_locker);
            }

            return Ok();
        }

    }

}
