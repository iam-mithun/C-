using CouponServices.Models;
using Microsoft.EntityFrameworkCore;

namespace CouponServices.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
        ) : base(options)
        {
        }


        public DbSet<Coupon> Coupons { get; set; }
    }
}
