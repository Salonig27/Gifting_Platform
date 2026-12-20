using Birdbox.DTOs;

namespace Birdbox.Services.Interfaces
{
    public interface IOrderDetailService
    {
        Task<OrderDetailResponseDto> CreateAsync(CreateOrderDetailDto dto);
    }
}