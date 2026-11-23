using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class SchoolDbContext:DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> Options)
            :base(Options)
        { }

        public DbSet<School> Schools { get; set; }
        public DbSet<Staff> Staffs { get; set; }

        public DbSet<Student> Students { get; set; }

    }
}
