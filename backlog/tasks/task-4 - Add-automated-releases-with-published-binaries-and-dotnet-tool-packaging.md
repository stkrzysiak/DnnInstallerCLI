---
id: TASK-4
title: Add automated releases with published binaries and dotnet tool packaging
status: In Progress
assignee:
  - '@stkrzysiak'
created_date: '2026-08-22 01:30'
updated_date: '2026-09-10 00:23'
labels:
  - 'difficulty:medium'
  - human
dependencies:
  - TASK-3
type: chore
ordinal: 4000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
There is no release process. Add a tag-triggered GitHub Actions workflow that publishes self-contained binaries (win-x64 at minimum, ideally linux-x64/osx-x64) to a GitHub Release, and packages the CLI as a dotnet global tool pushed to NuGet.org. Requires a maintainer to create a NuGet.org API key and store it as a repository secret.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Pushing a v* tag creates a GitHub Release with attached platform binaries
- [x] #2 The project packs as a dotnet global tool (PackAsTool) and installs via dotnet tool install
- [ ] #3 The workflow pushes the package to NuGet.org using a NUGET_API_KEY repository secret
- [x] #4 README documents how to install from a release or via dotnet tool
<!-- AC:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Add PackAsTool/ToolCommandName/package metadata to DnnInstallerCLI.csproj
2. Add .github/workflows/release.yml triggered on v* tags: publish self-contained win-x64/linux-x64/osx-x64 binaries, attach to a GitHub Release, dotnet pack and push to NuGet.org using NUGET_API_KEY secret; version derived from the tag
3. Document install-from-release and dotnet tool install in README.md
4. Verify locally: dotnet pack + dotnet tool install from local source; validate workflow YAML with actionlint
5. Tag-run and NuGet push cannot be verified without a real tag and NUGET_API_KEY secret - leave those ACs for a maintainer
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Implemented .github/workflows/release.yml (tag-triggered on v*): matrix job publishes self-contained single-file binaries for win-x64/linux-x64/osx-x64 (version derived from the tag), a nuget job packs the tool, smoke-installs it from the local package, and pushes to NuGet.org with the NUGET_API_KEY secret (--skip-duplicate), and a release job attaches all archives plus the nupkg to a GitHub Release via softprops/action-gh-release. csproj now sets PackAsTool, ToolCommandName=dnn-installer, package metadata, RollForward=Major (net6.0 tool runs on newer runtimes), and InvariantGlobalization=true (self-contained binaries do not need system ICU). README.md documents both install paths.

Verified locally with dotnet SDK 8.0.424: dotnet pack produced DnnInstallerCLI.0.1.0.nupkg with DotnetTool package type; dotnet tool install --add-source from that package succeeded and dnn-installer help runs (AC #2). Self-contained linux-x64 single-file publish runs standalone. Workflow passes actionlint 1.7.12 with no findings. AC #1 and #3 cannot be verified without a pushed v* tag and a real NUGET_API_KEY repository secret.
<!-- SECTION:NOTES:END -->

## Comments

<!-- COMMENTS:BEGIN -->
author: @stkrzysiak
created: 2026-09-10 00:23
---
Maintainer steps to finish: 1) create a NuGet.org API key scoped to push DnnInstallerCLI and add it as the NUGET_API_KEY repository secret; 2) push a v* tag (e.g. git tag v0.1.0 && git push origin v0.1.0) and confirm the workflow creates the GitHub Release with binaries and pushes the package; then check AC #1 and #3 and mark the task Done.
---
<!-- COMMENTS:END -->
