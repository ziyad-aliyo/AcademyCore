using Microsoft.EntityFrameworkCore;
using AcademyCore.API.Models.Domain;

namespace AcademyCore.API.Data
{
    public class AcademyCoreDbContext : DbContext
    {
        public AcademyCoreDbContext(DbContextOptions<AcademyCoreDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<LessonProgress> LessonProgresses { get; set; }
        public DbSet<Review> Reviews { get; set; }
    }
}