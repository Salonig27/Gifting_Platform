using Birdbox.DTOs;
using Birdbox.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Birdbox.Controllers
{
    [ApiController]
    [Route("api/order-details")]
    public class OrderDetailsController : ControllerBase
    {
        private readonly IOrderDetailService _orderDetailService;

        public OrderDetailsController(IOrderDetailService orderDetailService)
        {
            _orderDetailService = orderDetailService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDetailDto dto)
        {
            var orderDetail = await _orderDetailService.CreateAsync(dto);

            return StatusCode(StatusCodes.Status201Created, orderDetail);
        }
    }
}