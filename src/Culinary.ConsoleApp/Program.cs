using Culinary.ConsoleApp;
using Culinary.ConsoleApp.Data;
using Culinary.ConsoleApp.Initializers;
using CulinaryService;
using CulinaryService.Dtos;
using Microsoft.Extensions.Configuration;


using var cts = new CancellationTokenSource();
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var output = OutputInitializer.Initialize();
var culinaryService = CulinaryServiceInitializer.Initialize(configuration);
var dbOptions = DbOptionsInitializer.Initialize(configuration);

await DbContextInitializer.InitializeAsync(dbOptions);

IReadOnlyCollection<MenuItemDto> menuItems;

try
{
    menuItems = await culinaryService.GetMenuItemsAsync(cts.Token);
}
catch (CulinaryServiceException ex)
{
    output.Error($"ќшибка: {ex.Message}");
    return;
}

await using (var dbContext = new CulinaryDbContext(dbOptions))
{
    foreach (var item in menuItems)
    {
        var existing = await dbContext.MenuItems.FindAsync(item.Id);
        if (existing is null)
        {
            dbContext.MenuItems.Add(new MenuItemEntity
            {
                Id = item.Id,
                Name = item.Name,
                Article = item.Article,
                Price = item.Price
            });
        }
        else
        {
            existing.Name = item.Name;
            existing.Article = item.Article;
            existing.Price = item.Price;
        }
    }

    await dbContext.SaveChangesAsync();
}

output.Info($"ѕолучено {menuItems.Count} позиций меню:");
foreach (var item in menuItems)
{
    output.Info($"  {item.Name} Ц {item.Article} Ц {item.Price:C}");
}

var orderBuilder = new OrderBuilder(menuItems, output);
var order = orderBuilder.Build();

try
{
    await culinaryService.SendOrderAsync(order, cts.Token);
    output.Info("”—ѕ≈’");
}
catch (CulinaryServiceException ex)
{
    output.Error($"ќшибка: {ex.Message}");
}
