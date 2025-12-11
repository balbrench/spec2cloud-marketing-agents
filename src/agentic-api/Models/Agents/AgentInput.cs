using System.Text.Json.Serialization;
using AgenticApi.Models.Technical;

namespace AgenticApi.Models.Agents;

/// <summary>
/// Base class for all agent inputs
/// </summary>
public abstract class AgentInputBase
{
    /// <summary>
    /// Unique identifier for this input
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Timestamp when input was created
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Campaign ID this input relates to
    /// </summary>
    public string CampaignId { get; set; } = string.Empty;

    /// <summary>
    /// Previous agent outputs that serve as context for this input
    /// </summary>
    public Dictionary<string, object> Context { get; set; } = new();
}

/// <summary>
/// Input for Campaign Planner Agent
/// </summary>
public class CampaignPlannerInput : AgentInputBase
{
    /// <summary>
    /// Raw user input describing the campaign requirements
    /// </summary>
    public string UserInput { get; set; } = string.Empty;

    /// <summary>
    /// Campaign brief provided by the user
    /// </summary>
    public CampaignBrief Brief { get; set; } = new();

    /// <summary>
    /// Additional requirements or constraints
    /// </summary>
    public Dictionary<string, object> Requirements { get; set; } = new();

    /// <summary>
    /// Business objective for the campaign
    /// </summary>
    public string BusinessObjective { get; set; } = string.Empty;

    /// <summary>
    /// Target audience information
    /// </summary>
    public string TargetAudience { get; set; } = string.Empty;

    /// <summary>
    /// Brand guidelines
    /// </summary>
    public BrandGuidelines BrandGuidelines { get; set; } = new();

    /// <summary>
    /// Campaign budget
    /// </summary>
    public decimal Budget { get; set; }

    /// <summary>
    /// Campaign timeline
    /// </summary>
    public CampaignTimeline Timeline { get; set; } = new();

    /// <summary>
    /// Market context information
    /// </summary>
    public MarketContext MarketContext { get; set; } = new();
}

/// <summary>
/// Input for Copywriter Agent
/// </summary>
public class CopywriterInput : AgentInputBase
{
    /// <summary>
    /// Campaign plan from the Planning Agent
    /// </summary>
    public CampaignPlanOutput CampaignPlan { get; set; } = new();

    /// <summary>
    /// Specific copywriting requirements
    /// </summary>
    public CopywritingRequirements Requirements { get; set; } = new();

    /// <summary>
    /// Brand voice and tone guidelines
    /// </summary>
    public BrandGuidelines BrandGuidelines { get; set; } = new();
}

/// <summary>
/// Input for Designer Agent
/// </summary>
public class DesignerInput : AgentInputBase
{
    /// <summary>
    /// Campaign plan from the Planning Agent
    /// </summary>
    public CampaignPlanOutput CampaignPlan { get; set; } = new();

    /// <summary>
    /// Marketing copy from the Copywriter Agent
    /// </summary>
    public CopywriterOutput MarketingCopy { get; set; } = new();

    /// <summary>
    /// Design requirements and preferences
    /// </summary>
    public DesignRequirements Requirements { get; set; } = new();

    /// <summary>
    /// Brand visual guidelines
    /// </summary>
    public VisualBrandGuidelines BrandGuidelines { get; set; } = new();

    /// <summary>
    /// Copy assets (alias for MarketingCopy)
    /// </summary>
    public CopywriterOutput CopyAssets => MarketingCopy;

    /// <summary>
    /// Design requirements (alias for Requirements)
    /// </summary>
    public DesignRequirements DesignRequirements => Requirements;

    /// <summary>
    /// Technical specifications
    /// </summary>
    public TechnicalSpecifications TechnicalSpecs { get; set; } = new();
}

/// <summary>
/// Input for Reviewer Agent
/// </summary>
public class ReviewerInput : AgentInputBase
{
    /// <summary>
    /// Campaign plan from the Planning Agent
    /// </summary>
    public CampaignPlanOutput CampaignPlan { get; set; } = new();

    /// <summary>
    /// Marketing copy from the Copywriter Agent
    /// </summary>
    public CopywriterOutput MarketingCopy { get; set; } = new();

    /// <summary>
    /// Design specifications from the Designer Agent
    /// </summary>
    public DesignerOutput DesignSpecs { get; set; } = new();

    /// <summary>
    /// Copy assets (alias for MarketingCopy)
    /// </summary>
    public CopywriterOutput CopyAssets => MarketingCopy;

    /// <summary>
    /// Design assets (alias for DesignSpecs)
    /// </summary>
    public DesignerOutput DesignAssets => DesignSpecs;

    /// <summary>
    /// Review criteria and quality standards
    /// </summary>
    public ReviewCriteria Criteria { get; set; } = new();

    /// <summary>
    /// Brand guidelines for compliance checking
    /// </summary>
    public BrandGuidelines BrandGuidelines { get; set; } = new();

    /// <summary>
    /// Review criteria (alias for Criteria)
    /// </summary>
    public ReviewCriteria ReviewCriteria => Criteria;

    /// <summary>
    /// Quality standards for evaluation
    /// </summary>
    public QualityStandards QualityStandards { get; set; } = new();

    /// <summary>
    /// Competitive context for comparison
    /// </summary>
    public CompetitiveContext CompetitiveContext { get; set; } = new();
}

// Supporting models

/// <summary>
/// Campaign brief provided by user
/// </summary>
public class CampaignBrief
{
    public string ProductName { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string TargetAudience { get; set; } = string.Empty;
    public string CampaignObjective { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<string> PreferredChannels { get; set; } = new();
    public Dictionary<string, object> CustomAttributes { get; set; } = new();
}

/// <summary>
/// Copywriting requirements
/// </summary>
public class CopywritingRequirements
{
    public int WordCountMin { get; set; }
    public int WordCountMax { get; set; }
    public string ToneOfVoice { get; set; } = string.Empty;
    public List<string> RequiredKeywords { get; set; } = new();
    public List<string> ProhibitedWords { get; set; } = new();
    public bool IncludeCallToAction { get; set; } = true;
    public int VariationsCount { get; set; } = 3;
    public Dictionary<string, object> ChannelSpecificRequirements { get; set; } = new();
}

/// <summary>
/// Brand voice and tone guidelines
/// </summary>
public class BrandGuidelines
{
    public string BrandName { get; set; } = string.Empty;
    public string BrandPersonality { get; set; } = string.Empty;
    public string ToneOfVoice { get; set; } = string.Empty;
    public List<string> BrandValues { get; set; } = new();
    public List<string> DosList { get; set; } = new();
    public List<string> DontsList { get; set; } = new();
    public Dictionary<string, string> VoiceAttributes { get; set; } = new();
    
    /// <summary>
    /// Primary brand color
    /// </summary>
    public string PrimaryColor { get; set; } = string.Empty;
    
    /// <summary>
    /// Secondary brand color
    /// </summary>
    public string SecondaryColor { get; set; } = string.Empty;
    
    /// <summary>
    /// Typography guidelines
    /// </summary>
    public string Typography { get; set; } = string.Empty;
    
    /// <summary>
    /// Logo usage guidelines
    /// </summary>
    public string LogoUsageGuidelines { get; set; } = string.Empty;
    
    /// <summary>
    /// Visual elements guidelines
    /// </summary>
    public List<string> VisualElements { get; set; } = new();
    
    /// <summary>
    /// Compliance requirements
    /// </summary>
    public List<string> ComplianceRequirements { get; set; } = new();
}

/// <summary>
/// Design requirements
/// </summary>
public class DesignRequirements
{
    public List<string> PreferredColors { get; set; } = new();
    public List<string> AvoidColors { get; set; } = new();
    public string StylePreference { get; set; } = string.Empty; // Modern, Classic, Minimalist, etc.
    public List<string> RequiredElements { get; set; } = new();
    public Dictionary<string, string> DimensionRequirements { get; set; } = new();
    public bool IncludeLogo { get; set; } = true;
    public string ImageStyle { get; set; } = string.Empty;
    public Dictionary<string, object> TechnicalSpecs { get; set; } = new();
    
    /// <summary>
    /// Required colors for the design
    /// </summary>
    public List<string> RequiredColors { get; set; } = new();
    
    /// <summary>
    /// Format requirements (PNG, JPG, SVG, etc.)
    /// </summary>
    public List<string> FormatRequirements { get; set; } = new() { "PNG", "JPG" };
    
    /// <summary>
    /// Accessibility level requirements (AA, AAA)
    /// </summary>
    public string AccessibilityLevel { get; set; } = "AA";
    
    /// <summary>
    /// Number of assets needed
    /// </summary>
    public int AssetCount { get; set; } = 1;
}

/// <summary>
/// Visual brand guidelines
/// </summary>
public class VisualBrandGuidelines
{
    public string PrimaryColor { get; set; } = string.Empty;
    public List<string> SecondaryColors { get; set; } = new();
    public string PrimaryFont { get; set; } = string.Empty;
    public string SecondaryFont { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string IconStyle { get; set; } = string.Empty;
    public Dictionary<string, string> ColorMeanings { get; set; } = new();
    public List<string> VisualPatterns { get; set; } = new();

    // Additional properties expected by agents
    public string BrandName { get; set; } = string.Empty;
    public string SecondaryColor => SecondaryColors.FirstOrDefault() ?? string.Empty;
    public string Typography { get; set; } = string.Empty;
    public string LogoUsageGuidelines { get; set; } = string.Empty;
    public List<string> VisualElements { get; set; } = new();
}

/// <summary>
/// Review criteria for quality assessment
/// </summary>
public class ReviewCriteria
{
    public Dictionary<string, double> CategoryWeights { get; set; } = new()
    {
        { "Clarity", 0.25 },
        { "Persuasiveness", 0.25 },
        { "BrandAlignment", 0.25 },
        { "TechnicalQuality", 0.25 }
    };
    
    public double MinimumScore { get; set; } = 7.0;
    public bool RequireExplicitApproval { get; set; } = true;
    public List<string> MandatoryElements { get; set; } = new();
    public Dictionary<string, object> QualityThresholds { get; set; } = new();
}