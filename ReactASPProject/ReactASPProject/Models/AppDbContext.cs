using Microsoft.EntityFrameworkCore;

namespace ReactASPProject.Models
{
    public class AppDbContext : DbContext
    {
       public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }
        public DbSet<Citizen> Citizens { get; set; }
        

    }
}
