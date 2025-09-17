using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Suntravel.Data
{
    public class SuntravelDbContextFactory : IDesignTimeDbContextFactory<SuntravelDbContext>
    {
        public SuntravelDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<SuntravelDbContext>();
            
            var connectionString = configuration.GetConnectionString("stringConnection");
            optionsBuilder.UseNpgsql(connectionString);

            return new SuntravelDbContext(optionsBuilder.Options);
        }
    }
}
