using Microsoft.EntityFrameworkCore;

namespace E_Project.Models
{
    public class EcommContext : DbContext
    {
        public EcommContext(DbContextOptions opt) : base(opt)
        {

        }
        public DbSet<Admin> tbl_admin { get; set; }
        public DbSet<Register> tbl_register { get; set; }
        public DbSet<airline> tbl_airlines { get; set; }
        public DbSet<AirlinePackages> tbl_airlinePackages { get; set; }
        public DbSet<Booking> tbl_booking { get; set; }
        public DbSet<Payment> tbl_payment { get; set; }
        public DbSet<Flight> tbl_flights { get; set; }



        internal void SavingChanges()
        {
            throw new NotImplementedException();
        }
    }
}
