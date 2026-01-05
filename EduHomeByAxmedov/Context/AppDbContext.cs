using EduHomeByAxmedov.Models;
using Microsoft.EntityFrameworkCore;

namespace EduHomeByAxmedov.Context
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
             
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseImage> CourseImages { get; set; }

    }
}
