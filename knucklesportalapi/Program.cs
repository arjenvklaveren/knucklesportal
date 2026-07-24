using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Routing.Constraints;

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

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

var sampleTodos = new Todo[] {
    new(1, "Walk the dog"),
    new(2, "Do the dishes", DateOnly.FromDateTime(DateTime.Now)),
    new(3, "Do the laundry", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
    new(4, "Clean the bathroom"),
    new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
};

var sampleComponents = new Component[] {
    new("header", "Header", true),
    new("sidebar", "Sidebar", true),
    new("dashboard-card", "Dashboard Card", false),
    new("plantation", "Plantation", false),
    new("desktop-card", "Desktop Card", true)
};

var todosApi = app.MapGroup("/api/todos");
todosApi.MapGet("/", () => sampleTodos);
todosApi.MapGet("/{id}", (int id) =>
    sampleTodos.FirstOrDefault(a => a.Id == id) is { } todo
        ? Results.Ok(todo)
        : Results.NotFound());

app.MapGet("/api/components", () => sampleComponents);
app.MapGet("/components", () => sampleComponents);

app.Run();

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);
public record Component(string Id, string Name, bool IsImportant);

[JsonSerializable(typeof(Todo[]))]
[JsonSerializable(typeof(Component[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
