namespace AgenticApi.Models.Agents;

/// <summary>
/// Represents a legal issue identified during campaign review
/// </summary>
public class LegalIssue
{
    /// <summary>
    /// Unique identifier for the legal issue
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Type or category of the legal issue
    /// </summary>
    public string IssueType { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the legal issue
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Severity level (Critical, High, Medium, Low)
    /// </summary>
    public string Severity { get; set; } = string.Empty;

    /// <summary>
    /// Specific regulation or law that applies
    /// </summary>
    public string ApplicableRegulation { get; set; } = string.Empty;

    /// <summary>
    /// Recommended action to resolve the issue
    /// </summary>
    public string RecommendedAction { get; set; } = string.Empty;

    /// <summary>
    /// Deadline for resolving the issue
    /// </summary>
    public DateTime? Deadline { get; set; }

    /// <summary>
    /// Additional context or notes
    /// </summary>
    public string Notes { get; set; } = string.Empty;
}