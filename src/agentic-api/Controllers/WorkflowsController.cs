using Microsoft.AspNetCore.Mvc;
using AgenticApi.Controllers.Base;
using AgenticApi.Services;
using AgenticApi.Models.Workflow;
using AgenticApi.Models.Agents;
using System.ComponentModel.DataAnnotations;

namespace AgenticApi.Controllers;

/// <summary>
/// API endpoints for managing marketing campaign workflows
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Tags("Marketing Workflows")]
public class WorkflowsController : BaseController
{
    private readonly WorkflowOrchestratorService _workflowOrchestrator;

    public WorkflowsController(WorkflowOrchestratorService workflowOrchestrator, ILogger<WorkflowsController> logger)
        : base(logger)
    {
        _workflowOrchestrator = workflowOrchestrator ?? throw new ArgumentNullException(nameof(workflowOrchestrator));
    }

    /// <summary>
    /// Execute a complete marketing campaign workflow
    /// </summary>
    /// <param name="request">Workflow execution request with campaign requirements</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Workflow result with all generated assets</returns>
    /// <response code="200">Workflow completed successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="500">Internal server error during workflow execution</response>
    [HttpPost("execute")]
    [ProducesResponseType(typeof(WorkflowResult), 200)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<WorkflowResult>> ExecuteWorkflowAsync(
        [FromBody] WorkflowExecutionRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            Logger.LogInformation("Starting workflow execution for campaign {CampaignId}", request.CampaignId);

            if (!ModelState.IsValid)
            {
                Logger.LogWarning("Invalid workflow execution request for campaign {CampaignId}", request.CampaignId);
                return BadRequest(ModelState);
            }

            var result = await _workflowOrchestrator.ExecuteMarketingWorkflowAsync(request, cancellationToken);

            if (result.IsSuccess)
            {
                Logger.LogInformation("Workflow execution completed successfully for campaign {CampaignId} in {Duration}ms", 
                    request.CampaignId, result.TotalProcessingTime.TotalMilliseconds);
                return Ok(result);
            }
            else
            {
                Logger.LogError("Workflow execution failed for campaign {CampaignId}: {ErrorMessage}", 
                    request.CampaignId, result.ErrorMessage);
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Workflow Execution Failed",
                    Detail = result.ErrorMessage,
                    Status = 500,
                    Instance = HttpContext.Request.Path
                });
            }
        }
        catch (ArgumentException ex)
        {
            Logger.LogError(ex, "Invalid argument in workflow execution for campaign {CampaignId}", request.CampaignId);
            return BadRequest(new ValidationProblemDetails
            {
                Title = "Invalid Request",
                Detail = ex.Message,
                Status = 400,
                Instance = HttpContext.Request.Path
            });
        }
        catch (OperationCanceledException)
        {
            Logger.LogWarning("Workflow execution cancelled for campaign {CampaignId}", request.CampaignId);
            return StatusCode(499, new ProblemDetails
            {
                Title = "Request Cancelled",
                Detail = "Workflow execution was cancelled",
                Status = 499,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Unexpected error in workflow execution for campaign {CampaignId}", request.CampaignId);
            return StatusCode(500, new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An unexpected error occurred during workflow execution",
                Status = 500,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get the status of a specific workflow
    /// </summary>
    /// <param name="workflowId">Unique workflow identifier</param>
    /// <returns>Current workflow status and progress</returns>
    /// <response code="200">Workflow status retrieved successfully</response>
    /// <response code="404">Workflow not found</response>
    [HttpGet("{workflowId}/status")]
    [ProducesResponseType(typeof(WorkflowStatusResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<WorkflowStatusResponse>> GetWorkflowStatusAsync(
        [FromRoute] [Required] string workflowId)
    {
        try
        {
            Logger.LogInformation("Getting status for workflow {WorkflowId}", workflowId);

            var status = await _workflowOrchestrator.GetWorkflowStatusAsync(workflowId);

            if (status.Status == WorkflowStatus.NotFound)
            {
                Logger.LogWarning("Workflow {WorkflowId} not found", workflowId);
                return NotFound(new ProblemDetails
                {
                    Title = "Workflow Not Found",
                    Detail = $"Workflow with ID {workflowId} was not found",
                    Status = 404,
                    Instance = HttpContext.Request.Path
                });
            }

            return Ok(status);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting status for workflow {WorkflowId}", workflowId);
            return StatusCode(500, new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An error occurred while retrieving workflow status",
                Status = 500,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get a list of all active workflows
    /// </summary>
    /// <returns>List of active workflow summaries</returns>
    /// <response code="200">Active workflows retrieved successfully</response>
    [HttpGet("active")]
    [ProducesResponseType(typeof(List<WorkflowSummary>), 200)]
    public async Task<ActionResult<List<WorkflowSummary>>> GetActiveWorkflowsAsync()
    {
        try
        {
            Logger.LogInformation("Getting list of active workflows");

            var activeWorkflows = await _workflowOrchestrator.GetActiveWorkflowsAsync();

            Logger.LogInformation("Retrieved {Count} active workflows", activeWorkflows.Count);
            return Ok(activeWorkflows);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting active workflows");
            return StatusCode(500, new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An error occurred while retrieving active workflows",
                Status = 500,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get workflow system health status
    /// </summary>
    /// <returns>Comprehensive health status of the workflow system</returns>
    /// <response code="200">Health status retrieved successfully</response>
    /// <response code="503">Service unavailable - workflow system unhealthy</response>
    [HttpGet("health")]
    [ProducesResponseType(typeof(WorkflowHealthStatus), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 503)]
    public async Task<ActionResult<WorkflowHealthStatus>> GetHealthStatusAsync()
    {
        try
        {
            Logger.LogInformation("Getting workflow system health status");

            var healthStatus = await _workflowOrchestrator.GetHealthStatusAsync();

            if (!healthStatus.IsHealthy)
            {
                Logger.LogWarning("Workflow system is unhealthy");
                return StatusCode(503, new ProblemDetails
                {
                    Title = "Service Unavailable",
                    Detail = "Workflow system is currently unhealthy",
                    Status = 503,
                    Instance = HttpContext.Request.Path
                });
            }

            return Ok(healthStatus);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting workflow health status");
            return StatusCode(500, new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An error occurred while checking workflow health",
                Status = 500,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get status of individual agents in the workflow system
    /// </summary>
    /// <returns>Status information for all marketing agents</returns>
    /// <response code="200">Agent statuses retrieved successfully</response>
    [HttpGet("agents/status")]
    [ProducesResponseType(typeof(Dictionary<string, AgentStatus>), 200)]
    public async Task<ActionResult<Dictionary<string, AgentStatus>>> GetAgentStatusesAsync()
    {
        try
        {
            Logger.LogInformation("Getting status of all marketing agents");

            // This would typically be injected or accessed through a service registry
            // For now, we'll return a simplified response
            var agentStatuses = new Dictionary<string, AgentStatus>
            {
                ["campaign_planner"] = new AgentStatus
                {
                    IsAvailable = true,
                    CurrentWorkload = 0.2,
                    ActiveTasks = 1,
                    AverageResponseTime = 2500.0,
                    LastHealthCheck = DateTime.UtcNow,
                    Metadata = new Dictionary<string, object>
                    {
                        ["AgentType"] = "CampaignPlanner",
                        ["Version"] = "1.0.0",
                        ["MaxConcurrentTasks"] = 5
                    }
                },
                ["copywriter"] = new AgentStatus
                {
                    IsAvailable = true,
                    CurrentWorkload = 0.1,
                    ActiveTasks = 1,
                    AverageResponseTime = 3200.0,
                    LastHealthCheck = DateTime.UtcNow,
                    Metadata = new Dictionary<string, object>
                    {
                        ["AgentType"] = "Copywriter",
                        ["Version"] = "1.0.0",
                        ["MaxConcurrentTasks"] = 10
                    }
                },
                ["designer"] = new AgentStatus
                {
                    IsAvailable = true,
                    CurrentWorkload = 0.0,
                    ActiveTasks = 0,
                    AverageResponseTime = 4100.0,
                    LastHealthCheck = DateTime.UtcNow,
                    Metadata = new Dictionary<string, object>
                    {
                        ["AgentType"] = "Designer",
                        ["Version"] = "1.0.0",
                        ["MaxConcurrentTasks"] = 5
                    }
                },
                ["reviewer"] = new AgentStatus
                {
                    IsAvailable = true,
                    CurrentWorkload = 0.0,
                    ActiveTasks = 0,
                    AverageResponseTime = 1800.0,
                    LastHealthCheck = DateTime.UtcNow,
                    Metadata = new Dictionary<string, object>
                    {
                        ["AgentType"] = "Reviewer",
                        ["Version"] = "1.0.0",
                        ["MaxConcurrentTasks"] = 3
                    }
                }
            };

            return Ok(agentStatuses);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting agent statuses");
            return StatusCode(500, new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An error occurred while retrieving agent statuses",
                Status = 500,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Create a sample workflow execution request for testing
    /// </summary>
    /// <param name="campaignId">Optional campaign ID for the sample request</param>
    /// <returns>Sample workflow execution request</returns>
    /// <response code="200">Sample request created successfully</response>
    [HttpGet("sample-request")]
    [ProducesResponseType(typeof(WorkflowExecutionRequest), 200)]
    public ActionResult<WorkflowExecutionRequest> GetSampleWorkflowRequest([FromQuery] string? campaignId = null)
    {
        var sampleRequest = new WorkflowExecutionRequest
        {
            CampaignId = campaignId ?? Guid.NewGuid().ToString(),
            BusinessObjective = "Increase brand awareness and drive product trial among tech-savvy professionals",
            TargetAudience = "IT professionals, software developers, and technology decision-makers aged 25-45",
            Budget = 50000.0m,
            Timeline = new CampaignTimeline
            {
                LaunchDate = DateTime.UtcNow.AddDays(7),
                EndDate = DateTime.UtcNow.AddDays(37)
            },
            BrandGuidelines = new BrandGuidelines
            {
                BrandName = "TechFlow Solutions",
                BrandPersonality = "Innovative, reliable, and developer-focused",
                ToneOfVoice = "Professional yet approachable, technical but accessible",
                PrimaryColor = "#2563eb",
                SecondaryColor = "#64748b",
                Typography = "Inter, system-ui, sans-serif",
                BrandValues = new List<string> { "Innovation", "Reliability", "Developer Experience", "Performance" },
                VoiceAttributes = new Dictionary<string, string>
                {
                    ["Tone"] = "Professional",
                    ["Style"] = "Conversational",
                    ["Personality"] = "Expert but approachable"
                },
                LogoUsageGuidelines = "Logo should have clear space equal to the x-height of the wordmark",
                VisualElements = new List<string> { "Clean, modern design", "Subtle gradients", "Technical imagery" },
                ComplianceRequirements = new List<string> { "B2B marketing compliance", "GDPR compliant" }
            },
            RequiredChannels = new List<string> { "LinkedIn", "Developer Blogs", "Tech Conferences", "Email Marketing" },
            GeographicTargets = new List<string> { "North America", "Europe", "Asia Pacific" },
            PerformanceTargets = new Dictionary<string, double>
            {
                ["CTR"] = 3.5,
                ["ConversionRate"] = 2.8,
                ["EngagementRate"] = 6.2,
                ["BrandLift"] = 15.0
            },
            RequestedBy = "Marketing Manager",
            Priority = "High",
            Configuration = new Dictionary<string, object>
            {
                ["EnableABTesting"] = true,
                ["RequireComplianceReview"] = true,
                ["GenerateMultipleVariations"] = true
            }
        };

        Logger.LogInformation("Generated sample workflow request for campaign {CampaignId}", sampleRequest.CampaignId);
        return Ok(sampleRequest);
    }
}