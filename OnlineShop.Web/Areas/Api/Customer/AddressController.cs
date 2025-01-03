using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.DataLayer.Enums;
using OnlineShop.DataLayer.Model;
using OnlineShop.DataLayer.Repository;
using OnlineShop.Utility.Roles;
using OnlineShop.Web.DTO.Address;

namespace OnlineShop.Web.Areas.Api.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.User)]
    public class AddressController : ControllerBase
    {
        private readonly ILogger<AddressController> _logger;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ICartsRepository _cartsRepository;
        private readonly IAddressRepository _addressRepository;

        public AddressController(ILogger<AddressController> logger, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, ICartsRepository cartsRepository, IAddressRepository addressRepository)
        {
            _logger = logger;
            _signInManager = signInManager;
            _userManager = userManager;
            _cartsRepository = cartsRepository;
            _addressRepository = addressRepository;
        }

        [HttpGet("Address")]
        public async Task<IActionResult> GetAll()
        {
            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getAddress = _addressRepository.GetUserAddress(getUser.Id).ToList();


            return Ok(getAddress);
        }

        [HttpPost("AddAddress")]
        public async Task<IActionResult> AddAddress(AddAddressRequest? request)
        {
            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            Address address = new Address()
            {
                UserId = getUser.Id,
                Country = request.Country,
                City = request.City,
                Street = request.Street,
                PostalCode = request.PostalCode,
                Status = AddressStatus.Active
            };

            await _addressRepository.Add(address);

            return Ok();

        }

        [HttpPatch("UpdateAddress")]
        public async Task<IActionResult> UpdateAddress(UpdateAddressRequest? request)
        {
            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getAddress = await _addressRepository
                .Where(c => c.Status == AddressStatus.Active)
                .Where(c=>c.UserId==getUser.Id)
                .FirstOrDefaultAsync(c => c.Id == request.AddressId);

            getAddress.Country = request.Country;
            getAddress.City = request.City;
            getAddress.Street = request.Street;

            await _addressRepository.Edit(getAddress);

            return Ok();
        }

        [HttpPatch("InActiveAddress")]
        public async Task<IActionResult> InActiveAddress(string? AddressId)
        {
            if (String.IsNullOrEmpty(AddressId))
            {
                return BadRequest();
            }

            var getUser = await _userManager.GetUserAsync(User);

            if (getUser == null)
            {
                return Unauthorized();
            }

            var getAddress = await _addressRepository
                .Where(c => c.UserId == getUser.Id)
                .Where(c => c.Status == AddressStatus.Active)
                .Where(c => c.Id == AddressId).FirstOrDefaultAsync();

            if (getAddress == null)
            {
                return NotFound();
            }

            getAddress.Status = AddressStatus.Inactive;

            await _addressRepository.Edit(getAddress);

            return Ok();
        }
    }
}
