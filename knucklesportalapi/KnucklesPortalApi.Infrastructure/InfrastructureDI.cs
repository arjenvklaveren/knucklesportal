using KnucklesPortalApi.Core.Components;
using KnucklesPortalApi.Infrastructure.Components;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace KnucklesPortalApi.Infrastructure;

public static class InfrastructureDI
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

    services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
    services.AddScoped<IComponentRepository, PostgresComponentRepository>();

    return services;
  }
}
