using System.ComponentModel.DataAnnotations;

namespace AgenticApi.Models.Agents;

/// <summary>
/// Requirements and constraints for campaign planning
/// </summary>
public class PlanningRequirements
{
    /// <summary>
    /// Marketing channels that must be included in the campaign
    /// </summary>
    [Required]
    public List<string> RequiredChannels { get; set; } = new();

    /// <summary>
    /// Marketing channels to exclude from the campaign
    /// </summary>
    public List<string> ExcludedChannels { get; set; } = new();

    /// <summary>
    /// Geographic markets to target
    /// </summary>
    public List<string> GeographicTargets { get; set; } = new();

    /// <summary>
    /// Compliance requirements that must be met
    /// </summary>
    public List<string> ComplianceRequirements { get; set; } = new();

    /// <summary>
    /// Performance targets and KPIs to achieve
    /// </summary>
    public Dictionary<string, double> PerformanceTargets { get; set; } = new();

    /// <summary>
    /// Specific messaging constraints or requirements
    /// </summary>
    public List<string> MessagingConstraints { get; set; } = new();

    /// <summary>
    /// Technical constraints for content delivery
    /// </summary>
    public Dictionary<string, string> TechnicalConstraints { get; set; } = new();

    /// <summary>
    /// Accessibility requirements to consider
    /// </summary>
    public List<string> AccessibilityRequirements { get; set; } = new();

    /// <summary>
    /// Additional planning considerations
    /// </summary>
    public Dictionary<string, object> AdditionalRequirements { get; set; } = new();
}