using KnucklesPortalApi.Core.Components;

namespace KnucklesPortalApi.Main.Endpoints;

public sealed class ComponentEndpoints : IEndpoint
{
  public void MapEndpoints(IEndpointRouteBuilder endpoints)
  {
    var componentEndpoints = endpoints.MapGroup("components");

    componentEndpoints.MapGet("", GetComponentsAsync)
      .WithName("Get all components")
      .WithSummary("Get all components");
  }

  private static async Task<IReadOnlyList<Component>> GetComponentsAsync(
      IComponentService componentService,
      CancellationToken cancellationToken) =>
      await componentService.GetComponentsAsync(cancellationToken);
}
