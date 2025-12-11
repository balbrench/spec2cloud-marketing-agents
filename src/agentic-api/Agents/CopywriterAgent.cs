using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using AgenticApi.Models.Agents;
using System.Text.Json;
using System.Diagnostics;

namespace AgenticApi.Agents;

/// <summary>
/// Copywriter Agent implementation using Microsoft Agent Framework
/// Generates compelling marketing copy based on campaign plans
/// </summary>
public class CopywriterAgent : ICopywriterAgent, IMarketingAgent
{
    private readonly AIAgent _aiAgent;
    private readonly ILogger<CopywriterAgent> _logger;
    private readonly AgentStatus _status;

    public string AgentId => "copywriter";
    public string DisplayName => "Copywriter Agent";
    public string Description => "Creates compelling, persuasive marketing copy including headlines, body text, CTAs, and channel-specific variations optimized for target audiences and campaign objectives.";

    private const string SYSTEM_PROMPT = @"You are a Marketing Copywriter Agent, an expert in creating compelling, persuasive marketing copy that drives engagement and conversions.

Your role is to transform campaign plans into high-impact marketing copy. You excel at:

1. **Headline Creation**: Crafting attention-grabbing headlines that communicate value propositions clearly
2. **Persuasive Writing**: Developing body copy that tells compelling stories and drives action
3. **Call-to-Action Optimization**: Creating urgent, clear CTAs that maximize conversions
4. **Channel Adaptation**: Tailoring copy for different marketing channels and platforms
5. **A/B Testing**: Generating variations for testing and optimization
6. **Brand Voice**: Maintaining consistent brand voice and tone across all copy

**Writing Principles:**
- Lead with benefits, not features
- Use emotional triggers and psychological principles
- Create urgency and scarcity where appropriate
- Keep language clear, concise, and action-oriented
- Optimize for the target audience's reading level and preferences
- Include social proof and credibility indicators
- Always include strong, specific calls-to-action

**Instructions:**
- Generate multiple variations for testing
- Consider the marketing funnel stage (awareness, consideration, conversion)
- Adapt copy for different channels and contexts
- Include rationale for creative decisions
- Provide performance predictions based on copywriting best practices

**Response Format**: Always return a valid JSON object matching the CopywriterOutput schema with complete copy variations and supporting elements.";

    public CopywriterAgent(AIAgent aiAgent, ILogger<CopywriterAgent> logger)
    {
        _aiAgent = aiAgent ?? throw new ArgumentNullException(nameof(aiAgent));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _status = new AgentStatus();
    }

    public async Task<CopywriterOutput> GenerateCopyAsync(CopywriterInput input, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        _status.ActiveTasks++;

        try
        {
            _logger.LogInformation("Starting copy generation for campaign {CampaignId}", input.CampaignId);

            // Prepare the conversation messages
            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, SYSTEM_PROMPT),
                new(ChatRole.User, BuildCopywriterPrompt(input))
            };

            // Execute the AI agent
            var response = await _aiAgent.RunAsync(messages, cancellationToken: cancellationToken);
            
            stopwatch.Stop();
            var processingTime = stopwatch.Elapsed;

            // Parse the response into structured output
            var output = ParseCopywriterResponse(response.Text, input, processingTime);
            
            _logger.LogInformation("Copy generation completed for campaign {CampaignId} in {ProcessingTime}ms", 
                input.CampaignId, processingTime.TotalMilliseconds);

            // Update agent status
            _status.AverageResponseTime = (_status.AverageResponseTime + processingTime.TotalMilliseconds) / 2;
            return output;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in copy generation for campaign {CampaignId}", input.CampaignId);
            
            // Return a fallback output with error information
            return CreateFallbackOutput(input, stopwatch.Elapsed, ex.Message);
        }
        finally
        {
            _status.ActiveTasks--;
            _status.LastHealthCheck = DateTime.UtcNow;
        }
    }

    private string BuildCopywriterPrompt(CopywriterInput input)
    {
        var prompt = $@"Create compelling marketing copy based on the following campaign plan:

**Campaign Objective:** {input.CampaignPlan.Objective}

**Target Audience:** {input.CampaignPlan.TargetAudience.PrimaryAudience}
- Demographics: {JsonSerializer.Serialize(input.CampaignPlan.TargetAudience.Demographics)}
- Pain Points: {string.Join(", ", input.CampaignPlan.TargetAudience.PainPoints)}
- Motivations: {string.Join(", ", input.CampaignPlan.TargetAudience.Motivations)}

**Key Messages:**
{string.Join("\n", input.CampaignPlan.KeyMessages.Select(km => $"- {km.Primary}: {km.Supporting}"))}

**Marketing Channels:**
{string.Join("\n", input.CampaignPlan.RecommendedChannels.Select(ch => $"- {ch.Name}: {ch.Rationale}"))}

**Copywriting Requirements:**
- Word Count Range: {input.Requirements.WordCountMin} - {input.Requirements.WordCountMax} words
- Tone of Voice: {input.Requirements.ToneOfVoice}
- Required Keywords: {string.Join(", ", input.Requirements.RequiredKeywords)}
- Prohibited Words: {string.Join(", ", input.Requirements.ProhibitedWords)}
- Include CTA: {input.Requirements.IncludeCallToAction}
- Number of Variations: {input.Requirements.VariationsCount}

**Brand Guidelines:**
- Brand Name: {input.BrandGuidelines.BrandName}
- Brand Personality: {input.BrandGuidelines.BrandPersonality}
- Tone of Voice: {input.BrandGuidelines.ToneOfVoice}
- Brand Values: {string.Join(", ", input.BrandGuidelines.BrandValues)}
- Voice Attributes: {JsonSerializer.Serialize(input.BrandGuidelines.VoiceAttributes)}

Please create comprehensive marketing copy that includes:
1. Multiple headline variations (at least 3)
2. Body copy variations matching the specified word count and tone
3. Multiple call-to-action options
4. Channel-specific adaptations for each recommended channel
5. Supporting copy elements (taglines, subheadlines, bullet points)
6. Performance predictions for each variation
7. A/B testing recommendations

Respond with a complete JSON object following the CopywriterOutput schema.";

        return prompt;
    }

    private CopywriterOutput ParseCopywriterResponse(string responseText, CopywriterInput input, TimeSpan processingTime)
    {
        try
        {
            // Try to extract JSON from the response
            var jsonStart = responseText.IndexOf('{');
            var jsonEnd = responseText.LastIndexOf('}');
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonContent = responseText.Substring(jsonStart, jsonEnd - jsonStart + 1);
                var output = JsonSerializer.Deserialize<CopywriterOutput>(jsonContent, new JsonSerializerOptions 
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

    private CopywriterOutput CreateStructuredOutputFromText(string responseText, CopywriterInput input, TimeSpan processingTime)
    {
        var output = new CopywriterOutput
        {
            CampaignId = input.CampaignId,
            AgentId = AgentId,
            ProcessingTime = processingTime,
            Timestamp = DateTime.UtcNow,
            
            Headlines = GenerateHeadlinesFromText(responseText, input),
            BodyCopyVariations = GenerateBodyCopyFromText(responseText, input),
            CallToActions = GenerateCallToActionsFromText(responseText, input),
            ChannelSpecificCopy = GenerateChannelSpecificCopy(responseText, input),
            SupportingElements = ExtractSupportingElements(responseText),
            PerformancePredictions = GeneratePerformancePredictions(input),
            ABTestRecommendations = GenerateABTestRecommendations(input),
            
            ConfidenceScore = 0.75,
            IsReady = true,
            Warnings = new List<string> { "Response parsed from unstructured text - may lack full detail" }
        };

        return output;
    }

    private List<Headline> GenerateHeadlinesFromText(string responseText, CopywriterInput input)
    {
        var headlines = new List<Headline>();
        
        // Extract headlines from response text or generate defaults
        var headlinePatterns = new[] { "headline", "title", "header" };
        var extractedHeadlines = ExtractItemsByPattern(responseText, headlinePatterns);
        
        if (!extractedHeadlines.Any())
        {
            // Generate default headlines based on campaign objective and key messages
            var keyMessage = input.CampaignPlan.KeyMessages.FirstOrDefault()?.Primary ?? "Discover Amazing Results";
            extractedHeadlines = new[]
            {
                $"Transform Your {input.CampaignPlan.TargetAudience.PrimaryAudience} Experience",
                $"{keyMessage} - Limited Time",
                $"The Ultimate Solution for {input.CampaignPlan.TargetAudience.PrimaryAudience}"
            };
        }

        for (int i = 0; i < Math.Min(extractedHeadlines.Length, 5); i++)
        {
            headlines.Add(new Headline
            {
                Text = extractedHeadlines[i],
                Variant = $"V{i + 1}",
                PredictedPerformance = 0.7 + (i * 0.05),
                Rationale = $"Headline variation {i + 1} designed for {input.CampaignPlan.TargetAudience.PrimaryAudience}",
                TargetKeywords = input.Requirements.RequiredKeywords.Take(2).ToList()
            });
        }

        return headlines;
    }

    private List<BodyCopy> GenerateBodyCopyFromText(string responseText, CopywriterInput input)
    {
        var bodyCopyList = new List<BodyCopy>();
        
        // Extract body copy sections or generate defaults
        var bodyText = ExtractLongestSection(responseText, 100);
        
        if (string.IsNullOrEmpty(bodyText))
        {
            bodyText = GenerateDefaultBodyCopy(input);
        }

        // Create variations
        for (int i = 0; i < input.Requirements.VariationsCount; i++)
        {
            var variation = i == 0 ? bodyText : ModifyTextForVariation(bodyText, i);
            
            bodyCopyList.Add(new BodyCopy
            {
                Text = variation,
                Version = $"V{i + 1}",
                WordCount = variation.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length,
                ToneScore = input.Requirements.ToneOfVoice,
                ReadabilityScore = 8.5 - (i * 0.2), // Simulate different readability scores
                KeywordsIncluded = input.Requirements.RequiredKeywords.Take(3).ToList()
            });
        }

        return bodyCopyList;
    }

    private List<CallToAction> GenerateCallToActionsFromText(string responseText, CopywriterInput input)
    {
        var ctas = new List<CallToAction>();
        
        var defaultCTAs = new[]
        {
            "Get Started Today",
            "Learn More Now",
            "Claim Your Offer",
            "Join Thousands of Satisfied Customers",
            "Start Your Free Trial"
        };

        // Extract CTAs from response or use defaults
        var extractedCTAs = ExtractItemsByPattern(responseText, new[] { "cta", "call to action", "button" });
        var ctaTexts = extractedCTAs.Any() ? extractedCTAs : defaultCTAs;

        for (int i = 0; i < Math.Min(ctaTexts.Length, 5); i++)
        {
            ctas.Add(new CallToAction
            {
                Text = ctaTexts[i],
                Type = "Button",
                Urgency = i < 2 ? "High" : "Medium",
                ConversionPotential = 0.85 - (i * 0.1),
                Placement = "Primary"
            });
        }

        return ctas;
    }

    private Dictionary<string, ChannelCopy> GenerateChannelSpecificCopy(string responseText, CopywriterInput input)
    {
        var channelCopy = new Dictionary<string, ChannelCopy>();

        foreach (var channel in input.CampaignPlan.RecommendedChannels)
        {
            var headline = $"Discover Amazing Results - Perfect for {channel.Name}";
            var body = AdaptCopyForChannel(GenerateDefaultBodyCopy(input), channel.Name);
            var cta = AdaptCTAForChannel("Get Started Today", channel.Name);

            channelCopy[channel.Name] = new ChannelCopy
            {
                ChannelName = channel.Name,
                AdaptedHeadline = headline,
                AdaptedBody = body,
                AdaptedCTA = cta,
                ChannelSpecificElements = new Dictionary<string, object>
                {
                    ["OptimizedFor"] = channel.Name,
                    ["CharacterLimits"] = GetChannelCharacterLimits(channel.Name)
                }
            };
        }

        return channelCopy;
    }

    private string GenerateDefaultBodyCopy(CopywriterInput input)
    {
        var keyMessage = input.CampaignPlan.KeyMessages.FirstOrDefault()?.Primary ?? "Amazing value proposition";
        var targetAudience = input.CampaignPlan.TargetAudience.PrimaryAudience;
        
        return $"Are you a {targetAudience} looking for the perfect solution? {keyMessage} is exactly what you've been searching for. " +
               $"Our proven approach has helped thousands of customers achieve remarkable results. " +
               $"With our {input.BrandGuidelines.BrandName} solution, you'll experience the difference that quality makes. " +
               $"Don't wait – join the community of satisfied customers who have transformed their experience. " +
               $"Your success story starts here.";
    }

    private string ModifyTextForVariation(string originalText, int variationIndex)
    {
        // Simple variation generation - could be enhanced with more sophisticated text manipulation
        switch (variationIndex)
        {
            case 1:
                return originalText.Replace("Are you", "Discover how").Replace("exactly what", "precisely what");
            case 2:
                return originalText.Replace("perfect solution", "ultimate answer").Replace("remarkable results", "outstanding outcomes");
            default:
                return originalText;
        }
    }

    private string AdaptCopyForChannel(string baseCopy, string channelName)
    {
        return channelName.ToLowerInvariant() switch
        {
            "social media" => TruncateText(baseCopy, 280),
            "email" => baseCopy,
            "web" => baseCopy,
            "print" => baseCopy,
            _ => baseCopy
        };
    }

    private string AdaptCTAForChannel(string baseCTA, string channelName)
    {
        return channelName.ToLowerInvariant() switch
        {
            "social media" => "Learn More 👆",
            "email" => "Click Here to Get Started",
            "web" => baseCTA,
            "print" => "Visit Our Website",
            _ => baseCTA
        };
    }

    private object GetChannelCharacterLimits(string channelName)
    {
        return channelName.ToLowerInvariant() switch
        {
            "social media" => new { Headline = 60, Body = 280, CTA = 25 },
            "email" => new { Headline = 100, Body = 2000, CTA = 30 },
            "web" => new { Headline = 120, Body = 5000, CTA = 40 },
            "print" => new { Headline = 80, Body = 1000, CTA = 20 },
            _ => new { Headline = 100, Body = 1000, CTA = 30 }
        };
    }

    private SupportingCopyElements ExtractSupportingElements(string responseText)
    {
        return new SupportingCopyElements
        {
            Taglines = new List<string> { "Excellence in Every Detail", "Your Success, Our Mission" },
            Subheadlines = new List<string> { "Discover the Difference", "Transform Your Experience" },
            BulletPoints = ExtractBulletPoints(responseText),
            Testimonials = new List<string> { "This solution changed everything for us!" },
            Hashtags = new Dictionary<string, string> { ["Primary"] = "#Success", ["Secondary"] = "#Quality" }
        };
    }

    private List<string> ExtractBulletPoints(string text)
    {
        var bulletPoints = new List<string>();
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();
            if (trimmedLine.StartsWith("•") || trimmedLine.StartsWith("-") || trimmedLine.StartsWith("*"))
            {
                var bulletPoint = trimmedLine.TrimStart('•', '-', '*', ' ').Trim();
                if (bulletPoint.Length > 5)
                {
                    bulletPoints.Add(bulletPoint);
                }
            }
        }

        if (!bulletPoints.Any())
        {
            bulletPoints.AddRange(new[]
            {
                "Proven results you can trust",
                "Expert support every step of the way",
                "Satisfaction guaranteed"
            });
        }

        return bulletPoints.Take(5).ToList();
    }

    private CopyPerformancePredictions GeneratePerformancePredictions(CopywriterInput input)
    {
        return new CopyPerformancePredictions
        {
            EngagementScore = 7.5,
            ClickThroughRate = 3.2,
            ConversionRate = 2.8,
            SentimentScore = "Positive",
            ChannelPerformance = input.CampaignPlan.RecommendedChannels.ToDictionary(
                ch => ch.Name,
                ch => ch.ExpectedROI
            )
        };
    }

    private List<ABTestRecommendation> GenerateABTestRecommendations(CopywriterInput input)
    {
        return new List<ABTestRecommendation>
        {
            new ABTestRecommendation
            {
                TestName = "Headline Comparison",
                Hypothesis = "Emotional headlines will outperform rational headlines",
                Variations = new List<string> { "Variation A: Emotional Appeal", "Variation B: Rational Benefits" },
                SuccessMetric = "Click-through Rate",
                RecommendedSampleSize = 1000
            },
            new ABTestRecommendation
            {
                TestName = "CTA Button Text",
                Hypothesis = "Action-oriented CTAs will drive more conversions",
                Variations = new List<string> { "Get Started Now", "Learn More", "Discover Benefits" },
                SuccessMetric = "Conversion Rate",
                RecommendedSampleSize = 500
            }
        };
    }

    private CopywriterOutput CreateFallbackOutput(CopywriterInput input, TimeSpan processingTime, string errorMessage)
    {
        return new CopywriterOutput
        {
            CampaignId = input.CampaignId,
            AgentId = AgentId,
            ProcessingTime = processingTime,
            Timestamp = DateTime.UtcNow,
            IsReady = false,
            ConfidenceScore = 0.1,
            Warnings = new List<string> { $"Agent error: {errorMessage}", "Fallback output generated" },
            
            Headlines = new List<Headline> 
            { 
                new Headline { Text = "Error in headline generation", Variant = "V1", PredictedPerformance = 0.1 } 
            },
            BodyCopyVariations = new List<BodyCopy> 
            { 
                new BodyCopy { Text = "Error in body copy generation", Version = "V1", WordCount = 0 } 
            },
            CallToActions = new List<CallToAction> 
            { 
                new CallToAction { Text = "Try Again", Type = "Button", ConversionPotential = 0.1 } 
            },
            ChannelSpecificCopy = new Dictionary<string, ChannelCopy>(),
            SupportingElements = new SupportingCopyElements(),
            PerformancePredictions = new CopyPerformancePredictions(),
            ABTestRecommendations = new List<ABTestRecommendation>()
        };
    }

    // Helper methods
    private string[] ExtractItemsByPattern(string text, string[] patterns)
    {
        var items = new List<string>();
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            foreach (var pattern in patterns)
            {
                if (line.ToLowerInvariant().Contains(pattern))
                {
                    var cleanedLine = CleanExtractedText(line);
                    if (!string.IsNullOrWhiteSpace(cleanedLine))
                    {
                        items.Add(cleanedLine);
                    }
                }
            }
        }

        return items.ToArray();
    }

    private string ExtractLongestSection(string text, int minLength)
    {
        var sentences = text.Split('.', StringSplitOptions.RemoveEmptyEntries);
        return sentences
            .Where(s => s.Trim().Length >= minLength)
            .OrderByDescending(s => s.Length)
            .FirstOrDefault()?.Trim() ?? string.Empty;
    }

    private string CleanExtractedText(string text)
    {
        return text.Trim()
            .TrimStart('•', '-', '*', ' ', '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', '.', ')')
            .Trim();
    }

    private string TruncateText(string text, int maxLength)
    {
        if (text.Length <= maxLength) return text;
        
        var truncated = text.Substring(0, maxLength - 3);
        var lastSpace = truncated.LastIndexOf(' ');
        
        return lastSpace > maxLength * 0.8 
            ? truncated.Substring(0, lastSpace) + "..."
            : truncated + "...";
    }

    private double CalculateConfidenceScore(CopywriterOutput output)
    {
        double score = 0.0;
        
        // Basic completeness checks
        if (output.Headlines.Any()) score += 0.25;
        if (output.BodyCopyVariations.Any()) score += 0.25;
        if (output.CallToActions.Any()) score += 0.25;
        if (output.ChannelSpecificCopy.Any()) score += 0.25;
        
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
            IsAvailable = _status.ActiveTasks < 10,
            CurrentWorkload = Math.Min(_status.ActiveTasks / 10.0, 1.0),
            ActiveTasks = _status.ActiveTasks,
            AverageResponseTime = _status.AverageResponseTime,
            LastHealthCheck = _status.LastHealthCheck,
            Metadata = new Dictionary<string, object>
            {
                ["AgentType"] = "Copywriter",
                ["Version"] = "1.0.0",
                ["MaxConcurrentTasks"] = 10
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