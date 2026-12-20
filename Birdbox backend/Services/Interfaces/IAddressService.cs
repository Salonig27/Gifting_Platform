using Birdbox.DTOs;

namespace Birdbox.Services.Interfaces
{
    public interface IAddressService
    {
        Task<AddressResponseDto> CreateAsync(CreateAddressDto dto);
    }
}