using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Repository;
using OnlineShop.Utility.Roles;

namespace OnlineShop.Web.Areas.Api.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemsRepository _orderItemsRepository;

        public OrderController(IOrderRepository orderRepository, IOrderItemsRepository orderItemsRepository)
        {
            _orderRepository = orderRepository;
            _orderItemsRepository = orderItemsRepository;
        }

        [HttpGet("GetAllOrders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var getorders = _orderRepository.GetAll().ToList();

            return Ok(getorders);
        }

        [HttpGet("GetOrderItems")]
        public async Task<IActionResult> GetOrderItems(string? OrderId)
        {
            if (String.IsNullOrEmpty(OrderId))
            {
                return BadRequest();
            }

            var getOrderItems = await _orderItemsRepository.Where(c => c.OrderId == OrderId).ToListAsync();
            
            return Ok(getOrderItems);

        }
        [HttpPut("UpdateOrderStatus")]
        public async Task<IActionResult> UpdateOrderStatus(string id, OrderStatus status)
        {
            var order = await _orderRepository.Find(o => o.Id == id);
            if (order == null)
                return NotFound("Order not found");

            order.Status = status;
            order.LastUpdate = DateTime.UtcNow;

            await _orderRepository.Edit(order);
            return Ok();
        }

        [HttpPut("UpdateOrderItemStatus")]
        public async Task<IActionResult> UpdateOrderItemStatus(string id, OrderItemStatus status)
        {
            var orderItem = await _orderItemsRepository.Find(oi => oi.Id == id);
            if (orderItem == null)
                return NotFound("Order item not found");

            orderItem.Status = status;

            await _orderItemsRepository.Edit(orderItem);
            return Ok();
        }

        [HttpPut("EditOrder")]
        public async Task<IActionResult> EditOrder(OrderUpdateDto dto)
        {
            var order = await _orderRepository.Find(o => o.Id == dto.Id);
            if (order == null)
                return NotFound("Order not found");

            order.Status = dto.Status;
            order.AddressId = dto.AddressId ?? order.AddressId;
            order.TransactionId = dto.TransactionId ?? order.TransactionId;
            order.TotalPrice = dto.TotalPrice ?? order.TotalPrice;

            order.LastUpdate = DateTime.UtcNow;

            await _orderRepository.Edit(order);
            return Ok();
        }

        [HttpPut("EditOrderItem")]
        public async Task<IActionResult> EditOrderItem(OrderItemUpdateDto dto)
        {
            var orderItem = await _orderItemsRepository.Find(oi => oi.Id == dto.Id);
            if (orderItem == null)
                return NotFound("Order item not found");

            orderItem.Status = dto.Status;
            orderItem.Quantity = dto.Quantity ?? orderItem.Quantity;
            orderItem.UnitPrice = dto.UnitPrice ?? orderItem.UnitPrice;

            await _orderItemsRepository.Edit(orderItem);
            return Ok();
        }
        [HttpDelete("DeleteOrder")]
        public async Task<IActionResult> DeleteOrder(string? OrderId)
        {
            if (String.IsNullOrEmpty(OrderId))
            {
                return BadRequest();
            }

            var getOrder = await _orderRepository.Where(c => c.Id == OrderId).FirstOrDefaultAsync();

            if (getOrder == null)
            {
                return NotFound();
            }

            await _orderRepository.Delete(getOrder);

            return Ok();

        }
    }
}
