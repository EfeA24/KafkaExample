using ECommerce.Model;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.ProductService.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductModel>().HasData(
                new ProductModel
                {
                    Id = 1,
                    Name = "Shirt",
                    Price = 20,
                    Quantity = 10
                },
                new ProductModel
                {
                    Id = 2,
                    Name = "Pants",
                    Price = 25,
                    Quantity = 25
                },
                new ProductModel
                {
                    Id = 3,
                    Name = "Polo",
                    Price = 15,
                    Quantity = 25
                }
            );
        }

        public DbSet<ProductModel> Products { get; set; }
    }
}
