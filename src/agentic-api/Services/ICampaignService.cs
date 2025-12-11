using agentic_api.Models.Campaign;
using System.Collections.Concurrent;

namespace agentic_api.Services;

/// <summary>
/// Service for managing campaign data and state
/// </summary>
public interface ICampaignService
{
    /// <summary>
    /// Creates a new campaign
    /// </summary>
    Task<CampaignResponse> CreateCampaignAsync(CampaignResponse campaign, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets a campaign by ID
    /// </summary>
    Task<CampaignResponse?> GetCampaignAsync(string campaignId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Updates campaign status
    /// </summary>
    Task UpdateCampaignStatusAsync(string campaignId, CampaignStatus status, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Updates campaign progress
    /// </summary>
    Task UpdateCampaignProgressAsync(string campaignId, int progress, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets all active campaign IDs
    /// </summary>
    Task<List<string>> GetActiveCampaignIdsAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Adds content to a campaign
    /// </summary>
    Task AddCampaignContentAsync(string campaignId, CampaignFormat format, CampaignContent content, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Adds images to a campaign
    /// </summary>
    Task AddCampaignImagesAsync(string campaignId, List<CampaignImage> images, CancellationToken cancellationToken = default);
}

/// <summary>
/// In-memory implementation of campaign service
/// TODO: Replace with database/storage implementation
/// </summary>
public class CampaignService : ICampaignService
{
    private readonly ILogger<CampaignService> _logger;
    private readonly ConcurrentDictionary<string, CampaignResponse> _campaigns = new();

    public CampaignService(ILogger<CampaignService> logger)
    {
        _logger = logger;
    }

    public Task<CampaignResponse> CreateCampaignAsync(CampaignResponse campaign, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating campaign: {CampaignId}", campaign.CampaignId);
        
        if (!_campaigns.TryAdd(campaign.CampaignId, campaign))
        {
            throw new InvalidOperationException($"Campaign with ID {campaign.CampaignId} already exists");
        }
        
        return Task.FromResult(campaign);
    }

    public Task<CampaignResponse?> GetCampaignAsync(string campaignId, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Getting campaign: {CampaignId}", campaignId);
        
        _campaigns.TryGetValue(campaignId, out var campaign);
        return Task.FromResult(campaign);
    }

    public Task UpdateCampaignStatusAsync(string campaignId, CampaignStatus status, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating campaign {CampaignId} status to {Status}", campaignId, status);
        
        if (_campaigns.TryGetValue(campaignId, out var campaign))
        {
            var updatedCampaign = campaign with 
            { 
                Status = status, 
                UpdatedAt = DateTime.UtcNow 
            };
            
            _campaigns.TryUpdate(campaignId, updatedCampaign, campaign);
        }
        else
        {
            throw new KeyNotFoundException($"Campaign with ID {campaignId} not found");
        }
        
        return Task.CompletedTask;
    }

    public Task UpdateCampaignProgressAsync(string campaignId, int progress, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Updating campaign {CampaignId} progress to {Progress}%", campaignId, progress);
        
        if (_campaigns.TryGetValue(campaignId, out var campaign))
        {
            var updatedCampaign = campaign with 
            { 
                Progress = Math.Clamp(progress, 0, 100),
                UpdatedAt = DateTime.UtcNow 
            };
            
            _campaigns.TryUpdate(campaignId, updatedCampaign, campaign);
        }
        else
        {
            throw new KeyNotFoundException($"Campaign with ID {campaignId} not found");
        }
        
        return Task.CompletedTask;
    }

    public Task<List<string>> GetActiveCampaignIdsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Getting active campaign IDs");
        
        var activeCampaigns = _campaigns.Values
            .Where(c => c.Status != CampaignStatus.Completed && c.Status != CampaignStatus.Failed)
            .Select(c => c.CampaignId)
            .ToList();
        
        return Task.FromResult(activeCampaigns);
    }

    public Task AddCampaignContentAsync(string campaignId, CampaignFormat format, CampaignContent content, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Adding {Format} content to campaign {CampaignId}", format, campaignId);
        
        if (_campaigns.TryGetValue(campaignId, out var campaign))
        {
            var updatedContent = new Dictionary<CampaignFormat, CampaignContent>(campaign.Content)
            {
                [format] = content
            };
            
            var updatedCampaign = campaign with 
            { 
                Content = updatedContent,
                UpdatedAt = DateTime.UtcNow 
            };
            
            _campaigns.TryUpdate(campaignId, updatedCampaign, campaign);
        }
        else
        {
            throw new KeyNotFoundException($"Campaign with ID {campaignId} not found");
        }
        
        return Task.CompletedTask;
    }

    public Task AddCampaignImagesAsync(string campaignId, List<CampaignImage> images, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Adding {ImageCount} images to campaign {CampaignId}", images.Count, campaignId);
        
        if (_campaigns.TryGetValue(campaignId, out var campaign))
        {
            var updatedImages = campaign.Images.Concat(images).ToList();
            
            var updatedCampaign = campaign with 
            { 
                Images = updatedImages,
                UpdatedAt = DateTime.UtcNow 
            };
            
            _campaigns.TryUpdate(campaignId, updatedCampaign, campaign);
        }
        else
        {
            throw new KeyNotFoundException($"Campaign with ID {campaignId} not found");
        }
        
        return Task.CompletedTask;
    }
}