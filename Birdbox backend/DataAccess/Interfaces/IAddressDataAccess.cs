using Birdbox.Models;

namespace Birdbox.DataAccess.Interfaces
{
    public interface IAddressDataAccess
    {
        Task<int> CreateAsync(AddressDetail address);
    }
}