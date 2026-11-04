---
id: TASK-5
title: Establish versioning scheme and changelog
status: Done
assignee: []
created_date: '2026-08-22 01:30'
updated_date: '2026-11-04 21:10'
labels:
  - 'difficulty:easy'
dependencies: []
type: chore
ordinal: 5000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The csproj has no version metadata and there is no changelog. Adopt semantic versioning, set Version in DnnInstallerCLI.csproj, add a Keep a Changelog-style CHANGELOG.md, and add a version command/flag to the CLI so users can report which build they are running.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 CHANGELOG.md exists following the Keep a Changelog format with an Unreleased section
- [x] #2 DnnInstallerCLI.csproj declares a semantic Version property
- [x] #3 Running the CLI with --version prints the assembly version
- [x] #4 The release process notes describe bumping the version and moving Unreleased entries on each release
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
CHANGELOG.md in Keep a Changelog format with Unreleased section; csproj already declared Version 0.1.0; version/--version prints 0.1.0 (verified); release steps added to CONTRIBUTING.md Releasing section.
<!-- SECTION:NOTES:END -->
