using System.Text.Json.Serialization;

namespace AgenticApi.Models.Agents;

/// <summary>
/// Base class for all agent outputs
/// </summary>
public abstract class AgentOutputBase
{
    /// <summary>
    /// Unique identifier for this output
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Timestamp when output was generated
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Campaign ID this output relates to
    /// </summary>
    public string CampaignId { get; set; } = string.Empty;

    /// <summary>
    /// Agent that generated this output
    /// </summary>
    public string AgentId { get; set; } = string.Empty;

    /// <summary>
    /// Processing time taken to generate this output
    /// </summary>
    public TimeSpan ProcessingTime { get; set; }

    /// <summary>
    /// Confidence score for this output (0.0 to 1.0)
    /// </summary>
    public double ConfidenceScore { get; set; } = 0.0;

    /// <summary>
    /// Whether this output is ready for the next agent
    /// </summary>
    public bool IsReady { get; set; } = true;

    /// <summary>
    /// Any warnings or notes about this output
    /// </summary>
    public List<string> Warnings { get; set; } = new();

    /// <summary>
    /// Metadata about the generation process
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Output from Campaign Planner Agent
/// </summary>
public class CampaignPlanOutput : AgentOutputBase
{
    /// <summary>
    /// Structured campaign objective
    /// </summary>
    public string Objective { get; set; } = string.Empty;

    /// <summary>
    /// Detailed target audience analysis
    /// </summary>
    public TargetAudienceAnalysis TargetAudience { get; set; } = new();

    /// <summary>
    /// Key messages for the campaign
    /// </summary>
    public List<KeyMessage> KeyMessages { get; set; } = new();

    /// <summary>
    /// Recommended marketing channels
    /// </summary>
    public List<MarketingChannel> RecommendedChannels { get; set; } = new();

    /// <summary>
    /// Campaign timeline and milestones
    /// </summary>
    public CampaignTimeline Timeline { get; set; } = new();

    /// <summary>
    /// Success metrics and KPIs
    /// </summary>
    public List<SuccessMetric> SuccessMetrics { get; set; } = new();

    /// <summary>
    /// Budget allocation recommendations
    /// </summary>
    public BudgetAllocation BudgetAllocation { get; set; } = new();

    /// <summary>
    /// Strategic recommendations
    /// </summary>
    public List<string> StrategicRecommendations { get; set; } = new();
}

/// <summary>
/// Output from Copywriter Agent
/// </summary>
public class CopywriterOutput : AgentOutputBase
{
    /// <summary>
    /// Primary headline options
    /// </summary>
    public List<Headline> Headlines { get; set; } = new();

    /// <summary>
    /// Main body copy variations
    /// </summary>
    public List<BodyCopy> BodyCopyVariations { get; set; } = new();

    /// <summary>
    /// Call-to-action options
    /// </summary>
    public List<CallToAction> CallToActions { get; set; } = new();

    /// <summary>
    /// Channel-specific copy adaptations
    /// </summary>
    public Dictionary<string, ChannelCopy> ChannelSpecificCopy { get; set; } = new();

    /// <summary>
    /// Supporting copy elements
    /// </summary>
    public SupportingCopyElements SupportingElements { get; set; } = new();

    /// <summary>
    /// Copy performance predictions
    /// </summary>
    public CopyPerformancePredictions PerformancePredictions { get; set; } = new();

    /// <summary>
    /// A/B testing recommendations
    /// </summary>
    public List<ABTestRecommendation> ABTestRecommendations { get; set; } = new();
}

/// <summary>
/// Output from Designer Agent
/// </summary>
public class DesignerOutput : AgentOutputBase
{
    /// <summary>
    /// Color palette recommendations
    /// </summary>
    public ColorPalette ColorPalette { get; set; } = new();

    /// <summary>
    /// Typography specifications
    /// </summary>
    public TypographySpecs Typography { get; set; } = new();

    /// <summary>
    /// Layout specifications
    /// </summary>
    public List<LayoutSpecification> LayoutSpecs { get; set; } = new();

    /// <summary>
    /// Visual element requirements
    /// </summary>
    public List<VisualElement> VisualElements { get; set; } = new();

    /// <summary>
    /// Asset requirements and specifications
    /// </summary>
    public List<AssetSpecification> AssetRequirements { get; set; } = new();

    /// <summary>
    /// Design rationale and reasoning
    /// </summary>
    public DesignRationale Rationale { get; set; } = new();

    /// <summary>
    /// Implementation guidelines
    /// </summary>
    public ImplementationGuidelines Implementation { get; set; } = new();

    // Additional properties expected by agents
    /// <summary>
    /// Design concept and creative direction
    /// </summary>
    public string DesignConcept { get; set; } = string.Empty;

    /// <summary>
    /// Typography specifications (alias for Typography)
    /// </summary>
    public TypographySpecs TypographySpecs => Typography;

    /// <summary>
    /// Layout concepts and guidelines
    /// </summary>
    public List<string> LayoutConcepts { get; set; } = new();

    /// <summary>
    /// Imagery and visual guidelines
    /// </summary>
    public List<string> ImageryGuidelines { get; set; } = new();

    /// <summary>
    /// Brand compliance assessment
    /// </summary>
    public string BrandCompliance { get; set; } = string.Empty;

    /// <summary>
    /// Channel-specific adaptations
    /// </summary>
    public List<string> ChannelAdaptations { get; set; } = new();

    /// <summary>
    /// Asset specifications (alias for AssetRequirements)
    /// </summary>
    public List<AssetSpecification> AssetSpecifications => AssetRequirements;

    /// <summary>
    /// Accessibility guidelines
    /// </summary>
    public List<string> AccessibilityGuidelines { get; set; } = new();

    /// <summary>
    /// Implementation plan and steps
    /// </summary>
    public string ImplementationPlan { get; set; } = string.Empty;

    /// <summary>
    /// Performance predictions and metrics
    /// </summary>
    public List<string> PerformancePredictions { get; set; } = new();
}

/// <summary>
/// Output from Reviewer Agent
/// </summary>
public class ReviewerOutput : AgentOutputBase
{
    /// <summary>
    /// Overall approval status
    /// </summary>
    public bool IsApproved { get; set; }

    /// <summary>
    /// Overall quality score (0.0 to 10.0)
    /// </summary>
    public double OverallScore { get; set; }

    /// <summary>
    /// Category-specific scores
    /// </summary>
    public Dictionary<string, double> CategoryScores { get; set; } = new();

    /// <summary>
    /// Detailed review comments
    /// </summary>
    public List<ReviewComment> ReviewComments { get; set; } = new();

    /// <summary>
    /// Improvement suggestions
    /// </summary>
    public List<ImprovementSuggestion> ImprovementSuggestions { get; set; } = new();

    /// <summary>
    /// Required changes before approval
    /// </summary>
    public List<RequiredChange> RequiredChanges { get; set; } = new();

    /// <summary>
    /// Quality assurance checklist results
    /// </summary>
    public QualityChecklistResults QualityChecklist { get; set; } = new();

    /// <summary>
    /// Compliance check results
    /// </summary>
    public ComplianceResults Compliance { get; set; } = new();

    /// <summary>
    /// Final recommendations
    /// </summary>
    public List<string> FinalRecommendations { get; set; } = new();

    // Additional properties expected by agents
    /// <summary>
    /// Content quality review
    /// </summary>
    public ContentQualityReview? ContentReview { get; set; }

    /// <summary>
    /// Brand compliance review
    /// </summary>
    public BrandComplianceAssessment? BrandComplianceReview { get; set; }

    /// <summary>
    /// Legal compliance review
    /// </summary>
    public LegalComplianceAssessment? LegalComplianceReview { get; set; }

    /// <summary>
    /// Performance analysis and optimization
    /// </summary>
    public PerformanceOptimizationAnalysis? PerformanceAnalysis { get; set; }

    /// <summary>
    /// Quality assurance checklist
    /// </summary>
    public QualityAssuranceChecklist? QualityAssurance { get; set; }

    /// <summary>
    /// Risk assessment
    /// </summary>
    public CampaignRiskAssessment? RiskAssessment { get; set; }

    /// <summary>
    /// Recommendations list
    /// </summary>
    public List<CampaignRecommendation> Recommendations { get; set; } = new();

    /// <summary>
    /// Score breakdown details
    /// </summary>
    public Dictionary<string, double> ScoreBreakdown { get; set; } = new();

    /// <summary>
    /// Approval status (alias for IsApproved)
    /// </summary>
    public bool ApprovalStatus => IsApproved;
}

// Supporting models for outputs

#region Reviewer Supporting Models

public class ContentQualityReview
{
    public double Score { get; set; }
    public string Assessment { get; set; } = string.Empty;
    public List<string> Issues { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
    public double AccuracyScore { get; set; }
    public double ClarityScore { get; set; }
    public double PersuasivenessScore { get; set; }
    public double ToneConsistency { get; set; }
    public double GrammarQuality { get; set; }
    public List<string> Strengths { get; set; } = new();
    public List<string> Improvements { get; set; } = new();
}

public class BrandComplianceAssessment  
{
    public double Score { get; set; }
    public bool IsCompliant { get; set; }
    public List<string> Violations { get; set; } = new();
    public string Assessment { get; set; } = string.Empty;
    public double VisualIdentityScore { get; set; }
    public double VoiceConsistencyScore { get; set; }
    public double GuidelineAdherenceScore { get; set; }
    public double ValueAlignmentScore { get; set; }
    public List<string> ComplianceChecks { get; set; } = new();
    public List<string> ComplianceNotes { get; set; } = new();
}

public class LegalComplianceAssessment
{
    public double Score { get; set; }
    public bool IsCompliant { get; set; }
    public List<string> Issues { get; set; } = new();
    public List<string> Requirements { get; set; } = new();
    public double RegulatoryComplianceScore { get; set; }
    public double ClaimSubstantiationScore { get; set; }
    public double DisclosureComplianceScore { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public List<string> ComplianceAreas { get; set; } = new();
    public List<string> LegalIssues { get; set; } = new();
    public List<string> RequiredDisclosures { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
}

public class PerformanceOptimizationAnalysis
{
    public double Score { get; set; }
    public List<OptimizationOpportunity> Opportunities { get; set; } = new();
    public List<ChannelPerformancePrediction> ChannelPredictions { get; set; } = new();
    public double AudienceAlignmentScore { get; set; }
    public double MessageEffectivenessScore { get; set; }
    public double ChannelOptimizationScore { get; set; }
    public double ConversionPotentialScore { get; set; }
    public List<OptimizationOpportunity> OptimizationOpportunities { get; set; } = new();
    public List<ChannelPerformancePrediction> ChannelPerformancePredictions { get; set; } = new();
    public string CompetitivePositioning { get; set; } = string.Empty;
}

public class OptimizationOpportunity
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double ImpactScore { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Impact { get; set; } = string.Empty;
    public string Effort { get; set; } = string.Empty;
    public string PotentialImprovement { get; set; } = string.Empty;
}

public class ChannelPerformancePrediction
{
    public string Channel { get; set; } = string.Empty;
    public double PredictedScore { get; set; }
    public string Metrics { get; set; } = string.Empty;
}

public class QualityAssuranceChecklist
{
    public Dictionary<string, bool> ChecklistItems { get; set; } = new();
    public double CompletionRate { get; set; }
    public List<string> FailedItems { get; set; } = new();
    public bool TechnicalCompliance { get; set; }
    public bool CrossChannelConsistency { get; set; }
    public bool AccessibilityCompliance { get; set; }
    public List<string> TestingRecommendations { get; set; } = new();
    public int QualityGatesPassed { get; set; }
    public int TotalQualityGates { get; set; }
    public double OverallQualityScore { get; set; }
}

public class CampaignRiskAssessment
{
    public double RiskScore { get; set; }
    public List<string> RiskFactors { get; set; } = new();
    public List<string> MitigationStrategies { get; set; } = new();
    public string OverallRiskLevel { get; set; } = string.Empty;
    public List<string> IdentifiedRisks { get; set; } = new();
    public List<string> MonitoringRecommendations { get; set; } = new();
}

public class CampaignRecommendation
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public double ImpactScore { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ExpectedImpact { get; set; } = string.Empty;
    public string ImplementationTime { get; set; } = string.Empty;
    public string RequiredResources { get; set; } = string.Empty;
}

#endregion

#region Campaign Planner Supporting Models

public class TargetAudienceAnalysis
{
    public string PrimaryAudience { get; set; } = string.Empty;
    public List<string> SecondaryAudiences { get; set; } = new();
    public Dictionary<string, object> Demographics { get; set; } = new();
    public Dictionary<string, object> Psychographics { get; set; } = new();
    public List<string> PainPoints { get; set; } = new();
    public List<string> Motivations { get; set; } = new();
    public List<string> PreferredChannels { get; set; } = new();
    public Dictionary<string, object> Preferences { get; set; } = new();
}

public class KeyMessage
{
    public string Primary { get; set; } = string.Empty;
    public string Supporting { get; set; } = string.Empty;
    public string ProofPoint { get; set; } = string.Empty;
    public int Priority { get; set; }
    public List<string> TargetSegments { get; set; } = new();
}

public class MarketingChannel
{
    public string Name { get; set; } = string.Empty;
    public string Rationale { get; set; } = string.Empty;
    public double ExpectedROI { get; set; }
    public decimal RecommendedBudget { get; set; }
    public Dictionary<string, object> ChannelSpecificRequirements { get; set; } = new();
}

public class CampaignTimeline
{
    public DateTime LaunchDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<Milestone> Milestones { get; set; } = new();
    public List<DeliverableSchedule> DeliverableSchedule { get; set; } = new();
}

public class Milestone
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<string> Dependencies { get; set; } = new();
}

public class DeliverableSchedule
{
    public string Deliverable { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public string Owner { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class SuccessMetric
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double TargetValue { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string MeasurementMethod { get; set; } = string.Empty;
}

public class BudgetAllocation
{
    public decimal TotalBudget { get; set; }
    public Dictionary<string, decimal> ChannelAllocations { get; set; } = new();
    public Dictionary<string, decimal> ActivityAllocations { get; set; } = new();
    public decimal ContingencyBudget { get; set; }
}

#endregion

#region Copywriter Supporting Models

public class Headline
{
    public string Text { get; set; } = string.Empty;
    public string Variant { get; set; } = string.Empty; // A, B, C, etc.
    public double PredictedPerformance { get; set; }
    public string Rationale { get; set; } = string.Empty;
    public List<string> TargetKeywords { get; set; } = new();
}

public class BodyCopy
{
    public string Text { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public int WordCount { get; set; }
    public string ToneScore { get; set; } = string.Empty;
    public double ReadabilityScore { get; set; }
    public List<string> KeywordsIncluded { get; set; } = new();
}

public class CallToAction
{
    public string Text { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Button, Link, etc.
    public string Urgency { get; set; } = string.Empty; // High, Medium, Low
    public double ConversionPotential { get; set; }
    public string Placement { get; set; } = string.Empty;
}

public class ChannelCopy
{
    public string ChannelName { get; set; } = string.Empty;
    public string AdaptedHeadline { get; set; } = string.Empty;
    public string AdaptedBody { get; set; } = string.Empty;
    public string AdaptedCTA { get; set; } = string.Empty;
    public Dictionary<string, object> ChannelSpecificElements { get; set; } = new();
}

public class SupportingCopyElements
{
    public List<string> Taglines { get; set; } = new();
    public List<string> Subheadlines { get; set; } = new();
    public List<string> BulletPoints { get; set; } = new();
    public List<string> Testimonials { get; set; } = new();
    public Dictionary<string, string> Hashtags { get; set; } = new();
}

public class CopyPerformancePredictions
{
    public double EngagementScore { get; set; }
    public double ClickThroughRate { get; set; }
    public double ConversionRate { get; set; }
    public string SentimentScore { get; set; } = string.Empty;
    public Dictionary<string, double> ChannelPerformance { get; set; } = new();
}

public class ABTestRecommendation
{
    public string TestName { get; set; } = string.Empty;
    public string Hypothesis { get; set; } = string.Empty;
    public List<string> Variations { get; set; } = new();
    public string SuccessMetric { get; set; } = string.Empty;
    public int RecommendedSampleSize { get; set; }
}

#endregion

#region Designer Supporting Models

public class ColorPalette
{
    public string Primary { get; set; } = string.Empty;
    public List<string> Secondary { get; set; } = new();
    public List<string> Accent { get; set; } = new();
    public string Background { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public Dictionary<string, string> ColorMeanings { get; set; } = new();
}

public class TypographySpecs
{
    public string PrimaryFont { get; set; } = string.Empty;
    public string SecondaryFont { get; set; } = string.Empty;
    public Dictionary<string, string> FontSizes { get; set; } = new();
    public Dictionary<string, string> FontWeights { get; set; } = new();
    public string LineHeight { get; set; } = string.Empty;
    public string LetterSpacing { get; set; } = string.Empty;
}

public class LayoutSpecification
{
    public string LayoutType { get; set; } = string.Empty;
    public string GridSystem { get; set; } = string.Empty;
    public Dictionary<string, object> Dimensions { get; set; } = new();
    public List<LayoutSection> Sections { get; set; } = new();
    public string ResponsiveBreakpoints { get; set; } = string.Empty;
}

public class LayoutSection
{
    public string Name { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public Dictionary<string, object> Positioning { get; set; } = new();
    public List<string> ContentRequirements { get; set; } = new();
}

public class VisualElement
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Dictionary<string, object> Specifications { get; set; } = new();
    public string Purpose { get; set; } = string.Empty;
    public int Priority { get; set; }
}

public class AssetSpecification
{
    public string AssetType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public Dictionary<string, object> Dimensions { get; set; } = new();
    public string Format { get; set; } = string.Empty;
    public string Quality { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> UsageContexts { get; set; } = new();
}

public class DesignRationale
{
    public string OverallApproach { get; set; } = string.Empty;
    public string ColorRationale { get; set; } = string.Empty;
    public string TypographyRationale { get; set; } = string.Empty;
    public string LayoutRationale { get; set; } = string.Empty;
    public List<string> DesignPrinciples { get; set; } = new();
}

public class ImplementationGuidelines
{
    public List<string> TechnicalRequirements { get; set; } = new();
    public Dictionary<string, string> FilePaths { get; set; } = new();
    public List<string> Dependencies { get; set; } = new();
    public string QualityChecklist { get; set; } = string.Empty;
    public List<string> TestingRecommendations { get; set; } = new();
}

#endregion

#region Reviewer Supporting Models

public class ReviewComment
{
    public string Category { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Positive, Negative, Suggestion
    public int Severity { get; set; } = 1; // 1-5 scale
    public string Component { get; set; } = string.Empty; // Which part of the campaign
    public bool RequiresAction { get; set; }
}

public class ImprovementSuggestion
{
    public string Area { get; set; } = string.Empty;
    public string Suggestion { get; set; } = string.Empty;
    public string Rationale { get; set; } = string.Empty;
    public int Priority { get; set; } = 1; // 1-5 scale
    public double ExpectedImprovement { get; set; }
}

public class RequiredChange
{
    public string Component { get; set; } = string.Empty;
    public string RequiredAction { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public bool IsBlocking { get; set; }
}

public class QualityChecklistResults
{
    public Dictionary<string, bool> ChecklistItems { get; set; } = new();
    public double OverallCompletionRate { get; set; }
    public List<string> FailedItems { get; set; } = new();
    public List<string> PassedItems { get; set; } = new();
}

public class ComplianceResults
{
    public bool IsCompliant { get; set; }
    public List<string> ComplianceChecks { get; set; } = new();
    public List<string> Violations { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
    public Dictionary<string, bool> RegulationCompliance { get; set; } = new();
}

#endregion