---
id: TASK-6
title: Write README with installation and usage documentation
status: Done
assignee: []
created_date: '2026-08-22 01:30'
updated_date: '2026-11-04 21:10'
labels:
  - 'difficulty:easy'
dependencies: []
type: docs
ordinal: 6000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The repo has no README.md, so newcomers have no idea what the tool does or how to use it. Write a README covering what DnnInstallerCLI is (a CLI for installing/managing DNN sites), prerequisites (.NET 6 SDK), build-from-source steps, and usage of the install/list/remove commands with examples mirroring the built-in help text.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 README.md exists with a one-paragraph project summary and prerequisites
- [x] #2 README documents building/running from source with dotnet commands
- [x] #3 Each command (install, list, remove) has a usage example matching the actual CLI behavior
- [x] #4 README links to CONTRIBUTING.md and states the license
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
README predated this task (summary, prerequisites, dotnet tool + release binary + from-source instructions, per-command usage, CONTRIBUTING/MIT links). Added the version command to the usage block; all ACs verified against actual CLI output 2026-11-04.
<!-- SECTION:NOTES:END -->
