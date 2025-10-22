using EMC.Application.AppService.Interfaces;
using EMC.BuildingBlocks.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace EMC.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrivateController : ApiController
    {
        private readonly IAddressClientWrapper _addresExternal;
        private readonly ILogger<PrivateController> _logger;
        public PrivateController(IAddressClientWrapper addresExternal, ILogger<PrivateController> logger)
        {
            _addresExternal = addresExternal;
            _logger = logger;
        }
        [HttpPost("AddressCreate")]
        public async Task<IActionResult> AddressCreate(AddressAppModel addressDto)
        {


            var address = new Address.Protos.CreateAddressRequest
            {
                AddressId = addressDto?.AddressId,
                City = addressDto?.CityId ?? 0,
                Floor = addressDto?.Floor ?? string.Empty,
                FloorLetter = addressDto?.FloorLetter ?? string.Empty,
                Street = addressDto?.Street ?? string.Empty,
                StreetNumber = addressDto?.StreetNumber ?? string.Empty,
                Zipcode = addressDto?.ZipCode ?? string.Empty,
                Complement = addressDto?.Complement ?? string.Empty
            };
            var addressRespons = await _addresExternal.CreateAddressAsync(address);
            if (addressRespons == null)
            {
                return BadRequest("address, it was not created correctly.");
            }
            return Ok(addressRespons);
        }
    }
}
