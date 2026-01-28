using OnlineShop.Models;

namespace OnlineShop.services
{
    public interface ICategoryService
    {
        public Task<IEnumerable<Category>>
        GetAllAsync(int page = 1, int PageSize = 20);
        Task<Category?> GetByIdAsync(int id);
        Task<Category> CreateAsync(Category category);
        Task UpdateAsync(Category categoy);
        Task DeleteAsync(int id);
    }
}
