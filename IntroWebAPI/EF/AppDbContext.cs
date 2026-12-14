using Microsoft.EntityFrameworkCore;
using IntroWebAPI.Model;

namespace IntroWebAPI.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> User { get; set; }
        public DbSet<Courses> Courses { get; set; }

    }

}