---
id: TASK-5
title: Establish versioning scheme and changelog
status: To Do
assignee: []
created_date: '2026-08-22 01:30'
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
- [ ] #1 CHANGELOG.md exists following the Keep a Changelog format with an Unreleased section
- [ ] #2 DnnInstallerCLI.csproj declares a semantic Version property
- [ ] #3 Running the CLI with --version prints the assembly version
- [ ] #4 The release process notes describe bumping the version and moving Unreleased entries on each release
<!-- AC:END -->
