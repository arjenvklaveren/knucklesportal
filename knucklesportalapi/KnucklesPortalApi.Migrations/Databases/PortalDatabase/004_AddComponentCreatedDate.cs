using FluentMigrator;

namespace KnucklesPortalApi.Migrations.PostgreSQL.PortalDatabase;

[Migration(4)]
public sealed class AddComponentCreatedDate : ForwardOnlyMigration
{
  public override void Up()
  {
    Execute.Sql("""
ALTER TABLE knucklesportal.components
ADD COLUMN IF NOT EXISTS created_date date NOT NULL DEFAULT CURRENT_DATE;
""");
  }
}
