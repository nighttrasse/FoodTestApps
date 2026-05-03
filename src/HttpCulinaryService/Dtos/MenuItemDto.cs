namespace CulinaryService.Dtos;

public record MenuItemDto
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required string Article { get; init; }

    public decimal Price { get; init; }
}
