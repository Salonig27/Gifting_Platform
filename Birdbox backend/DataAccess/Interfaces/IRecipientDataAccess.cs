using Birdbox.Models;

namespace Birdbox.DataAccess.Interfaces
{
    public interface IRecipientDataAccess
    {
        Task<int> CreateAsync(RecipientDetail recipient);

        Task<bool> ExistsAsync(int id);
    }
}