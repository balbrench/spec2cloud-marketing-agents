using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace agentic_api.Controllers;

/// <summary>
/// Base controller with common functionality for all API controllers
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseController : ControllerBase
{
    protected readonly ILogger _logger;

    protected BaseController(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Gets the current user ID from the authentication claims
    /// </summary>
    protected string? GetCurrentUserId()
    {
        return User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }

    /// <summary>
    /// Gets the current user email from the authentication claims
    /// </summary>
    protected string? GetCurrentUserEmail()
    {
        return User?.FindFirst(ClaimTypes.Email)?.Value;
    }

    /// <summary>
    /// Creates a standardized success response
    /// </summary>
    protected IActionResult Ok<T>(T data, string? message = null)
    {
        return base.Ok(new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message ?? "Request completed successfully"
        });
    }

    /// <summary>
    /// Creates a standardized error response
    /// </summary>
    protected IActionResult Error(string message, int statusCode = 400)
    {
        return StatusCode(statusCode, new ApiResponse<object>
        {
            Success = false,
            Message = message,
            Data = null
        });
    }

    /// <summary>
    /// Creates a standardized validation error response
    /// </summary>
    protected IActionResult ValidationError(string message = "Validation failed")
    {
        var errors = ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
            );

        return BadRequest(new ValidationErrorResponse
        {
            Success = false,
            Message = message,
            Errors = errors
        });
    }

    /// <summary>
    /// Logs and returns a standardized not found response
    /// </summary>
    protected IActionResult NotFound(string resourceName, object resourceId)
    {
        var message = $"{resourceName} with ID '{resourceId}' was not found";
        _logger.LogWarning("Resource not found: {ResourceName} ID: {ResourceId}", resourceName, resourceId);
        return NotFound(new ApiResponse<object>
        {
            Success = false,
            Message = message,
            Data = null
        });
    }
}

/// <summary>
/// Standard API response wrapper
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Validation error response with field-specific errors
/// </summary>
public class ValidationErrorResponse : ApiResponse<object>
{
    public Dictionary<string, string[]> Errors { get; set; } = new();
}