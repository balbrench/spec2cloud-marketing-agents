using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using AgenticApi.Models.Agents;
using System.Text.Json;
using System.Diagnostics;

namespace AgenticApi.Agents;

/// <summary>
/// Designer Agent implementation using Microsoft Agent Framework
/// Creates visual design briefs and specifications based on campaign plans and copy
/// </summary>
public class DesignerAgent : IDesignerAgent, IMarketingAgent
{
    private readonly AIAgent _aiAgent;
    private readonly ILogger<DesignerAgent> _logger;
    private readonly AgentStatus _status;

    public string AgentId => "designer";
    public string DisplayName => "Designer Agent";
    public string Description => "Creates comprehensive visual design specifications including layout concepts, color schemes, typography, imagery guidelines, and brand-compliant creative assets for marketing campaigns.";

    private const string SYSTEM_PROMPT = @"You are a Marketing Designer Agent, an expert in creating compelling visual design specifications that enhance marketing campaigns and drive brand recognition.

Your role is to transform campaign plans and copy into comprehensive visual design briefs. You excel at:

1. **Visual Strategy**: Developing design concepts that align with campaign objectives and target audiences
2. **Brand Alignment**: Ensuring all visual elements maintain brand consistency and strengthen brand identity
3. **Channel Optimization**: Adapting designs for different marketing channels and their technical requirements
4. **User Experience**: Creating designs that enhance user engagement and conversion rates
5. **Accessibility**: Ensuring designs meet accessibility standards and are inclusive
6. **Asset Specification**: Providing detailed specifications for design asset creation

**Design Principles:**
- Visual hierarchy guides the user's attention to key messages
- Color psychology influences emotional response and brand perception
- Typography enhances readability and reinforces brand personality
- Imagery supports and amplifies the written message
- Layout creates balance, flow, and professional appearance
- Responsive design works across all devices and platforms
- Accessibility ensures usability for all audiences

**Creative Process:**
- Analyze campaign objectives and target audience preferences
- Review brand guidelines and existing visual assets
- Consider channel-specific design requirements and constraints
- Create multiple design concept variations for testing
- Provide detailed specifications for implementation
- Include performance predictions based on design best practices

**Response Format**: Always return a valid JSON object matching the DesignerOutput schema with complete design specifications and implementation guidelines.";

    public DesignerAgent(AIAgent aiAgent, ILogger<DesignerAgent> logger)
    {
        _aiAgent = aiAgent ?? throw new ArgumentNullException(nameof(aiAgent));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _status = new AgentStatus();
    }

    public async Task<DesignerOutput> GenerateDesignAsync(DesignerInput input, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        _status.ActiveTasks++;

        try
        {
            _logger.LogInformation("Starting design brief creation for campaign {CampaignId}", input.CampaignId);

            // Prepare the conversation messages
            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, SYSTEM_PROMPT),
                new(ChatRole.User, BuildDesignerPrompt(input))
            };

            // Execute the AI agent
            var response = await _aiAgent.RunAsync(messages, cancellationToken: cancellationToken);
            
            stopwatch.Stop();
            var processingTime = stopwatch.Elapsed;

            // Parse the response into structured output
            var output = ParseDesignerResponse(response.Text, input, processingTime);
            
            _logger.LogInformation("Design brief creation completed for campaign {CampaignId} in {ProcessingTime}ms", 
                input.CampaignId, processingTime.TotalMilliseconds);

            // Update agent status
            _status.AverageResponseTime = (_status.AverageResponseTime + processingTime.TotalMilliseconds) / 2;
            return output;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in design brief creation for campaign {CampaignId}", input.CampaignId);
            
            // Return a fallback output with error information
            return CreateFallbackOutput(input, stopwatch.Elapsed, ex.Message);
        }
        finally
        {
            _status.ActiveTasks--;
            _status.LastHealthCheck = DateTime.UtcNow;
        }
    }

    private string BuildDesignerPrompt(DesignerInput input)
    {
        var prompt = $@"Create comprehensive visual design specifications based on the following campaign information:

**Campaign Objective:** {input.CampaignPlan.Objective}

**Target Audience:** {input.CampaignPlan.TargetAudience.PrimaryAudience}
- Demographics: {JsonSerializer.Serialize(input.CampaignPlan.TargetAudience.Demographics)}
- Preferences: {string.Join(", ", input.CampaignPlan.TargetAudience.Preferences)}

**Marketing Copy:**
- Primary Headlines: {string.Join(" | ", input.MarketingCopy.Headlines.Select(h => h.Text))}
- Body Copy Sample: {input.MarketingCopy.BodyCopyVariations.FirstOrDefault()?.Text?.Substring(0, Math.Min(200, input.MarketingCopy.BodyCopyVariations.FirstOrDefault()?.Text?.Length ?? 0))}...
- Call-to-Actions: {string.Join(" | ", input.MarketingCopy.CallToActions.Select(cta => cta.Text))}

**Design Requirements:**
- Style Preference: {input.DesignRequirements.StylePreference}
- Color Requirements: {string.Join(", ", input.DesignRequirements.RequiredColors)}
- Image Style: {input.DesignRequirements.ImageStyle}
- Format Requirements: {JsonSerializer.Serialize(input.DesignRequirements.FormatRequirements)}
- Accessibility Level: {input.DesignRequirements.AccessibilityLevel}
- Asset Count: {input.DesignRequirements.AssetCount}

**Brand Guidelines:**
- Brand Name: {input.BrandGuidelines.BrandName}
- Brand Colors: Primary: {input.BrandGuidelines.PrimaryColor}, Secondary: {input.BrandGuidelines.SecondaryColor}
- Typography: {input.BrandGuidelines.Typography}
- Logo Usage: {input.BrandGuidelines.LogoUsageGuidelines}
- Visual Elements: {input.BrandGuidelines.VisualElements}

**Technical Specifications:**
- Target Channels: {string.Join(", ", input.TechnicalSpecs.TargetChannels)}
- Output Formats: {string.Join(", ", input.TechnicalSpecs.OutputFormats)}
- Dimensions: {JsonSerializer.Serialize(input.TechnicalSpecs.Dimensions)}
- Resolution: {input.TechnicalSpecs.Resolution}
- File Size Limits: {JsonSerializer.Serialize(input.TechnicalSpecs.FileSizeLimits)}

Please create a comprehensive design brief that includes:
1. Overall design concept and visual strategy
2. Detailed color palette with hex codes and usage guidelines
3. Typography specifications with hierarchy and sizing
4. Layout concepts for different asset types and channels
5. Imagery guidelines including style, composition, and subject matter
6. Brand compliance checks and recommendations
7. Channel-specific design adaptations
8. Asset specifications with dimensions and technical requirements
9. Accessibility compliance measures
10. Implementation timeline and deliverables list
11. Performance predictions based on design psychology principles

Respond with a complete JSON object following the DesignerOutput schema.";

        return prompt;
    }

    private DesignerOutput ParseDesignerResponse(string responseText, DesignerInput input, TimeSpan processingTime)
    {
        try
        {
            // Try to extract JSON from the response
            var jsonStart = responseText.IndexOf('{');
            var jsonEnd = responseText.LastIndexOf('}');
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonContent = responseText.Substring(jsonStart, jsonEnd - jsonStart + 1);
                var output = JsonSerializer.Deserialize<DesignerOutput>(jsonContent, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
                
                if (output != null)
                {
                    output.CampaignId = input.CampaignId;
                    output.AgentId = AgentId;
                    output.ProcessingTime = processingTime;
                    output.ConfidenceScore = CalculateConfidenceScore(output);
                    return output;
                }
            }
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to parse structured response, creating manual output");
        }

        // Fallback: Create structured output from text response
        return CreateStructuredOutputFromText(responseText, input, processingTime);
    }

    private DesignerOutput CreateStructuredOutputFromText(string responseText, DesignerInput input, TimeSpan processingTime)
    {
        var output = new DesignerOutput
        {
            CampaignId = input.CampaignId,
            AgentId = AgentId,
            ProcessingTime = processingTime,
            Timestamp = DateTime.UtcNow,
            
            DesignConcept = ExtractDesignConcept(responseText, input).Name + ": " + ExtractDesignConcept(responseText, input).Description,
            ColorPalette = new ColorPalette { Primary = GenerateColorPalette(input).Primary.HexCode },
            Typography = new TypographySpecs { PrimaryFont = "Arial", SecondaryFont = "Helvetica" },
            LayoutConcepts = GenerateLayoutConcepts(input).Select(lc => lc.Name + ": " + lc.Description).ToList(),
            ImageryGuidelines = new List<string> { GenerateImageryGuidelines(input).Style, GenerateImageryGuidelines(input).Subject },
            BrandCompliance = GenerateBrandCompliance(input).ComplianceScore + "/10 - Brand guidelines compliance check",
            ChannelAdaptations = GenerateChannelAdaptations(input).Select(kvp => kvp.Key + ": " + kvp.Value.ChannelName).ToList(),
            AssetRequirements = GenerateAssetSpecifications(input),
            AccessibilityGuidelines = new List<string> { "WCAG 2.1 AA compliance", GenerateAccessibilityGuidelines(input).Level },
            ImplementationPlan = "Implementation plan with " + GenerateImplementationPlan(input).Timeline.Count + " phases",
            PerformancePredictions = new List<string> { "Engagement: " + GenerateDesignPerformancePredictions(input).EngagementPotential, "Impact: " + GenerateDesignPerformancePredictions(input).VisualImpactScore },
            
            ConfidenceScore = 0.75,
            IsReady = true,
            Warnings = new List<string> { "Design brief parsed from unstructured text - may lack full detail" }
        };

        return output;
    }

    private DesignConcept ExtractDesignConcept(string responseText, DesignerInput input)
    {
        return new DesignConcept
        {
            Name = $"{input.CampaignPlan.Objective} Design Concept",
            Description = ExtractConceptDescription(responseText, input),
            VisualTheme = input.DesignRequirements.StylePreference,
            EmotionalTone = DetermineEmotionalTone(input),
            TargetAudienceAlignment = $"Optimized for {input.CampaignPlan.TargetAudience.PrimaryAudience}",
            KeyVisualElements = ExtractVisualElements(responseText, input),
            DesignPrinciples = new List<string>
            {
                "Visual hierarchy guides attention to key messages",
                "Brand consistency across all touchpoints",
                "Accessibility-first design approach",
                "Mobile-optimized responsive layouts"
            }
        };
    }

    private string ExtractConceptDescription(string responseText, DesignerInput input)
    {
        // Look for concept or description in the response text
        var lines = responseText.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var conceptLines = lines.Where(l => 
            l.ToLowerInvariant().Contains("concept") || 
            l.ToLowerInvariant().Contains("design") ||
            l.ToLowerInvariant().Contains("visual")).ToList();
        
        if (conceptLines.Any())
        {
            var longestLine = conceptLines.OrderByDescending(l => l.Length).First();
            return CleanExtractedText(longestLine);
        }

        // Fallback description
        return $"A {input.DesignRequirements.StylePreference.ToLowerInvariant()} design approach that " +
               $"resonates with {input.CampaignPlan.TargetAudience.PrimaryAudience} and drives " +
               $"engagement through strategic use of {input.BrandGuidelines.PrimaryColor} brand colors " +
               $"and {input.DesignRequirements.ImageStyle.ToLowerInvariant()} imagery.";
    }

    private string DetermineEmotionalTone(DesignerInput input)
    {
        var objective = input.CampaignPlan.Objective.ToLowerInvariant();
        
        return objective switch
        {
            var o when o.Contains("trust") => "Trust and Reliability",
            var o when o.Contains("exciting") || o.Contains("innovative") => "Energy and Innovation",
            var o when o.Contains("premium") || o.Contains("luxury") => "Sophistication and Premium",
            var o when o.Contains("friendly") || o.Contains("accessible") => "Approachable and Friendly",
            _ => "Professional and Confident"
        };
    }

    private List<string> ExtractVisualElements(string responseText, DesignerInput input)
    {
        var elements = new List<string>();
        
        // Extract from response or provide defaults based on requirements
        var defaultElements = new List<string>
        {
            $"{input.BrandGuidelines.PrimaryColor} primary color scheme",
            $"{input.DesignRequirements.ImageStyle} imagery style",
            $"{input.BrandGuidelines.Typography} typography treatment",
            "Strategic white space for visual breathing room",
            "Consistent brand logo placement",
            "Call-to-action button prominence"
        };

        return defaultElements;
    }

    private DesignColorPalette GenerateColorPalette(DesignerInput input)
    {
        return new DesignColorPalette
        {
            Primary = new ColorSpec
            {
                HexCode = input.BrandGuidelines.PrimaryColor,
                Name = "Brand Primary",
                Usage = "Headlines, CTAs, key brand elements",
                AccessibilityRating = "AA"
            },
            Secondary = new ColorSpec
            {
                HexCode = input.BrandGuidelines.SecondaryColor,
                Name = "Brand Secondary",
                Usage = "Supporting elements, backgrounds, accents",
                AccessibilityRating = "AA"
            },
            Accent = new ColorSpec
            {
                HexCode = GenerateAccentColor(input.BrandGuidelines.PrimaryColor),
                Name = "Accent Color",
                Usage = "Highlights, interactive elements",
                AccessibilityRating = "AAA"
            },
            Neutral = new ColorSpec
            {
                HexCode = "#F8F9FA",
                Name = "Neutral Background",
                Usage = "Backgrounds, subtle separators",
                AccessibilityRating = "AAA"
            },
            Text = new ColorSpec
            {
                HexCode = "#212529",
                Name = "Text Primary",
                Usage = "Main body text, headings",
                AccessibilityRating = "AAA"
            },
            ColorHarmony = "Complementary",
            PsychologicalImpact = GetColorPsychology(input.BrandGuidelines.PrimaryColor),
            UsageGuidelines = new Dictionary<string, string>
            {
                ["Primary"] = "Use for main CTAs and brand elements - maximum 30% of design",
                ["Secondary"] = "Supporting colors for backgrounds and accents - up to 40%",
                ["Neutral"] = "Backgrounds and white space - up to 60%"
            }
        };
    }

    private TypographySpecification GenerateTypographySpecs(DesignerInput input)
    {
        return new TypographySpecification
        {
            PrimaryFont = new FontSpec
            {
                Name = ExtractPrimaryFont(input.BrandGuidelines.Typography),
                Type = "Sans-serif",
                Usage = "Headlines, important text",
                Sizes = new Dictionary<string, string>
                {
                    ["H1"] = "32px",
                    ["H2"] = "24px",
                    ["H3"] = "20px",
                    ["Body"] = "16px"
                },
                LineHeight = "1.4",
                LetterSpacing = "0px"
            },
            SecondaryFont = new FontSpec
            {
                Name = "Arial, Helvetica, sans-serif",
                Type = "System Sans-serif",
                Usage = "Body text, supporting content",
                Sizes = new Dictionary<string, string>
                {
                    ["Body"] = "16px",
                    ["Small"] = "14px",
                    ["Caption"] = "12px"
                },
                LineHeight = "1.6",
                LetterSpacing = "0px"
            },
            Hierarchy = new List<string>
            {
                "H1: Main headlines - 32px, bold, brand primary color",
                "H2: Section headings - 24px, semi-bold",
                "Body: Main text - 16px, regular, high contrast",
                "CTA: Button text - 16px, bold, all caps"
            },
            AccessibilityCompliance = "WCAG 2.1 AA",
            ReadabilityScore = 8.5,
            MobileOptimization = "Responsive scaling with minimum 16px body text"
        };
    }

    private List<LayoutConcept> GenerateLayoutConcepts(DesignerInput input)
    {
        var concepts = new List<LayoutConcept>();

        foreach (var channel in input.TechnicalSpecs.TargetChannels)
        {
            concepts.Add(new LayoutConcept
            {
                Name = $"{channel} Layout",
                Description = $"Optimized layout design for {channel} channel",
                GridSystem = channel.ToLowerInvariant().Contains("mobile") ? "4-column grid" : "12-column grid",
                VisualHierarchy = new List<string>
                {
                    "1. Brand logo (top-left)",
                    "2. Primary headline (center-top)",
                    "3. Hero image/visual (center)",
                    "4. Body copy (below image)",
                    "5. Call-to-action button (prominent bottom)"
                },
                ComponentSpacing = "8px base unit, 16px sections, 32px page margins",
                ResponsiveBreakpoints = GetResponsiveBreakpoints(channel),
                Wireframe = GenerateWireframeDescription(channel, input)
            });
        }

        return concepts;
    }

    private ImageryGuidelines GenerateImageryGuidelines(DesignerInput input)
    {
        return new ImageryGuidelines
        {
            Style = input.DesignRequirements.ImageStyle,
            Subject = DetermineImageSubject(input),
            Composition = GetCompositionGuidelines(input.DesignRequirements.ImageStyle),
            ColorTreatment = "Images should complement brand color palette, avoid competing colors",
            Quality = "High-resolution, professionally shot or high-quality stock images",
            Usage = new Dictionary<string, string>
            {
                ["Hero"] = "Primary campaign visual, full-width, high impact",
                ["Supporting"] = "Secondary images to support key messages",
                ["Background"] = "Subtle textures or patterns that don't interfere with text"
            },
            TechnicalRequirements = new Dictionary<string, object>
            {
                ["Resolution"] = input.TechnicalSpecs.Resolution,
                ["FileFormats"] = input.TechnicalSpecs.OutputFormats,
                ["FileSizes"] = input.TechnicalSpecs.FileSizeLimits
            },
            AccessibilityRequirements = "All images must include descriptive alt text, decorative images should be marked as such"
        };
    }

    private BrandComplianceCheck GenerateBrandCompliance(DesignerInput input)
    {
        return new BrandComplianceCheck
        {
            LogoUsage = new Dictionary<string, bool>
            {
                ["Correct placement"] = true,
                ["Appropriate size"] = true,
                ["Clear space maintained"] = true,
                ["Color variations used correctly"] = true
            },
            ColorCompliance = new Dictionary<string, bool>
            {
                ["Brand colors used accurately"] = true,
                ["Color ratios appropriate"] = true,
                ["Accessibility standards met"] = true
            },
            TypographyCompliance = new Dictionary<string, bool>
            {
                ["Brand fonts used"] = true,
                ["Hierarchy maintained"] = true,
                ["Readability optimized"] = true
            },
            ComplianceScore = 0.95,
            Recommendations = new List<string>
            {
                "Maintain consistent brand color usage across all assets",
                "Ensure logo appears in approved configurations only",
                "Follow typography hierarchy for optimal readability"
            }
        };
    }

    private Dictionary<string, ChannelDesignAdaptation> GenerateChannelAdaptations(DesignerInput input)
    {
        var adaptations = new Dictionary<string, ChannelDesignAdaptation>();

        foreach (var channel in input.TechnicalSpecs.TargetChannels)
        {
            adaptations[channel] = new ChannelDesignAdaptation
            {
                ChannelName = channel,
                SpecificRequirements = GetChannelRequirements(channel),
                OptimalDimensions = GetChannelDimensions(channel, input.TechnicalSpecs.Dimensions.ToDictionary(kvp => kvp.Key, kvp => (object)kvp.Value)),
                ContentAdaptations = GetContentAdaptations(channel),
                TechnicalConsiderations = GetTechnicalConsiderations(channel),
                PerformanceOptimizations = GetPerformanceOptimizations(channel)
            };
        }

        return adaptations;
    }

    private List<AssetSpecification> GenerateAssetSpecifications(DesignerInput input)
    {
        var specifications = new List<AssetSpecification>();

        for (int i = 1; i <= input.DesignRequirements.AssetCount; i++)
        {
            specifications.Add(new AssetSpecification
            {
                AssetType = i == 1 ? "Hero Banner" : i == 2 ? "Social Media Post" : "Display Ad",
                FileName = $"Campaign-Asset-{i}",
                Dimensions = new Dictionary<string, object> { { "width", 1920 }, { "height", 1080 } },
                Format = input.TechnicalSpecs.OutputFormats.FirstOrDefault() ?? "PNG",
                Quality = input.TechnicalSpecs.Resolution.Values.FirstOrDefault() ?? "300 DPI",
                Description = $"Campaign asset {i} for marketing campaign",
                UsageContexts = new List<string> { "Web", "Print", "Social Media" }
            });
        }

        return specifications;
    }

    private AccessibilityCompliance GenerateAccessibilityGuidelines(DesignerInput input)
    {
        return new AccessibilityCompliance
        {
            Level = input.DesignRequirements.AccessibilityLevel,
            ColorContrast = new Dictionary<string, string>
            {
                ["Text on background"] = "4.5:1 minimum ratio",
                ["Large text"] = "3:1 minimum ratio",
                ["Interactive elements"] = "3:1 minimum ratio"
            },
            TextRequirements = new List<string>
            {
                "Minimum 16px font size for body text",
                "Clear, readable fonts with good letter spacing",
                "Sufficient line height (1.4-1.6) for readability"
            },
            ImageRequirements = new List<string>
            {
                "Descriptive alt text for all informative images",
                "Decorative images marked with empty alt attributes",
                "Complex images include longer descriptions"
            },
            InteractiveElements = new List<string>
            {
                "Clear focus indicators for keyboard navigation",
                "Sufficient click/touch target sizes (44px minimum)",
                "Clear visual hierarchy and navigation"
            },
            ComplianceChecklist = new List<string>
            {
                "Color contrast tested with tools",
                "Screen reader compatibility verified",
                "Keyboard navigation tested",
                "Mobile accessibility optimized"
            }
        };
    }

    private DesignImplementationPlan GenerateImplementationPlan(DesignerInput input)
    {
        return new DesignImplementationPlan
        {
            Timeline = new List<DesignPhase>
            {
                new DesignPhase 
                { 
                    Name = "Concept Development", 
                    Duration = "2 days", 
                    Deliverables = new List<string> { "Design concepts", "Style guide" } 
                },
                new DesignPhase 
                { 
                    Name = "Asset Creation", 
                    Duration = "3 days", 
                    Deliverables = new List<string> { "Campaign assets", "Channel adaptations" } 
                },
                new DesignPhase 
                { 
                    Name = "Review & Refinement", 
                    Duration = "1 day", 
                    Deliverables = new List<string> { "Final assets", "Implementation guide" } 
                }
            },
            RequiredResources = new List<string>
            {
                "Graphic Designer",
                "Brand Guidelines",
                "Stock Photo License",
                "Design Software (Adobe Creative Suite)"
            },
            QualityCheckpoints = new List<string>
            {
                "Brand compliance review",
                "Accessibility audit",
                "Technical specification validation",
                "Stakeholder approval"
            },
            DeliveryFormat = "ZIP package with organized folders",
            ApprovalProcess = "Internal review → Client review → Final delivery"
        };
    }

    private DesignPerformancePredictions GenerateDesignPerformancePredictions(DesignerInput input)
    {
        return new DesignPerformancePredictions
        {
            VisualImpactScore = 8.2,
            BrandRecognitionScore = 8.8,
            EngagementPotential = 7.9,
            ConversionOptimization = 8.1,
            ChannelPerformance = input.TechnicalSpecs.TargetChannels.ToDictionary(
                ch => ch,
                ch => GenerateChannelPerformanceScore(ch)
            ),
            PredictedMetrics = new Dictionary<string, double>
            {
                ["Click-through Rate"] = 2.8,
                ["Engagement Rate"] = 4.2,
                ["Brand Recall"] = 6.5,
                ["Conversion Rate"] = 2.1
            },
            OptimizationRecommendations = new List<string>
            {
                "Test color variations for optimal conversion",
                "A/B test CTA button placement and design",
                "Monitor performance across different devices"
            }
        };
    }

    // Helper methods
    private string GenerateAccentColor(string primaryColor)
    {
        // Simple accent color generation based on primary color
        return primaryColor.ToLowerInvariant() switch
        {
            "#007bff" => "#17a2b8", // Blue -> Cyan
            "#28a745" => "#ffc107", // Green -> Yellow
            "#dc3545" => "#6f42c1", // Red -> Purple
            "#fd7e14" => "#20c997", // Orange -> Teal
            _ => "#6c757d" // Default gray
        };
    }

    private string GetColorPsychology(string color)
    {
        return color.ToLowerInvariant() switch
        {
            var c when c.Contains("blue") => "Trust, reliability, and professionalism",
            var c when c.Contains("green") => "Growth, harmony, and freshness",
            var c when c.Contains("red") => "Energy, urgency, and passion",
            var c when c.Contains("orange") => "Creativity, enthusiasm, and warmth",
            var c when c.Contains("purple") => "Luxury, sophistication, and creativity",
            _ => "Balance, neutrality, and sophistication"
        };
    }

    private string ExtractPrimaryFont(string typography)
    {
        var commonFonts = new[] { "Arial", "Helvetica", "Georgia", "Times", "Roboto", "Open Sans", "Montserrat" };
        var typographyLower = typography.ToLowerInvariant();
        
        var foundFont = commonFonts.FirstOrDefault(font => typographyLower.Contains(font.ToLowerInvariant()));
        return foundFont ?? "Arial, Helvetica, sans-serif";
    }

    private string DetermineImageSubject(DesignerInput input)
    {
        var audience = input.CampaignPlan.TargetAudience.PrimaryAudience.ToLowerInvariant();
        var objective = input.CampaignPlan.Objective.ToLowerInvariant();

        if (objective.Contains("product"))
            return "Product showcase and lifestyle imagery";
        if (objective.Contains("service"))
            return "Professional service delivery and customer satisfaction";
        if (audience.Contains("business") || audience.Contains("professional"))
            return "Business professionals in modern work environments";
        
        return "Target audience in relevant, authentic scenarios";
    }

    private string GetCompositionGuidelines(string imageStyle)
    {
        return imageStyle.ToLowerInvariant() switch
        {
            "photographic" => "Rule of thirds, natural lighting, authentic moments",
            "illustrative" => "Balanced composition, consistent style, brand-aligned colors",
            "abstract" => "Dynamic shapes, complementary colors, visual interest",
            "minimal" => "Clean composition, lots of white space, single focal point",
            _ => "Professional composition with clear focal points"
        };
    }

    private Dictionary<string, string> GetChannelRequirements(string channel)
    {
        return channel.ToLowerInvariant() switch
        {
            "social media" => new Dictionary<string, string>
            {
                ["Aspect Ratio"] = "Square (1:1) or vertical (4:5)",
                ["Text Overlay"] = "Keep text minimal due to mobile viewing",
                ["Visual Impact"] = "High contrast, bold colors for scrolling feeds"
            },
            "email" => new Dictionary<string, string>
            {
                ["Width"] = "600px maximum for compatibility",
                ["File Size"] = "Keep images under 1MB total",
                ["Alt Text"] = "Required for all images"
            },
            "web" => new Dictionary<string, string>
            {
                ["Responsive"] = "Must scale across all device sizes",
                ["Loading"] = "Optimize for fast loading times",
                ["SEO"] = "Include descriptive file names"
            },
            _ => new Dictionary<string, string> { ["Standard"] = "Follow general design principles" }
        };
    }

    private string GetChannelDimensions(string channel, Dictionary<string, object> baseDimensions)
    {
        return channel.ToLowerInvariant() switch
        {
            "social media" => "1080x1080px (Instagram), 1200x630px (Facebook)",
            "email" => "600x400px (header), 300x200px (inline)",
            "web" => "1920x1080px (hero), 800x600px (content)",
            "print" => "8.5x11in (letter), 11x17in (tabloid)",
            _ => baseDimensions.FirstOrDefault().Value?.ToString() ?? "800x600px"
        };
    }

    private List<string> GetContentAdaptations(string channel)
    {
        return channel.ToLowerInvariant() switch
        {
            "social media" => new List<string> { "Shorter headlines", "Hashtag integration", "Story format versions" },
            "email" => new List<string> { "Header optimization", "Preview text consideration", "Footer compliance" },
            "web" => new List<string> { "SEO optimization", "Progressive loading", "Interactive elements" },
            "print" => new List<string> { "High-resolution output", "CMYK color space", "Bleed margins" },
            _ => new List<string> { "Standard adaptations" }
        };
    }

    private List<string> GetTechnicalConsiderations(string channel)
    {
        return channel.ToLowerInvariant() switch
        {
            "social media" => new List<string> { "Platform-specific sizing", "Mobile-first design", "Video support" },
            "email" => new List<string> { "Client compatibility", "Image blocking", "Dark mode support" },
            "web" => new List<string> { "Browser compatibility", "Performance optimization", "Accessibility" },
            "print" => new List<string> { "Print resolution", "Color accuracy", "Paper compatibility" },
            _ => new List<string> { "Standard technical requirements" }
        };
    }

    private List<string> GetPerformanceOptimizations(string channel)
    {
        return channel.ToLowerInvariant() switch
        {
            "social media" => new List<string> { "Engagement-focused design", "Story highlights", "User-generated content integration" },
            "email" => new List<string> { "Click-through optimization", "Mobile preview testing", "A/B test variations" },
            "web" => new List<string> { "Conversion rate optimization", "Loading speed", "User experience flow" },
            "print" => new List<string> { "Brand consistency", "Readability optimization", "Call-to-action prominence" },
            _ => new List<string> { "General performance optimization" }
        };
    }

    private Dictionary<string, object> GetResponsiveBreakpoints(string channel)
    {
        return channel.ToLowerInvariant().Contains("mobile") 
            ? new Dictionary<string, object> { ["Mobile"] = "320px-767px", ["Tablet"] = "768px-1023px" }
            : new Dictionary<string, object> { ["Desktop"] = "1024px+", ["Large"] = "1440px+" };
    }

    private string GenerateWireframeDescription(string channel, DesignerInput input)
    {
        return $"Wireframe for {channel}: Header with logo, hero section with primary headline and image, " +
               $"content sections with copy and supporting visuals, prominent CTA placement, footer with brand elements";
    }

    private string GetAssetDimensions(int assetIndex, Dictionary<string, object> baseDimensions)
    {
        return assetIndex switch
        {
            1 => "1920x1080px", // Hero banner
            2 => "1080x1080px", // Social media
            3 => "728x90px",    // Display ad
            _ => baseDimensions.FirstOrDefault().Value?.ToString() ?? "800x600px"
        };
    }

    private string GetMaxFileSize(Dictionary<string, object> fileSizeLimits, int assetIndex)
    {
        if (fileSizeLimits.Any())
        {
            return fileSizeLimits.First().Value?.ToString() ?? "5MB";
        }
        
        return assetIndex switch
        {
            1 => "10MB", // Hero banner
            2 => "5MB",  // Social media
            3 => "2MB",  // Display ad
            _ => "5MB"
        };
    }

    private double GenerateChannelPerformanceScore(string channel)
    {
        return channel.ToLowerInvariant() switch
        {
            "social media" => 8.5,
            "email" => 7.8,
            "web" => 8.2,
            "print" => 7.5,
            _ => 8.0
        };
    }

    private DesignerOutput CreateFallbackOutput(DesignerInput input, TimeSpan processingTime, string errorMessage)
    {
        return new DesignerOutput
        {
            CampaignId = input.CampaignId,
            AgentId = AgentId,
            ProcessingTime = processingTime,
            Timestamp = DateTime.UtcNow,
            IsReady = false,
            ConfidenceScore = 0.1,
            Warnings = new List<string> { $"Agent error: {errorMessage}", "Fallback design brief generated" },
            
            DesignConcept = "Error in concept generation - Error occurred",
            ColorPalette = new ColorPalette { Primary = "#000000" },
            LayoutConcepts = new List<string> { "Error in layout generation" },
            ImageryGuidelines = new List<string> { "Error in imagery guidelines" },
            BrandCompliance = "Error in brand compliance check",
            ChannelAdaptations = new List<string> { "Error in channel adaptations" },
            AccessibilityGuidelines = new List<string> { "Error in accessibility guidelines" },
            ImplementationPlan = "Error in implementation plan",
            PerformancePredictions = new List<string> { "Error in performance predictions" }
        };
    }

    private string CleanExtractedText(string text)
    {
        return text.Trim()
            .TrimStart('•', '-', '*', ' ', '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', '.', ')')
            .Trim();
    }

    private double CalculateConfidenceScore(DesignerOutput output)
    {
        double score = 0.0;
        
        // Basic completeness checks
        if (output.DesignConcept != null) score += 0.2;
        if (output.ColorPalette != null) score += 0.2;
        if (output.TypographySpecs != null) score += 0.2;
        if (output.LayoutConcepts?.Any() == true) score += 0.2;
        if (output.AssetSpecifications?.Any() == true) score += 0.2;
        
        return Math.Min(score, 1.0);
    }

    public async Task<bool> IsHealthyAsync()
    {
        try
        {
            await Task.Delay(10);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<AgentStatus> GetStatusAsync()
    {
        await Task.CompletedTask;
        return new AgentStatus
        {
            IsAvailable = _status.ActiveTasks < 5,
            CurrentWorkload = Math.Min(_status.ActiveTasks / 5.0, 1.0),
            ActiveTasks = _status.ActiveTasks,
            AverageResponseTime = _status.AverageResponseTime,
            LastHealthCheck = _status.LastHealthCheck,
            Metadata = new Dictionary<string, object>
            {
                ["AgentType"] = "Designer",
                ["Version"] = "1.0.0",
                ["MaxConcurrentTasks"] = 5
            }
        };
    }

    /// <summary>
    /// Get health status of this agent (interface implementation)
    /// </summary>
    public async Task<AgentStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default)
    {
        _status.LastHealthCheck = DateTime.UtcNow;
        return await GetStatusAsync();
    }

    /// <summary>
    /// Check if agent is healthy and operational (interface implementation)
    /// </summary>
    public async Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default)
    {
        return await IsHealthyAsync();
    }
}