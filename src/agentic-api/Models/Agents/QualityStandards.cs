using System.ComponentModel.DataAnnotations;

namespace AgenticApi.Models.Agents;

/// <summary>
/// Quality standards for campaign evaluation
/// </summary>
public class QualityStandards
{
    /// <summary>
    /// Content quality requirements
    /// </summary>
    public ContentQualityStandards ContentQuality { get; set; } = new();
    
    /// <summary>
    /// Design quality requirements
    /// </summary>
    public DesignQualityStandards DesignQuality { get; set; } = new();
    
    /// <summary>
    /// Brand compliance standards
    /// </summary>
    public BrandComplianceStandards BrandCompliance { get; set; } = new();
    
    /// <summary>
    /// Performance standards
    /// </summary>
    public PerformanceStandards Performance { get; set; } = new();
}

/// <summary>
/// Content quality standards
/// </summary>
public class ContentQualityStandards
{
    public int MinimumReadabilityScore { get; set; } = 70;
    public bool RequireGrammarCheck { get; set; } = true;
    public bool RequireSEOOptimization { get; set; } = true;
    public int MaximumWordCount { get; set; } = 500;
    public int MinimumWordCount { get; set; } = 50;
    public List<string> RequiredKeywords { get; set; } = new();
    public List<string> ProhibitedWords { get; set; } = new();
}

/// <summary>
/// Design quality standards
/// </summary>
public class DesignQualityStandards
{
    public bool RequireAccessibilityCompliance { get; set; } = true;
    public List<string> SupportedFileFormats { get; set; } = new() { "PNG", "JPG", "SVG", "PDF" };
    public int MinimumResolution { get; set; } = 1920;
    public bool RequireMobileOptimization { get; set; } = true;
    public List<string> RequiredColorContrast { get; set; } = new() { "AAA" };
}

/// <summary>
/// Brand compliance standards
/// </summary>
public class BrandComplianceStandards
{
    public bool RequireBrandApproval { get; set; } = true;
    public List<string> ApprovedColors { get; set; } = new();
    public List<string> ApprovedFonts { get; set; } = new();
    public bool RequireLogoUsage { get; set; } = false;
    public string ToneOfVoice { get; set; } = string.Empty;
}

/// <summary>
/// Performance standards
/// </summary>
public class PerformanceStandards
{
    public double MinimumClickThroughRate { get; set; } = 0.02;
    public double MinimumConversionRate { get; set; } = 0.05;
    public int MaximumLoadTime { get; set; } = 3000; // milliseconds
    public double MinimumEngagementRate { get; set; } = 0.10;
}

/// <summary>
/// Competitive context for campaign review
/// </summary>
public class CompetitiveContext
{
    /// <summary>
    /// Key competitors
    /// </summary>
    public List<Competitor> Competitors { get; set; } = new();
    
    /// <summary>
    /// Market analysis
    /// </summary>
    public MarketAnalysis MarketAnalysis { get; set; } = new();
    
    /// <summary>
    /// Competitive advantages to highlight
    /// </summary>
    public List<string> CompetitiveAdvantages { get; set; } = new();
    
    /// <summary>
    /// Market positioning
    /// </summary>
    public string MarketPositioning { get; set; } = string.Empty;
}

/// <summary>
/// Competitor information
/// </summary>
public class Competitor
{
    public string Name { get; set; } = string.Empty;
    public string MarketShare { get; set; } = string.Empty;
    public List<string> StrengthsFromDifferentiation { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public List<string> RecentCampaigns { get; set; } = new();
}

/// <summary>
/// Market analysis information
/// </summary>
public class MarketAnalysis
{
    public string MarketSize { get; set; } = string.Empty;
    public double GrowthRate { get; set; }
    public List<string> MarketTrends { get; set; } = new();
    public List<string> ConsumerBehaviors { get; set; } = new();
    public Dictionary<string, decimal> ChannelEffectiveness { get; set; } = new();
}

/// <summary>
/// Market context information
/// </summary>
public class MarketContext
{
    /// <summary>
    /// Target market information
    /// </summary>
    public TargetMarket TargetMarket { get; set; } = new();
    
    /// <summary>
    /// Seasonal considerations
    /// </summary>
    public List<SeasonalFactor> SeasonalFactors { get; set; } = new();
    
    /// <summary>
    /// Economic factors
    /// </summary>
    public EconomicFactors EconomicFactors { get; set; } = new();
    
    /// <summary>
    /// Cultural considerations
    /// </summary>
    public List<CulturalFactor> CulturalFactors { get; set; } = new();
}

/// <summary>
/// Target market information
/// </summary>
public class TargetMarket
{
    public string Name { get; set; } = string.Empty;
    public string Demographics { get; set; } = string.Empty;
    public string Psychographics { get; set; } = string.Empty;
    public List<string> PreferredChannels { get; set; } = new();
    public Dictionary<string, object> Preferences { get; set; } = new();
}

/// <summary>
/// Seasonal factors affecting campaigns
/// </summary>
public class SeasonalFactor
{
    public string Name { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public string Impact { get; set; } = string.Empty;
    public List<string> Recommendations { get; set; } = new();
}

/// <summary>
/// Economic factors affecting campaigns
/// </summary>
public class EconomicFactors
{
    public string EconomicClimate { get; set; } = string.Empty;
    public string ConsumerSpending { get; set; } = string.Empty;
    public List<string> EconomicIndicators { get; set; } = new();
}

/// <summary>
/// Cultural factors affecting campaigns
/// </summary>
public class CulturalFactor
{
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Consideration { get; set; } = string.Empty;
    public List<string> Recommendations { get; set; } = new();
}