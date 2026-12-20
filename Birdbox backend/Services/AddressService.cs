using Birdbox.DataAccess.Interfaces;
using Birdbox.DTOs;
using Birdbox.Models;
using Birdbox.Services.Interfaces;

namespace Birdbox.Services
{
    public class AddressService : IAddressService
    {
        private readonly IAddressDataAccess _addressDataAccess;
        private readonly IRecipientDataAccess _recipientDataAccess;

        public AddressService(IAddressDataAccess addressDataAccess, IRecipientDataAccess recipientDataAccess)
        {
            _addressDataAccess = addressDataAccess;
            _recipientDataAccess = recipientDataAccess;
        }

        public async Task<AddressResponseDto> CreateAsync(CreateAddressDto dto)
        {
            var recipientExists = await _recipientDataAccess.ExistsAsync(dto.RecipientId);

            if (!recipientExists)
            {
                throw new KeyNotFoundException($"Recipient with ID {dto.RecipientId} was not found.");
            }

            var address = new AddressDetail
            {
                RecipientId = dto.RecipientId,
                AddressLine1 = dto.AddressLine1,
                AddressLine2 = dto.AddressLine2,
                Country = dto.Country,
                ZipCode = dto.ZipCode,
                City = dto.City,
                State = dto.State
            };

            var addressId = await _addressDataAccess.CreateAsync(address);

            return new AddressResponseDto
            {
                Id = addressId,
                RecipientId = address.RecipientId,
                AddressLine1 = address.AddressLine1,
                AddressLine2 = address.AddressLine2,
                Country = address.Country,
                ZipCode = address.ZipCode,
                City = address.City,
                State = address.State
            };
        }
    }
}