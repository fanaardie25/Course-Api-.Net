using CourseApi2.Model;
using Microsoft.EntityFrameworkCore;

namespace CourseApi2.Data
{
    public class CourseApi2DbContext : DbContext
    {
        public CourseApi2DbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get;set; }
        public DbSet<Course> Courses { get;set; }
        public DbSet<Module> Modules { get;set; }
        public DbSet<Purchase> Purchases { get;set; }
        public DbSet<Coupon> Coupons { get;set; }
    }
}
