using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Models;

namespace P01_StudentSystem.Data
{
    public class StudentSystemContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Homework> HomeworkSubmissions { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=StudentSystem;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(e =>
            {
                e.Property(s => s.Name).HasMaxLength(100).IsUnicode(true);
                e.Property(s => s.PhoneNumber).HasColumnType("char(10)").IsUnicode(false);
            });

            modelBuilder.Entity<Course>(e =>
            {
                e.Property(c => c.Name).HasMaxLength(80).IsUnicode(true);
                e.Property(c => c.Description).IsUnicode(true);
                e.Property(c => c.Price).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Resource>(e =>
            {
                e.Property(r => r.Name).HasMaxLength(50).IsUnicode(true);
                e.Property(r => r.Url).IsUnicode(false);
            });

            modelBuilder.Entity<Homework>(e =>
            {
                e.Property(h => h.Content).IsUnicode(false);
            });

            modelBuilder.Entity<StudentCourse>(e =>
            {
                e.HasKey(sc => new { sc.StudentId, sc.CourseId });
            });
        }
    }
}