using Microsoft.EntityFrameworkCore;

namespace Asp.Net_Assignment.Models
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions opt) : base(opt)
        {

        }
        public DbSet<Product> tbl_products { get; set; }

    }
}
