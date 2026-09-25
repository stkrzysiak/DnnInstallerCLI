---
id: TASK-2
title: Implement site tracking for the list and remove commands
status: To Do
assignee: []
created_date: '2026-08-22 01:30'
labels:
  - 'difficulty:medium'
dependencies:
  - TASK-1
type: feature
ordinal: 2000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
list and remove are placeholder stubs in Program.cs. The CLI needs a registry of installed sites (e.g. a JSON manifest in a well-known location) so list shows real installed sites and remove actually deletes a site's files and registry entry. Depends on install writing to the same registry.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 list shows every site created by install with name, path, and database type; prints a friendly empty-state message when none exist
- [ ] #2 remove <site-name> deletes the site's files and its registry entry, and exits non-zero with a clear error for an unknown site name
- [ ] #3 remove asks for confirmation or requires a --force flag before deleting
<!-- AC:END -->
