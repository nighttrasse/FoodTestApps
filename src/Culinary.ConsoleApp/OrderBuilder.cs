using CulinaryService.Dtos;

namespace Culinary.ConsoleApp;

public class OrderBuilder
{
    private readonly IReadOnlyCollection<MenuItemDto> availableItems;
    private readonly OutputService output;

    public OrderBuilder(IReadOnlyCollection<MenuItemDto> availableItems, OutputService output)
    {
        this.availableItems = availableItems;
        this.output = output;
    }

    public OrderDto Build()
    {
        var orderItems = ReadOrderItems();

        return new OrderDto
        {
            OrderId = Guid.NewGuid(),
            MenuItems = orderItems
        };
    }

    private List<OrderMenuItemDto> ReadOrderItems()
    {
        var articleToId = availableItems.ToDictionary(i => i.Article, i => i.Id);

        while (true)
        {
            output.Prompt("Введите блюда (Код1:Количество1;Код2:Количество2;...): ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                output.Error("Ввод не может быть пустым. Попробуйте снова.");
                continue;
            }

            var (items, error) = ParseAndValidate(input, articleToId);

            if (error is not null)
            {
                output.Error(error);
                continue;
            }

            return items!;
        }
    }

    private static (List<OrderMenuItemDto>? Items, string? Error) ParseAndValidate(
        string input,
        Dictionary<string, string> articleToId)
    {
        var parts = input.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var items = new List<OrderMenuItemDto>();

        foreach (var part in parts)
        {
            var segments = part.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (segments.Length != 2)
            {
                return (null, $"Неверный формат в '{part}'. Ожидается Код:Количество.");
            }

            var code = segments[0].Trim();
            var quantityText = segments[1].Trim();

            if (!articleToId.TryGetValue(code, out var itemId))
            {
                return (null, $"Неизвестный код блюда '{code}'. Попробуйте снова.");
            }

            if (!double.TryParse(quantityText, out var quantity) || quantity <= 0)
            {
                return (null, $"Количество для '{code}' должно быть числом больше нуля. Попробуйте снова.");
            }

            items.Add(new OrderMenuItemDto
            {
                Id = itemId,
                Quantity = quantity
            });
        }

        return (items, null);
    }
}
