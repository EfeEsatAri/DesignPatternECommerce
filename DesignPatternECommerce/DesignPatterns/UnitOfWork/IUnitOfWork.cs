using DesignPatternECommerce.DesignPatterns.Repository;
using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<ProductSection> ProductSections { get; }
        IGenericRepository<QualitySection> QualitySections { get; }
        IGenericRepository<BlogSection> BlogSections { get; }
        IGenericRepository<SaleSection> SaleSections { get; }
        IGenericRepository<Testimonial> Testimonials { get; }
        IGenericRepository<InstagramSection> InstagramSections { get; }
        Task<int> SaveAsync();
        IGenericRepository<T> GetRepository<T>() where T : class;
        IGenericRepository<CartItem> CartItems { get; }
        IGenericRepository<Order> Orders { get; }
        IGenericRepository<OrderItem> OrderItems { get; }
    }
}