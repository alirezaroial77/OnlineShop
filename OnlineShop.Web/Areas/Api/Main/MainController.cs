using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DataLayer.Repository;

namespace OnlineShop.Web.Areas.Api.Main
{
    [Route("api/[controller]")]
    [ApiController]
    public class MainController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public MainController(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }
        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var getProducts = _productRepository.GetAll().ToList();

            return Ok(getProducts);
        }

        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetCategories()
        {

            var GetAll = _categoryRepository.GetAll().ToList();

            return Ok(GetAll);

        }
    }
}
