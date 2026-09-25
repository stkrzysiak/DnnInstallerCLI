---
id: TASK-7
title: Add LICENSE and contribution guidelines
status: Done
assignee:
  - '@stkrzysiak'
created_date: '2026-08-22 01:30'
updated_date: '2026-09-10 00:21'
labels:
  - 'difficulty:easy'
  - human
dependencies: []
type: docs
ordinal: 7000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
As a FOSS project the repo must carry a license, and it currently has none, meaning nobody can legally use or contribute to it. A maintainer must choose and approve the license (e.g. MIT). Add the LICENSE file plus a short CONTRIBUTING.md covering how to file issues, run the build/tests, and submit PRs.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 LICENSE file exists with a maintainer-approved OSI license
- [x] #2 DnnInstallerCLI.csproj sets PackageLicenseExpression to match
- [x] #3 CONTRIBUTING.md explains issue reporting, local build/test steps, and the PR process
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Add MIT LICENSE (per maintainer direction) with Steve Krzysiak as copyright holder
2. Set PackageLicenseExpression=MIT in DnnInstallerCLI.csproj
3. Write CONTRIBUTING.md covering issue reporting, local build/test, and PR process
4. Verify: LICENSE present, csproj builds, CONTRIBUTING covers all three areas
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Added MIT LICENSE (copyright Steve Krzysiak) per maintainer direction to use MIT. Set PackageLicenseExpression=MIT in DnnInstallerCLI.csproj; verified via dotnet pack (nuspec contains <license type="expression">MIT</license>). Added CONTRIBUTING.md covering issue reporting (GitHub issues, what to include), local build/run/test/pack commands, and the PR process. dotnet build -c Release passes with 0 errors.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added MIT LICENSE, CONTRIBUTING.md, and PackageLicenseExpression=MIT in the csproj. Verified with dotnet build/pack (nuspec shows MIT expression) and by review of CONTRIBUTING.md content against the AC.
<!-- SECTION:FINAL_SUMMARY:END -->
