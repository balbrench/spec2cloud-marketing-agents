namespace AgenticApi.Models.Agents;

/// <summary>
/// Represents a risk identified in a marketing campaign
/// </summary>
public class CampaignRisk
{
    /// <summary>
    /// Unique identifier for the risk
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Type or category of risk
    /// </summary>
    public string RiskType { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the risk
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Severity level of the risk (Critical, High, Medium, Low)
    /// </summary>
    public string Severity { get; set; } = string.Empty;

    /// <summary>
    /// Probability of the risk occurring (High, Medium, Low)
    /// </summary>
    public string Probability { get; set; } = string.Empty;

    /// <summary>
    /// Potential impact if the risk occurs (High, Medium, Low)
    /// </summary>
    public string Impact { get; set; } = string.Empty;

    /// <summary>
    /// Strategy to mitigate or address the risk
    /// </summary>
    public string MitigationStrategy { get; set; } = string.Empty;

    /// <summary>
    /// Owner or responsible party for managing the risk
    /// </summary>
    public string Owner { get; set; } = string.Empty;

    /// <summary>
    /// Due date for implementing mitigation measures
    /// </summary>
    public DateTime? MitigationDeadline { get; set; }

    /// <summary>
    /// Current status of risk mitigation efforts
    /// </summary>
    public string Status { get; set; } = "Identified";
}