using KnucklesPortalApi.Core.Components;
using KnucklesPortalApi.Core.Skills.Interfaces;
using KnucklesPortalApi.Infrastructure.Components;
using KnucklesPortalApi.Infrastructure.Skills;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace KnucklesPortalApi.Infrastructure;

public static class InfrastructureDI
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddScoped<IComponentRepository, ComponentRepository>();
    services.AddScoped<ISkillsRepository, SkillsRepository>();

    return services;
  }
}
