using MiniApi2.Endpoints;

namespace MiniApi2.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapApplicationEndpoints(this WebApplication app)
    {
        app.MapTaskEndpoints();
        return app;
    }
}
