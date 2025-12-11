# ADR-0002: Use In-Memory Session Storage for Campaign Delivery

**Date:** December 7, 2025  
**Status:** ✅ Accepted  
**Deciders:** Architect Agent, Dev Lead Agent  
**Technical Story:** Campaign Output Delivery and Session State Management Integration

## Context and Problem Statement

The Campaign Output Delivery system needs to store generated files and package metadata during the campaign creation process. The system must decide between persistent storage solutions (database, Azure Blob Storage) versus in-memory session-based storage that aligns with the overall system architecture.

**Key Considerations:**
- PRD REQ-12 specifies session state management without persistent database requirements
- System is designed as prototype/demo with 10 concurrent user constraint
- .NET Aspire architecture emphasizes simplicity and local development
- Files are temporary and only needed during active user sessions

## Decision Drivers

- **Architectural Consistency:** Align with overall session-based architecture (REQ-12)
- **Simplicity-First:** Minimize infrastructure complexity for prototype phase
- **Resource Efficiency:** Avoid persistent storage costs during demo/prototype phase
- **Development Speed:** Reduce setup complexity and external dependencies
- **Performance Requirements:** Meet 2-minute package generation target with simple approach

## Considered Options

### Option 1: Azure Blob Storage with Database Metadata
- **Pros:** Scalable, persistent, production-ready, handles large files
- **Cons:** Complex setup, ongoing costs, over-engineered for prototype

### Option 2: Local File System with Database Tracking
- **Pros:** Simple storage, persistent between restarts
- **Cons:** Not scalable, requires database setup, cleanup complexity

### Option 3: In-Memory Session Storage (Chosen)
- **Pros:** Consistent with REQ-12, simple implementation, automatic cleanup
- **Cons:** Files lost on restart, limited by server memory

## Decision Outcome

**Chosen Option:** In-Memory Session Storage

**Implementation Details:**
```csharp
public class SessionCampaignStorage
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<SessionCampaignStorage> _logger;
    
    // Store campaign packages in memory with session-based expiration
    public void StoreCampaignPackage(string sessionId, CampaignPackage package)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(2),
            SlidingExpiration = TimeSpand.FromMinutes(30)
        };
        _cache.Set($"campaign_package_{sessionId}", package, options);
    }
}
```

**Storage Strategy:**
- **Session Identification:** Use ASP.NET Core session IDs for package association
- **Memory Cache:** Leverage IMemoryCache with configurable expiration
- **File Organization:** Organize generated files in session-specific memory structures
- **Automatic Cleanup:** Session expiration automatically cleans up associated files
- **Size Limits:** Implement reasonable memory limits to prevent resource exhaustion

## Consequences

### Positive
- **Architectural Alignment:** Perfect consistency with REQ-12 session management approach
- **Implementation Simplicity:** Uses built-in .NET Core memory caching capabilities
- **Automatic Cleanup:** No manual file cleanup or background jobs needed
- **Development Velocity:** Zero external infrastructure setup required
- **Cost Efficiency:** No persistent storage costs during prototype phase
- **Performance:** Fast access times for session-based file retrieval

### Negative
- **Data Loss Risk:** Files lost if server restarts during active sessions
- **Memory Constraints:** Limited by available server memory for concurrent users
- **Scalability Limitations:** Not suitable for high-traffic production use
- **Session Dependency:** Requires careful session management and validation

### Risk Mitigation
- **Session Validation:** Verify session exists before package operations
- **Memory Monitoring:** Track memory usage and implement reasonable limits
- **Graceful Degradation:** Handle memory pressure by cleaning up oldest packages
- **User Communication:** Clear messaging about session-based file availability
- **Backup Strategy:** Consider temporary disk writing for critical failure recovery

## Technical Requirements

### Session Management Integration
- **Session Lifecycle:** Coordinate with ASP.NET Core session management
- **Memory Cache Configuration:** Proper cache sizing and eviction policies
- **Concurrent Access:** Thread-safe operations for simultaneous users
- **Error Handling:** Graceful handling of session expiration during package generation

### Memory Management
- **Size Monitoring:** Track per-session and total memory usage
- **Eviction Policies:** LRU eviction when approaching memory limits
- **Cleanup Triggers:** Proactive cleanup based on memory pressure
- **Performance Monitoring:** Track cache hit rates and memory efficiency

### API Integration
```csharp
// Package delivery endpoints work with session storage
[HttpGet("/api/campaigns/{campaignId}/package")]
public async Task<IActionResult> GetCampaignPackage(string campaignId)
{
    var sessionId = HttpContext.Session.Id;
    var package = await _sessionStorage.GetCampaignPackageAsync(sessionId, campaignId);
    
    if (package == null)
    {
        return NotFound("Package not found or session expired");
    }
    
    return Ok(package);
}
```

## Future Evolution Path

### Phase 2: Hybrid Approach
- Add optional Azure Blob Storage for packages exceeding memory limits
- Maintain in-memory storage for small packages and active sessions
- Implement configurable storage strategy based on package size

### Phase 3: Production Storage
- Full Azure Blob Storage with database metadata tracking
- User authentication and persistent package history
- Advanced sharing and collaboration features

## Validation Criteria

- [x] **Session Integration:** Package storage/retrieval works with ASP.NET Core sessions
- [x] **Memory Efficiency:** System handles 10 concurrent users within reasonable memory limits
- [x] **Automatic Cleanup:** Expired sessions release associated memory automatically
- [x] **Error Handling:** Graceful handling of session expiration and memory pressure
- [x] **Performance:** Package generation and retrieval meet 2-minute target

## Notes

This decision prioritizes architectural consistency and development simplicity for the prototype phase. The in-memory approach enables rapid development and testing while providing a clear evolution path to more sophisticated storage solutions when explicitly required for production deployment.