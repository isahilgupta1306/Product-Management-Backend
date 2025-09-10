using Microsoft.EntityFrameworkCore;
using MyFirstApi.Models; // We need this to find the 'Product' class

// This namespace is the crucial fix.
namespace MyFirstApi.Data
{
    /// <summary>
    /// Represents the database session and provides access to our tables.
    /// </summary>
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// This DbSet represents the "Products" table in the database.
        /// EF Core will use this to perform CRUD operations on Product objects.
        /// </summary>
        public DbSet<Product> Products { get; set; }
    }
}
