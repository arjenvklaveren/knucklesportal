using System.Reflection;
using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KnucklesPortalApi.Migrations;

public static class DatabaseMigrationsRunner
{
  public static void Run()
  {
    var configuration = new ConfigurationBuilder()
      .AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true)
      .AddEnvironmentVariables()
      .Build();

    RunPortalDatabaseMigrations(configuration);
  }

  private static void RunPortalDatabaseMigrations(IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("PORTALDB_CONNECTION_STRING")
      ?? throw new InvalidOperationException("ConnectionStrings:PortalDatabase is not configured.");

    using var serviceProvider = new ServiceCollection()
      .AddFluentMigratorCore()
      .ConfigureRunner(runner => runner
        .AddPostgres()
        .WithGlobalConnectionString(connectionString)
        .ScanIn(typeof(DatabaseMigrationsRunner).Assembly).For.Migrations())
      .AddLogging(logging => logging.AddFluentMigratorConsole())
      .BuildServiceProvider(false);

    serviceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();
  }
}
