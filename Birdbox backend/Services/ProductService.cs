using Birdbox.DataAccess.Interfaces;
using Birdbox.DTOs;
using Birdbox.Models;
using Birdbox.Services.Interfaces;

namespace Birdbox.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductDataAccess _productDataAccess;

        public ProductService( IProductDataAccess productDataAccess )
        {
            _productDataAccess = productDataAccess;
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product = await _productDataAccess.GetByIdAsync(id);

            if (product == null)
            {
                return null;
            }

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                ProcessingTime = product.ProcessingTime,
                Price = product.Price,
                Status = product.Status,
                ImagePath = product.ImagePath,
                CreatedDate = product.CreatedDate,
                ModifiedDate = product.ModifiedDate
            };
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync(string? search)
        {
            var products = await _productDataAccess.GetAllAsync(search);

            return products.Select(product => new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                ProcessingTime = product.ProcessingTime,
                Price = product.Price,
                Status = product.Status,
                ImagePath = product.ImagePath,
                CreatedDate = product.CreatedDate,
                ModifiedDate = product.ModifiedDate
            });
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                ProcessingTime = dto.ProcessingTime,
                Price = dto.Price,
                Status = "Active",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "System",
                ImagePath = dto.ImagePath,
                Deleted = false
            };

            var productId = await _productDataAccess.CreateAsync(product);

            product.Id = productId;

            foreach (var optionGroupDto in dto.OptionGroups)
            {
                var optionGroup = new ProductOptionGroup
                {
                    ProductId = productId,
                    Name = optionGroupDto.Name,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = "System",
                    Deleted = false
                };

                var optionGroupId = await _productDataAccess.CreateOptionGroupAsync(optionGroup);

                foreach (var value in optionGroupDto.Values)
                {
                    var option = new ProductOption
                    {
                        ProductOptionGroupId = optionGroupId,
                        Value = value,
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = "System",
                        Deleted = false
                    };

                    await _productDataAccess.CreateOptionAsync(option);
                }
            }

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                ProcessingTime = product.ProcessingTime,
                Price = product.Price,
                Status = product.Status,
                ImagePath = product.ImagePath,
                CreatedDate = product.CreatedDate,
                ModifiedDate = product.ModifiedDate
            };
        }

        public async Task<ProductResponseDto?> UpdateAsync(int id, UpdateProductDto dto)
        {
            var existingProduct = await _productDataAccess.GetByIdAsync(id);

            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.Name = dto.Name;
            existingProduct.Description = dto.Description;
            existingProduct.CategoryId = dto.CategoryId;
            existingProduct.ProcessingTime = dto.ProcessingTime;
            existingProduct.Price = dto.Price;
            existingProduct.Status = dto.Status;
            existingProduct.ImagePath = dto.ImagePath;
            existingProduct.ModifiedDate = DateTime.UtcNow;
            existingProduct.ModifiedBy = "System";

            var updated = await _productDataAccess.UpdateAsync(existingProduct);

            if (!updated)
            {
                return null;
            }

            return new ProductResponseDto
            {
                Id = existingProduct.Id,
                Name = existingProduct.Name,
                Description = existingProduct.Description,
                CategoryId = existingProduct.CategoryId,
                ProcessingTime = existingProduct.ProcessingTime,
                Price = existingProduct.Price,
                Status = existingProduct.Status,
                ImagePath = existingProduct.ImagePath,
                CreatedDate = existingProduct.CreatedDate,
                ModifiedDate = existingProduct.ModifiedDate
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingProduct = await _productDataAccess.GetByIdAsync(id);

            if (existingProduct == null)
            {
                return false;
            }

            return await _productDataAccess.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProductOptionGroupResponseDto>>GetOptionGroupsByProductIdAsync(int productId)
        {
            var product = await _productDataAccess.GetByIdAsync(productId);

            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {productId} was not found.");
            }

            var groups = await _productDataAccess.GetOptionGroupsByProductIdAsync(productId);

            var response = new List<ProductOptionGroupResponseDto>();

            foreach (var group in groups)
            {
                var options =
                    await _productDataAccess.GetOptionsByGroupIdAsync(group.Id);

                response.Add(new ProductOptionGroupResponseDto
                {
                    Id = group.Id,
                    Name = group.Name,
                    Options = options.Select(option => new ProductOptionResponseDto
                    {
                        Id = option.Id,
                        Value = option.Value,
                    }).ToList()
                });
            }

            return response;
        }

    }
}