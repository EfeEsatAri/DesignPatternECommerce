using DesignPatternECommerce.Context;
using DesignPatternECommerce.DesignPatterns.Repository;
using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private ProductRepository? _productRepository;
        private GenericRepository<Category>? _categoryRepository;
        private GenericRepository<CartItem>? _cartItemRepository;
        private GenericRepository<Order>? _orderRepository;
        private GenericRepository<OrderItem>? _orderItemRepository;
        private GenericRepository<ProductSection>? _productSectionRepository;
        private GenericRepository<QualitySection>? _qualitySectionRepository;
        private GenericRepository<BlogSection>? _blogSectionRepository;
        private GenericRepository<SaleSection>? _saleSectionRepository;
        private GenericRepository<Testimonial>? _testimonialRepository;
        private GenericRepository<InstagramSection>? _instagramSectionRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IProductRepository Products =>
            _productRepository ??= new ProductRepository(_context);

        public IGenericRepository<Category> Categories =>
            _categoryRepository ??= new GenericRepository<Category>(_context);

        public IGenericRepository<CartItem> CartItems =>
            _cartItemRepository ??= new GenericRepository<CartItem>(_context);

        public IGenericRepository<Order> Orders =>
            _orderRepository ??= new GenericRepository<Order>(_context);

        public IGenericRepository<OrderItem> OrderItems =>
            _orderItemRepository ??= new GenericRepository<OrderItem>(_context);

        public IGenericRepository<ProductSection> ProductSections =>
            _productSectionRepository ??= new GenericRepository<ProductSection>(_context);

        public IGenericRepository<QualitySection> QualitySections =>
           _qualitySectionRepository ??= new GenericRepository<QualitySection>(_context);

        public IGenericRepository<BlogSection> BlogSections =>
           _blogSectionRepository ??= new GenericRepository<BlogSection>(_context);

        public IGenericRepository<SaleSection> SaleSections =>
           _saleSectionRepository ??= new GenericRepository<SaleSection>(_context);

        public IGenericRepository<Testimonial> Testimonials =>
           _testimonialRepository ??= new GenericRepository<Testimonial>(_context);

        public IGenericRepository<InstagramSection> InstagramSections =>
           _instagramSectionRepository ??= new GenericRepository<InstagramSection>(_context);

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public IGenericRepository<T> GetRepository<T>() where T : class
        {
            return new GenericRepository<T>(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}