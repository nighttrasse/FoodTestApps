using HttpCulinaryService;
using Microsoft.Extensions.Configuration;

namespace Culinary.ConsoleApp.Initializers;

public static class CulinaryServiceInitializer
{
    public static ICulinaryService Initialize(IConfigurationRoot configuration)
    {
        var serviceConfig = configuration.GetSection("CulinaryService");
        var baseUrl = serviceConfig["BaseUrl"]!;
        var username = serviceConfig["Username"]!;
        var password = serviceConfig["Password"]!;

        var culinaryService = new CulinaryService.HttpCulinaryService(baseUrl, username, password);

        return culinaryService;
    }
}
