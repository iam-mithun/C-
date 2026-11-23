using CRUD_React.js.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRUD_React.js.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .Property(s => s.Id)
                .UseIdentityColumn(22502730, 1);
        }

        public DbSet<Student> Students { get; set; }
    }
}
