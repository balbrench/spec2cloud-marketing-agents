#!/bin/bash

# Update Task Files with GitHub Issue Links
# Run this script after creating GitHub issues to add links to task specification files

echo "Updating task files with GitHub issue links..."

# Array of task files and their corresponding issue numbers
declare -A TASK_ISSUES
TASK_ISSUES[001]="Backend API Scaffolding"
TASK_ISSUES[002]="Frontend Application Scaffolding" 
TASK_ISSUES[003]="Documentation Structure Setup"
TASK_ISSUES[004]="Infrastructure Configuration"
TASK_ISSUES[005]="Campaign Input and Management API"
TASK_ISSUES[006]="AI Agent Workflow Implementation"
TASK_ISSUES[007]="Campaign Creation Frontend Interface"
TASK_ISSUES[008]="Real-Time Progress Tracking System"
TASK_ISSUES[009]="Campaign Output Delivery System"
TASK_ISSUES[010]="Error Handling and Recovery System"

# Get list of issues created for this repository
REPO_URL="https://github.com/EmeaAppGbb/spec2cloud-marketing-agents"

# Function to add issue link to task file
update_task_file() {
    local task_id=$1
    local issue_number=$2
    local task_file="specs/tasks/${task_id}-task-*.md"
    
    # Find the actual task file (handling wildcard)
    for file in $task_file; do
        if [ -f "$file" ]; then
            # Add GitHub issue link at the top after the title
            sed -i "2i\\**GitHub Issue:** [#${issue_number}](${REPO_URL}/issues/${issue_number})\n" "$file"
            echo "Updated $file with issue #${issue_number}"
        fi
    done
}

# Get current GitHub issues and match them to tasks
echo "Fetching GitHub issues..."
ISSUES=$(gh issue list --limit 20 --json number,title)

# Parse issues and update corresponding task files
echo "$ISSUES" | jq -r '.[] | "\(.number)|\(.title)"' | while IFS='|' read -r issue_number title; do
    case "$title" in
        "Implement Backend API Scaffolding")
            update_task_file "001" "$issue_number"
            ;;
        "Implement Frontend Application Scaffolding")
            update_task_file "002" "$issue_number"
            ;;
        "Setup Documentation Structure with MkDocs")
            update_task_file "003" "$issue_number"
            ;;
        "Configure Infrastructure with .NET Aspire")
            update_task_file "004" "$issue_number"
            ;;
        "Implement Campaign Input and Management API")
            update_task_file "005" "$issue_number"
            ;;
        "Implement AI Agent Workflow System")
            update_task_file "006" "$issue_number"
            ;;
        "Implement Campaign Creation Frontend Interface")
            update_task_file "007" "$issue_number"
            ;;
        "Implement Real-Time Progress Tracking with SignalR")
            update_task_file "008" "$issue_number"
            ;;
        "Implement Campaign Output Delivery System")
            update_task_file "009" "$issue_number"
            ;;
        "Implement Error Handling and Recovery System")
            update_task_file "010" "$issue_number"
            ;;
    esac
done

echo "Task files updated with GitHub issue links!"