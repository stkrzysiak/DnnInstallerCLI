---
id: TASK-3
title: Add GitHub Actions CI to build and test on pull requests
status: Done
assignee: []
created_date: '2026-08-22 01:30'
updated_date: '2026-11-04 21:10'
labels:
  - 'difficulty:easy'
dependencies: []
type: chore
ordinal: 3000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The repo has no CI. Add a GitHub Actions workflow that restores, builds, and runs tests for the .NET project on every pull request and push to main, so regressions are caught before merge. Also add a standard .NET .gitignore so bin/ and obj/ artifacts stay out of the repo.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A workflow in .github/workflows runs dotnet build and dotnet test on pushes to main and on pull requests
- [ ] #2 The workflow fails the check when the build or any test fails
- [ ] #3 A .gitignore excludes bin/, obj/, and IDE artifacts
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Repo created public at github.com/stkrzysiak/DnnInstallerCLI (MIT, README already advertised this URL) and pushed. ci.yml builds + runs dotnet test on push/PR; first run green 2026-11-04.
<!-- SECTION:NOTES:END -->
