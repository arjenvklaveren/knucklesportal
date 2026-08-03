using KnucklesPortalApi.Core.Components;
using KnucklesPortalApi.Core.Skills.Interfaces;
using KnucklesPortalApi.Core.Skills.Services;
using Microsoft.Extensions.DependencyInjection;

namespace KnucklesPortalApi.Core;

public static class CoreDI
{
  public static IServiceCollection AddCore(this IServiceCollection services)
  {
    services.AddScoped<IComponentService, ComponentService>();
    services.AddScoped<ISkillsService, SkillsService>();

    return services;
  }
}
