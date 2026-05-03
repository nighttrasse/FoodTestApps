namespace CulinaryService.Dtos;

public record OrderDto
{
    public Guid OrderId { get; init; }

    public required IReadOnlyCollection<OrderMenuItemDto> MenuItems { get; init; }
}
