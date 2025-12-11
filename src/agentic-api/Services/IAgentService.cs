using agentic_api.Models.Campaign;

namespace agentic_api.Services;

/// <summary>
/// Service for managing AI agents and workflows
/// </summary>
public interface IAgentService
{
    /// <summary>
    /// Starts a marketing campaign workflow
    /// </summary>
    Task<string> StartCampaignWorkflowAsync(CampaignRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets the status of a running workflow
    /// </summary>
    Task<CampaignResponse> GetWorkflowStatusAsync(string workflowId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Lists all active workflows
    /// </summary>
    Task<List<string>> GetActiveWorkflowsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Cancels a running workflow
    /// </summary>
    Task<bool> CancelWorkflowAsync(string workflowId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementation of agent service
/// </summary>
public class AgentService : IAgentService
{
    private readonly ILogger<AgentService> _logger;
    private readonly ICampaignService _campaignService;

    public AgentService(ILogger<AgentService> logger, ICampaignService campaignService)
    {
        _logger = logger;
        _campaignService = campaignService;
    }

    public async Task<string> StartCampaignWorkflowAsync(CampaignRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting campaign workflow for product: {Product}", request.Product);
        
        // Generate unique workflow ID
        var workflowId = Guid.NewGuid().ToString();
        
        // Create initial campaign response
        var campaign = new CampaignResponse
        {
            CampaignId = workflowId,
            Request = request,
            Status = CampaignStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Progress = 0
        };

        // Store the campaign
        await _campaignService.CreateCampaignAsync(campaign, cancellationToken);
        
        // TODO: Start actual agent workflow here
        _logger.LogInformation("Campaign workflow started with ID: {WorkflowId}", workflowId);
        
        return workflowId;
    }

    public async Task<CampaignResponse> GetWorkflowStatusAsync(string workflowId, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Getting workflow status for ID: {WorkflowId}", workflowId);
        
        var campaign = await _campaignService.GetCampaignAsync(workflowId, cancellationToken);
        if (campaign == null)
        {
            throw new KeyNotFoundException($"Workflow with ID {workflowId} not found");
        }
        
        return campaign;
    }

    public async Task<List<string>> GetActiveWorkflowsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Getting active workflows");
        return await _campaignService.GetActiveCampaignIdsAsync(cancellationToken);
    }

    public async Task<bool> CancelWorkflowAsync(string workflowId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Cancelling workflow: {WorkflowId}", workflowId);
        
        // TODO: Implement actual workflow cancellation
        // For now, just mark as failed
        await _campaignService.UpdateCampaignStatusAsync(workflowId, CampaignStatus.Failed, cancellationToken);
        
        return true;
    }
}