using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TestReactASP.Models;

namespace TestReactASP.Models
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) :
            base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}

//(DbContextOptions < StudentDbContext > options) :
//            base(options) { }