var builder = DistributedApplication.CreateBuilder(args);

// Register ASP.NET Core API with Aspire
var api = builder.AddDotnetProject("codemate-api", "../CodeMate.Api/CodeMate.Api.csproj")
    .WithHttpHealthCheck("/health");

// Build and run the distributed application
builder.Build().Run();
