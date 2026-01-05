using Microsoft.EntityFrameworkCore;
using ProductCategoryManagementSystem.Models;

namespace ProductCategoryManagementSystem.Data
{
    public class ProductCategoryDbContext : DbContext
    {
        public ProductCategoryDbContext(DbContextOptions<ProductCategoryDbContext> options) : base(options)
        {

        }
        public DbSet<Category> TblCategory {get;set;}
        public DbSet<Product> Products { get;set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasMany(c=> c.Products)        // Each Product has one Category
                .WithOne(p => p.Category)      // Each Category has many Products
                .HasForeignKey(p => p.Cat_ID);  // Foreign Key in Product table
        }
    }
}
