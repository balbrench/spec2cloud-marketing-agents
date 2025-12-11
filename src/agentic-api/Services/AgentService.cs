using AgenticApi.Models.Workflow;
using AgenticApi.Agents;
using AgentStatus = AgenticApi.Models.Agents.AgentStatus;

namespace AgenticApi.Services;

/// <summary>
/// Interface for managing agent operations and health monitoring
/// </summary>
public interface IAgentService
{
    /// <summary>
    /// Get health status of all agents
    /// </summary>
    Task<Dictionary<string, AgentStatus>> GetAgentHealthAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get specific agent health status
    /// </summary>
    Task<AgentStatus> GetAgentHealthAsync(string agentId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Reset agent health metrics
    /// </summary>
    Task ResetAgentHealthAsync(string agentId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get agent performance metrics
    /// </summary>
    Task<AgentPerformanceMetrics> GetAgentMetricsAsync(string agentId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Service for managing agent operations and health monitoring
/// </summary>
public class AgentService : IAgentService
{
    private readonly ILogger<AgentService> _logger;
    private readonly ICampaignPlannerAgent _campaignPlanner;
    private readonly ICopywriterAgent _copywriter;
    private readonly IDesignerAgent _designer;
    private readonly IReviewerAgent _reviewer;
    
    public AgentService(
        ILogger<AgentService> logger,
        ICampaignPlannerAgent campaignPlanner,
        ICopywriterAgent copywriter,
        IDesignerAgent designer,
        IReviewerAgent reviewer)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _campaignPlanner = campaignPlanner ?? throw new ArgumentNullException(nameof(campaignPlanner));
        _copywriter = copywriter ?? throw new ArgumentNullException(nameof(copywriter));
        _designer = designer ?? throw new ArgumentNullException(nameof(designer));
        _reviewer = reviewer ?? throw new ArgumentNullException(nameof(reviewer));
    }
    
    public async Task<Dictionary<string, AgentStatus>> GetAgentHealthAsync(CancellationToken cancellationToken = default)
    {
        var healthStatus = new Dictionary<string, AgentStatus>();
        
        try
        {
            healthStatus["CampaignPlanner"] = await _campaignPlanner.GetHealthStatusAsync(cancellationToken);
            healthStatus["Copywriter"] = await _copywriter.GetHealthStatusAsync(cancellationToken);
            healthStatus["Designer"] = await _designer.GetHealthStatusAsync(cancellationToken);
            healthStatus["Reviewer"] = await _reviewer.GetHealthStatusAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting agent health status");
            throw;
        }
        
        return healthStatus;
    }
    
    public async Task<AgentStatus> GetAgentHealthAsync(string agentId, CancellationToken cancellationToken = default)
    {
        return agentId.ToLower() switch
        {
            "campaignplanner" => await _campaignPlanner.GetHealthStatusAsync(cancellationToken),
            "copywriter" => await _copywriter.GetHealthStatusAsync(cancellationToken),
            "designer" => await _designer.GetHealthStatusAsync(cancellationToken),
            "reviewer" => await _reviewer.GetHealthStatusAsync(cancellationToken),
            _ => throw new ArgumentException($"Unknown agent ID: {agentId}")
        };
    }
    
    public async Task ResetAgentHealthAsync(string agentId, CancellationToken cancellationToken = default)
    {
        var status = await GetAgentHealthAsync(agentId, cancellationToken);
        status.ErrorCount = 0;
        status.LastError = null;
        status.LastHealthCheck = DateTime.UtcNow;
        
        _logger.LogInformation("Reset health status for agent {AgentId}", agentId);
    }
    
    public async Task<AgentPerformanceMetrics> GetAgentMetricsAsync(string agentId, CancellationToken cancellationToken = default)
    {
        var status = await GetAgentHealthAsync(agentId, cancellationToken);
        
        return new AgentPerformanceMetrics
        {
            AgentId = agentId,
            TotalRequests = status.TotalRequests,
            ActiveTasks = status.ActiveTasks,
            AverageResponseTime = TimeSpan.FromMilliseconds(status.AverageResponseTime),
            ErrorRate = status.TotalRequests > 0 ? (double)status.ErrorCount / status.TotalRequests : 0,
            SuccessRate = status.TotalRequests > 0 ? (double)status.SuccessfulRequests / status.TotalRequests : 0,
            LastActivity = status.LastHealthCheck
        };
    }
}

/// <summary>
/// Agent performance metrics
/// </summary>
public class AgentPerformanceMetrics
{
    public string AgentId { get; set; } = string.Empty;
    public int TotalRequests { get; set; }
    public int ActiveTasks { get; set; }
    public TimeSpan AverageResponseTime { get; set; }
    public double ErrorRate { get; set; }
    public double SuccessRate { get; set; }
    public DateTime LastActivity { get; set; }
}