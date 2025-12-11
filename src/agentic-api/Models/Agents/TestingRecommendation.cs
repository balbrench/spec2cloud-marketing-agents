namespace AgenticApi.Models.Agents;

/// <summary>
/// Represents a testing recommendation for campaign optimization
/// </summary>
public class TestingRecommendation
{
    /// <summary>
    /// Type of test to conduct (e.g., A/B Test, Multivariate Test)
    /// </summary>
    public string TestType { get; set; } = string.Empty;

    /// <summary>
    /// Area or element to test
    /// </summary>
    public string Area { get; set; } = string.Empty;

    /// <summary>
    /// Description of what to test and why
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Priority level of the test (High, Medium, Low)
    /// </summary>
    public string Priority { get; set; } = string.Empty;

    /// <summary>
    /// Estimated duration to run the test
    /// </summary>
    public string EstimatedDuration { get; set; } = string.Empty;

    /// <summary>
    /// Recommended sample size for statistical significance
    /// </summary>
    public int RecommendedSampleSize { get; set; }

    /// <summary>
    /// Expected improvement from the test
    /// </summary>
    public string ExpectedImprovement { get; set; } = string.Empty;

    /// <summary>
    /// Success metrics to track
    /// </summary>
    public List<string> SuccessMetrics { get; set; } = new List<string>();
}