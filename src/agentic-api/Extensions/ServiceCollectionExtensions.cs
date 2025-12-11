using Microsoft.Extensions.AI;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Workflows;
using AgenticApi.Services;
using AgenticApi.Agents;
using AgenticApi.Models.Agents;

namespace AgenticApi.Extensions;

/// <summary>
/// Service collection extensions for dependency injection registration
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all application services
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Register Azure AI services
        services.AddAzureAIServices(configuration);
        
        // Register agent services
        services.AddAgentServices();
        
        // Register business services
        services.AddBusinessServices();
        
        return services;
    }

    /// <summary>
    /// Registers Azure AI services with proper configuration
    /// </summary>
    public static IServiceCollection AddAzureAIServices(this IServiceCollection services, IConfiguration configuration)
    {
        string endpoint = configuration["AZURE_OPENAI_ENDPOINT"]
            ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT is not set.");

        string deploymentName = configuration["AZURE_OPENAI_DEPLOYMENT_NAME"]
            ?? throw new InvalidOperationException("AZURE_OPENAI_DEPLOYMENT_NAME is not set.");

        // Register IChatClient with managed identity
        services.AddSingleton<IChatClient>(_ =>
        {
            var credential = new DefaultAzureCredential();
            return new AzureOpenAIClient(new Uri(endpoint), credential)
                .GetChatClient(deploymentName)
                .AsIChatClient();
        });

        return services;
    }

    /// <summary>
    /// Registers agent framework services
    /// </summary>
    public static IServiceCollection AddAgentServices(this IServiceCollection services)
    {
        // Add Microsoft Agent Framework services
        services.AddOpenAIResponses();
        services.AddOpenAIConversations();
        
        // Register agent service interface
        services.AddScoped<IAgentService, AgentService>();
        
        // Register Microsoft Agent Framework AI Agent
        services.AddScoped<Microsoft.Agents.AI.AIAgent>();
        
        // Register marketing agents
        services.AddScoped<ICampaignPlannerAgent, CampaignPlannerAgent>();
        services.AddScoped<ICopywriterAgent, CopywriterAgent>();
        services.AddScoped<IDesignerAgent, DesignerAgent>();
        services.AddScoped<IReviewerAgent, ReviewerAgent>();
        
        // Register workflow orchestrator
        services.AddScoped<WorkflowOrchestratorService>();
        
        return services;
    }

    /// <summary>
    /// Registers business logic services
    /// </summary>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        // Register campaign services
        services.AddScoped<ICampaignService, CampaignService>();
        
        return services;
    }

    /// <summary>
    /// Configures application settings and options
    /// </summary>
    public static IServiceCollection AddApplicationConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure strongly-typed settings
        services.Configure<AzureAIOptions>(configuration.GetSection("AzureAI"));
        services.Configure<AgentOptions>(configuration.GetSection("Agents"));
        
        return services;
    }
}

/// <summary>
/// Azure AI configuration options
/// </summary>
public class AzureAIOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string DeploymentName { get; set; } = string.Empty;
    public string ImageDeploymentName { get; set; } = string.Empty;
    public int MaxTokens { get; set; } = 4000;
    public double Temperature { get; set; } = 0.7;
}

/// <summary>
/// Agent configuration options
/// </summary>
public class AgentOptions
{
    public int MaxConcurrentWorkflows { get; set; } = 5;
    public TimeSpan WorkflowTimeout { get; set; } = TimeSpan.FromMinutes(10);
    public bool EnableDetailedLogging { get; set; } = false;
}