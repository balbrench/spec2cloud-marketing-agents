namespace AgenticApi.Models.Agents;

/// <summary>
/// Represents the status and health information of an agent
/// </summary>
public class AgentStatus
{
    /// <summary>
    /// Whether the agent is available to accept new tasks
    /// </summary>
    public bool IsAvailable { get; set; }

    /// <summary>
    /// Current workload as a percentage (0.0 to 1.0)
    /// </summary>
    public double CurrentWorkload { get; set; }

    /// <summary>
    /// Number of active tasks the agent is processing
    /// </summary>
    public int ActiveTasks { get; set; }

    /// <summary>
    /// Average response time in milliseconds
    /// </summary>
    public double AverageResponseTime { get; set; }

    /// <summary>
    /// Last time the agent health was checked
    /// </summary>
    public DateTime LastHealthCheck { get; set; }

    /// <summary>
    /// Additional metadata about the agent
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();

    // Additional properties expected by services
    /// <summary>
    /// Number of errors encountered by the agent
    /// </summary>
    public int ErrorCount { get; set; }

    /// <summary>
    /// Last error message encountered
    /// </summary>
    public string? LastError { get; set; }

    /// <summary>
    /// Whether the agent is considered healthy
    /// </summary>
    public bool IsHealthy => ErrorCount == 0 && IsAvailable;

    /// <summary>
    /// Total number of requests processed by the agent
    /// </summary>
    public int TotalRequests { get; set; }

    /// <summary>
    /// Number of successfully processed requests
    /// </summary>
    public int SuccessfulRequests { get; set; }
}