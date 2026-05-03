using Culinary.ConsoleApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Culinary.ConsoleApp.Initializers
{
    public static class DbOptionsInitializer
    {
        public static DbContextOptions<CulinaryDbContext> Initialize(IConfigurationRoot configuration)
        {
            var connectionString = configuration.GetConnectionString("CulinaryDb")!;

            var dbOptions = new DbContextOptionsBuilder<CulinaryDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            return dbOptions;
        }
    }
}
