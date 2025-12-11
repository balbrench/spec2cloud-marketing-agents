using System.Text.Json.Serialization;

namespace AgenticApi.Models.Workflow;

/// <summary>
/// Represents the current state of a marketing campaign workflow execution
/// </summary>
public class WorkflowState
{
    /// <summary>
    /// Unique identifier for the workflow execution
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Campaign ID associated with this workflow
    /// </summary>
    public string CampaignId { get; set; } = string.Empty;

    /// <summary>
    /// Current status of the workflow execution
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WorkflowStatus Status { get; set; } = WorkflowStatus.NotStarted;

    /// <summary>
    /// Current step in the workflow execution
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WorkflowStep CurrentStep { get; set; } = WorkflowStep.Planning;

    /// <summary>
    /// Percentage of workflow completion (0-100)
    /// </summary>
    public int ProgressPercentage { get; set; } = 0;

    /// <summary>
    /// Timestamp when workflow started
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// Timestamp when workflow completed
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// List of completed workflow steps with their results
    /// </summary>
    public List<WorkflowStepResult> CompletedSteps { get; set; } = new();

    /// <summary>
    /// Current step execution details
    /// </summary>
    public WorkflowStepExecution? CurrentExecution { get; set; }

    /// <summary>
    /// Any errors that occurred during workflow execution
    /// </summary>
    public List<WorkflowError> Errors { get; set; } = new();

    /// <summary>
    /// Workflow execution ID (alias for Id for compatibility)
    /// </summary>
    public string WorkflowId => Id;

    /// <summary>
    /// Results from each workflow step
    /// </summary>
    public Dictionary<string, StepResult> StepResults { get; set; } = new();

    /// <summary>
    /// Total processing time for the workflow
    /// </summary>
    public TimeSpan TotalProcessingTime => (CompletedAt ?? DateTime.UtcNow) - (StartedAt ?? DateTime.UtcNow);

    /// <summary>
    /// Final workflow output (available when completed)
    /// </summary>
    public WorkflowOutput? FinalOutput { get; set; }

    /// <summary>
    /// Metadata about the workflow execution
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Workflow execution status
/// </summary>
public enum WorkflowStatus
{
    NotStarted,
    Running,
    Paused,
    Completed,
    Failed,
    Cancelled,
    NotFound
}

/// <summary>
/// Marketing campaign workflow steps
/// </summary>
public enum WorkflowStep
{
    Planning,
    Copywriting,
    Design,
    Review,
    Completed
}

/// <summary>
/// Result of a completed workflow step
/// </summary>
public class WorkflowStepResult
{
    /// <summary>
    /// The workflow step that was completed
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WorkflowStep Step { get; set; }

    /// <summary>
    /// Timestamp when step started
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// Timestamp when step completed
    /// </summary>
    public DateTime CompletedAt { get; set; }

    /// <summary>
    /// Whether the step completed successfully
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Output data from the step
    /// </summary>
    public Dictionary<string, object> Output { get; set; } = new();

    /// <summary>
    /// Any errors that occurred during step execution
    /// </summary>
    public List<string> Errors { get; set; } = new();

    /// <summary>
    /// Duration of step execution
    /// </summary>
    public TimeSpan Duration => CompletedAt - StartedAt;
}

/// <summary>
/// Current step execution details
/// </summary>
public class WorkflowStepExecution
{
    /// <summary>
    /// The step currently being executed
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WorkflowStep Step { get; set; }

    /// <summary>
    /// When this step started executing
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// Current progress within this step (0-100)
    /// </summary>
    public int StepProgress { get; set; } = 0;

    /// <summary>
    /// Current status message
    /// </summary>
    public string StatusMessage { get; set; } = string.Empty;

    /// <summary>
    /// Estimated completion time for this step
    /// </summary>
    public DateTime? EstimatedCompletionAt { get; set; }
}

/// <summary>
/// Workflow execution error
/// </summary>
public class WorkflowError
{
    /// <summary>
    /// When the error occurred
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The workflow step where error occurred
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WorkflowStep Step { get; set; }

    /// <summary>
    /// Error message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Detailed error information
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Whether this is a recoverable error
    /// </summary>
    public bool IsRecoverable { get; set; } = false;

    /// <summary>
    /// Number of retry attempts made
    /// </summary>
    public int RetryCount { get; set; } = 0;
}

/// <summary>
/// Final workflow output
/// </summary>
public class WorkflowOutput
{
    /// <summary>
    /// Generated campaign plan
    /// </summary>
    public CampaignPlan? Plan { get; set; }

    /// <summary>
    /// Generated marketing copy
    /// </summary>
    public MarketingCopy? Copy { get; set; }

    /// <summary>
    /// Generated design specifications
    /// </summary>
    public DesignSpecifications? Design { get; set; }

    /// <summary>
    /// Review and approval results
    /// </summary>
    public ReviewResults? Review { get; set; }

    /// <summary>
    /// Overall workflow quality score
    /// </summary>
    public double QualityScore { get; set; }

    /// <summary>
    /// Workflow execution summary
    /// </summary>
    public WorkflowSummary? Summary { get; set; }
}

/// <summary>
/// Campaign plan generated by Planning Agent
/// </summary>
public class CampaignPlan
{
    public string Objective { get; set; } = string.Empty;
    public string TargetAudience { get; set; } = string.Empty;
    public List<string> KeyMessages { get; set; } = new();
    public List<string> Channels { get; set; } = new();
    public Dictionary<string, object> Requirements { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Marketing copy generated by Copywriter Agent
/// </summary>
public class MarketingCopy
{
    public string Headlines { get; set; } = string.Empty;
    public string BodyText { get; set; } = string.Empty;
    public string CallToAction { get; set; } = string.Empty;
    public List<string> Variations { get; set; } = new();
    public Dictionary<string, string> ChannelSpecificCopy { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Design specifications generated by Designer Agent
/// </summary>
public class DesignSpecifications
{
    public string ColorScheme { get; set; } = string.Empty;
    public string Typography { get; set; } = string.Empty;
    public List<string> VisualElements { get; set; } = new();
    public string Layout { get; set; } = string.Empty;
    public Dictionary<string, object> AssetRequirements { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Review results from Reviewer Agent
/// </summary>
public class ReviewResults
{
    public bool Approved { get; set; }
    public double OverallScore { get; set; }
    public List<ReviewComment> Comments { get; set; } = new();
    public List<string> Suggestions { get; set; } = new();
    public Dictionary<string, double> CategoryScores { get; set; } = new();
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Individual review comment
/// </summary>
public class ReviewComment
{
    public string Category { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Severity { get; set; } = 1; // 1-5 scale
    public bool RequiresAction { get; set; }
}

/// <summary>
/// Workflow execution summary
/// </summary>
public class WorkflowExecutionSummary
{
    public TimeSpan TotalDuration { get; set; }
    public int TotalSteps { get; set; }
    public int SuccessfulSteps { get; set; }
    public int FailedSteps { get; set; }
    public double SuccessRate => TotalSteps > 0 ? (double)SuccessfulSteps / TotalSteps : 0;
    public Dictionary<string, TimeSpan> StepDurations { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}