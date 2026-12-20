using Birdbox.Models;

namespace Birdbox.DataAccess.Interfaces
{
    public interface IOrderDetailDataAccess
    {
        Task<int> CreateAsync(OrderDetail orderDetail);
    }
}