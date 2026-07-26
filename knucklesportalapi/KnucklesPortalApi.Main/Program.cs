using System.Text.Json.Serialization;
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
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

await InitializeDatabaseAsync(app.Services.GetRequiredService<NpgsqlDataSource>());

var todosApi = app.MapGroup("/api/todos");
todosApi.MapGet("/", GetTodosAsync);
todosApi.MapGet("/{id}", GetTodoByIdAsync);

app.MapGet("/api/components", GetComponentsAsync);
app.MapGet("/components", GetComponentsAsync);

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

        CREATE TABLE IF NOT EXISTS knucklesportal.todos (
            id integer PRIMARY KEY,
            title text,
            due_by date,
            is_complete boolean NOT NULL DEFAULT false
        );

        INSERT INTO knucklesportal.components (id, name, is_important)
        VALUES
            ('header', 'Header', true),
            ('sidebar', 'Sidebar', true),
            ('dashboard-card', 'Dashboard Card', false),
            ('plantation', 'Plantation', false),
            ('desktop-card', 'Desktop Card', true)
        ON CONFLICT (id) DO NOTHING;

        INSERT INTO knucklesportal.todos (id, title, due_by, is_complete)
        VALUES
            (1, 'Walk the dog', null, false),
            (2, 'Do the dishes', CURRENT_DATE, false),
            (3, 'Do the laundry', CURRENT_DATE + 1, false),
            (4, 'Clean the bathroom', null, false),
            (5, 'Clean the car', CURRENT_DATE + 2, false)
        ON CONFLICT (id) DO NOTHING;
        """);

    await command.ExecuteNonQueryAsync();
}

static async Task<Component[]> GetComponentsAsync(NpgsqlDataSource dataSource)
{
    var components = new List<Component>();

    await using var command = dataSource.CreateCommand("""
        SELECT id, name, is_important
        FROM knucklesportal.components
        ORDER BY id;
        """);
    await using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        components.Add(new Component(
            reader.GetString(0),
            reader.GetString(1),
            reader.GetBoolean(2)));
    }

    return components.ToArray();
}

static async Task<Todo[]> GetTodosAsync(NpgsqlDataSource dataSource)
{
    var todos = new List<Todo>();

    await using var command = dataSource.CreateCommand("""
        SELECT id, title, due_by, is_complete
        FROM knucklesportal.todos
        ORDER BY id;
        """);
    await using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        todos.Add(ReadTodo(reader));
    }

    return todos.ToArray();
}

static async Task<IResult> GetTodoByIdAsync(int id, NpgsqlDataSource dataSource)
{
    await using var command = dataSource.CreateCommand("""
        SELECT id, title, due_by, is_complete
        FROM knucklesportal.todos
        WHERE id = @id;
        """);
    command.Parameters.AddWithValue("id", id);

    await using var reader = await command.ExecuteReaderAsync();
    return await reader.ReadAsync()
        ? Results.Ok(ReadTodo(reader))
        : Results.NotFound();
}

static Todo ReadTodo(NpgsqlDataReader reader) => new(
    reader.GetInt32(0),
    reader.IsDBNull(1) ? null : reader.GetString(1),
    reader.IsDBNull(2) ? null : DateOnly.FromDateTime(reader.GetDateTime(2)),
    reader.GetBoolean(3));

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);
public record Component(string Id, string Name, bool IsImportant);

[JsonSerializable(typeof(Todo[]))]
[JsonSerializable(typeof(Component[]))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{

}
