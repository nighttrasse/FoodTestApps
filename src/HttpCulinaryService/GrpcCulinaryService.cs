using CulinaryService.Dtos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using HttpCulinaryService;
using Sms.Test;

namespace CulinaryService;

public class GrpcCulinaryService : ICulinaryService
{
    private readonly SmsTestService.SmsTestServiceClient _client;

    public GrpcCulinaryService(string address)
    {
        var channel = GrpcChannel.ForAddress(address);
        _client = new SmsTestService.SmsTestServiceClient(channel);
    }

    public async Task<IReadOnlyCollection<MenuItemDto>> GetMenuItemsAsync(CancellationToken cancellationToken)
    {
        var response = await _client.GetMenuAsync(new BoolValue { Value = true }, cancellationToken: cancellationToken);

        if (!response.Success)
        {
            throw new CulinaryServiceException(response.ErrorMessage);
        }

        return [.. response.MenuItems.Select(item => new MenuItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Article = item.Article,
            Price = (decimal)item.Price,
        })];
    }

    public async Task SendOrderAsync(OrderDto order, CancellationToken cancellationToken)
    {
        var grpcOrder = new Order
        {
            Id = order.OrderId.ToString()
        };

        foreach (var item in order.MenuItems)
        {
            grpcOrder.OrderItems.Add(new OrderItem
            {
                Id = item.Id,
                Quantity = item.Quantity,
            });
        }

        var response = await _client.SendOrderAsync(grpcOrder, cancellationToken: cancellationToken);

        if (!response.Success)
        {
            throw new CulinaryServiceException(response.ErrorMessage);
        }
    }
}
