using KnucklesPortalApi.Core.Components;
using Microsoft.Extensions.DependencyInjection;

namespace KnucklesPortalApi.Core;

public static class CoreDI
{
  public static IServiceCollection AddCore(this IServiceCollection services)
  {
    services.AddScoped<IComponentService, ComponentService>();

    return services;
  }
}
