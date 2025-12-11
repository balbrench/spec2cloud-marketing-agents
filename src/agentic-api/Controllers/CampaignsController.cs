using Microsoft.AspNetCore.Mvc;
using agentic_api.Controllers;
using agentic_api.Models.Campaign;
using agentic_api.Services;
using System.ComponentModel.DataAnnotations;

namespace agentic_api.Controllers;

/// <summary>
/// Controller for managing marketing campaigns
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CampaignsController : BaseController
{
    private readonly IAgentService _agentService;
    private readonly ICampaignService _campaignService;

    public CampaignsController(
        ILogger<CampaignsController> logger,
        IAgentService agentService,
        ICampaignService campaignService) : base(logger)
    {
        _agentService = agentService;
        _campaignService = campaignService;
    }

    /// <summary>
    /// Creates a new marketing campaign
    /// </summary>
    /// <param name="request">Campaign creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Campaign creation response with workflow ID</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CampaignCreationResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateCampaign([FromBody] CampaignRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return ValidationError();
            }

            _logger.LogInformation("Creating campaign for product: {Product}", request.Product);

            var workflowId = await _agentService.StartCampaignWorkflowAsync(request, cancellationToken);

            var response = new CampaignCreationResponse
            {
                CampaignId = workflowId,
                Message = "Campaign creation started successfully",
                StatusUrl = Url.Action(nameof(GetCampaign), new { id = workflowId })!
            };

            return Created($"/api/campaigns/{workflowId}", new ApiResponse<CampaignCreationResponse>
            {
                Success = true,
                Data = response,
                Message = "Campaign creation initiated successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating campaign for product: {Product}", request.Product);
            return Error("Failed to create campaign. Please try again later.", StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Gets a campaign by ID
    /// </summary>
    /// <param name="id">Campaign ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Campaign details and status</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CampaignResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCampaign([Required] string id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Getting campaign: {CampaignId}", id);

            var campaign = await _agentService.GetWorkflowStatusAsync(id, cancellationToken);
            
            return Ok(campaign, "Campaign retrieved successfully");
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Campaign", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving campaign: {CampaignId}", id);
            return Error("Failed to retrieve campaign", StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Gets all active campaigns
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active campaign IDs</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveCampaigns(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Getting active campaigns");

            var activeCampaigns = await _agentService.GetActiveWorkflowsAsync(cancellationToken);
            
            return Ok(activeCampaigns, "Active campaigns retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active campaigns");
            return Error("Failed to retrieve active campaigns", StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Cancels a running campaign
    /// </summary>
    /// <param name="id">Campaign ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Cancellation result</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CampaignCancellationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelCampaign([Required] string id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Cancelling campaign: {CampaignId}", id);

            var success = await _agentService.CancelWorkflowAsync(id, cancellationToken);
            
            if (!success)
            {
                return NotFound("Campaign", id);
            }

            var response = new CampaignCancellationResponse
            {
                CampaignId = id,
                Message = "Campaign cancelled successfully"
            };

            return Ok(response, "Campaign cancelled successfully");
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Campaign", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling campaign: {CampaignId}", id);
            return Error("Failed to cancel campaign", StatusCodes.Status500InternalServerError);
        }
    }
}

/// <summary>
/// Response model for campaign creation
/// </summary>
public record CampaignCreationResponse
{
    public string CampaignId { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string StatusUrl { get; init; } = string.Empty;
}

/// <summary>
/// Response model for campaign cancellation
/// </summary>
public record CampaignCancellationResponse
{
    public string CampaignId { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}