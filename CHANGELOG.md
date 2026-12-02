# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- `install` now performs a real installation: downloads the DNN Platform
  install zip (`--dnn-version`, default 9.13.7) or uses `--package`, extracts
  it into `--path/<site-name>`, and writes the SiteSqlServer connection string
  (from `--server`, `--db-name`, `--db-user`/`--db-password`, or
  `--connection-string`) into `web.config`. `--verify-db` checks the database
  server is reachable. Failures exit 1 with a clear error and clean up.
- `version` / `--version` command printing the semantic version.
- xUnit test project (`tests/DnnInstallerCLI.Tests`): unit coverage of command
  dispatch and argument parsing, plus integration tests running the built CLI.
- GitHub Actions CI building and testing every push and pull request.

### Changed

- Commands now return proper exit codes: unknown commands and missing
  arguments exit 1 and print their error to stderr.

## [0.1.0] - 2026-11-04

### Added

- Initial CLI skeleton: `install <site-name> [--database <type>]
  [--server <name>]`, `list`, `remove <site-name>`, `help`.
- Packaging as a dotnet global tool (`dnn-installer`) and self-contained
  release binaries via the tag-triggered Release workflow.
