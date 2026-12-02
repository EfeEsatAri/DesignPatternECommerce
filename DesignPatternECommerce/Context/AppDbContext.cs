using DesignPatternECommerce.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace DesignPatternECommerce.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<ProductSection> ProductSections { get; set; }
        public DbSet<QualitySection> QualitySections { get; set; }
        public DbSet<BlogSection> BlogSections { get; set; }
        public DbSet<SaleSection> SaleSections { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<InstagramSection> InstagramSections { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Precision Ayarı (Para birimleri için)
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // Organik Çiftlik Temasına Uygun Örnek Başlangıç Verileri (Seed Data)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Organik Meyveler", Description = "Taze ve mevsiminde toplanmış meyveler" },
                new Category { CategoryId = 2, CategoryName = "Taze Sebzeler", Description = "Günlük çiftlik üretimi sebzeler" },
                new Category { CategoryId = 3, CategoryName = "Yeşillik & Otlar", Description = "İlaçsız yetiştirilen taze yeşillikler" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Amasya Elması", Price = 45.00m, Stock = 150, Unit = "Kg", IsOrganic = true, CategoryId = 1, ImageUrl = "/images/apple.jpg" },
                new Product { ProductId = 2, ProductName = "Çanakkale Domatesi", Price = 35.50m, Stock = 200, Unit = "Kg", IsOrganic = true, CategoryId = 2, ImageUrl = "/images/tomato.jpg" },
                new Product { ProductId = 3, ProductName = "Köy Maydanozu", Price = 12.00m, Stock = 80, Unit = "Demet", IsOrganic = true, CategoryId = 3, ImageUrl = "/images/parsley.jpg" }
            );
        }
    }
}