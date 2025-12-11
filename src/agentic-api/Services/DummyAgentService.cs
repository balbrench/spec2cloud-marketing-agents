using agentic_api.Models.Campaign;

namespace agentic_api.Services;

/// <summary>
/// Dummy implementation of agent service for when AI is not configured
/// </summary>
public class DummyAgentService : IAgentService
{
    private readonly ILogger<DummyAgentService> _logger;
    private readonly ICampaignService _campaignService;

    public DummyAgentService(ILogger<DummyAgentService> logger, ICampaignService campaignService)
    {
        _logger = logger;
        _campaignService = campaignService;
    }

    public async Task<string> StartCampaignWorkflowAsync(CampaignRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting dummy campaign workflow for product: {Product} (AI not configured)", request.Product);
        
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
        
        _logger.LogInformation("Dummy campaign workflow started with ID: {WorkflowId}", workflowId);
        
        return workflowId;
    }

    public async Task<CampaignResponse> GetWorkflowStatusAsync(string workflowId, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Getting dummy workflow status for ID: {WorkflowId}", workflowId);
        
        var campaign = await _campaignService.GetCampaignAsync(workflowId, cancellationToken);
        if (campaign == null)
        {
            throw new KeyNotFoundException($"Workflow with ID {workflowId} not found");
        }
        
        return campaign;
    }

    public async Task<List<string>> GetActiveWorkflowsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Getting active dummy workflows");
        return await _campaignService.GetActiveCampaignIdsAsync(cancellationToken);
    }

    public async Task<bool> CancelWorkflowAsync(string workflowId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Cancelling dummy workflow: {WorkflowId}", workflowId);
        
        // Mark as cancelled (using Failed status)
        await _campaignService.UpdateCampaignStatusAsync(workflowId, CampaignStatus.Failed, cancellationToken);
        
        return true;
    }
}