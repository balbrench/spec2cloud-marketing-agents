using agentic_api.Services;
using agentic_api.Models.Campaign;
using Microsoft.Extensions.Logging;
using Moq;

namespace agentic_api_tests.Unit;

/// <summary>
/// Unit tests for CampaignService
/// </summary>
public class CampaignServiceTests
{
    private readonly Mock<ILogger<CampaignService>> _loggerMock;
    private readonly CampaignService _campaignService;

    public CampaignServiceTests()
    {
        _loggerMock = new Mock<ILogger<CampaignService>>();
        _campaignService = new CampaignService(_loggerMock.Object);
    }

    [Fact]
    public async Task CreateCampaignAsync_WithValidCampaign_ShouldSucceed()
    {
        // Arrange
        var campaign = new CampaignResponse
        {
            CampaignId = Guid.NewGuid().ToString(),
            Request = new CampaignRequest
            {
                Product = "Test Product",
                TargetAudience = "Test Audience",
                Objective = "Test Objective"
            },
            Status = CampaignStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        var result = await _campaignService.CreateCampaignAsync(campaign);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(campaign.CampaignId, result.CampaignId);
        Assert.Equal(campaign.Status, result.Status);
    }

    [Fact]
    public async Task CreateCampaignAsync_WithDuplicateId_ShouldThrowException()
    {
        // Arrange
        var campaignId = Guid.NewGuid().ToString();
        var campaign1 = new CampaignResponse
        {
            CampaignId = campaignId,
            Request = new CampaignRequest
            {
                Product = "Test Product 1",
                TargetAudience = "Test Audience 1",
                Objective = "Test Objective 1"
            },
            Status = CampaignStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var campaign2 = new CampaignResponse
        {
            CampaignId = campaignId, // Same ID
            Request = new CampaignRequest
            {
                Product = "Test Product 2",
                TargetAudience = "Test Audience 2",
                Objective = "Test Objective 2"
            },
            Status = CampaignStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Act & Assert
        await _campaignService.CreateCampaignAsync(campaign1);
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _campaignService.CreateCampaignAsync(campaign2));
    }

    [Fact]
    public async Task GetCampaignAsync_WithExistingId_ShouldReturnCampaign()
    {
        // Arrange
        var campaign = new CampaignResponse
        {
            CampaignId = Guid.NewGuid().ToString(),
            Request = new CampaignRequest
            {
                Product = "Test Product",
                TargetAudience = "Test Audience",
                Objective = "Test Objective"
            },
            Status = CampaignStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _campaignService.CreateCampaignAsync(campaign);

        // Act
        var result = await _campaignService.GetCampaignAsync(campaign.CampaignId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(campaign.CampaignId, result.CampaignId);
    }

    [Fact]
    public async Task GetCampaignAsync_WithNonExistentId_ShouldReturnNull()
    {
        // Arrange
        var campaignId = Guid.NewGuid().ToString();

        // Act
        var result = await _campaignService.GetCampaignAsync(campaignId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCampaignStatusAsync_WithExistingId_ShouldUpdateStatus()
    {
        // Arrange
        var campaign = new CampaignResponse
        {
            CampaignId = Guid.NewGuid().ToString(),
            Request = new CampaignRequest
            {
                Product = "Test Product",
                TargetAudience = "Test Audience",
                Objective = "Test Objective"
            },
            Status = CampaignStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _campaignService.CreateCampaignAsync(campaign);

        // Act
        await _campaignService.UpdateCampaignStatusAsync(campaign.CampaignId, CampaignStatus.InProgress);

        // Assert
        var updatedCampaign = await _campaignService.GetCampaignAsync(campaign.CampaignId);
        Assert.NotNull(updatedCampaign);
        Assert.Equal(CampaignStatus.InProgress, updatedCampaign.Status);
    }

    [Fact]
    public async Task UpdateCampaignProgressAsync_WithValidData_ShouldUpdateProgress()
    {
        // Arrange
        var campaign = new CampaignResponse
        {
            CampaignId = Guid.NewGuid().ToString(),
            Request = new CampaignRequest
            {
                Product = "Test Product",
                TargetAudience = "Test Audience",
                Objective = "Test Objective"
            },
            Status = CampaignStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Progress = 0
        };

        await _campaignService.CreateCampaignAsync(campaign);

        // Act
        await _campaignService.UpdateCampaignProgressAsync(campaign.CampaignId, 50);

        // Assert
        var updatedCampaign = await _campaignService.GetCampaignAsync(campaign.CampaignId);
        Assert.NotNull(updatedCampaign);
        Assert.Equal(50, updatedCampaign.Progress);
    }

    [Fact]
    public async Task GetActiveCampaignIdsAsync_WithMixedStatuses_ShouldReturnOnlyActive()
    {
        // Arrange
        var activeCampaign = new CampaignResponse
        {
            CampaignId = Guid.NewGuid().ToString(),
            Request = new CampaignRequest
            {
                Product = "Active Product",
                TargetAudience = "Test Audience",
                Objective = "Test Objective"
            },
            Status = CampaignStatus.InProgress,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var completedCampaign = new CampaignResponse
        {
            CampaignId = Guid.NewGuid().ToString(),
            Request = new CampaignRequest
            {
                Product = "Completed Product",
                TargetAudience = "Test Audience",
                Objective = "Test Objective"
            },
            Status = CampaignStatus.Completed,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _campaignService.CreateCampaignAsync(activeCampaign);
        await _campaignService.CreateCampaignAsync(completedCampaign);

        // Act
        var activeCampaignIds = await _campaignService.GetActiveCampaignIdsAsync();

        // Assert
        Assert.Contains(activeCampaign.CampaignId, activeCampaignIds);
        Assert.DoesNotContain(completedCampaign.CampaignId, activeCampaignIds);
    }
}