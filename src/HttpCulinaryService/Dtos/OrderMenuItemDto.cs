namespace CulinaryService.Dtos;

public record OrderMenuItemDto
{
    public required string Id { get; init; }

    public double Quantity { get; init; }
}
