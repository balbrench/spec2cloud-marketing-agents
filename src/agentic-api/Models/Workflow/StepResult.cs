using AgenticApi.Models.Workflow;

namespace AgenticApi.Models.Workflow;

/// <summary>
/// Result of a workflow step execution
/// </summary>
public class StepResult
{
    /// <summary>
    /// Name of the step
    /// </summary>
    public string StepName { get; set; } = string.Empty;
    
    /// <summary>
    /// Status of step execution
    /// </summary>
    public StepStatus Status { get; set; }
    
    /// <summary>
    /// When the step started
    /// </summary>
    public DateTime StartTime { get; set; }
    
    /// <summary>
    /// When the step completed
    /// </summary>
    public DateTime? EndTime { get; set; }
    
    /// <summary>
    /// Duration of step execution
    /// </summary>
    public TimeSpan Duration { get; set; }
    
    /// <summary>
    /// Result data from step execution
    /// </summary>
    public object? ResultData { get; set; }
    
    /// <summary>
    /// Any errors that occurred
    /// </summary>
    public List<string> Errors { get; set; } = new();
    
    /// <summary>
    /// Additional metadata
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    /// <summary>
    /// Processing time for the step (alias for Duration)
    /// </summary>
    public TimeSpan ProcessingTime => Duration;
    
    /// <summary>
    /// Output data from step execution (alias for ResultData)
    /// </summary>
    public object? Output => ResultData;
    
    /// <summary>
    /// Warnings that occurred during step execution
    /// </summary>
    public List<string> Warnings { get; set; } = new();
}

/// <summary>
/// Status of a workflow step
/// </summary>
public enum StepStatus
{
    NotStarted = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    Skipped = 4
}