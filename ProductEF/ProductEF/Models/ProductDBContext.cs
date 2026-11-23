using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace ProductEF.Models
{
    public class ProducttDBContext : DbContext
    {
        public ProducttDBContext(DbContextOptions<ProducttDBContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}
