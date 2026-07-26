using KnucklesPortalApi.Core.Components;
using Npgsql;

namespace KnucklesPortalApi.Infrastructure.Components;

public sealed class PostgresComponentRepository(NpgsqlDataSource dataSource) : IComponentRepository
{
  public async Task<IReadOnlyList<Component>> GetComponentsAsync(CancellationToken cancellationToken = default)
  {
    var components = new List<Component>();

    await using var command = dataSource.CreateCommand("""
        SELECT id, name, is_important
        FROM knucklesportal.components
        ORDER BY id;
        """);
    await using var reader = await command.ExecuteReaderAsync(cancellationToken);

    while (await reader.ReadAsync(cancellationToken))
    {
      components.Add(new Component(
          reader.GetString(0),
          reader.GetString(1),
          reader.GetBoolean(2)));
    }

    return components;
  }
}
