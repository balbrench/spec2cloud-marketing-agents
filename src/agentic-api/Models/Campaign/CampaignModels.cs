using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace agentic_api.Models.Campaign;

/// <summary>
/// Request model for creating a new marketing campaign
/// </summary>
public record CampaignRequest
{
    /// <summary>
    /// The product or service to create a campaign for
    /// </summary>
    [Required(ErrorMessage = "Product name is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Product name must be between 2 and 200 characters")]
    public string Product { get; init; } = string.Empty;

    /// <summary>
    /// Target audience description
    /// </summary>
    [Required(ErrorMessage = "Target audience is required")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Target audience must be between 5 and 500 characters")]
    public string TargetAudience { get; init; } = string.Empty;

    /// <summary>
    /// Campaign objective or goal
    /// </summary>
    [Required(ErrorMessage = "Campaign objective is required")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Campaign objective must be between 5 and 300 characters")]
    public string Objective { get; init; } = string.Empty;

    /// <summary>
    /// Preferred tone of voice for the campaign
    /// </summary>
    [StringLength(100, ErrorMessage = "Tone of voice cannot exceed 100 characters")]
    public string? ToneOfVoice { get; init; }

    /// <summary>
    /// Additional context or requirements
    /// </summary>
    [StringLength(1000, ErrorMessage = "Additional context cannot exceed 1000 characters")]
    public string? AdditionalContext { get; init; }

    /// <summary>
    /// Requested campaign formats (email, social, blog, etc.)
    /// </summary>
    public List<CampaignFormat> RequestedFormats { get; init; } = [];

    /// <summary>
    /// Campaign priority level
    /// </summary>
    public CampaignPriority Priority { get; init; } = CampaignPriority.Medium;
}

/// <summary>
/// Campaign response model containing generated content
/// </summary>
public record CampaignResponse
{
    /// <summary>
    /// Unique campaign identifier
    /// </summary>
    public string CampaignId { get; init; } = string.Empty;

    /// <summary>
    /// Original campaign request
    /// </summary>
    public CampaignRequest Request { get; init; } = new();

    /// <summary>
    /// Current status of the campaign generation
    /// </summary>
    public CampaignStatus Status { get; init; }

    /// <summary>
    /// Generated campaign content by format
    /// </summary>
    public Dictionary<CampaignFormat, CampaignContent> Content { get; init; } = new();

    /// <summary>
    /// Generated images for the campaign
    /// </summary>
    public List<CampaignImage> Images { get; init; } = [];

    /// <summary>
    /// Campaign creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Last update timestamp
    /// </summary>
    public DateTime UpdatedAt { get; init; }

    /// <summary>
    /// Progress percentage (0-100)
    /// </summary>
    public int Progress { get; init; }

    /// <summary>
    /// Error messages if any step failed
    /// </summary>
    public List<string> Errors { get; init; } = [];
}

/// <summary>
/// Campaign content for a specific format
/// </summary>
public record CampaignContent
{
    /// <summary>
    /// Main headline or title
    /// </summary>
    public string Headline { get; init; } = string.Empty;

    /// <summary>
    /// Main body content
    /// </summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>
    /// Call to action text
    /// </summary>
    public string CallToAction { get; init; } = string.Empty;

    /// <summary>
    /// Additional metadata for the content
    /// </summary>
    public Dictionary<string, string> Metadata { get; init; } = new();

    /// <summary>
    /// Content generation timestamp
    /// </summary>
    public DateTime GeneratedAt { get; init; }
}

/// <summary>
/// Campaign image information
/// </summary>
public record CampaignImage
{
    /// <summary>
    /// Image URL
    /// </summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>
    /// Image description or alt text
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Image format (PNG, JPEG, etc.)
    /// </summary>
    public string Format { get; init; } = string.Empty;

    /// <summary>
    /// Image dimensions
    /// </summary>
    public ImageDimensions Dimensions { get; init; } = new();

    /// <summary>
    /// Image generation timestamp
    /// </summary>
    public DateTime GeneratedAt { get; init; }
}

/// <summary>
/// Image dimensions
/// </summary>
public record ImageDimensions
{
    public int Width { get; init; }
    public int Height { get; init; }
}

/// <summary>
/// Available campaign formats
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CampaignFormat
{
    Email,
    SocialMedia,
    BlogPost,
    WebsiteCopy,
    Advertisement,
    Newsletter,
    LandingPage,
    ProductDescription
}

/// <summary>
/// Campaign generation status
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CampaignStatus
{
    Created,
    InProgress,
    GeneratingCopy,
    GeneratingImages,
    ReviewRequired,
    Completed,
    Failed
}

/// <summary>
/// Campaign priority levels
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CampaignPriority
{
    Low,
    Medium,
    High,
    Urgent
}