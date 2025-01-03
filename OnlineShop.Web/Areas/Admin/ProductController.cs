using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;
using OnlineShop.Utility.Roles;

namespace OnlineShop.Web.Areas.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class ProductController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAddressRepository _addressRepository;
        private readonly ICartsRepository _carts;
        private readonly ICartItemsRepository _cartItems;
        private readonly IProductRepository _productRepository;
        private readonly IProductVariantRepository _productVariantRepository;

        public ProductController(UserManager<IdentityUser> userManager, IAddressRepository addressRepository, ICartsRepository carts, ICartItemsRepository cartItems, IProductRepository productRepository, IProductVariantRepository productVariantRepository)
        {
            _userManager = userManager;
            _addressRepository = addressRepository;
            _carts = carts;
            _cartItems = cartItems;
            _productRepository = productRepository;
            _productVariantRepository = productVariantRepository;
        }

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            var getProducts = _productRepository.GetAll().ToList();

            return Ok(getProducts);
        }

        [HttpGet("GetProduct")]
        public async Task<IActionResult> GetProduct(string? ProductId)
        {
            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            var getProduct =await _productRepository.Find(c => c.Id == ProductId);

            return Ok(getProduct);

        }

        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct(Product? product)
        {
            if (product == null)
            {
                return BadRequest();
            }
            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            await _productRepository.Add(product);

            return Ok();
        }

        [HttpPut("UpdateVariant")]
        public async Task<IActionResult> UpdateVariant(Product_Variant? productVariant)
        {
            if (productVariant == null)
            {
                return BadRequest();
            }
            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            var getProduct = await _productVariantRepository.Any(c => c.Id == productVariant.Id);
            
            if (!getProduct)
            {
                return NotFound();
            }

            await _productVariantRepository.Edit(productVariant);

            return Ok();
        }

        [HttpPost("AddVariant")]
        public async Task<IActionResult> AddVariant(Product_Variant? productVariant)
        {
            if (productVariant == null)
            {
                return BadRequest();
            }

            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            await _productVariantRepository.Add(productVariant);

            return Ok();
        }

        [HttpPut("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct(Product? product)
        {
            if (product == null)
            {
                return BadRequest();
            }
            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            var getProduct = await _productRepository.Any(c => c.Id == product.Id);

            if (!getProduct)
            {
                return NotFound();
            }

            await _productRepository.Edit(product);

            return Ok();
        }

        [HttpDelete("RemoveProduct")]
        public async Task<IActionResult> RemoveProduct(string? ProductId)
        {
            if (String.IsNullOrEmpty(ProductId))
            {
                return BadRequest();
            }

            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getProduct =await _productRepository.Find(c => c.Id == ProductId);

            if (getProduct == null)
            {
                return NotFound();
            }

            await _productRepository.Delete(getProduct);

            return Ok();
        }
        [HttpDelete("RemoveProductVariant")]
        public async Task<IActionResult> RemoveProductVariant(string? RemoveProductVariantId)
        {
            if (String.IsNullOrEmpty(RemoveProductVariantId))
            {
                return BadRequest();
            }

            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getProduct = await _productVariantRepository.Find(c => c.Id == RemoveProductVariantId);

            if (getProduct == null)
            {
                return NotFound();
            }

            await _productVariantRepository.Delete(getProduct);

            return Ok();
        }
    }
}
