using Microsoft.EntityFrameworkCore;
using OfficeReservation.Domain;

namespace AppDbContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Building>
        
    }
}
