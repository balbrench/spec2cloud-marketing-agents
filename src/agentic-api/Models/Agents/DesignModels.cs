namespace AgenticApi.Models.Agents;

/// <summary>
/// Represents a comprehensive design concept for a marketing campaign
/// </summary>
public class DesignConcept
{
    /// <summary>
    /// Name of the design concept
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the concept
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Visual theme or style
    /// </summary>
    public string VisualTheme { get; set; } = string.Empty;

    /// <summary>
    /// Emotional tone the design should convey
    /// </summary>
    public string EmotionalTone { get; set; } = string.Empty;

    /// <summary>
    /// How the design aligns with target audience
    /// </summary>
    public string TargetAudienceAlignment { get; set; } = string.Empty;

    /// <summary>
    /// Key visual elements to include
    /// </summary>
    public List<string> KeyVisualElements { get; set; } = new();

    /// <summary>
    /// Design principles to follow
    /// </summary>
    public List<string> DesignPrinciples { get; set; } = new();
}

/// <summary>
/// Color palette specification for design assets
/// </summary>
public class DesignColorPalette
{
    /// <summary>
    /// Primary color specification
    /// </summary>
    public ColorSpec Primary { get; set; } = new();

    /// <summary>
    /// Secondary color specification
    /// </summary>
    public ColorSpec Secondary { get; set; } = new();

    /// <summary>
    /// Accent color specification
    /// </summary>
    public ColorSpec Accent { get; set; } = new();

    /// <summary>
    /// Neutral color specification
    /// </summary>
    public ColorSpec Neutral { get; set; } = new();

    /// <summary>
    /// Text color specification
    /// </summary>
    public ColorSpec Text { get; set; } = new();

    /// <summary>
    /// Color harmony approach
    /// </summary>
    public string ColorHarmony { get; set; } = string.Empty;

    /// <summary>
    /// Psychological impact of the color scheme
    /// </summary>
    public string PsychologicalImpact { get; set; } = string.Empty;

    /// <summary>
    /// Usage guidelines for colors
    /// </summary>
    public Dictionary<string, string> UsageGuidelines { get; set; } = new();
}

/// <summary>
/// Individual color specification
/// </summary>
public class ColorSpec
{
    /// <summary>
    /// Hex code for the color
    /// </summary>
    public string HexCode { get; set; } = string.Empty;

    /// <summary>
    /// Name of the color
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Usage context for the color
    /// </summary>
    public string Usage { get; set; } = string.Empty;

    /// <summary>
    /// Accessibility rating (AA, AAA, etc.)
    /// </summary>
    public string AccessibilityRating { get; set; } = string.Empty;
}

/// <summary>
/// Typography specifications for design assets
/// </summary>
public class TypographySpecification
{
    /// <summary>
    /// Primary font specification
    /// </summary>
    public FontSpec PrimaryFont { get; set; } = new();

    /// <summary>
    /// Secondary font specification
    /// </summary>
    public FontSpec SecondaryFont { get; set; } = new();

    /// <summary>
    /// Typography hierarchy guidelines
    /// </summary>
    public List<string> Hierarchy { get; set; } = new();

    /// <summary>
    /// Accessibility compliance level
    /// </summary>
    public string AccessibilityCompliance { get; set; } = string.Empty;

    /// <summary>
    /// Readability score
    /// </summary>
    public double ReadabilityScore { get; set; }

    /// <summary>
    /// Mobile optimization notes
    /// </summary>
    public string MobileOptimization { get; set; } = string.Empty;
}

/// <summary>
/// Font specification details
/// </summary>
public class FontSpec
{
    /// <summary>
    /// Font name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Font type (serif, sans-serif, etc.)
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Usage context
    /// </summary>
    public string Usage { get; set; } = string.Empty;

    /// <summary>
    /// Size specifications
    /// </summary>
    public Dictionary<string, string> Sizes { get; set; } = new();

    /// <summary>
    /// Line height
    /// </summary>
    public string LineHeight { get; set; } = string.Empty;

    /// <summary>
    /// Letter spacing
    /// </summary>
    public string LetterSpacing { get; set; } = string.Empty;
}

/// <summary>
/// Layout concept for design assets
/// </summary>
public class LayoutConcept
{
    /// <summary>
    /// Layout name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Layout description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Grid system used
    /// </summary>
    public string GridSystem { get; set; } = string.Empty;

    /// <summary>
    /// Visual hierarchy elements
    /// </summary>
    public List<string> VisualHierarchy { get; set; } = new();

    /// <summary>
    /// Component spacing guidelines
    /// </summary>
    public string ComponentSpacing { get; set; } = string.Empty;

    /// <summary>
    /// Responsive breakpoints
    /// </summary>
    public Dictionary<string, object> ResponsiveBreakpoints { get; set; } = new();

    /// <summary>
    /// Wireframe description
    /// </summary>
    public string Wireframe { get; set; } = string.Empty;
}

/// <summary>
/// Guidelines for imagery in design assets
/// </summary>
public class ImageryGuidelines
{
    /// <summary>
    /// Image style preference
    /// </summary>
    public string Style { get; set; } = string.Empty;

    /// <summary>
    /// Subject matter guidelines
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Composition guidelines
    /// </summary>
    public string Composition { get; set; } = string.Empty;

    /// <summary>
    /// Color treatment approach
    /// </summary>
    public string ColorTreatment { get; set; } = string.Empty;

    /// <summary>
    /// Quality requirements
    /// </summary>
    public string Quality { get; set; } = string.Empty;

    /// <summary>
    /// Usage guidelines for different contexts
    /// </summary>
    public Dictionary<string, string> Usage { get; set; } = new();

    /// <summary>
    /// Technical requirements
    /// </summary>
    public Dictionary<string, object> TechnicalRequirements { get; set; } = new();

    /// <summary>
    /// Accessibility requirements
    /// </summary>
    public string AccessibilityRequirements { get; set; } = string.Empty;
}

/// <summary>
/// Brand compliance check results
/// </summary>
public class BrandComplianceCheck
{
    /// <summary>
    /// Logo usage compliance
    /// </summary>
    public Dictionary<string, bool> LogoUsage { get; set; } = new();

    /// <summary>
    /// Color compliance checks
    /// </summary>
    public Dictionary<string, bool> ColorCompliance { get; set; } = new();

    /// <summary>
    /// Typography compliance checks
    /// </summary>
    public Dictionary<string, bool> TypographyCompliance { get; set; } = new();

    /// <summary>
    /// Overall compliance score
    /// </summary>
    public double ComplianceScore { get; set; }

    /// <summary>
    /// Compliance recommendations
    /// </summary>
    public List<string> Recommendations { get; set; } = new();
}

/// <summary>
/// Channel-specific design adaptations
/// </summary>
public class ChannelDesignAdaptation
{
    /// <summary>
    /// Channel name
    /// </summary>
    public string ChannelName { get; set; } = string.Empty;

    /// <summary>
    /// Channel-specific requirements
    /// </summary>
    public Dictionary<string, string> SpecificRequirements { get; set; } = new();

    /// <summary>
    /// Optimal dimensions for the channel
    /// </summary>
    public string OptimalDimensions { get; set; } = string.Empty;

    /// <summary>
    /// Content adaptations needed
    /// </summary>
    public List<string> ContentAdaptations { get; set; } = new();

    /// <summary>
    /// Technical considerations
    /// </summary>
    public List<string> TechnicalConsiderations { get; set; } = new();

    /// <summary>
    /// Performance optimizations
    /// </summary>
    public List<string> PerformanceOptimizations { get; set; } = new();
}

// AssetSpecification is already defined in AgentOutput.cs

/// <summary>
/// Accessibility compliance guidelines
/// </summary>
public class AccessibilityCompliance
{
    /// <summary>
    /// Compliance level (WCAG 2.1 AA, AAA, etc.)
    /// </summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>
    /// Color contrast requirements
    /// </summary>
    public Dictionary<string, string> ColorContrast { get; set; } = new();

    /// <summary>
    /// Text requirements
    /// </summary>
    public List<string> TextRequirements { get; set; } = new();

    /// <summary>
    /// Image requirements
    /// </summary>
    public List<string> ImageRequirements { get; set; } = new();

    /// <summary>
    /// Interactive element requirements
    /// </summary>
    public List<string> InteractiveElements { get; set; } = new();

    /// <summary>
    /// Compliance checklist
    /// </summary>
    public List<string> ComplianceChecklist { get; set; } = new();
}

/// <summary>
/// Design implementation plan
/// </summary>
public class DesignImplementationPlan
{
    /// <summary>
    /// Implementation timeline with phases
    /// </summary>
    public List<DesignPhase> Timeline { get; set; } = new();

    /// <summary>
    /// Required resources
    /// </summary>
    public List<string> RequiredResources { get; set; } = new();

    /// <summary>
    /// Quality checkpoints
    /// </summary>
    public List<string> QualityCheckpoints { get; set; } = new();

    /// <summary>
    /// Delivery format
    /// </summary>
    public string DeliveryFormat { get; set; } = string.Empty;

    /// <summary>
    /// Approval process
    /// </summary>
    public string ApprovalProcess { get; set; } = string.Empty;
}

/// <summary>
/// Individual design phase
/// </summary>
public class DesignPhase
{
    /// <summary>
    /// Phase name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Duration of the phase
    /// </summary>
    public string Duration { get; set; } = string.Empty;

    /// <summary>
    /// Deliverables for this phase
    /// </summary>
    public List<string> Deliverables { get; set; } = new();
}

/// <summary>
/// Design performance predictions
/// </summary>
public class DesignPerformancePredictions
{
    /// <summary>
    /// Visual impact score
    /// </summary>
    public double VisualImpactScore { get; set; }

    /// <summary>
    /// Brand recognition score
    /// </summary>
    public double BrandRecognitionScore { get; set; }

    /// <summary>
    /// Engagement potential
    /// </summary>
    public double EngagementPotential { get; set; }

    /// <summary>
    /// Conversion optimization score
    /// </summary>
    public double ConversionOptimization { get; set; }

    /// <summary>
    /// Performance predictions by channel
    /// </summary>
    public Dictionary<string, double> ChannelPerformance { get; set; } = new();

    /// <summary>
    /// Predicted metrics
    /// </summary>
    public Dictionary<string, double> PredictedMetrics { get; set; } = new();

    /// <summary>
    /// Optimization recommendations
    /// </summary>
    public List<string> OptimizationRecommendations { get; set; } = new();
}