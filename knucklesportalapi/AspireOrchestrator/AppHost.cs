var builder = DistributedApplication.CreateBuilder(args);

var migrations = builder.AddProject<Projects.KnucklesPortalApi_Migrations>("migrations");

var api = builder.AddProject<Projects.knucklesportalapi>("api")
    .WaitForCompletion(migrations);

builder.AddExecutable("web", "npm", "..\\..\\knucklesportalweb")
    .WithArgs("run", "dev", "--", "--host", "0.0.0.0")
    .WithHttpEndpoint(targetPort: 5173, name: "http")
    .WithEnvironment("VITE_API_URL", api.GetEndpoint("http"))
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
