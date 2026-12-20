using CodeMate.Api.Agents;
using CodeMate.Api.Configurations;
using CodeMate.Api.Services;
using CodeMate.Api.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------
// 1. Aspire configuration
// ---------------------------------------------

builder.AddServiceDefaults();

// ---------------------------------------------
// 2. Controllers and Swagger
// ---------------------------------------------

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

// ---------------------------------------------
// 3. Workspace configuration
// ---------------------------------------------

builder.Services.Configure<CodeMateWorkspaceOptions>(
    builder.Configuration.GetSection("CodeMate"));

builder.Services.AddSingleton<IWorkspaceFileService, WorkspaceFileService>();

// ---------------------------------------------
// 4. OpenAI configuration
// ---------------------------------------------

string apiKey = builder.Configuration["OpenAI:OpenAIKey"]
    ?? throw new InvalidOperationException(
        "OpenAI API key is not configured.");

string model =builder.Configuration["OpenAI:Model"]
    ?? "gpt-5.4-mini";

IChatClient chatClient = new OpenAIClient(apiKey).GetChatClient(model)
    .AsIChatClient();

builder.Services.AddSingleton<IChatClient>(chatClient);

// ---------------------------------------------
// 5. Register all tools
// ---------------------------------------------

builder.Services.AddSingleton<CodeAnalyzerTool>();
builder.Services.AddSingleton<CodeFixTool>();
builder.Services.AddSingleton<CodeGenerationTool>();
builder.Services.AddSingleton<UnitTestGeneratorTool>();
builder.Services.AddSingleton<BuildAndTestTool>();

// ---------------------------------------------
// 6. Register AI Agent
// ---------------------------------------------

builder.Services.AddSingleton<AIAgent>(serviceProvider =>
{
    var client = serviceProvider
        .GetRequiredService<IChatClient>();

    var analyzer = serviceProvider
        .GetRequiredService<CodeAnalyzerTool>();

    var fixer = serviceProvider
        .GetRequiredService<CodeFixTool>();

    var generator = serviceProvider
        .GetRequiredService<CodeGenerationTool>();

    var buildAndTestTool =
        serviceProvider.GetRequiredService<BuildAndTestTool>();


    var testGenerator = serviceProvider.GetRequiredService<UnitTestGeneratorTool>();

    var tools = new List<AITool>
    {
        AIFunctionFactory.Create(analyzer.AnalyzeFile),

        AIFunctionFactory.Create(fixer.GenerateFix),

        AIFunctionFactory.Create(generator.GenerateCode),

        AIFunctionFactory.Create(testGenerator.GenerateUnitTests),
        AIFunctionFactory.Create(buildAndTestTool.RunBuildAndTest)
    };

    return client.AsAIAgent(
        name: "CodeMate",
        instructions: AgentInstructions.SystemPrompt,
        tools: tools);
});

// ---------------------------------------------
// 7. Application services
// ---------------------------------------------

builder.Services.AddScoped<IAIService, AIService>();
builder.Services.AddScoped<CodingAgent>();

// ---------------------------------------------
// 8. CORS
// ---------------------------------------------

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ---------------------------------------------
// 9. Build application
// ---------------------------------------------

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseCors("ReactFrontend");

app.MapControllers();

app.MapDefaultEndpoints();

app.Run();
