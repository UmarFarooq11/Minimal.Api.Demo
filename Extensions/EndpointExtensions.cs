using Minimal.Api.Demo.Endpoints;

namespace Minimal.Api.Demo.Extensions;

public static class EndpointExtensions
{
    public static void RegisterEndpoints(this WebApplication app)
    {
        app.MapProductEndpoints();
    }
}
