using Birdbox.DataAccess.Interfaces;
using Birdbox.DTOs;
using Birdbox.Models;
using Birdbox.Services.Interfaces;

namespace Birdbox.Services
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IOrderDetailDataAccess _orderDetailDataAccess;
        private readonly IProductDataAccess _productDataAccess;
        private readonly IRecipientDataAccess _recipientDataAccess;

        public OrderDetailService(IOrderDetailDataAccess orderDetailDataAccess, IProductDataAccess productDataAccess, IRecipientDataAccess recipientDataAccess)
        {
            _orderDetailDataAccess = orderDetailDataAccess;
            _productDataAccess = productDataAccess;
            _recipientDataAccess = recipientDataAccess;
        }

        public async Task<OrderDetailResponseDto> CreateAsync(CreateOrderDetailDto dto)
        {
            var product = await _productDataAccess.GetByIdAsync(dto.ProductId);

            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {dto.ProductId} was not found.");
            }

            var recipientExists = await _recipientDataAccess.ExistsAsync(dto.RecipientId);

            if (!recipientExists)
            {
                throw new KeyNotFoundException($"Recipient with ID {dto.RecipientId} was not found.");
            }

            var options = await _productDataAccess.GetOptionByIdAsync(dto.ProductOptionSelectedId);

            if (options == null)
            {
                throw new KeyNotFoundException(
                    $"Product option with ID {dto.ProductOptionSelectedId} was not found.");
            }

            var selectedOption = await _productDataAccess.GetOptionByIdAsync(dto.ProductOptionSelectedId);

            if (selectedOption == null)
            {
                throw new KeyNotFoundException($"Product option with ID {dto.ProductOptionSelectedId} was not found.");
            }

            var orderDetail = new OrderDetail
            {
                ProductId = dto.ProductId,
                ProductOptionSelectedId = dto.ProductOptionSelectedId,
                RecipientId = dto.RecipientId
            };

            var orderDetailId = await _orderDetailDataAccess.CreateAsync(orderDetail);

            return new OrderDetailResponseDto
            {
                Id = orderDetailId,
                ProductId = orderDetail.ProductId,
                ProductOptionSelectedId = orderDetail.ProductOptionSelectedId,
                RecipientId = orderDetail.RecipientId
            };
        }
    }
}