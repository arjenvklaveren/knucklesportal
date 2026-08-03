using System.Reflection;
using System.Text.Json.Serialization;
using DbUp;
using KnucklesPortalApi.Core.Components;
using KnucklesPortalApi.Core.Skills.Models;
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

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

RunDatabaseMigrations(connectionString);

builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));

builder.Services.AddKnucklesPortalServices(builder.Configuration);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

app.MapKnucklesPortalEndpoints();

app.Run();

static void RunDatabaseMigrations(string connectionString)
{
  var upgrader = DeployChanges.To
    .PostgresqlDatabase(connectionString)
    .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
    .LogToConsole()
    .Build();

  var result = upgrader.PerformUpgrade();
  if (!result.Successful)
  {
    throw new InvalidOperationException("Database migration failed.", result.Error);
  }
}

[JsonSerializable(typeof(IReadOnlyList<Component>))]
[JsonSerializable(typeof(IReadOnlyList<Skill>))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
