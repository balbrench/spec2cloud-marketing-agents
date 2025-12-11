using System.ComponentModel.DataAnnotations;

namespace AgenticApi.Models.Technical;

/// <summary>
/// Technical specifications for campaign implementation
/// </summary>
public class TechnicalSpecifications
{
    /// <summary>
    /// Platform and technology requirements
    /// </summary>
    public PlatformRequirements Platform { get; set; } = new();
    
    /// <summary>
    /// Integration requirements with existing systems
    /// </summary>
    public IntegrationRequirements Integration { get; set; } = new();
    
    /// <summary>
    /// Performance and scalability requirements
    /// </summary>
    public PerformanceRequirements Performance { get; set; } = new();
    
    /// <summary>
    /// Security and privacy requirements
    /// </summary>
    public SecurityRequirements Security { get; set; } = new();
    
    /// <summary>
    /// Data requirements and specifications
    /// </summary>
    public DataRequirements Data { get; set; } = new();
    
    /// <summary>
    /// Analytics and tracking requirements
    /// </summary>
    public AnalyticsRequirements Analytics { get; set; } = new();
    
    /// <summary>
    /// Content delivery and hosting requirements
    /// </summary>
    public ContentDeliveryRequirements ContentDelivery { get; set; } = new();
    
    /// <summary>
    /// Automation and workflow requirements
    /// </summary>
    public AutomationRequirements Automation { get; set; } = new();

    // Additional properties expected by agents
    /// <summary>
    /// Target channels for campaign distribution
    /// </summary>
    public List<string> TargetChannels { get; set; } = new();

    /// <summary>
    /// Required output formats for campaign assets
    /// </summary>
    public List<string> OutputFormats { get; set; } = new();

    /// <summary>
    /// Dimensions specifications for various assets
    /// </summary>
    public Dictionary<string, string> Dimensions { get; set; } = new();

    /// <summary>
    /// Resolution requirements for different asset types
    /// </summary>
    public Dictionary<string, string> Resolution { get; set; } = new();

    /// <summary>
    /// File size limits for different asset types
    /// </summary>
    public Dictionary<string, string> FileSizeLimits { get; set; } = new();
}

/// <summary>
/// Platform and technology requirements
/// </summary>
public class PlatformRequirements
{
    /// <summary>
    /// Required marketing platforms
    /// </summary>
    public List<MarketingPlatform> MarketingPlatforms { get; set; } = new();
    
    /// <summary>
    /// Content management system requirements
    /// </summary>
    public ContentManagementSystem CMS { get; set; } = new();
    
    /// <summary>
    /// Email marketing platform requirements
    /// </summary>
    public EmailPlatform EmailPlatform { get; set; } = new();
    
    /// <summary>
    /// Social media management tools
    /// </summary>
    public List<SocialMediaTool> SocialMediaTools { get; set; } = new();
    
    /// <summary>
    /// Advertising platform requirements
    /// </summary>
    public List<AdvertisingPlatform> AdPlatforms { get; set; } = new();
    
    /// <summary>
    /// Mobile platform requirements
    /// </summary>
    public MobilePlatformRequirements Mobile { get; set; } = new();
}

/// <summary>
/// Integration requirements with existing systems
/// </summary>
public class IntegrationRequirements
{
    /// <summary>
    /// CRM system integration requirements
    /// </summary>
    public CRMIntegration CRM { get; set; } = new();
    
    /// <summary>
    /// E-commerce platform integrations
    /// </summary>
    public List<ECommerceIntegration> ECommercePlatforms { get; set; } = new();
    
    /// <summary>
    /// Analytics platform integrations
    /// </summary>
    public List<AnalyticsIntegration> AnalyticsPlatforms { get; set; } = new();
    
    /// <summary>
    /// Third-party API requirements
    /// </summary>
    public List<APIIntegration> ThirdPartyAPIs { get; set; } = new();
    
    /// <summary>
    /// Data synchronization requirements
    /// </summary>
    public DataSynchronization DataSync { get; set; } = new();
    
    /// <summary>
    /// Single sign-on requirements
    /// </summary>
    public SSORequirements SSO { get; set; } = new();
}

/// <summary>
/// Performance and scalability requirements
/// </summary>
public class PerformanceRequirements
{
    /// <summary>
    /// Expected traffic volumes
    /// </summary>
    public TrafficVolume ExpectedTraffic { get; set; } = new();
    
    /// <summary>
    /// Response time requirements
    /// </summary>
    public ResponseTimeRequirements ResponseTime { get; set; } = new();
    
    /// <summary>
    /// Scalability requirements
    /// </summary>
    public ScalabilityRequirements Scalability { get; set; } = new();
    
    /// <summary>
    /// Load testing requirements
    /// </summary>
    public LoadTestingRequirements LoadTesting { get; set; } = new();
    
    /// <summary>
    /// Content delivery network requirements
    /// </summary>
    public CDNRequirements CDN { get; set; } = new();
}

/// <summary>
/// Security and privacy requirements
/// </summary>
public class SecurityRequirements
{
    /// <summary>
    /// Data protection requirements
    /// </summary>
    public DataProtection DataProtection { get; set; } = new();
    
    /// <summary>
    /// Authentication and authorization requirements
    /// </summary>
    public AuthenticationRequirements Authentication { get; set; } = new();
    
    /// <summary>
    /// Compliance requirements (GDPR, CCPA, etc.)
    /// </summary>
    public List<ComplianceStandard> ComplianceStandards { get; set; } = new();
    
    /// <summary>
    /// Encryption requirements
    /// </summary>
    public EncryptionRequirements Encryption { get; set; } = new();
    
    /// <summary>
    /// Audit and logging requirements
    /// </summary>
    public AuditRequirements Audit { get; set; } = new();
    
    /// <summary>
    /// Vulnerability scanning and security testing
    /// </summary>
    public SecurityTesting SecurityTesting { get; set; } = new();
}

/// <summary>
/// Data requirements and specifications
/// </summary>
public class DataRequirements
{
    /// <summary>
    /// Customer data requirements
    /// </summary>
    public CustomerDataRequirements CustomerData { get; set; } = new();
    
    /// <summary>
    /// Campaign data tracking requirements
    /// </summary>
    public CampaignDataTracking CampaignData { get; set; } = new();
    
    /// <summary>
    /// Data storage requirements
    /// </summary>
    public DataStorage Storage { get; set; } = new();
    
    /// <summary>
    /// Data backup and recovery requirements
    /// </summary>
    public BackupRecovery BackupRecovery { get; set; } = new();
    
    /// <summary>
    /// Data migration requirements
    /// </summary>
    public DataMigration Migration { get; set; } = new();
}

/// <summary>
/// Analytics and tracking requirements
/// </summary>
public class AnalyticsRequirements
{
    /// <summary>
    /// Web analytics requirements
    /// </summary>
    public WebAnalytics WebAnalytics { get; set; } = new();
    
    /// <summary>
    /// Campaign attribution tracking
    /// </summary>
    public AttributionTracking Attribution { get; set; } = new();
    
    /// <summary>
    /// Conversion tracking requirements
    /// </summary>
    public ConversionTracking ConversionTracking { get; set; } = new();
    
    /// <summary>
    /// Real-time reporting requirements
    /// </summary>
    public RealtimeReporting RealtimeReporting { get; set; } = new();
    
    /// <summary>
    /// Custom analytics requirements
    /// </summary>
    public List<CustomAnalytic> CustomAnalytics { get; set; } = new();
}

/// <summary>
/// Content delivery and hosting requirements
/// </summary>
public class ContentDeliveryRequirements
{
    /// <summary>
    /// Hosting infrastructure requirements
    /// </summary>
    public HostingInfrastructure Hosting { get; set; } = new();
    
    /// <summary>
    /// Content storage requirements
    /// </summary>
    public ContentStorage Storage { get; set; } = new();
    
    /// <summary>
    /// Media delivery requirements
    /// </summary>
    public MediaDelivery MediaDelivery { get; set; } = new();
    
    /// <summary>
    /// Geographic distribution requirements
    /// </summary>
    public GeographicDistribution Geographic { get; set; } = new();
    
    /// <summary>
    /// Caching strategy requirements
    /// </summary>
    public CachingStrategy Caching { get; set; } = new();
}

/// <summary>
/// Automation and workflow requirements
/// </summary>
public class AutomationRequirements
{
    /// <summary>
    /// Marketing automation workflows
    /// </summary>
    public List<MarketingAutomationWorkflow> MarketingAutomation { get; set; } = new();
    
    /// <summary>
    /// Content publishing automation
    /// </summary>
    public ContentPublishingAutomation ContentPublishing { get; set; } = new();
    
    /// <summary>
    /// Lead nurturing automation
    /// </summary>
    public LeadNurturingAutomation LeadNurturing { get; set; } = new();
    
    /// <summary>
    /// Reporting automation requirements
    /// </summary>
    public ReportingAutomation Reporting { get; set; } = new();
    
    /// <summary>
    /// A/B testing automation
    /// </summary>
    public ABTestingAutomation ABTesting { get; set; } = new();
}

// Supporting model classes
public class MarketingPlatform
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public List<string> RequiredFeatures { get; set; } = new();
    public bool IsRequired { get; set; } = true;
}

public class ContentManagementSystem
{
    public string Platform { get; set; } = string.Empty;
    public List<string> RequiredPlugins { get; set; } = new();
    public List<string> ContentTypes { get; set; } = new();
    public bool MultiLanguageSupport { get; set; }
}

public class EmailPlatform
{
    public string Provider { get; set; } = string.Empty;
    public int MaxEmailsPerMonth { get; set; }
    public bool AdvancedSegmentation { get; set; }
    public bool AutomationSupport { get; set; }
    public List<string> RequiredIntegrations { get; set; } = new();
}

public class SocialMediaTool
{
    public string Platform { get; set; } = string.Empty;
    public List<string> SupportedNetworks { get; set; } = new();
    public bool SchedulingSupport { get; set; }
    public bool AnalyticsSupport { get; set; }
}

public class AdvertisingPlatform
{
    public string Platform { get; set; } = string.Empty;
    public List<string> AdFormats { get; set; } = new();
    public decimal MaxBudget { get; set; }
    public List<string> TargetingOptions { get; set; } = new();
}

public class MobilePlatformRequirements
{
    public bool ResponsiveDesign { get; set; } = true;
    public bool NativeAppSupport { get; set; }
    public List<string> SupportedDevices { get; set; } = new();
    public PerformanceMetrics Performance { get; set; } = new();
}

public class CRMIntegration
{
    public string CRMPlatform { get; set; } = string.Empty;
    public List<string> DataSyncFields { get; set; } = new();
    public string SyncFrequency { get; set; } = string.Empty;
    public bool BidirectionalSync { get; set; }
}

public class ECommerceIntegration
{
    public string Platform { get; set; } = string.Empty;
    public List<string> ProductDataFields { get; set; } = new();
    public bool OrderTracking { get; set; }
    public bool InventorySync { get; set; }
}

public class AnalyticsIntegration
{
    public string Platform { get; set; } = string.Empty;
    public List<string> TrackedEvents { get; set; } = new();
    public bool CustomDimensions { get; set; }
    public string ReportingFrequency { get; set; } = string.Empty;
}

public class APIIntegration
{
    public string APIName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public List<string> RequiredEndpoints { get; set; } = new();
    public AuthenticationType AuthType { get; set; }
    public int RateLimitPerHour { get; set; }
}

public class TrafficVolume
{
    public int DailyPageViews { get; set; }
    public int PeakHourlyViews { get; set; }
    public int ConcurrentUsers { get; set; }
    public decimal GrowthRate { get; set; }
}

public class ResponseTimeRequirements
{
    public int MaxPageLoadTime { get; set; } // in milliseconds
    public int MaxAPIResponseTime { get; set; } // in milliseconds
    public decimal UptimeRequirement { get; set; } // as percentage
}

public class PerformanceMetrics
{
    public int MaxLoadTime { get; set; }
    public int MaxMemoryUsage { get; set; }
    public int MaxCPUUsage { get; set; }
}

public enum AuthenticationType
{
    APIKey,
    OAuth2,
    JWT,
    BasicAuth
}

// Additional supporting classes would continue here...
// For brevity, I'm including key classes but there would be more in a complete implementation

public class ScalabilityRequirements
{
    public bool AutoScaling { get; set; }
    public int MaxInstances { get; set; }
    public List<string> ScalingTriggers { get; set; } = new();
}

public class LoadTestingRequirements
{
    public int MaxConcurrentUsers { get; set; }
    public int TestDurationMinutes { get; set; }
    public List<string> TestScenarios { get; set; } = new();
}

public class CDNRequirements
{
    public bool Required { get; set; }
    public List<string> GeographicRegions { get; set; } = new();
    public int CacheExpiryHours { get; set; }
}

public class DataProtection
{
    public bool EncryptionAtRest { get; set; }
    public bool EncryptionInTransit { get; set; }
    public List<string> ComplianceStandards { get; set; } = new();
}

public class ComplianceStandard
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> RequiredControls { get; set; } = new();
    public DateTime ComplianceDeadline { get; set; }
}

public class MarketingAutomationWorkflow
{
    public string Name { get; set; } = string.Empty;
    public List<string> Triggers { get; set; } = new();
    public List<string> Actions { get; set; } = new();
    public string Description { get; set; } = string.Empty;
}

// Placeholder classes for remaining complex types
public class DataSynchronization { }
public class SSORequirements { }
public class AuthenticationRequirements { }
public class EncryptionRequirements { }
public class AuditRequirements { }
public class SecurityTesting { }
public class CustomerDataRequirements { }
public class CampaignDataTracking { }
public class DataStorage { }
public class BackupRecovery { }
public class DataMigration { }
public class WebAnalytics { }
public class AttributionTracking { }
public class ConversionTracking { }
public class RealtimeReporting { }
public class CustomAnalytic { }
public class HostingInfrastructure { }
public class ContentStorage { }
public class MediaDelivery { }
public class GeographicDistribution { }
public class CachingStrategy { }
public class ContentPublishingAutomation { }
public class LeadNurturingAutomation { }
public class ReportingAutomation { }
public class ABTestingAutomation { }