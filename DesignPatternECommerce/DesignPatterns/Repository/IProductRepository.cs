using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Repository
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<Product>> GetProductsWithCategoryAsync();
    }
}