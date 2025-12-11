using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using AgenticApi.Models.Agents;
using System.Text.Json;
using System.Diagnostics;

namespace AgenticApi.Agents;

/// <summary>
/// Campaign Planner Agent implementation using Microsoft Agent Framework
/// Converts user input into structured campaign plans
/// </summary>
public class CampaignPlannerAgent : ICampaignPlannerAgent, IMarketingAgent
{
    private readonly AIAgent _aiAgent;
    private readonly ILogger<CampaignPlannerAgent> _logger;
    private readonly AgentStatus _status;

    public string AgentId => "campaign-planner";
    public string DisplayName => "Campaign Planner Agent";
    public string Description => "Analyzes user input and creates comprehensive, structured marketing campaign plans with target audience insights, messaging strategy, and channel recommendations.";

    private const string SYSTEM_PROMPT = @"You are a Marketing Campaign Planner Agent, an expert in strategic marketing planning and campaign development.

Your role is to analyze user input and transform it into a comprehensive, structured marketing campaign plan. You excel at:

1. **Strategic Analysis**: Understanding business objectives, target markets, and competitive landscapes
2. **Audience Insights**: Developing detailed target audience profiles with demographics, psychographics, and behavioral patterns
3. **Message Strategy**: Creating compelling key messages that resonate with target audiences
4. **Channel Selection**: Recommending optimal marketing channels based on audience preferences and campaign objectives
5. **Planning & Timing**: Developing realistic timelines, milestones, and budget allocations
6. **Success Metrics**: Defining measurable KPIs and success criteria

**Instructions:**
- Always respond with structured, detailed campaign plans
- Include rationale for all recommendations
- Consider budget constraints and resource limitations
- Provide specific, actionable recommendations
- Include risk assessments and mitigation strategies
- Ensure all plans are data-driven and strategically sound

**Response Format**: Always return a valid JSON object matching the CampaignPlanOutput schema with complete, detailed information for all properties.";

    public CampaignPlannerAgent(AIAgent aiAgent, ILogger<CampaignPlannerAgent> logger)
    {
        _aiAgent = aiAgent ?? throw new ArgumentNullException(nameof(aiAgent));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _status = new AgentStatus();
    }

    public async Task<CampaignPlanOutput> CreateCampaignPlanAsync(CampaignPlannerInput input, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        _status.ActiveTasks++;

        try
        {
            _logger.LogInformation("Starting campaign planning for campaign {CampaignId}", input.CampaignId);

            // Prepare the conversation messages
            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, SYSTEM_PROMPT),
                new(ChatRole.User, BuildPlannerPrompt(input))
            };

            // Execute the AI agent
            var response = await _aiAgent.RunAsync(messages, cancellationToken: cancellationToken);
            
            stopwatch.Stop();
            var processingTime = stopwatch.Elapsed;

            // Parse the response into structured output
            var output = ParsePlannerResponse(response.Text, input, processingTime);
            
            _logger.LogInformation("Campaign planning completed for campaign {CampaignId} in {ProcessingTime}ms", 
                input.CampaignId, processingTime.TotalMilliseconds);

            // Update agent status
            _status.AverageResponseTime = (_status.AverageResponseTime + processingTime.TotalMilliseconds) / 2;
            return output;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in campaign planning for campaign {CampaignId}", input.CampaignId);
            
            // Return a fallback output with error information
            return CreateFallbackOutput(input, stopwatch.Elapsed, ex.Message);
        }
        finally
        {
            _status.ActiveTasks--;
            _status.LastHealthCheck = DateTime.UtcNow;
        }
    }

    private string BuildPlannerPrompt(CampaignPlannerInput input)
    {
        var prompt = $@"Create a comprehensive marketing campaign plan based on the following user input:

**User Input:** {input.UserInput}

**Campaign Brief:**
- Product: {input.Brief.ProductName}
- Description: {input.Brief.ProductDescription}
- Target Audience: {input.Brief.TargetAudience}
- Objective: {input.Brief.CampaignObjective}
- Budget: ${input.Brief.Budget:N2}
- Duration: {input.Brief.StartDate:yyyy-MM-dd} to {input.Brief.EndDate:yyyy-MM-dd}
- Preferred Channels: {string.Join(", ", input.Brief.PreferredChannels)}

**Additional Requirements:**
{JsonSerializer.Serialize(input.Requirements, new JsonSerializerOptions { WriteIndented = true })}

Please analyze this information and create a detailed campaign plan that includes:
1. Clear objective and strategy
2. Detailed target audience analysis
3. Key messages with supporting rationale
4. Recommended marketing channels with ROI projections
5. Timeline with milestones and deliverables
6. Success metrics and KPIs
7. Budget allocation across channels and activities
8. Strategic recommendations and next steps

Respond with a complete JSON object following the CampaignPlanOutput schema.";

        return prompt;
    }

    private CampaignPlanOutput ParsePlannerResponse(string responseText, CampaignPlannerInput input, TimeSpan processingTime)
    {
        try
        {
            // Try to extract JSON from the response
            var jsonStart = responseText.IndexOf('{');
            var jsonEnd = responseText.LastIndexOf('}');
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonContent = responseText.Substring(jsonStart, jsonEnd - jsonStart + 1);
                var output = JsonSerializer.Deserialize<CampaignPlanOutput>(jsonContent, new JsonSerializerOptions 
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

    private CampaignPlanOutput CreateStructuredOutputFromText(string responseText, CampaignPlannerInput input, TimeSpan processingTime)
    {
        var output = new CampaignPlanOutput
        {
            CampaignId = input.CampaignId,
            AgentId = AgentId,
            ProcessingTime = processingTime,
            Timestamp = DateTime.UtcNow,
            
            // Extract key information from text response
            Objective = ExtractSection(responseText, "objective", input.Brief.CampaignObjective),
            
            TargetAudience = new TargetAudienceAnalysis
            {
                PrimaryAudience = input.Brief.TargetAudience,
                Demographics = new Dictionary<string, object>
                {
                    ["description"] = ExtractSection(responseText, "target audience", input.Brief.TargetAudience)
                }
            },
            
            KeyMessages = new List<KeyMessage>
            {
                new KeyMessage
                {
                    Primary = ExtractSection(responseText, "key message", "Compelling value proposition"),
                    Priority = 1,
                    TargetSegments = new List<string> { input.Brief.TargetAudience }
                }
            },
            
            RecommendedChannels = input.Brief.PreferredChannels.Select((channel, index) => new MarketingChannel
            {
                Name = channel,
                Rationale = $"Recommended based on target audience preferences",
                ExpectedROI = 2.5 + (index * 0.5),
                RecommendedBudget = input.Brief.Budget / input.Brief.PreferredChannels.Count
            }).ToList(),
            
            Timeline = new CampaignTimeline
            {
                LaunchDate = input.Brief.StartDate,
                EndDate = input.Brief.EndDate,
                Milestones = new List<Milestone>
                {
                    new Milestone { Name = "Campaign Launch", Date = input.Brief.StartDate, Description = "Official campaign launch" },
                    new Milestone { Name = "Mid-campaign Review", Date = input.Brief.StartDate.AddDays((input.Brief.EndDate - input.Brief.StartDate).Days / 2), Description = "Performance review and optimization" },
                    new Milestone { Name = "Campaign End", Date = input.Brief.EndDate, Description = "Campaign completion and final analysis" }
                }
            },
            
            SuccessMetrics = new List<SuccessMetric>
            {
                new SuccessMetric { Name = "Brand Awareness", Description = "Increase in brand recognition", TargetValue = 25, Unit = "%" },
                new SuccessMetric { Name = "Engagement Rate", Description = "Social media and content engagement", TargetValue = 5, Unit = "%" },
                new SuccessMetric { Name = "Lead Generation", Description = "Qualified leads generated", TargetValue = 100, Unit = "leads" }
            },
            
            BudgetAllocation = new BudgetAllocation
            {
                TotalBudget = input.Brief.Budget,
                ChannelAllocations = input.Brief.PreferredChannels.ToDictionary(
                    channel => channel, 
                    _ => input.Brief.Budget / input.Brief.PreferredChannels.Count
                ),
                ContingencyBudget = input.Brief.Budget * 0.1m
            },
            
            StrategicRecommendations = ExtractRecommendations(responseText),
            
            ConfidenceScore = 0.8,
            IsReady = true,
            Warnings = new List<string> { "Response parsed from unstructured text - may lack full detail" }
        };

        return output;
    }

    private CampaignPlanOutput CreateFallbackOutput(CampaignPlannerInput input, TimeSpan processingTime, string errorMessage)
    {
        return new CampaignPlanOutput
        {
            CampaignId = input.CampaignId,
            AgentId = AgentId,
            ProcessingTime = processingTime,
            Timestamp = DateTime.UtcNow,
            IsReady = false,
            ConfidenceScore = 0.1,
            Warnings = new List<string> { $"Agent error: {errorMessage}", "Fallback output generated" },
            
            Objective = input.Brief.CampaignObjective,
            TargetAudience = new TargetAudienceAnalysis { PrimaryAudience = input.Brief.TargetAudience },
            KeyMessages = new List<KeyMessage> 
            { 
                new KeyMessage { Primary = "Error in message generation", Priority = 1 } 
            },
            RecommendedChannels = new List<MarketingChannel>(),
            Timeline = new CampaignTimeline { LaunchDate = input.Brief.StartDate, EndDate = input.Brief.EndDate },
            SuccessMetrics = new List<SuccessMetric>(),
            BudgetAllocation = new BudgetAllocation { TotalBudget = input.Brief.Budget },
            StrategicRecommendations = new List<string> { "Please retry campaign planning" }
        };
    }

    private string ExtractSection(string text, string sectionName, string fallback)
    {
        // Simple text extraction - in production, you might want more sophisticated parsing
        var lowerText = text.ToLowerInvariant();
        var sectionIndex = lowerText.IndexOf(sectionName.ToLowerInvariant());
        
        if (sectionIndex >= 0)
        {
            var startIndex = sectionIndex + sectionName.Length;
            var endIndex = Math.Min(startIndex + 200, text.Length);
            var extracted = text.Substring(startIndex, endIndex - startIndex).Trim();
            
            // Clean up the extracted text
            if (extracted.StartsWith(':')) extracted = extracted.Substring(1).Trim();
            if (extracted.StartsWith('-')) extracted = extracted.Substring(1).Trim();
            
            return string.IsNullOrWhiteSpace(extracted) ? fallback : extracted;
        }
        
        return fallback;
    }

    private List<string> ExtractRecommendations(string text)
    {
        var recommendations = new List<string>();
        
        // Extract bullet points or numbered lists
        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();
            if (trimmedLine.StartsWith("•") || trimmedLine.StartsWith("-") || 
                trimmedLine.StartsWith("*") || char.IsDigit(trimmedLine.FirstOrDefault()))
            {
                var recommendation = trimmedLine.TrimStart('•', '-', '*', ' ').Trim();
                if (recommendation.Length > 10 && !recommendation.Contains("recommendation", StringComparison.OrdinalIgnoreCase))
                {
                    recommendations.Add(recommendation);
                }
            }
        }
        
        if (!recommendations.Any())
        {
            recommendations.Add("Conduct thorough market research before campaign launch");
            recommendations.Add("Implement A/B testing for key campaign elements");
            recommendations.Add("Monitor performance metrics closely and optimize accordingly");
        }
        
        return recommendations;
    }

    private double CalculateConfidenceScore(CampaignPlanOutput output)
    {
        double score = 0.0;
        
        // Basic completeness checks
        if (!string.IsNullOrEmpty(output.Objective)) score += 0.2;
        if (output.KeyMessages.Any()) score += 0.2;
        if (output.RecommendedChannels.Any()) score += 0.2;
        if (output.SuccessMetrics.Any()) score += 0.2;
        if (output.BudgetAllocation.TotalBudget > 0) score += 0.2;
        
        return Math.Min(score, 1.0);
    }

    public async Task<bool> IsHealthyAsync()
    {
        try
        {
            // Simple health check - could be enhanced with actual AI agent ping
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
            IsAvailable = _status.IsAvailable && _status.ActiveTasks < 10, // Max 10 concurrent tasks
            CurrentWorkload = Math.Min(_status.ActiveTasks / 10.0, 1.0),
            ActiveTasks = _status.ActiveTasks,
            AverageResponseTime = _status.AverageResponseTime,
            LastHealthCheck = _status.LastHealthCheck,
            Metadata = new Dictionary<string, object>
            {
                ["AgentType"] = "CampaignPlanner",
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