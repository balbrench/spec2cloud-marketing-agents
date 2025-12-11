#!/bin/bash

# Complete GitHub Issue Delegation Script for Spec2Cloud Marketing Agents
# This script creates GitHub issues for all 10 implementation tasks and assigns them to GitHub Copilot

# Prerequisites: gh auth login --web

echo "Creating GitHub issues for task delegation..."

# Issue #1: Backend API Scaffolding
gh issue create \
  --title "Implement Backend API Scaffolding" \
  --label "feature,backend,priority:critical,scaffolding" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 001  
**Priority:** Critical  
**Dependencies:** None (foundation task)

## Description

Create the foundational backend API structure following Clean Architecture patterns with Microsoft Agent Framework integration.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **FRD:** [AI Chat Interface](./specs/features/ai-chat-interface.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/001-task-backend-api-scaffolding.md](./specs/tasks/001-task-backend-api-scaffolding.md)

## Acceptance Criteria

- ✅ API project builds without errors
- ✅ Swagger UI accessible at `/swagger` endpoint
- ✅ Health check endpoint returns 200 OK
- ✅ Microsoft Agent Framework services registered
- ✅ CORS configured for frontend integration

## Testing Requirements

- Unit tests with ≥85% coverage
- Integration tests for health checks and middleware
- OpenAPI specification validation

## Files to Implement

- `src/agentic-api/Controllers/BaseController.cs`
- `src/agentic-api/Models/Campaign/*.cs`
- `src/agentic-api/Services/IAgentService.cs`
- `src/agentic-api/Middleware/ErrorHandlingMiddleware.cs`
- `tests/agentic-api-tests/Unit/ServiceRegistrationTests.cs`
EOF
)

# Issue #2: Frontend Application Scaffolding
gh issue create \
  --title "Implement Frontend Application Scaffolding" \
  --label "feature,frontend,priority:critical,scaffolding" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 002  
**Priority:** Critical  
**Dependencies:** None (foundation task)

## Description

Create foundational frontend application structure using Next.js 16 with React 19, TypeScript, and CopilotKit.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **FRD:** [AI Chat Interface](./specs/features/ai-chat-interface.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/002-task-frontend-app-scaffolding.md](./specs/tasks/002-task-frontend-app-scaffolding.md)

## Acceptance Criteria

- ✅ Next.js application starts without errors
- ✅ TypeScript compilation passes
- ✅ CopilotKit chat interface renders
- ✅ API client connects to backend health check
- ✅ Responsive design works on mobile and desktop

## Testing Requirements

- Unit tests with ≥85% coverage
- Integration tests for CopilotKit and API integration
- E2E tests for chat interface functionality

## Files to Implement

- `src/agentic-ui/app/layout.tsx`
- `src/agentic-ui/components/Chat/ChatInterface.tsx`
- `src/agentic-ui/lib/api-client.ts`
- `src/agentic-ui/hooks/useApi.ts`
EOF
)

# Issue #3: Documentation Structure Setup
gh issue create \
  --title "Setup Documentation Structure with MkDocs" \
  --label "feature,documentation,priority:high,scaffolding" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 003  
**Priority:** High  
**Dependencies:** None (foundation task)

## Description

Create comprehensive documentation structure using MkDocs with Material theme following AGENTS.md standards.

## Related Documentation

- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/003-task-documentation-structure-setup.md](./specs/tasks/003-task-documentation-structure-setup.md)

## Acceptance Criteria

- ✅ MkDocs serves documentation locally without errors
- ✅ Material theme renders properly with navigation
- ✅ ADR framework established
- ✅ API documentation integration configured

## Files to Implement

- `mkdocs.yml`
- `docs/index.md`
- `docs/getting-started/installation.md`
- `specs/adr/0001-use-mkdocs-for-documentation.md`
- `.github/workflows/docs.yml`
EOF
)

# Issue #4: Infrastructure Configuration with .NET Aspire
gh issue create \
  --title "Configure Infrastructure with .NET Aspire" \
  --label "feature,infrastructure,priority:critical" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 004  
**Priority:** Critical  
**Dependencies:** 001-task-backend-api-scaffolding, 002-task-frontend-app-scaffolding

## Description

Configure .NET Aspire orchestration for local development with service discovery and Azure deployment preparation.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/004-task-infrastructure-aspire-configuration.md](./specs/tasks/004-task-infrastructure-aspire-configuration.md)

## Acceptance Criteria

- ✅ `aspire run` starts all services successfully
- ✅ Service discovery allows API and frontend communication
- ✅ Health checks report service status correctly
- ✅ Azure deployment manifests generate correctly

## Files to Implement

- `apphost.cs` (update existing)
- `apphost.settings.template.json`
- `infra/aspire-manifest.json`
- `infra/azure-container-apps.bicep`
EOF
)

# Issue #5: Campaign Input and Management API
gh issue create \
  --title "Implement Campaign Input and Management API" \
  --label "feature,backend,priority:high" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 005  
**Priority:** High  
**Dependencies:** 001-task-backend-api-scaffolding

## Description

Implement REST API endpoints for campaign input, validation, and management with session-based storage.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **FRD:** [Marketing Campaign Workflow](./specs/features/marketing-campaign-workflow.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/005-task-campaign-input-management-api.md](./specs/tasks/005-task-campaign-input-management-api.md)

## Acceptance Criteria

- ✅ All API endpoints respond with appropriate HTTP status codes
- ✅ Campaign creation accepts all required parameters
- ✅ Input validation returns clear error messages
- ✅ Campaign data persists in memory cache during session

## Files to Implement

- `src/agentic-api/Controllers/CampaignsController.cs`
- `src/agentic-api/Models/Campaign/Campaign.cs`
- `src/agentic-api/Services/CampaignService.cs`
- `src/agentic-api/Validators/CampaignRequestValidator.cs`
EOF
)

# Issue #6: AI Agent Workflow Implementation
gh issue create \
  --title "Implement AI Agent Workflow System" \
  --label "feature,backend,priority:critical,ai" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 006  
**Priority:** Critical  
**Dependencies:** 001-task-backend-api-scaffolding, 005-task-campaign-input-management-api

## Description

Implement multi-agent workflow orchestration with four specialized agents using Microsoft Agent Framework.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **FRD:** [Multi-Agent Workflow Orchestration](./specs/features/multi-agent-workflow-orchestration.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/006-task-ai-agent-workflow-implementation.md](./specs/tasks/006-task-ai-agent-workflow-implementation.md)

## Acceptance Criteria

- ✅ All four agents (Planner, Copywriter, Designer, Reviewer) implemented
- ✅ Agent workflow executes sequentially
- ✅ Agent handoffs work with proper data transformation
- ✅ Azure OpenAI integration works for all agents

## Files to Implement

- `src/agentic-api/Agents/CampaignPlannerAgent.cs`
- `src/agentic-api/Agents/CopywriterAgent.cs`
- `src/agentic-api/Agents/DesignerAgent.cs`
- `src/agentic-api/Agents/ReviewerAgent.cs`
- `src/agentic-api/Services/WorkflowOrchestrator.cs`
EOF
)

# Issue #7: Campaign Creation Frontend Interface
gh issue create \
  --title "Implement Campaign Creation Frontend Interface" \
  --label "feature,frontend,priority:high" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 007  
**Priority:** High  
**Dependencies:** 002-task-frontend-app-scaffolding, 005-task-campaign-input-management-api

## Description

Implement frontend user interface for campaign creation using CopilotKit integrated with backend campaign API.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **FRD:** [AI Chat Interface](./specs/features/ai-chat-interface.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/007-task-campaign-creation-frontend.md](./specs/tasks/007-task-campaign-creation-frontend.md)

## Acceptance Criteria

- ✅ CopilotKit chat interface accepts campaign input
- ✅ Guided conversation collects required parameters
- ✅ Real-time progress updates show workflow status
- ✅ Campaign results display with copy and design elements

## Files to Implement

- `src/agentic-ui/components/Campaign/CampaignCreationChat.tsx`
- `src/agentic-ui/components/Campaign/ProgressTracker.tsx`
- `src/agentic-ui/components/Campaign/CampaignResults.tsx`
- `src/agentic-ui/hooks/useCampaignCreation.ts`
EOF
)

# Issue #8: Real-Time Progress Tracking System
gh issue create \
  --title "Implement Real-Time Progress Tracking with SignalR" \
  --label "feature,backend,frontend,priority:medium" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 008  
**Priority:** Medium  
**Dependencies:** 006-task-ai-agent-workflow-implementation, 007-task-campaign-creation-frontend

## Description

Implement real-time progress tracking for agent workflow execution using SignalR for live updates.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **FRD:** [Real-Time Progress Tracking](./specs/features/real-time-progress-tracking.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/008-task-realtime-progress-tracking.md](./specs/tasks/008-task-realtime-progress-tracking.md)

## Acceptance Criteria

- ✅ SignalR Hub broadcasts progress events to connected clients
- ✅ Frontend receives real-time updates for active campaigns
- ✅ Connection recovery works for temporary disconnections
- ✅ Multiple users can track their respective campaigns

## Files to Implement

- `src/agentic-api/Hubs/WorkflowProgressHub.cs`
- `src/agentic-api/Services/ProgressPublisher.cs`
- `src/agentic-ui/services/signalRService.ts`
- `src/agentic-ui/hooks/useWorkflowProgress.ts`
EOF
)

# Issue #9: Campaign Output Delivery System
gh issue create \
  --title "Implement Campaign Output Delivery System" \
  --label "feature,backend,priority:high" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 009  
**Priority:** High  
**Dependencies:** 006-task-ai-agent-workflow-implementation

## Description

Implement campaign output delivery system that packages and serves completed marketing materials in multiple formats.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **FRD:** [Campaign Output Delivery](./specs/features/campaign-output-delivery.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/009-task-campaign-output-delivery.md](./specs/tasks/009-task-campaign-output-delivery.md)

## Acceptance Criteria

- ✅ Campaign materials generated in all required formats (text, HTML, markdown, JSON)
- ✅ Direct file download works for all formats
- ✅ Session-based security prevents unauthorized access
- ✅ Generated content meets quality standards

## Files to Implement

- `src/agentic-api/Controllers/CampaignOutputController.cs`
- `src/agentic-api/Services/OutputGenerator.cs`
- `src/agentic-api/Services/FileDeliveryService.cs`
- `src/agentic-api/Models/Output/CampaignOutput.cs`
EOF
)

# Issue #10: Error Handling and Recovery System
gh issue create \
  --title "Implement Error Handling and Recovery System" \
  --label "feature,backend,frontend,priority:medium" \
  --assignee "@github-copilot[bot]" \
  --body-file <(cat << 'EOF'
## Task Overview

**Task ID:** 010  
**Priority:** Medium  
**Dependencies:** 006-task-ai-agent-workflow-implementation, 007-task-campaign-creation-frontend

## Description

Implement comprehensive error handling and recovery mechanisms for AI agent failures and API service errors.

## Related Documentation

- **PRD:** [specs/prd.md](./specs/prd.md)
- **FRD:** [Error Handling Recovery](./specs/features/error-handling-recovery.md)
- **Standards:** [AGENTS.md](./AGENTS.md)
- **Task Specification:** [specs/tasks/010-task-error-handling-recovery.md](./specs/tasks/010-task-error-handling-recovery.md)

## Acceptance Criteria

- ✅ Global error handling catches unhandled exceptions
- ✅ Agent failures trigger automatic retry with exponential backoff
- ✅ Frontend displays user-friendly error messages
- ✅ Workflow state preserved and recoverable after failures

## Files to Implement

- `src/agentic-api/Middleware/GlobalExceptionHandlingMiddleware.cs`
- `src/agentic-api/Services/AgentRetryService.cs`
- `src/agentic-ui/components/Error/ErrorBoundary.tsx`
- `src/agentic-ui/hooks/useErrorRecovery.ts`
EOF
)

echo "All GitHub issues created successfully!"
echo "Issues will be automatically assigned to @github-copilot[bot]"
echo ""
echo "Next steps:"
echo "1. Monitor GitHub repository for new branches and PRs"
echo "2. Review pull requests created by GitHub Copilot"
echo "3. Update task files with issue links once issues are created"