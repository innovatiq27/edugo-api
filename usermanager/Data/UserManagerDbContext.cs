using Microsoft.EntityFrameworkCore;
using usermanager.Models;

namespace usermanager.Data
{
    public class UserManagerDbContext : DbContext
    {
        public UserManagerDbContext(DbContextOptions<UserManagerDbContext> options)
            : base(options)
        {
        }

        public DbSet<CollegeEntity> Universities { get; set; } = null!;
        public DbSet<CourseEntity> courses { get; set; } = null!;

        public DbSet<StudentEntity> students { get; set; } = null!;


    }
}
