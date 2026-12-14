using CourseApi.Model;
using Microsoft.EntityFrameworkCore;

namespace CourseApi.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Section> Sections { get; set; } = null!;
        public DbSet<AppUser> AppUsers { get; set; } = null!;
    }
}
