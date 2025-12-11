using Microsoft.AspNetCore.Mvc;

namespace AgenticApi.Controllers.Base;

/// <summary>
/// Base controller providing common functionality for all API controllers
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseController : ControllerBase
{
    /// <summary>
    /// Logger instance for the controller
    /// </summary>
    protected readonly ILogger Logger;

    /// <summary>
    /// Initializes a new instance of the BaseController
    /// </summary>
    /// <param name="logger">Logger instance</param>
    protected BaseController(ILogger logger)
    {
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets the current user identifier from the request context
    /// </summary>
    protected string GetCurrentUserId()
    {
        // In a real implementation, this would extract user ID from JWT or other auth mechanism
        return HttpContext.User?.Identity?.Name ?? "anonymous";
    }

    /// <summary>
    /// Gets the correlation ID for request tracing
    /// </summary>
    protected string GetCorrelationId()
    {
        return HttpContext.TraceIdentifier;
    }

    /// <summary>
    /// Creates a standardized validation problem response
    /// </summary>
    protected ActionResult ValidationProblem(string title, string detail)
    {
        return ValidationProblem(new ValidationProblemDetails
        {
            Title = title,
            Detail = detail,
            Status = 400,
            Instance = HttpContext.Request.Path
        });
    }

    /// <summary>
    /// Creates a standardized error response
    /// </summary>
    protected ActionResult ErrorResponse(int statusCode, string title, string detail)
    {
        return StatusCode(statusCode, new ProblemDetails
        {
            Title = title,
            Detail = detail,
            Status = statusCode,
            Instance = HttpContext.Request.Path
        });
    }

    /// <summary>
    /// Logs and returns an internal server error response
    /// </summary>
    protected ActionResult InternalServerError(Exception ex, string message = "An internal server error occurred")
    {
        Logger.LogError(ex, message);
        
        return StatusCode(500, new ProblemDetails
        {
            Title = "Internal Server Error",
            Detail = message,
            Status = 500,
            Instance = HttpContext.Request.Path
        });
    }
}