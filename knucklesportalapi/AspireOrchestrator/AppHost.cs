var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.knucklesportalapi>("api");

builder.AddExecutable("web", "npm", "..\\..\\knucklesportalweb")
    .WithArgs("run", "dev", "--", "--host", "0.0.0.0")
    .WithHttpEndpoint(targetPort: 5173, name: "http")
    .WithEnvironment("VITE_API_URL", api.GetEndpoint("http"))
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
