---
id: TASK-8
title: Add test project with unit and integration coverage for CLI commands
status: Done
assignee: []
created_date: '2026-08-22 01:30'
updated_date: '2026-11-04 21:10'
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
- [x] #1 A test project exists and runs via dotnet test
- [x] #2 Unit tests cover command dispatch and argument parsing, including unknown commands and missing arguments
- [x] #3 Integration tests execute the CLI binary and assert on stdout and exit codes for help, install (stub or real), list, and remove
- [x] #4 All tests pass locally and in CI
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
tests/DnnInstallerCLI.Tests (xUnit, net8): 14 unit tests over Cli.Run dispatch/parsing incl. unknown command + missing args, 5 integration tests executing the built DLL asserting stdout/stderr/exit codes. 19/19 locally and in CI (run green 2026-11-04). Required making Cli public with int exit codes + excluding tests/ from the app csproj glob.
<!-- SECTION:NOTES:END -->
