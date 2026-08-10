using System.Text.Json.Serialization;
using KnucklesPortalApi.Core.Components;
using KnucklesPortalApi.Core.Skills.Models;
using KnucklesPortalApi.Main.Endpoints;
using KnucklesPortalApi.Main.Extensions;
using KnucklesPortalApi.Migrations;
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

var connectionString = builder.Configuration.GetConnectionString("PORTALDB_CONNECTION_STRING")
    ?? throw new InvalidOperationException("ConnectionStrings:PORTALDB_CONNECTION_STRING is not configured.");

DatabaseMigrationsRunner.Run();

builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));

builder.Services.AddKnucklesPortalServices(builder.Configuration);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

app.MapKnucklesPortalEndpoints();

app.Run();

[JsonSerializable(typeof(IReadOnlyList<Component>))]
[JsonSerializable(typeof(IReadOnlyList<Skill>))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
