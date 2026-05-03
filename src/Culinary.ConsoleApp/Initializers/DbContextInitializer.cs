using Culinary.ConsoleApp.Data;
using Microsoft.EntityFrameworkCore;

namespace Culinary.ConsoleApp.Initializers;

public static class DbContextInitializer
{
    public static async Task InitializeAsync(DbContextOptions<CulinaryDbContext> dbOptions)
    {
        await using var dbContext = new CulinaryDbContext(dbOptions);
        await dbContext.Database.MigrateAsync();
    }
}
