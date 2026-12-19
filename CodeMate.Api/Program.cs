
using CodeMate.Api.Agents;
using CodeMate.Api.Configurations;
using CodeMate.Api.Services;
using CodeMate.Api.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// Aspire common service configuration
//builder.AddServiceDefaults();

// Register MVC controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// --------------------------------------------------
// 3. Workspace configuration
// --------------------------------------------------
builder.Services.Configure<CodeMateWorkspaceOptions>(builder.Configuration.GetSection("CodeMate"));

// --------------------------------------------------
// 4. Register workspace service
// --------------------------------------------------

builder.Services.AddSingleton<IWorkspaceFileService, WorkspaceFileService>();


// Read OpenAI configuration.
string apiKey =
    builder.Configuration["OpenAI:OpenAIKey"]
    ?? throw new InvalidOperationException(
        "OpenAI API key is not configured.");

string model =
    builder.Configuration["OpenAI:Model"]
    ?? "gpt-5.4-mini";


//// Register OpenAI as Microsoft.Extensions.AI IChatClient.
IChatClient chatClient = new OpenAIClient(apiKey)
    .GetChatClient(model)
    .AsIChatClient();
builder.Services.AddSingleton<IChatClient>(chatClient);

// --------------------------------------------------
// 6. Register coding tools
// --------------------------------------------------
builder.Services.AddSingleton<CodeAnalyzerTool>();
builder.Services.AddSingleton<CodeFixTool>();
//builder.Services.AddSingleton<UnitTestGeneratorTool>();




builder.Services.AddSingleton<AIAgent>(serviceProvider =>
{
    var client = serviceProvider.GetRequiredService<IChatClient>();
    var analyzer = serviceProvider.GetRequiredService<CodeAnalyzerTool>();
    var fixer = serviceProvider.GetRequiredService<CodeFixTool>();
    //var testGenerator = serviceProvider.GetRequiredService<UnitTestGeneratorTool>();
    // Convert C# methods into AI function tools.
    var tools = new List<AITool>
    {
        AIFunctionFactory.Create(analyzer.AnalyzeFile),
        AIFunctionFactory.Create(fixer.GenerateFix)
      //  AIFunctionFactory.Create(testGenerator.GenerateUnitTests)
    };
    return client.AsAIAgent(name: "CodeMate",
        instructions: AgentInstructions.SystemPrompt, tools: tools);
});


builder.Services.AddScoped<IAIService, AIService>();

builder.Services.AddScoped<CodingAgent>();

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

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();


app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("ReactFrontend");

app.MapControllers();
// Aspire health and diagnostic endpoints
//app.MapDefaultEndpoints();

// React SPA fallback
app.MapFallbackToFile("index.html");


app.Run();
