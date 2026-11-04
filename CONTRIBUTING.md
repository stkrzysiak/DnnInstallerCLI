# Contributing to DnnInstallerCLI

Thanks for your interest in contributing. This document covers how to report
issues, build and test the project locally, and submit changes.

## Reporting issues

File bugs and feature requests on the GitHub issue tracker:
<https://github.com/stkrzysiak/DnnInstallerCLI/issues>

For bugs, please include:

- The command you ran and its full output.
- What you expected to happen versus what actually happened.
- Your OS and .NET SDK version (`dotnet --info`).

Search existing issues first to avoid duplicates. For larger feature ideas,
open an issue to discuss the approach before writing code.

## Building and testing locally

You need the [.NET SDK](https://dotnet.microsoft.com/download) (8.0 or later
works; the project targets `net6.0`).

```bash
git clone https://github.com/stkrzysiak/DnnInstallerCLI.git
cd DnnInstallerCLI

# Build
dotnet build

# Run the CLI
dotnet run -- help

# Run tests (once a test project exists)
dotnet test

# Pack as a dotnet tool
dotnet pack -c Release
```

## Submitting pull requests

1. Fork the repository and create a topic branch off `main`.
2. Make your changes in focused commits with clear messages.
3. Ensure `dotnet build` (and `dotnet test`, where applicable) pass locally.
4. Open a pull request against `main` describing what the change does and
   why. Link any related issues.
5. Keep PRs small and single-purpose; large or mixed PRs take longer to
   review.

By contributing, you agree that your contributions are licensed under the
[MIT License](LICENSE) that covers this project.

## Releasing

1. Bump `<Version>` in `DnnInstallerCLI.csproj` (semantic versioning).
2. Move the `Unreleased` entries in `CHANGELOG.md` under a new
   `## [x.y.z] - YYYY-MM-DD` heading, leaving `Unreleased` empty.
3. Commit, then tag `vx.y.z` and push the tag; the Release workflow builds the
   binaries and publishes the GitHub release.
