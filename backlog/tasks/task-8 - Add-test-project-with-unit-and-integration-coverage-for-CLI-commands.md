---
id: TASK-8
title: Add test project with unit and integration coverage for CLI commands
status: To Do
assignee: []
created_date: '2026-08-22 01:30'
labels:
  - 'difficulty:medium'
dependencies: []
type: task
ordinal: 8000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
There are no tests at all. Add an xUnit (or similar) test project to the solution covering argument parsing and command dispatch (unknown command, missing site name, --database/--server parsing), plus integration tests that run the built CLI end-to-end against a temp directory and assert on output and exit codes. This is a prerequisite for CI to be meaningful.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A test project exists and runs via dotnet test
- [ ] #2 Unit tests cover command dispatch and argument parsing, including unknown commands and missing arguments
- [ ] #3 Integration tests execute the CLI binary and assert on stdout and exit codes for help, install (stub or real), list, and remove
- [ ] #4 All tests pass locally and in CI
<!-- AC:END -->
