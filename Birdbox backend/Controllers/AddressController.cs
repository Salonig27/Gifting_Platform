using Birdbox.DTOs;
using Birdbox.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Birdbox.Controllers
{
    [ApiController]
    [Route("api/addresses")]
    public class AddressesController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressesController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAddressDto dto)
        {
            var address = await _addressService.CreateAsync(dto);

            return StatusCode(StatusCodes.Status201Created, address);
        }
    }
}