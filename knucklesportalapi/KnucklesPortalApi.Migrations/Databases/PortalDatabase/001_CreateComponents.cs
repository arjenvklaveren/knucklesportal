using FluentMigrator;

namespace KnucklesPortalApi.Migrations.PostgreSQL.PortalDatabase;

[Migration(1)]
public sealed class CreateComponents : ForwardOnlyMigration
{
  public override void Up()
  {
    Execute.Sql("""
CREATE SCHEMA IF NOT EXISTS knucklesportal;

CREATE TABLE IF NOT EXISTS knucklesportal.components (
    id text PRIMARY KEY,
    name text NOT NULL,
    is_important boolean NOT NULL
);

INSERT INTO knucklesportal.components (id, name, is_important)
VALUES
    ('header', 'Header', true),
    ('sidebar', 'Sidebar', true),
    ('dashboard-card', 'Dashboard Card', false),
    ('plantation', 'Plantation', false),
    ('desktop-card', 'Desktop Card', true)
ON CONFLICT (id) DO NOTHING;
""");
  }
}
