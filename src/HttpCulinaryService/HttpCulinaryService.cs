using CulinaryService.Dtos;
using HttpCulinaryService;
using RestSharp;
using RestSharp.Authenticators;

namespace CulinaryService;

public class HttpCulinaryService : ICulinaryService
{
    private readonly RestClient _client;

    public HttpCulinaryService(string baseUrl, string username, string password)
    {
        var options = new RestClientOptions(baseUrl)
        {
            Authenticator = new HttpBasicAuthenticator(username, password)
        };

        _client = new RestClient(options);
    }

    public async Task<IReadOnlyCollection<MenuItemDto>> GetMenuItemsAsync(CancellationToken cancellationToken)
    {
        var request = new RestRequest("dishes");

        return await ExecuteAsync<List<MenuItemDto>>(request, cancellationToken) ?? [];
    }

    public async Task SendOrderAsync(OrderDto order, CancellationToken cancellationToken)
    {
        var body = new
        {
            Command = "SendOrder",
            CommandParameters = order
        };

        var request = new RestRequest("orders", Method.Post).AddJsonBody(body);
        await ExecuteAsync<object>(request, cancellationToken);
    }

    private async Task<T?> ExecuteAsync<T>(RestRequest request, CancellationToken cancellationToken) where T : class
    {
        var response = await _client.ExecuteAsync<ApiResponse<T>>(request, cancellationToken);

        if (!response.IsSuccessful)
        {
            throw new CulinaryServiceException(
                $"Request to {request.Resource} failed with status {response.StatusCode}: {response.ErrorMessage}");
        }

        var body = response.Data;

        if (body is { Success: false })
        {
            throw new CulinaryServiceException(
                body.ErrorMessage ?? $"Request to {request.Resource} returned an error.");
        }

        return body?.Data;
    }

    private sealed class ApiResponse<T> where T : class
    {
        public bool Success { get; init; }
        public string? ErrorMessage { get; init; }
        public T? Data { get; init; }
    }
}
