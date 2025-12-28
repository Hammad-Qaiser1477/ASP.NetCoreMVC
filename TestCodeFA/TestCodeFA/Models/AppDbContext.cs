using Microsoft.EntityFrameworkCore;
namespace TestCodeFA.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) 
        {

        }
        public DbSet<Book> Books { get; set; }
    }
}
