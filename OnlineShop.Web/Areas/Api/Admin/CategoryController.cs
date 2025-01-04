using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;
using OnlineShop.Utility.Roles;

namespace OnlineShop.Web.Areas.Api.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class CategoryController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(UserManager<IdentityUser> userManager, ICategoryRepository categoryRepository)
        {
            _userManager = userManager;
            _categoryRepository = categoryRepository;
        }
        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetCategories()
        {
            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            var GetAll = _categoryRepository.GetAll().ToList();

            return Ok(GetAll);

        }

        [HttpPost("AddCategory")]
        public async Task<IActionResult> AddCategory(Category? category)
        {
            if (category == null)
            {
                return BadRequest();
            }
            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            await _categoryRepository.Add(category);

            return Ok();
        }

        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory(Category? category)
        {
            if (category == null)
            {
                return BadRequest();
            }
            var getUser = await _userManager.GetUserAsync(User);
            if (getUser == null)
            {
                return Unauthorized();
            }

            var getcategory = await _categoryRepository.Any(c => c.Id == category.Id);

            if (!getcategory)
            {
                return NotFound();
            }

            await _categoryRepository.Edit(category);

            return Ok();
        }
        [HttpDelete("RemoveCategory")]
        public async Task<IActionResult> RemoveCategory(string? categoryId)
        {
            if (string.IsNullOrEmpty(categoryId))
            {
                return BadRequest();
            }

            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getcategory = await _categoryRepository.Find(c => c.Id == categoryId);

            if (getcategory == null)
            {
                return NotFound();
            }

            await _categoryRepository.Delete(getcategory);

            return Ok();
        }

    }
}
