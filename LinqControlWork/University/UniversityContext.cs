using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.University
{
    public class UniversityContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                Environment.GetEnvironmentVariable("UNIVERSITY_DB_CONNECTION")
                ?? throw new InvalidOperationException(
                    "Connection string is missing"));
        }
    }
}