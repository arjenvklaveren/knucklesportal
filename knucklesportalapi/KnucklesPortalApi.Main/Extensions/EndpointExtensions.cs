namespace KnucklesPortalApi.Main.Endpoints;

public static class EndpointExtensions
{
  public static IEndpointRouteBuilder MapKnucklesPortalEndpoints(this IEndpointRouteBuilder endpoints)
  {
    var apiEndpoints = endpoints.MapGroup("/api");

    foreach (var endpoint in endpoints.ServiceProvider.GetRequiredService<IEnumerable<IEndpoint>>())
    {
      endpoint.MapEndpoints(apiEndpoints);
    }

    return endpoints;
  }
}
