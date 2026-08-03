using KnucklesPortalApi.Core;
using KnucklesPortalApi.Infrastructure;
using KnucklesPortalApi.Main.Endpoints;

namespace KnucklesPortalApi.Main.Extensions;

public static class ServicesExtensions
{
  public static IServiceCollection AddKnucklesPortalServices(
      this IServiceCollection services,
      IConfiguration configuration)
  {
    services.AddCore();
    services.AddInfrastructure(configuration);
    services.AddEndpoints();

    return services;
  }

  private static IServiceCollection AddEndpoints(this IServiceCollection services)
  {
    services.AddSingleton<IEndpoint, ComponentEndpoints>();
    services.AddSingleton<IEndpoint, SkillsEndpoints>();

    return services;
  }
}
