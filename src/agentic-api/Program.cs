using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using agentic_api.Workflows;
using Microsoft.Agents.AI.Hosting;
using AgenticApi.Extensions;
using AgenticApi.Middleware;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
    });

// Add API Explorer and OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy())
    .AddCheck("azure-openai", () =>
    {
        // Add Azure OpenAI health check logic here
        return HealthCheckResult.Healthy("Azure OpenAI connection available");
    });

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? ["http://localhost:3000", "https://localhost:3001"])
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Add application services
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddApplicationConfiguration(builder.Configuration);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddHttpClient().AddLogging();
builder.Services.AddAGUI();

string endpoint = builder.Configuration["AZURE_OPENAI_ENDPOINT"]
    ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT is not set.");

string deploymentName = builder.Configuration["AZURE_OPENAI_DEPLOYMENT_NAME"]
    ?? throw new InvalidOperationException("AZURE_OPENAI_DEPLOYMENT_NAME is not set.");

// Register IChatClient
builder.Services.AddSingleton(_ =>
    new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
        .GetChatClient(deploymentName)
        .AsIChatClient());

// Register the dummy workflow factory
builder.Services.AddSingleton<DummyWorkflowFactory>();

builder.Services.AddOpenAIResponses();
builder.Services.AddOpenAIConversations();

builder.AddWorkflow("DummyWorkflow" , (sp, name) => {
    var factory = sp.GetRequiredService<DummyWorkflowFactory>();
    return factory.BuildWorkflow("DummyWorkflow");
}).AddAsAIAgent();

var app = builder.Build();

// Configure middleware pipeline
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Marketing Agents API v1");
        c.RoutePrefix = "swagger";
    });
    
    // Map DevUI endpoint to /devui
    app.MapDevUI();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

// Map Health Checks
app.MapHealthChecks("/health");

// Map Controllers
app.MapControllers();

// Get the dummy workflow and convert it to an agent
var dummyWorkflowFactory = app.Services.GetRequiredService<DummyWorkflowFactory>();
var dummyWorkflow = dummyWorkflowFactory.BuildWorkflow("DummyWorkflow");
var dummyAgent = new AGUIWorkflowAgent(dummyWorkflow.AsAgent(name: "DummyWorkflow"));

app.MapOpenAIResponses();
app.MapOpenAIConversations();

// Map the dummy workflow agent to the AGUI chat endpoint
app.MapAGUI("/chat", dummyAgent);

app.Logger.LogInformation("Marketing Agents API started successfully");
app.Logger.LogInformation("Health checks available at: /health");
app.Logger.LogInformation("OpenAPI documentation available at: /swagger");
app.Logger.LogInformation("Chat interface available at: /chat");

await app.RunAsync();