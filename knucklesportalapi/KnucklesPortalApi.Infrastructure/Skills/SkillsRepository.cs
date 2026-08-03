using Dapper;
using KnucklesPortalApi.Core.Skills.Interfaces;
using KnucklesPortalApi.Core.Skills.Models;
using Npgsql;

namespace KnucklesPortalApi.Infrastructure.Skills;

public class SkillsRepository(NpgsqlDataSource dataSource) : ISkillsRepository
{
  public async Task<IReadOnlyList<Skill>> GetSkillsAsync(CancellationToken cancellationToken = default)
  {
    await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
    var skills = await connection.QueryAsync<Skill>(new CommandDefinition("""
        SELECT id AS Id, name AS Name, description AS Description, source as Source, owner as Owner
        FROM knucklesportal.skills
        ORDER BY id;
        """, cancellationToken: cancellationToken));

    return skills.AsList();
  }
}
