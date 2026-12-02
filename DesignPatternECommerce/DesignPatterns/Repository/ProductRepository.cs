using DesignPatternECommerce.Context;
using DesignPatternECommerce.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesignPatternECommerce.DesignPatterns.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Product>> GetProductsWithCategoryAsync()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }
    }
}