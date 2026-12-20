using Birdbox.Models;

namespace Birdbox.DataAccess.Interfaces
{
    public interface IProductDataAccess
    {
        Task<IEnumerable<Product>> GetAllAsync( string? search);

        Task<Product?> GetByIdAsync(int id);

        Task<int> CreateAsync(Product product);

        Task<bool> UpdateAsync(Product product);

        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<ProductOptionGroup>> GetOptionGroupsByProductIdAsync(int productId);

        Task<int> CreateOptionGroupAsync(ProductOptionGroup optionGroup);

        Task<int> CreateOptionAsync(ProductOption option);

        Task<IEnumerable<ProductOption>> GetOptionsByGroupIdAsync(int groupId);

        Task<ProductOption?> GetOptionByIdAsync(int optionId);

    }
}