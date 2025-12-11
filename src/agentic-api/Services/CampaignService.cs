using AgenticApi.Models.Workflow;

namespace AgenticApi.Services;

/// <summary>
/// Interface for campaign management operations
/// </summary>
public interface ICampaignService
{
    /// <summary>
    /// Create a new campaign
    /// </summary>
    Task<string> CreateCampaignAsync(CreateCampaignRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get campaign by ID
    /// </summary>
    Task<Campaign?> GetCampaignAsync(string campaignId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Update campaign
    /// </summary>
    Task<Campaign> UpdateCampaignAsync(string campaignId, UpdateCampaignRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Delete campaign
    /// </summary>
    Task DeleteCampaignAsync(string campaignId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// List campaigns
    /// </summary>
    Task<List<Campaign>> ListCampaignsAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get campaign statistics
    /// </summary>
    Task<CampaignStatistics> GetCampaignStatisticsAsync(string campaignId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Service for managing marketing campaigns
/// </summary>
public class CampaignService : ICampaignService
{
    private readonly ILogger<CampaignService> _logger;
    private readonly Dictionary<string, Campaign> _campaigns = new();
    
    public CampaignService(ILogger<CampaignService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    public async Task<string> CreateCampaignAsync(CreateCampaignRequest request, CancellationToken cancellationToken = default)
    {
        var campaignId = Guid.NewGuid().ToString();
        
        var campaign = new Campaign
        {
            Id = campaignId,
            Name = request.Name,
            Description = request.Description,
            Status = CampaignStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Settings = request.Settings ?? new Dictionary<string, object>()
        };
        
        _campaigns[campaignId] = campaign;
        
        _logger.LogInformation("Created campaign {CampaignId} with name {CampaignName}", campaignId, request.Name);
        
        return campaignId;
    }
    
    public async Task<Campaign?> GetCampaignAsync(string campaignId, CancellationToken cancellationToken = default)
    {
        _campaigns.TryGetValue(campaignId, out var campaign);
        return campaign;
    }
    
    public async Task<Campaign> UpdateCampaignAsync(string campaignId, UpdateCampaignRequest request, CancellationToken cancellationToken = default)
    {
        if (!_campaigns.TryGetValue(campaignId, out var campaign))
        {
            throw new KeyNotFoundException($"Campaign {campaignId} not found");
        }
        
        campaign.Name = request.Name ?? campaign.Name;
        campaign.Description = request.Description ?? campaign.Description;
        campaign.Status = request.Status ?? campaign.Status;
        campaign.UpdatedAt = DateTime.UtcNow;
        
        if (request.Settings != null)
        {
            foreach (var setting in request.Settings)
            {
                campaign.Settings[setting.Key] = setting.Value;
            }
        }
        
        _logger.LogInformation("Updated campaign {CampaignId}", campaignId);
        
        return campaign;
    }
    
    public async Task DeleteCampaignAsync(string campaignId, CancellationToken cancellationToken = default)
    {
        if (!_campaigns.ContainsKey(campaignId))
        {
            throw new KeyNotFoundException($"Campaign {campaignId} not found");
        }
        
        _campaigns.Remove(campaignId);
        
        _logger.LogInformation("Deleted campaign {CampaignId}", campaignId);
    }
    
    public async Task<List<Campaign>> ListCampaignsAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var skip = (page - 1) * pageSize;
        return _campaigns.Values
            .OrderByDescending(c => c.UpdatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToList();
    }
    
    public async Task<CampaignStatistics> GetCampaignStatisticsAsync(string campaignId, CancellationToken cancellationToken = default)
    {
        if (!_campaigns.TryGetValue(campaignId, out var campaign))
        {
            throw new KeyNotFoundException($"Campaign {campaignId} not found");
        }
        
        return new CampaignStatistics
        {
            CampaignId = campaignId,
            CampaignName = campaign.Name,
            Status = campaign.Status,
            CreatedAt = campaign.CreatedAt,
            LastUpdated = campaign.UpdatedAt,
            WorkflowExecutions = 0, // TODO: Track workflow executions
            SuccessfulExecutions = 0,
            FailedExecutions = 0,
            AverageExecutionTime = TimeSpan.Zero
        };
    }
}

/// <summary>
/// Request to create a new campaign
/// </summary>
public class CreateCampaignRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Dictionary<string, object>? Settings { get; set; }
}

/// <summary>
/// Request to update a campaign
/// </summary>
public class UpdateCampaignRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public CampaignStatus? Status { get; set; }
    public Dictionary<string, object>? Settings { get; set; }
}

/// <summary>
/// Campaign entity
/// </summary>
public class Campaign
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CampaignStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Dictionary<string, object> Settings { get; set; } = new();
}

/// <summary>
/// Campaign status enumeration
/// </summary>
public enum CampaignStatus
{
    Draft,
    Active,
    Paused,
    Completed,
    Cancelled
}

/// <summary>
/// Campaign statistics
/// </summary>
public class CampaignStatistics
{
    public string CampaignId { get; set; } = string.Empty;
    public string CampaignName { get; set; } = string.Empty;
    public CampaignStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdated { get; set; }
    public int WorkflowExecutions { get; set; }
    public int SuccessfulExecutions { get; set; }
    public int FailedExecutions { get; set; }
    public TimeSpan AverageExecutionTime { get; set; }
}