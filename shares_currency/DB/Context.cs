using Microsoft.EntityFrameworkCore;
using shares_currency.Entities;

namespace shares_currency.DB
{
    public class AppDbContext : DbContext
    {
        public DbSet<Instrument> Instruments { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}
