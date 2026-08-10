using FluentMigrator;

namespace KnucklesPortalApi.Migrations.PostgreSQL.PortalDatabase;

[Migration(2)]
public sealed class CreateSkills : ForwardOnlyMigration
{
  public override void Up()
  {
    Execute.Sql("""
CREATE TABLE IF NOT EXISTS knucklesportal.skills (
    id text PRIMARY KEY,
    name text NOT NULL,
    description text NOT NULL,
    source text NOT NULL,
    owner text NOT NULL
);
""");
  }
}
