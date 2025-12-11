# Task: Infrastructure Configuration with .NET Aspire

## Task Overview

**Task ID:** 004  
**Task Name:** Infrastructure Configuration with .NET Aspire  
**Priority:** Critical  
**Estimated Effort:** 3 hours  
**Dependencies:** 001-task-backend-api-scaffolding, 002-task-frontend-app-scaffolding

## Description

Configure .NET Aspire orchestration for local development environment with service discovery, configuration management, and health monitoring. Set up Azure deployment manifests and container configuration for production deployment.

## Technical Requirements

### .NET Aspire AppHost Configuration
- Configure AppHost project with service definitions
- Set up service discovery for API and frontend communication
- Implement configuration management for different environments
- Configure telemetry and monitoring for local development

### Service Orchestration
- Define API service configuration with health checks
- Configure frontend service with proper routing
- Set up service dependencies and startup order
- Implement graceful shutdown handling

### Development Environment
- Configure local development service URLs and ports
- Set up environment-specific configuration files
- Implement hot reload and live development features
- Configure logging and debugging for multi-service development

### Azure Deployment Preparation
- Generate Azure Container Apps manifests from Aspire configuration
- Configure environment variables for Azure services
- Set up Azure service connections and authentication
- Prepare infrastructure as code templates for deployment

## Acceptance Criteria

- ✅ `aspire run` starts all services successfully
- ✅ Service discovery allows API and frontend to communicate
- ✅ Health checks report service status correctly
- ✅ Configuration loads properly for different environments
- ✅ Telemetry data visible in Aspire dashboard
- ✅ Services restart properly during development
- ✅ Azure deployment manifests generate correctly
- ✅ All services stop gracefully on shutdown
- ✅ Resource allocation appropriate for development workloads

## Testing Requirements

### Infrastructure Tests (≥85% coverage)
- Service startup and health check validation tests
- Configuration loading and environment handling tests
- Service discovery communication tests
- Graceful shutdown and error recovery tests

### Integration Tests
- Multi-service communication flow tests
- Configuration management across services tests
- Health monitoring and alerting tests
- Azure manifest generation and validation tests

### End-to-End Tests
- Complete application startup through `aspire run`
- Frontend can successfully call backend APIs
- Health monitoring reports accurate service states
- Services recover from temporary failures

## Implementation Notes

- Follow .NET Aspire best practices for service configuration
- Use proper resource allocation for development vs. production
- Implement structured logging across all services
- Configure appropriate timeouts and retry policies
- Ensure secrets management is properly configured

## Files to Create/Modify

- `apphost.cs` (update existing)
- `apphost.settings.template.json`
- `src/agentic-api/appsettings.Development.json`
- `src/agentic-ui/.env.local.template`
- `infra/aspire-manifest.json`
- `infra/azure-container-apps.bicep`
- `tests/integration/AspireOrchestrationTests.cs`

## Definition of Done

- [ ] All acceptance criteria met
- [ ] Services start and communicate properly with `aspire run`
- [ ] Health monitoring shows all services as healthy
- [ ] Configuration properly isolated between environments
- [ ] Azure deployment manifests validate successfully
- [ ] Integration tests pass for multi-service scenarios
- [ ] PR approved by technical reviewer
- [ ] Performance acceptable for development workloads