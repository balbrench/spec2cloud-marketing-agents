using System.ComponentModel.DataAnnotations;

namespace AgenticApi.Models.Requirements;

/// <summary>
/// Requirements for campaign planning process
/// </summary>
public class PlanningRequirements
{
    /// <summary>
    /// Strategic objectives for the campaign planning
    /// </summary>
    public List<string> StrategicObjectives { get; set; } = new();
    
    /// <summary>
    /// Specific constraints that must be considered
    /// </summary>
    public PlanningConstraints Constraints { get; set; } = new();
    
    /// <summary>
    /// Required deliverables from the planning process
    /// </summary>
    public List<string> RequiredDeliverables { get; set; } = new();
    
    /// <summary>
    /// Success criteria for evaluating the plan
    /// </summary>
    public List<SuccessCriterion> SuccessCriteria { get; set; } = new();
    
    /// <summary>
    /// Stakeholder requirements and expectations
    /// </summary>
    public StakeholderRequirements Stakeholders { get; set; } = new();
    
    /// <summary>
    /// Compliance and regulatory requirements
    /// </summary>
    public List<ComplianceRequirement> ComplianceRequirements { get; set; } = new();
    
    /// <summary>
    /// Performance benchmarks to achieve
    /// </summary>
    public PerformanceBenchmarks Performance { get; set; } = new();
}

/// <summary>
/// Planning constraints that limit campaign options
/// </summary>
public class PlanningConstraints
{
    /// <summary>
    /// Budget limitations
    /// </summary>
    public decimal? MaxBudget { get; set; }
    
    /// <summary>
    /// Time constraints for campaign execution
    /// </summary>
    public TimeConstraints TimeConstraints { get; set; } = new();
    
    /// <summary>
    /// Resource availability constraints
    /// </summary>
    public ResourceConstraints Resources { get; set; } = new();
    
    /// <summary>
    /// Geographic or market limitations
    /// </summary>
    public List<string> GeographicLimitations { get; set; } = new();
    
    /// <summary>
    /// Channel restrictions
    /// </summary>
    public List<string> RestrictedChannels { get; set; } = new();
    
    /// <summary>
    /// Brand or messaging constraints
    /// </summary>
    public BrandConstraints BrandConstraints { get; set; } = new();
}

/// <summary>
/// Time-related constraints for campaign planning
/// </summary>
public class TimeConstraints
{
    /// <summary>
    /// Earliest possible start date
    /// </summary>
    public DateTime? EarliestStartDate { get; set; }
    
    /// <summary>
    /// Latest acceptable end date
    /// </summary>
    public DateTime? LatestEndDate { get; set; }
    
    /// <summary>
    /// Fixed dates that cannot be changed
    /// </summary>
    public List<DateTime> FixedDates { get; set; } = new();
    
    /// <summary>
    /// Blackout periods when campaigns cannot run
    /// </summary>
    public List<DateRange> BlackoutPeriods { get; set; } = new();
}

/// <summary>
/// Resource availability constraints
/// </summary>
public class ResourceConstraints
{
    /// <summary>
    /// Available team members and their capacity
    /// </summary>
    public List<TeamResource> AvailableTeam { get; set; } = new();
    
    /// <summary>
    /// Technology and tool limitations
    /// </summary>
    public List<string> TechnologyConstraints { get; set; } = new();
    
    /// <summary>
    /// Content creation capacity
    /// </summary>
    public ContentCapacity ContentCapacity { get; set; } = new();
}

/// <summary>
/// Brand-related constraints and guidelines
/// </summary>
public class BrandConstraints
{
    /// <summary>
    /// Approved messaging frameworks
    /// </summary>
    public List<string> ApprovedMessaging { get; set; } = new();
    
    /// <summary>
    /// Restricted words or phrases
    /// </summary>
    public List<string> RestrictedTerms { get; set; } = new();
    
    /// <summary>
    /// Visual identity requirements
    /// </summary>
    public List<string> VisualRequirements { get; set; } = new();
    
    /// <summary>
    /// Tone of voice guidelines
    /// </summary>
    public string ToneOfVoice { get; set; } = string.Empty;
}

/// <summary>
/// Success criteria for evaluating campaign plans
/// </summary>
public class SuccessCriterion
{
    /// <summary>
    /// Name of the success criterion
    /// </summary>
    [Required]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Detailed description of what success looks like
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Measurable metric for this criterion
    /// </summary>
    public string Metric { get; set; } = string.Empty;
    
    /// <summary>
    /// Target value to achieve
    /// </summary>
    public decimal? TargetValue { get; set; }
    
    /// <summary>
    /// Priority level of this criterion
    /// </summary>
    public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;
}

/// <summary>
/// Stakeholder requirements and expectations
/// </summary>
public class StakeholderRequirements
{
    /// <summary>
    /// Primary stakeholders and their requirements
    /// </summary>
    public List<StakeholderRequirement> PrimaryStakeholders { get; set; } = new();
    
    /// <summary>
    /// Secondary stakeholders and their interests
    /// </summary>
    public List<StakeholderRequirement> SecondaryStakeholders { get; set; } = new();
    
    /// <summary>
    /// Approval workflow requirements
    /// </summary>
    public ApprovalWorkflow ApprovalWorkflow { get; set; } = new();
}

/// <summary>
/// Individual stakeholder requirement
/// </summary>
public class StakeholderRequirement
{
    /// <summary>
    /// Stakeholder name or role
    /// </summary>
    [Required]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Their specific requirements
    /// </summary>
    public List<string> Requirements { get; set; } = new();
    
    /// <summary>
    /// Level of influence on the campaign
    /// </summary>
    public InfluenceLevel Influence { get; set; } = InfluenceLevel.Medium;
    
    /// <summary>
    /// Communication preferences
    /// </summary>
    public List<string> CommunicationPreferences { get; set; } = new();
}

/// <summary>
/// Compliance and regulatory requirements
/// </summary>
public class ComplianceRequirement
{
    /// <summary>
    /// Name of the compliance requirement
    /// </summary>
    [Required]
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Description of the requirement
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Regulatory body or standard
    /// </summary>
    public string RegulatoryBody { get; set; } = string.Empty;
    
    /// <summary>
    /// Mandatory compliance elements
    /// </summary>
    public List<string> MandatoryElements { get; set; } = new();
    
    /// <summary>
    /// Penalties for non-compliance
    /// </summary>
    public string Penalties { get; set; } = string.Empty;
}

/// <summary>
/// Performance benchmarks for the campaign
/// </summary>
public class PerformanceBenchmarks
{
    /// <summary>
    /// Industry benchmark data
    /// </summary>
    public IndustryBenchmarks IndustryBenchmarks { get; set; } = new();
    
    /// <summary>
    /// Historical performance data from previous campaigns
    /// </summary>
    public List<HistoricalPerformance> HistoricalData { get; set; } = new();
    
    /// <summary>
    /// Competitive benchmark data
    /// </summary>
    public List<CompetitiveBenchmark> CompetitiveBenchmarks { get; set; } = new();
}

/// <summary>
/// Supporting classes for planning requirements
/// </summary>
public class DateRange
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
}

public class TeamResource
{
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal CapacityPercentage { get; set; }
    public List<string> Skills { get; set; } = new();
}

public class ContentCapacity
{
    public int MaxVideosPerWeek { get; set; }
    public int MaxImagesPerWeek { get; set; }
    public int MaxArticlesPerWeek { get; set; }
    public int MaxSocialPostsPerDay { get; set; }
}

public class ApprovalWorkflow
{
    public List<ApprovalStage> Stages { get; set; } = new();
    public int MaxApprovalDays { get; set; }
    public bool RequiresFinalSignOff { get; set; }
}

public class ApprovalStage
{
    public string StageName { get; set; } = string.Empty;
    public List<string> Approvers { get; set; } = new();
    public int MaxDays { get; set; }
    public bool IsRequired { get; set; } = true;
}

public class IndustryBenchmarks
{
    public Dictionary<string, decimal> ClickThroughRates { get; set; } = new();
    public Dictionary<string, decimal> ConversionRates { get; set; } = new();
    public Dictionary<string, decimal> CostPerClick { get; set; } = new();
    public Dictionary<string, decimal> CostPerAcquisition { get; set; } = new();
}

public class HistoricalPerformance
{
    public string CampaignName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public Dictionary<string, decimal> Metrics { get; set; } = new();
    public List<string> LessonsLearned { get; set; } = new();
}

public class CompetitiveBenchmark
{
    public string CompetitorName { get; set; } = string.Empty;
    public Dictionary<string, decimal> EstimatedMetrics { get; set; } = new();
    public List<string> SuccessFactors { get; set; } = new();
}

/// <summary>
/// Priority levels for requirements
/// </summary>
public enum PriorityLevel
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

/// <summary>
/// Influence levels for stakeholders
/// </summary>
public enum InfluenceLevel
{
    Low = 1,
    Medium = 2,
    High = 3,
    Executive = 4
}