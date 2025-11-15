
using Microsoft.AspNetCore.Routing;

namespace AspireApp.Shared;

public interface IEndpoint
{
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}

