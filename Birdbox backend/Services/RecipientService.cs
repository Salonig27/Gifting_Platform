using Birdbox.DataAccess.Interfaces;
using Birdbox.DTOs;
using Birdbox.Models;
using Birdbox.Services.Interfaces;

namespace Birdbox.Services
{
    public class RecipientService : IRecipientService
    {
        private readonly IRecipientDataAccess _recipientDataAccess;

        public RecipientService(IRecipientDataAccess recipientDataAccess)
        {
            _recipientDataAccess = recipientDataAccess;
        }

        public async Task<RecipientResponseDto> CreateAsync(CreateRecipientDto dto)
        {
            var recipient = new RecipientDetail
            {
                Email = dto.Email,
                Name = dto.Name,
                Company = dto.Company
            };

            var recipientId = await _recipientDataAccess.CreateAsync(recipient);

            return new RecipientResponseDto
            {
                Id = recipientId,
                Email = recipient.Email,
                Name = recipient.Name,
                Company = recipient.Company
            };
        }
    }
}