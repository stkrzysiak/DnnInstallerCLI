---
id: TASK-1
title: Implement real DNN site installation in the install command
status: In Progress
assignee: []
created_date: '2026-08-22 01:29'
updated_date: '2026-12-02 19:05'
labels:
  - 'difficulty:hard'
  - 'agent:tier1'
  - 'agent:running:cloud-1'
dependencies: []
type: feature
ordinal: 1000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The install command currently only prints its parsed arguments and a placeholder message (Program.cs TODO). Implement the actual installation flow so the CLI delivers its core purpose: download/extract a DNN release, create the site directory, configure the database connection (per --database), and set up the site on the target --server. Without this the tool is a stub.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Running install <site-name> produces a DNN site directory with the release payload extracted
- [ ] #2 The --database option provisions or validates a database connection and writes it into the site configuration
- [ ] #3 The --server option is honored, with localhost as the default
- [ ] #4 Failures (network, permissions, duplicate site name) exit non-zero with a clear error message
- [ ] #5 Help text reflects the implemented options
<!-- AC:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Agent attempt 2026-12-02T14:00:12 -- tier=new worker=pro2000 elapsed=1800s turns=None outcome=timeout branch=agent/TASK-1-new
wall-clock budget exceeded
<!-- SECTION:NOTES:END -->
