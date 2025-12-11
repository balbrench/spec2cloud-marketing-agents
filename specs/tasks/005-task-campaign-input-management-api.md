# Task: Campaign Input and Management API

**GitHub Issue:** [#15](https://github.com/EmeaAppGbb/spec2cloud-marketing-agents/issues/15)

## Task Overview

**Task ID:** 005  
**Task Name:** Campaign Input and Management API  
**Priority:** High  
**Estimated Effort:** 6 hours  
**Dependencies:** 001-task-backend-api-scaffolding

## Description

Implement REST API endpoints for campaign input, validation, and management based on the Marketing Campaign Workflow feature requirements. This includes creating campaign models, validation logic, and session-based storage.

## Technical Requirements

### Campaign Data Models
- Create Campaign data model with all required properties
- Implement CampaignRequest/CampaignResponse DTOs
- Add validation attributes for user input validation
- Define campaign status enumeration and workflow states

### API Endpoints
- POST `/api/campaigns` - Create new campaign from user input
- GET `/api/campaigns/{id}` - Retrieve campaign details and status
- PUT `/api/campaigns/{id}` - Update campaign parameters
- GET `/api/campaigns/{id}/status` - Get current workflow status
- DELETE `/api/campaigns/{id}` - Cancel/delete campaign

### Input Validation
- Validate required campaign parameters (objective, audience, tone)
- Implement business rule validation for campaign constraints
- Provide detailed validation error messages
- Sanitize and normalize user input

### Session Storage
- Implement in-memory campaign storage using IMemoryCache
- Configure appropriate cache expiration policies
- Handle session cleanup and memory management
- Provide thread-safe access to campaign data

## Acceptance Criteria

- ✅ All API endpoints respond with appropriate HTTP status codes
- ✅ Campaign creation accepts all required parameters from PRD/FRD
- ✅ Input validation returns clear error messages for invalid data
- ✅ Campaign data persists in memory cache during user session
- ✅ Campaign status tracking works through workflow phases
- ✅ Thread-safe access to campaign data in concurrent scenarios
- ✅ OpenAPI documentation generated for all endpoints
- ✅ Proper error handling for edge cases and failures
- ✅ Performance acceptable for expected user load

## Testing Requirements

### Unit Tests (≥85% coverage)
- Campaign model validation tests with valid/invalid data
- API controller action tests with mocked dependencies
- Campaign storage and retrieval logic tests
- Input validation and sanitization tests

### Integration Tests
- End-to-end API endpoint testing with test server
- Campaign lifecycle testing (create → update → complete)
- Concurrent access and thread safety tests
- Error handling and edge case scenario tests

### Contract Tests
- OpenAPI specification validation for all endpoints
- Request/response schema validation tests
- HTTP status code correctness tests
- API versioning and backward compatibility tests

## Implementation Notes

- Use Data Transfer Objects (DTOs) to separate API contracts from domain models
- Implement proper async/await patterns for all I/O operations
- Use FluentValidation or similar for complex validation scenarios
- Configure appropriate cache policies for memory management
- Include comprehensive XML documentation for API generation

## Files to Create/Modify

- `src/agentic-api/Models/Campaign/Campaign.cs`
- `src/agentic-api/Models/Campaign/CampaignRequest.cs`
- `src/agentic-api/Models/Campaign/CampaignResponse.cs`
- `src/agentic-api/Controllers/CampaignsController.cs`
- `src/agentic-api/Services/ICampaignService.cs`
- `src/agentic-api/Services/CampaignService.cs`
- `src/agentic-api/Validators/CampaignRequestValidator.cs`
- `tests/agentic-api-tests/Unit/CampaignsControllerTests.cs`
- `tests/agentic-api-tests/Integration/CampaignApiTests.cs`

## Definition of Done

- [ ] All acceptance criteria met
- [ ] Unit tests pass with ≥85% coverage
- [ ] Integration tests pass including concurrent access scenarios
- [ ] OpenAPI documentation validates and renders correctly
- [ ] Performance tests show acceptable response times
- [ ] Security analysis shows no vulnerabilities
- [ ] PR approved by technical reviewer
- [ ] Manual testing confirms UI integration works