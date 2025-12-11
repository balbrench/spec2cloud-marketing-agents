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
        string? endpoint = configuration["AZURE_OPENAI_ENDPOINT"];
        string? deploymentName = configuration["AZURE_OPENAI_DEPLOYMENT_NAME"];
        
        // Skip Azure OpenAI registration if not configured (for local development)
        if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(deploymentName))
        {
            Console.WriteLine("Azure OpenAI not configured - skipping AI services registration");
            return services;
        }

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
        // Only add agent services if we have AI capabilities
        var serviceProvider = services.BuildServiceProvider();
        var hasChatClient = serviceProvider.GetService<IChatClient>() != null;
        
        if (hasChatClient)
        {
            // Add Microsoft Agent Framework services
            services.AddOpenAIResponses();
            services.AddOpenAIConversations();
            
            // Register agent service interface (from IAgentService.cs)
            services.AddScoped<agentic_api.Services.IAgentService, agentic_api.Services.AgentService>();
            
            // Register Microsoft Agent Framework AI Agent
            services.AddScoped<Microsoft.Agents.AI.AIAgent>();
        }
        else
        {
            Console.WriteLine("No chat client configured - skipping agent services");
        }
        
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
    /// Registers agent services without AI capabilities (for local development)
    /// </summary>
    public static IServiceCollection AddAgentServicesWithoutAI(this IServiceCollection services)
    {
        // Register a dummy agent service that returns "AI not configured" responses
        services.AddScoped<agentic_api.Services.IAgentService, agentic_api.Services.DummyAgentService>();
        
        // Skip individual agent registrations since they require AI
        Console.WriteLine("Individual marketing agents disabled - Azure OpenAI not configured");
        
        return services;
    }

    /// <summary>
    /// Registers business logic services
    /// </summary>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        // Register campaign services (from ICampaignService.cs)
        services.AddScoped<agentic_api.Services.ICampaignService, agentic_api.Services.CampaignService>();
        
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