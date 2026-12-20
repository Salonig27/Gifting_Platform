using Birdbox.DTOs;

namespace Birdbox.Services.Interfaces
{
    public interface IRecipientService
    {
        Task<RecipientResponseDto> CreateAsync(CreateRecipientDto dto);
    }
}