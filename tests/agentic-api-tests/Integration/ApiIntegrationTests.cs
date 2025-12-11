using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text.Json;
using agentic_api.Models.Campaign;
using System.Text;

namespace agentic_api_tests.Integration;

/// <summary>
/// Integration tests for the API endpoints
/// </summary>
public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task HealthCheck_ReturnsHealthy()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SwaggerUI_IsAccessible()
    {
        // Act
        var response = await _client.GetAsync("/swagger/index.html");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateCampaign_WithValidRequest_ReturnsCreated()
    {
        // Arrange
        var request = new CampaignRequest
        {
            Product = "Test Product",
            TargetAudience = "Tech professionals",
            Objective = "Increase brand awareness",
            RequestedFormats = [CampaignFormat.Email, CampaignFormat.SocialMedia]
        };

        var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/campaigns", content);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<dynamic>(responseContent);
        
        Assert.NotNull(apiResponse);
    }

    [Fact]
    public async Task CreateCampaign_WithInvalidRequest_ReturnsBadRequest()
    {
        // Arrange
        var request = new CampaignRequest
        {
            Product = "", // Invalid - empty product
            TargetAudience = "Tech professionals",
            Objective = "Increase brand awareness"
        };

        var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/campaigns", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetCampaign_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var campaignId = Guid.NewGuid().ToString();

        // Act
        var response = await _client.GetAsync($"/api/campaigns/{campaignId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetActiveCampaigns_ReturnsOk()
    {
        // Act
        var response = await _client.GetAsync("/api/campaigns");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.NotNull(responseContent);
    }
}