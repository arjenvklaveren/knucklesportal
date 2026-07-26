using System.Text.Json.Serialization;
using KnucklesPortalApi.Core.Components;
using KnucklesPortalApi.Main.Endpoints;
using KnucklesPortalApi.Main.Extensions;
using Microsoft.AspNetCore.Routing.Constraints;
using Npgsql;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
  options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
builder.Services.Configure<RouteOptions>(options =>
    options.SetParameterPolicy<RegexInlineRouteConstraint>("regex"));

builder.Services.AddKnucklesPortalServices(builder.Configuration);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

await InitializeDatabaseAsync(app.Services.GetRequiredService<NpgsqlDataSource>());

app.MapKnucklesPortalEndpoints();

app.Run();

static async Task InitializeDatabaseAsync(NpgsqlDataSource dataSource)
{
  await using var command = dataSource.CreateCommand("""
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

  await command.ExecuteNonQueryAsync();
}

[JsonSerializable(typeof(IReadOnlyList<Component>))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
