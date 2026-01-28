using OnlineShop.Data;
using OnlineShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;


namespace OnlineShop.services
{
    public class ProductService : IProductService

    {
        private readonly ApplicationDbContext _db;
        public ProductService(ApplicationDbContext db) => _db = db;
        public async Task<IEnumerable<Product>> GetAllAsync(int page = 1, int pageSize = 20)
        {
            return await _db.Products.OrderBy(p => p.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            
        }

        public async Task<Product?> GetByIdAsync(int id) => await _db.Products.FindAsync(id);

        public async Task<Product> CreateAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return product;
        }

        public async Task UpdateAsync(Product product)
        {  _db.Products.Update(product);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
                
            if (p != null)
            {
                _db.Products.Remove(p);
                await _db.SaveChangesAsync();
            }

                
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _db.Categories
                .Include(c => c.Products)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        public int GetStock(int productId)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == productId);
            return product?.Stock?? 0;
        }




    }
}
