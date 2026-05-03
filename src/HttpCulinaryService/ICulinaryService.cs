using CulinaryService.Dtos;

namespace HttpCulinaryService;

public interface ICulinaryService
{
    Task<IReadOnlyCollection<MenuItemDto>> GetMenuItemsAsync(CancellationToken cancellationToken);

    Task SendOrderAsync(OrderDto order, CancellationToken cancellationToken);
}
