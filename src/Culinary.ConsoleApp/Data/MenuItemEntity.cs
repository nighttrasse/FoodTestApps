namespace Culinary.ConsoleApp.Data;

public class MenuItemEntity
{
    public required string Id { get; set; }

    public required string Name { get; set; }

    public required string Article { get; set; }

    public decimal Price { get; set; }
}
