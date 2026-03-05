
using Microsoft.EntityFrameworkCore;
using StudentCourseApp_MVC_net10.Models;

namespace StudentCourseApp_MVC_net10.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Enrollment>().HasKey(e => new { e.StudentId, e.CourseId });

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);
        }
    }

    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (!db.Courses.Any())
            {
                db.Courses.AddRange(new List<Course>
                {
                    new Course { Id = Guid.NewGuid(), Title = "Math", Description = "Algebra and Calculus" },
                    new Course { Id = Guid.NewGuid(), Title = "Science", Description = "Physics and Chemistry" },
                    new Course { Id = Guid.NewGuid(), Title = "History", Description = "World History Overview" }
                });
                db.SaveChanges();
            }
        }
    }
}
