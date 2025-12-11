using AgenticApi.Agents;
using AgenticApi.Models.Agents;
using AgenticApi.Models.Workflow;
using AgenticApi.Models.Technical;
using System.Text.Json;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace AgenticApi.Services;

/// <summary>
/// Orchestrates the marketing campaign workflow by coordinating multiple agents
/// Manages sequential execution and handoff protocols between agents
/// </summary>
public class WorkflowOrchestratorService
{
    private readonly ICampaignPlannerAgent _campaignPlannerAgent;
    private readonly ICopywriterAgent _copywriterAgent;
    private readonly IDesignerAgent _designerAgent;
    private readonly IReviewerAgent _reviewerAgent;
    private readonly ILogger<WorkflowOrchestratorService> _logger;

    private readonly ConcurrentDictionary<string, WorkflowState> _activeWorkflows;
    private readonly SemaphoreSlim _workflowSemaphore;

    public WorkflowOrchestratorService(
        ICampaignPlannerAgent campaignPlannerAgent,
        ICopywriterAgent copywriterAgent,
        IDesignerAgent designerAgent,
        IReviewerAgent reviewerAgent,
        ILogger<WorkflowOrchestratorService> logger)
    {
        _campaignPlannerAgent = campaignPlannerAgent ?? throw new ArgumentNullException(nameof(campaignPlannerAgent));
        _copywriterAgent = copywriterAgent ?? throw new ArgumentNullException(nameof(copywriterAgent));
        _designerAgent = designerAgent ?? throw new ArgumentNullException(nameof(designerAgent));
        _reviewerAgent = reviewerAgent ?? throw new ArgumentNullException(nameof(reviewerAgent));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _activeWorkflows = new ConcurrentDictionary<string, WorkflowState>();
        _workflowSemaphore = new SemaphoreSlim(5, 5); // Allow up to 5 concurrent workflows
    }

    /// <summary>
    /// Executes the complete marketing campaign workflow
    /// </summary>
    public async Task<WorkflowResult> ExecuteMarketingWorkflowAsync(
        WorkflowExecutionRequest request,
        CancellationToken cancellationToken = default)
    {
        var workflowId = Guid.NewGuid().ToString();
        var workflowState = InitializeWorkflowState(workflowId, request);

        await _workflowSemaphore.WaitAsync(cancellationToken);
        
        try
        {
            _activeWorkflows[workflowId] = workflowState;
            _logger.LogInformation("Starting marketing workflow {WorkflowId} for campaign {CampaignId}", 
                workflowId, request.CampaignId);

            // Step 1: Campaign Planning
            var plannerResult = await ExecuteCampaignPlannerAsync(workflowState, request, cancellationToken);
            if (!plannerResult.IsSuccess)
            {
                return CreateFailureResult(workflowState, "Campaign planning failed", plannerResult.ErrorMessage);
            }

            // Step 2: Copywriting (depends on campaign plan)
            var copywriterResult = await ExecuteCopywriterAsync(workflowState, request, cancellationToken);
            if (!copywriterResult.IsSuccess)
            {
                return CreateFailureResult(workflowState, "Copywriting failed", copywriterResult.ErrorMessage);
            }

            // Step 3: Design (depends on campaign plan and copy)
            var designerResult = await ExecuteDesignerAsync(workflowState, request, cancellationToken);
            if (!designerResult.IsSuccess)
            {
                return CreateFailureResult(workflowState, "Design creation failed", designerResult.ErrorMessage);
            }

            // Step 4: Review (depends on all previous outputs)
            var reviewerResult = await ExecuteReviewerAsync(workflowState, request, cancellationToken);
            if (!reviewerResult.IsSuccess)
            {
                return CreateFailureResult(workflowState, "Campaign review failed", reviewerResult.ErrorMessage);
            }

            // Finalize workflow
            workflowState.Status = WorkflowStatus.Completed;
            workflowState.CompletedAt = DateTime.UtcNow;

            _logger.LogInformation("Marketing workflow {WorkflowId} completed successfully in {TotalTime}ms", 
                workflowId, workflowState.TotalProcessingTime.TotalMilliseconds);

            return CreateSuccessResult(workflowState);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in marketing workflow {WorkflowId}", workflowId);
            workflowState.Status = WorkflowStatus.Failed;
            workflowState.Errors.Add(new WorkflowError { Message = $"Workflow execution error: {ex.Message}", Step = WorkflowStep.Planning });
            
            return CreateFailureResult(workflowState, "Workflow execution failed", ex.Message);
        }
        finally
        {
            _workflowSemaphore.Release();
            
            // Clean up completed/failed workflows after a delay
            _ = Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromMinutes(30), CancellationToken.None);
                _activeWorkflows.TryRemove(workflowId, out _);
            });
        }
    }

    /// <summary>
    /// Gets the current status of a workflow
    /// </summary>
    public async Task<WorkflowStatusResponse> GetWorkflowStatusAsync(string workflowId)
    {
        await Task.CompletedTask;

        if (!_activeWorkflows.TryGetValue(workflowId, out var workflowState))
        {
            return new WorkflowStatusResponse
            {
                WorkflowId = workflowId,
                Status = WorkflowStatus.NotFound,
                Message = "Workflow not found or has been cleaned up"
            };
        }

        return new WorkflowStatusResponse
        {
            WorkflowId = workflowId,
            Status = workflowState.Status,
            CurrentStep = workflowState.CurrentStep.ToString(),
            Progress = CalculateProgress(workflowState),
            ProcessingTime = workflowState.StartedAt.HasValue ? DateTime.UtcNow - workflowState.StartedAt.Value : TimeSpan.Zero,
            Message = GetStatusMessage(workflowState),
            StepResults = workflowState.StepResults.ToDictionary(
                kvp => kvp.Key,
                kvp => (object)new { 
                    Status = kvp.Value.Status, 
                    ProcessingTime = kvp.Value.ProcessingTime,
                    HasOutput = kvp.Value.ResultData != null 
                }
            )
        };
    }

    /// <summary>
    /// Lists all active workflows
    /// </summary>
    public async Task<List<WorkflowSummary>> GetActiveWorkflowsAsync()
    {
        await Task.CompletedTask;

        return _activeWorkflows.Values
            .Select(ws => new WorkflowSummary
            {
                WorkflowId = ws.WorkflowId,
                CampaignId = ws.CampaignId,
                Status = ws.Status,
                CurrentStep = ws.CurrentStep.ToString(),
                Progress = CalculateProgress(ws),
                StartedAt = ws.StartedAt ?? DateTime.UtcNow,
                ProcessingTime = DateTime.UtcNow - (ws.StartedAt ?? DateTime.UtcNow)
            })
            .OrderByDescending(ws => ws.StartedAt)
            .ToList();
    }

    /// <summary>
    /// Gets comprehensive workflow health status
    /// </summary>
    public async Task<WorkflowHealthStatus> GetHealthStatusAsync()
    {
        var agentHealthTasks = new[]
        {
            _campaignPlannerAgent.IsHealthyAsync(),
            _copywriterAgent.IsHealthyAsync(),
            _designerAgent.IsHealthyAsync(),
            _reviewerAgent.IsHealthyAsync()
        };

        var agentHealthResults = await Task.WhenAll(agentHealthTasks);

        var activeWorkflows = _activeWorkflows.Values.ToList();

        return new WorkflowHealthStatus
        {
            IsHealthy = agentHealthResults.All(h => h),
            ActiveWorkflows = activeWorkflows.Count,
            AvailableCapacity = _workflowSemaphore.CurrentCount,
            MaxCapacity = 5,
            AgentHealth = new Dictionary<string, bool>
            {
                ["CampaignPlanner"] = agentHealthResults[0],
                ["Copywriter"] = agentHealthResults[1],
                ["Designer"] = agentHealthResults[2],
                ["Reviewer"] = agentHealthResults[3]
            },
            WorkflowsByStatus = activeWorkflows
                .GroupBy(ws => ws.Status)
                .ToDictionary(g => g.Key.ToString(), g => g.Count())
        };
    }

    #region Private Methods

    private WorkflowState InitializeWorkflowState(string workflowId, WorkflowExecutionRequest request)
    {
        return new WorkflowState
        {
            Id = workflowId,
            CampaignId = request.CampaignId,
            Status = WorkflowStatus.Running,
            CurrentStep = WorkflowStep.Planning,
            StartedAt = DateTime.UtcNow,
            StepResults = new Dictionary<string, StepResult>(),
            Errors = new List<WorkflowError>(),
            Metadata = new Dictionary<string, object>
            {
                ["RequestedBy"] = request.RequestedBy ?? "System",
                ["Priority"] = request.Priority ?? "Normal",
                ["Configuration"] = request.Configuration ?? new Dictionary<string, object>()
            }
        };
    }

    private async Task<StepExecutionResult> ExecuteCampaignPlannerAsync(
        WorkflowState workflowState,
        WorkflowExecutionRequest request,
        CancellationToken cancellationToken)
    {
        const string stepName = "campaign_planning";
        workflowState.CurrentStep = WorkflowStep.Planning;

        try
        {
            _logger.LogInformation("Executing campaign planning step for workflow {WorkflowId}", workflowState.WorkflowId);

            var plannerInput = new CampaignPlannerInput
            {
                CampaignId = request.CampaignId,
                BusinessObjective = request.BusinessObjective,
                TargetAudience = request.TargetAudience,
                BrandGuidelines = request.BrandGuidelines,
                Budget = request.Budget,
                Timeline = request.Timeline,
                Requirements = new Dictionary<string, object>
                {
                    ["RequiredChannels"] = request.RequiredChannels ?? new List<string>(),
                    ["ExcludedChannels"] = new List<string>(),
                    ["GeographicTargets"] = request.GeographicTargets ?? new List<string>(),
                    ["ComplianceRequirements"] = request.BrandGuidelines?.ComplianceRequirements ?? new List<string>(),
                    ["PerformanceTargets"] = request.PerformanceTargets ?? new Dictionary<string, double>()
                },
                MarketContext = new MarketContext()
            };

            var plannerOutput = await _campaignPlannerAgent.CreateCampaignPlanAsync(plannerInput, cancellationToken);

            var stepResult = new StepResult
            {
                StepName = stepName,
                Status = plannerOutput.IsReady ? StepStatus.Completed : StepStatus.Failed,
                Duration = plannerOutput.ProcessingTime,
                ResultData = plannerOutput,
                Warnings = plannerOutput.Warnings ?? new List<string>()
            };

            workflowState.StepResults[stepName] = stepResult;

            return new StepExecutionResult
            {
                IsSuccess = plannerOutput.IsReady,
                StepName = stepName,
                Output = plannerOutput,
                ErrorMessage = plannerOutput.IsReady ? null : "Campaign planning did not complete successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in campaign planning step for workflow {WorkflowId}", workflowState.WorkflowId);
            
            var stepResult = new StepResult
            {
                StepName = stepName,
                Status = StepStatus.Failed,
                Duration = TimeSpan.Zero,
                ResultData = null,
                Warnings = new List<string> { ex.Message }
            };

            workflowState.StepResults[stepName] = stepResult;
            workflowState.Errors.Add(new WorkflowError { Message = $"Campaign planning error: {ex.Message}", Step = WorkflowStep.Planning });

            return new StepExecutionResult
            {
                IsSuccess = false,
                StepName = stepName,
                ErrorMessage = ex.Message
            };
        }
    }

    private async Task<StepExecutionResult> ExecuteCopywriterAsync(
        WorkflowState workflowState,
        WorkflowExecutionRequest request,
        CancellationToken cancellationToken)
    {
        const string stepName = "copywriting";
        workflowState.CurrentStep = WorkflowStep.Copywriting;

        try
        {
            _logger.LogInformation("Executing copywriting step for workflow {WorkflowId}", workflowState.WorkflowId);

            // Get campaign plan from previous step
            if (!workflowState.StepResults.TryGetValue("campaign_planning", out var planningResult) ||
                planningResult.Output is not CampaignPlanOutput campaignPlan)
            {
                return new StepExecutionResult
                {
                    IsSuccess = false,
                    StepName = stepName,
                    ErrorMessage = "Campaign plan not available for copywriting"
                };
            }

            var copywriterInput = new CopywriterInput
            {
                CampaignId = request.CampaignId,
                CampaignPlan = campaignPlan,
                BrandGuidelines = request.BrandGuidelines,
                Requirements = request.CopywritingRequirements ?? new CopywritingRequirements
                {
                    WordCountMin = 50,
                    WordCountMax = 500,
                    ToneOfVoice = request.BrandGuidelines?.ToneOfVoice ?? "Professional",
                    RequiredKeywords = new List<string>(),
                    ProhibitedWords = new List<string>(),
                    IncludeCallToAction = true,
                    VariationsCount = 3
                }
            };

            var copywriterOutput = await _copywriterAgent.GenerateCopyAsync(copywriterInput, cancellationToken);

            var stepResult = new StepResult
            {
                StepName = stepName,
                Status = copywriterOutput.IsReady ? StepStatus.Completed : StepStatus.Failed,
                Duration = copywriterOutput.ProcessingTime,
                ResultData = copywriterOutput,
                Warnings = copywriterOutput.Warnings ?? new List<string>()
            };

            workflowState.StepResults[stepName] = stepResult;

            return new StepExecutionResult
            {
                IsSuccess = copywriterOutput.IsReady,
                StepName = stepName,
                Output = copywriterOutput,
                ErrorMessage = copywriterOutput.IsReady ? null : "Copywriting did not complete successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in copywriting step for workflow {WorkflowId}", workflowState.WorkflowId);

            var stepResult = new StepResult
            {
                StepName = stepName,
                Status = StepStatus.Failed,
                Duration = TimeSpan.Zero,
                ResultData = null,
                Warnings = new List<string> { ex.Message }
            };

            workflowState.StepResults[stepName] = stepResult;
            workflowState.Errors.Add(new WorkflowError { Message = $"Copywriting error: {ex.Message}", Step = WorkflowStep.Copywriting });

            return new StepExecutionResult
            {
                IsSuccess = false,
                StepName = stepName,
                ErrorMessage = ex.Message
            };
        }
    }

    private async Task<StepExecutionResult> ExecuteDesignerAsync(
        WorkflowState workflowState,
        WorkflowExecutionRequest request,
        CancellationToken cancellationToken)
    {
        const string stepName = "design";
        workflowState.CurrentStep = WorkflowStep.Design;

        try
        {
            _logger.LogInformation("Executing design step for workflow {WorkflowId}", workflowState.WorkflowId);

            // Get dependencies from previous steps
            if (!workflowState.StepResults.TryGetValue("campaign_planning", out var planningResult) ||
                planningResult.Output is not CampaignPlanOutput campaignPlan)
            {
                return new StepExecutionResult
                {
                    IsSuccess = false,
                    StepName = stepName,
                    ErrorMessage = "Campaign plan not available for copywriting"
                };
            }

            if (!workflowState.StepResults.TryGetValue("copywriting", out var copywritingResult) ||
                copywritingResult.Output is not CopywriterOutput copyAssets)
            {
                return new StepExecutionResult
                {
                    IsSuccess = false,
                    StepName = stepName,
                    ErrorMessage = "Copy assets not available for design"
                };
            }

            var designerInput = new DesignerInput
            {
                CampaignId = request.CampaignId,
                CampaignPlan = campaignPlan,
                MarketingCopy = copyAssets,
                BrandGuidelines = new VisualBrandGuidelines(),
                Requirements = request.DesignRequirements ?? new DesignRequirements
                {
                    StylePreference = "Modern",
                    RequiredColors = new List<string> { request.BrandGuidelines?.PrimaryColor ?? "#007bff" },
                    ImageStyle = "Professional",
                    FormatRequirements = new List<string> { "PNG", "JPG", "PDF" },
                    AccessibilityLevel = "WCAG 2.1 AA",
                    AssetCount = 3
                },
                TechnicalSpecs = new TechnicalSpecifications
                {
                    TargetChannels = campaignPlan.RecommendedChannels.Select(ch => ch.Name).ToList(),
                    OutputFormats = new List<string> { "PNG", "JPG" },
                    Dimensions = new Dictionary<string, string> { ["Standard"] = "1920x1080" },
                    Resolution = new Dictionary<string, string> { ["Standard"] = "300 DPI" },
                    FileSizeLimits = new Dictionary<string, string> { ["Standard"] = "5MB" }
                }
            };

            var designerOutput = await _designerAgent.GenerateDesignAsync(designerInput, cancellationToken);

            var stepResult = new StepResult
            {
                StepName = stepName,
                Status = designerOutput.IsReady ? StepStatus.Completed : StepStatus.Failed,
                Duration = designerOutput.ProcessingTime,
                ResultData = designerOutput,
                Warnings = designerOutput.Warnings ?? new List<string>()
            };

            workflowState.StepResults[stepName] = stepResult;

            return new StepExecutionResult
            {
                IsSuccess = designerOutput.IsReady,
                StepName = stepName,
                Output = designerOutput,
                ErrorMessage = designerOutput.IsReady ? null : "Design creation did not complete successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in design step for workflow {WorkflowId}", workflowState.WorkflowId);

            var stepResult = new StepResult
            {
                StepName = stepName,
                Status = StepStatus.Failed,
                Duration = TimeSpan.Zero,
                ResultData = null,
                Warnings = new List<string> { ex.Message }
            };

            workflowState.StepResults[stepName] = stepResult;
            workflowState.Errors.Add(new WorkflowError { Message = $"Design error: {ex.Message}", Step = WorkflowStep.Design });

            return new StepExecutionResult
            {
                IsSuccess = false,
                StepName = stepName,
                ErrorMessage = ex.Message
            };
        }
    }

    private async Task<StepExecutionResult> ExecuteReviewerAsync(
        WorkflowState workflowState,
        WorkflowExecutionRequest request,
        CancellationToken cancellationToken)
    {
        const string stepName = "review";
        workflowState.CurrentStep = WorkflowStep.Review;

        try
        {
            _logger.LogInformation("Executing review step for workflow {WorkflowId}", workflowState.WorkflowId);

            // Get dependencies from previous steps
            if (!workflowState.StepResults.TryGetValue("campaign_planning", out var planningResult) ||
                planningResult.Output is not CampaignPlanOutput campaignPlan)
            {
                return new StepExecutionResult
                {
                    IsSuccess = false,
                    StepName = stepName,
                    ErrorMessage = "Campaign plan not available for review"
                };
            }

            if (!workflowState.StepResults.TryGetValue("copywriting", out var copywritingResult) ||
                copywritingResult.Output is not CopywriterOutput copyAssets)
            {
                return new StepExecutionResult
                {
                    IsSuccess = false,
                    StepName = stepName,
                    ErrorMessage = "Copy assets not available for review"
                };
            }

            if (!workflowState.StepResults.TryGetValue("design", out var designResult) ||
                designResult.Output is not DesignerOutput designAssets)
            {
                return new StepExecutionResult
                {
                    IsSuccess = false,
                    StepName = stepName,
                    ErrorMessage = "Design assets not available for review"
                };
            }

            var reviewerInput = new ReviewerInput
            {
                CampaignId = request.CampaignId,
                CampaignPlan = campaignPlan,
                MarketingCopy = copyAssets,
                DesignSpecs = designAssets,
                BrandGuidelines = request.BrandGuidelines,
                Criteria = new ReviewCriteria
                {
                    MinimumScore = 7.0,
                    RequireExplicitApproval = true,
                    CategoryWeights = new Dictionary<string, double>
                    {
                        { "Content Quality", 0.25 },
                        { "Brand Compliance", 0.25 },
                        { "Legal Compliance", 0.20 },
                        { "Performance Potential", 0.30 }
                    }
                },
                QualityStandards = new Models.Agents.QualityStandards(),
                CompetitiveContext = new CompetitiveContext()
            };

            var reviewerOutput = await _reviewerAgent.ReviewCampaignAsync(reviewerInput, cancellationToken);

            var stepResult = new StepResult
            {
                StepName = stepName,
                Status = reviewerOutput.IsReady ? StepStatus.Completed : StepStatus.Failed,
                Duration = reviewerOutput.ProcessingTime,
                ResultData = reviewerOutput,
                Warnings = reviewerOutput.Warnings ?? new List<string>()
            };

            workflowState.StepResults[stepName] = stepResult;

            return new StepExecutionResult
            {
                IsSuccess = reviewerOutput.IsReady,
                StepName = stepName,
                Output = reviewerOutput,
                ErrorMessage = reviewerOutput.IsReady ? null : "Campaign review did not complete successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in review step for workflow {WorkflowId}", workflowState.WorkflowId);

            var stepResult = new StepResult
            {
                StepName = stepName,
                Status = StepStatus.Failed,
                Duration = TimeSpan.Zero,
                ResultData = null,
                Warnings = new List<string> { ex.Message }
            };

            workflowState.StepResults[stepName] = stepResult;
            workflowState.Errors.Add(new WorkflowError { Message = $"Review error: {ex.Message}", Step = WorkflowStep.Review });

            return new StepExecutionResult
            {
                IsSuccess = false,
                StepName = stepName,
                ErrorMessage = ex.Message
            };
        }
    }

    private List<ReviewCriterion> GetDefaultReviewCriteria()
    {
        return new List<ReviewCriterion>
        {
            new ReviewCriterion { Name = "Content Quality", Weight = 0.25, PassingThreshold = 0.8 },
            new ReviewCriterion { Name = "Brand Compliance", Weight = 0.25, PassingThreshold = 0.85 },
            new ReviewCriterion { Name = "Legal Compliance", Weight = 0.20, PassingThreshold = 0.90 },
            new ReviewCriterion { Name = "Performance Potential", Weight = 0.20, PassingThreshold = 0.75 },
            new ReviewCriterion { Name = "Quality Assurance", Weight = 0.10, PassingThreshold = 0.80 }
        };
    }

    private Models.Workflow.QualityStandards GetDefaultQualityStandards()
    {
        return new Models.Workflow.QualityStandards
        {
            ContentAccuracy = "High",
            BrandCompliance = "Strict",
            LegalCompliance = "Full",
            PerformanceStandards = "Industry Standard"
        };
    }

    private WorkflowResult CreateSuccessResult(WorkflowState workflowState)
    {
        return new WorkflowResult
        {
            WorkflowId = workflowState.WorkflowId,
            CampaignId = workflowState.CampaignId,
            IsSuccess = true,
            Status = workflowState.Status,
            TotalProcessingTime = workflowState.TotalProcessingTime,
            CompletedSteps = workflowState.StepResults.Keys.ToList(),
            Results = new WorkflowOutputs
            {
                CampaignPlan = workflowState.StepResults.TryGetValue("campaign_planning", out var planResult) 
                    ? planResult.Output as CampaignPlanOutput : null,
                CopyAssets = workflowState.StepResults.TryGetValue("copywriting", out var copyResult) 
                    ? copyResult.Output as CopywriterOutput : null,
                DesignAssets = workflowState.StepResults.TryGetValue("design", out var designResult) 
                    ? designResult.Output as DesignerOutput : null,
                ReviewResults = workflowState.StepResults.TryGetValue("review", out var reviewResult) 
                    ? reviewResult.Output as ReviewerOutput : null
            },
            Warnings = workflowState.StepResults.Values.SelectMany(sr => sr.Warnings).ToList()
        };
    }

    private WorkflowResult CreateFailureResult(WorkflowState workflowState, string message, string? details)
    {
        workflowState.Status = WorkflowStatus.Failed;
        workflowState.CompletedAt = DateTime.UtcNow;

        return new WorkflowResult
        {
            WorkflowId = workflowState.WorkflowId,
            CampaignId = workflowState.CampaignId,
            IsSuccess = false,
            Status = workflowState.Status,
            TotalProcessingTime = workflowState.TotalProcessingTime,
            CompletedSteps = workflowState.StepResults.Where(kvp => kvp.Value.Status == StepStatus.Completed)
                .Select(kvp => kvp.Key).ToList(),
            ErrorMessage = message,
            ErrorDetails = details,
            Errors = workflowState.Errors.Select(e => e.Message).ToList()
        };
    }

    private double CalculateProgress(WorkflowState workflowState)
    {
        var totalSteps = 4; // campaign_planning, copywriting, design, review
        var completedSteps = workflowState.StepResults.Values.Count(sr => sr.Status == StepStatus.Completed);
        
        return (double)completedSteps / totalSteps;
    }

    private string GetStatusMessage(WorkflowState workflowState)
    {
        return workflowState.Status switch
        {
            WorkflowStatus.Running => $"Currently executing: {workflowState.CurrentStep}",
            WorkflowStatus.Completed => "Workflow completed successfully",
            WorkflowStatus.Failed => $"Workflow failed during: {workflowState.CurrentStep}",
            WorkflowStatus.Cancelled => "Workflow was cancelled",
            _ => "Unknown status"
        };
    }

    #endregion

    #region Helper Classes

    private class StepExecutionResult
    {
        public bool IsSuccess { get; set; }
        public string StepName { get; set; } = string.Empty;
        public object? Output { get; set; }
        public string? ErrorMessage { get; set; }
    }

    #endregion
}