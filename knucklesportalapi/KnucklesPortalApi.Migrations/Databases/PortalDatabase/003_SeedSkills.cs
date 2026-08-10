using FluentMigrator;

namespace KnucklesPortalApi.Migrations.PostgreSQL.PortalDatabase;

[Migration(3)]
public sealed class SeedSkills : ForwardOnlyMigration
{
  public override void Up()
  {
    Execute.Sql("""
INSERT INTO knucklesportal.skills (id, name, description, source, owner)
VALUES
    ('test1', 'test1', 'test1', 'test1', 'test'),
    ('test2', 'test2', 'test2', 'test2', 'test2'),
    ('test3', 'test3', 'test3', 'test3', 'test3'),
    ('test4', 'test4', 'test4', 'test4', 'test4'),
    ('test5', 'test5', 'test5', 'test5', 'test5'),
    ('test6', 'test6', 'test6', 'test6', 'test6')
ON CONFLICT (id) DO NOTHING;
""");
  }
}
