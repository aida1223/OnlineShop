using OnlineShop.Models;

namespace OnlineShop.services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>>
        GetAllAsync(int page = 1, int pageSize = 20);
        Task<Product?>GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
        Task<List<Category>> GetCategoriesAsync();
        int GetStock(int productId);

    }
}
