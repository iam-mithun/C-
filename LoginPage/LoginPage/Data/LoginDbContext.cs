using LoginPage.Models;
using Microsoft.EntityFrameworkCore;

namespace LoginPage.Data
{
    public class LoginDbContext : DbContext
    {

        public LoginDbContext(DbContextOptions<LoginDbContext> options) :
            base(options){ }

        public DbSet<LoginDetail> Login { get; set; }
    }
}
