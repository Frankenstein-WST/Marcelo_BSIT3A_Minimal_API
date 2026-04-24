using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Marcelo_BSIT3A_API.Data
{
    public class DesignTimeDbContextFactory
        : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // tells EF Core which database to use during migrations
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS; Database=MarceloDB; " +
                "Trusted_Connection=True; TrustServerCertificate=True;");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}