using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;
using OnlineShop.DataLayer.Service;
using OnlineShop.Utility.Roles;

namespace OnlineShop.Web.Areas.Api.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class StockController : ControllerBase
    {
        private readonly IProductStockRepository _productStockRepository;

        public StockController(IProductStockRepository productStockRepository)
        {
            _productStockRepository = productStockRepository;
        }

        [HttpGet("GetStockById/{id}")]
        public async Task<IActionResult> GetStockById(string id)
        {
            var stock = await _productStockRepository.Find(s => s.Id == id);
            if (stock == null)
                return NotFound("Stock not found.");
            return Ok(stock);
        }


        [HttpPost]
        public async Task<IActionResult> AddStock(Stock stock)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _productStockRepository.Add(stock);

            return Ok();
        }

        [HttpPut("EditStock/{id}")]
        public async Task<IActionResult> EditStock(Stock stock)
        {
            if (stock == null)
            {
                return BadRequest();
            }

            var existingStock = await _productStockRepository.Find(s => s.Id == stock.Id);

            if (existingStock == null)
            {
                return NotFound("Stock not found.");
            }

            await _productStockRepository.Edit(stock);
            return NoContent();
        }

        [HttpDelete("DeleteStock/{id}")]
        public async Task<IActionResult> DeleteStock(string id)
        {
            var stock = await _productStockRepository.Find(s => s.Id == id);
            if (stock == null)
                return NotFound("Stock not found.");

            await _productStockRepository.Delete(stock);
            return NoContent();
        }
    }
}
