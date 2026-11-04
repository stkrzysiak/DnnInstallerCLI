# DnnInstallerCLI

A command-line tool for installing and managing DNN (DotNetNuke) sites.

## Installation

### As a dotnet global tool (recommended)

Requires the [.NET SDK](https://dotnet.microsoft.com/download):

```bash
dotnet tool install --global DnnInstallerCLI
dnn-installer help
```

To update later:

```bash
dotnet tool update --global DnnInstallerCLI
```

### From a GitHub release binary

Download the self-contained binary for your platform from the
[releases page](https://github.com/stkrzysiak/DnnInstallerCLI/releases)
(`win-x64`, `linux-x64`, or `osx-x64`), extract it, and run it directly —
no .NET runtime required:

```bash
# Linux/macOS
tar -xzf DnnInstallerCLI-*-linux-x64.tar.gz
./DnnInstallerCLI help
```

On Windows, extract the `.zip` and run `DnnInstallerCLI.exe`.

## Usage

```
dnn-installer install <site-name> [options]   Install a new DNN site
dnn-installer list                            List installed sites
dnn-installer remove <site-name>              Remove a site
dnn-installer version                         Print the version
dnn-installer help                            Show help
```

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Licensed under the
[MIT License](LICENSE).
