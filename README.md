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

### Installing a site

`install` downloads the official DNN Platform install zip (default 9.13.7,
change with `--dnn-version`), extracts it into `<path>/<site-name>`, and
writes the `SiteSqlServer` connection string into the site's `web.config`
(both `connectionStrings` and `appSettings`). DNN only runs on SQL Server, so
`sqlserver` is the only `--database` type. The database itself is created by
the DNN install wizard on first browse (`/Install/Install.aspx`), so the SQL
login you configure needs rights to create it, or you create it beforehand.

```bash
# Windows auth against localhost, database named after the site
dnn-installer install mysite

# SQL login on a remote server, checking the server is reachable first
dnn-installer install mysite --server db01,1433 --db-user dnn --db-password secret --verify-db

# Offline: use a zip you already have, install under /srv/sites
dnn-installer install mysite --package ./DNN_Platform_9.13.7_Install.zip --path /srv/sites
```

Every failure (download error, unreadable package, permission problem,
existing site directory, invalid connection string, unreachable server with
`--verify-db`) prints `Error: ...` to stderr and exits 1, leaving no partial
site directory behind. Run `dnn-installer help` for the full option list.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Licensed under the
[MIT License](LICENSE).
