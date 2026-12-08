using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Library
{
    public class LibraryContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                Environment.GetEnvironmentVariable("LIBRARY_DB_CONNECTION")
                ?? throw new InvalidOperationException(
                    "Connection string is missing"));
        }
    }
}