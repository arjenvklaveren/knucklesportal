using Dapper;
using KnucklesPortalApi.Core.Components;
using Npgsql;

namespace KnucklesPortalApi.Infrastructure.Components;

public sealed class ComponentRepository(NpgsqlDataSource dataSource) : IComponentRepository
{
  public async Task<IReadOnlyList<Component>> GetComponentsAsync(CancellationToken cancellationToken = default)
  {
    await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
    var components = await connection.QueryAsync<Component>(new CommandDefinition("""
        SELECT id AS Id, name AS Name, is_important AS IsImportant, created_date AS CreatedDate
        FROM knucklesportal.components
        ORDER BY id;
        """, cancellationToken: cancellationToken));

    return components.AsList();
  }
}
