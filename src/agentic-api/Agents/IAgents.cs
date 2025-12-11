using Microsoft.Agents.AI;
using AgenticApi.Models.Agents;
using AgentStatus = AgenticApi.Models.Agents.AgentStatus;

namespace AgenticApi.Agents;

/// <summary>
/// Interface for Campaign Planner Agent that converts user input into structured campaign plans
/// </summary>
public interface ICampaignPlannerAgent
{
    /// <summary>
    /// Process user input and generate a comprehensive campaign plan
    /// </summary>
    /// <param name="input">Campaign planning input</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Structured campaign plan output</returns>
    Task<CampaignPlanOutput> CreateCampaignPlanAsync(CampaignPlannerInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get health status of this agent
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Agent health status</returns>
    Task<AgentStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if agent is healthy and operational
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if agent is healthy</returns>
    Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Interface for Copywriter Agent that generates marketing copy based on campaign plans
/// </summary>
public interface ICopywriterAgent
{
    /// <summary>
    /// Generate marketing copy based on campaign plan
    /// </summary>
    /// <param name="input">Copywriting input with campaign plan</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Marketing copy output with multiple variations</returns>
    Task<CopywriterOutput> GenerateCopyAsync(CopywriterInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get health status of this agent
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Agent health status</returns>
    Task<AgentStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if agent is healthy and operational
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if agent is healthy</returns>
    Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Interface for Designer Agent that creates visual design specifications
/// </summary>
public interface IDesignerAgent
{
    /// <summary>
    /// Generate design specifications based on campaign plan and copy
    /// </summary>
    /// <param name="input">Design input with campaign plan and copy</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Design specifications output</returns>
    Task<DesignerOutput> GenerateDesignAsync(DesignerInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get health status of this agent
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Agent health status</returns>
    Task<AgentStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if agent is healthy and operational
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if agent is healthy</returns>
    Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Interface for Reviewer Agent that performs quality assurance and approval
/// </summary>
public interface IReviewerAgent
{
    /// <summary>
    /// Review and assess the quality of all campaign components
    /// </summary>
    /// <param name="input">Review input with all campaign components</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Review results with approval status and feedback</returns>
    Task<ReviewerOutput> ReviewCampaignAsync(ReviewerInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get health status of this agent
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Agent health status</returns>
    Task<AgentStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if agent is healthy and operational
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if agent is healthy</returns>
    Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Base interface for all marketing agents
/// </summary>
public interface IMarketingAgent
{
    /// <summary>
    /// Unique identifier for this agent
    /// </summary>
    string AgentId { get; }

    /// <summary>
    /// Display name for this agent
    /// </summary>
    string DisplayName { get; }

    /// <summary>
    /// Description of this agent's capabilities
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Health check for the agent
    /// </summary>
    /// <returns>True if agent is healthy and ready</returns>
    Task<bool> IsHealthyAsync();

    /// <summary>
    /// Get agent status and current workload
    /// </summary>
    /// <returns>Agent status information</returns>
    Task<AgentStatus> GetStatusAsync();
}

