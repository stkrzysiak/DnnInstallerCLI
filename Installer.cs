using System;
using System.Data.Common;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DnnInstallerCLI
{
    /// <summary>Raised for any expected install failure; the message is shown to the user.</summary>
    public class InstallException : Exception
    {
        public InstallException(string message, Exception? inner = null) : base(message, inner) { }
    }

    public class InstallOptions
    {
        public const string DefaultDnnVersion = "9.13.7";

        public string SiteName { get; set; } = "";
        public string DatabaseType { get; set; } = "sqlserver";
        public string Server { get; set; } = "localhost";
        public string? DatabaseName { get; set; }
        public string? DbUser { get; set; }
        public string? DbPassword { get; set; }
        public string? ConnectionString { get; set; }
        public string? Package { get; set; }
        public string DnnVersion { get; set; } = DefaultDnnVersion;
        public string? SitesRoot { get; set; }
        public bool VerifyDatabase { get; set; }

        /// <summary>Package source: explicit --package, else the official DNN install zip for --dnn-version.</summary>
        public string PackageSource => Package ??
            $"https://github.com/dnnsoftware/Dnn.Platform/releases/download/v{DnnVersion}/DNN_Platform_{DnnVersion}_Install.zip";
    }

    public static class Installer
    {
        public static readonly string[] SupportedDatabases = { "sqlserver" };

        static readonly Regex SiteNamePattern = new("^[A-Za-z0-9][A-Za-z0-9._-]*$");

        /// <summary>Install a site; returns the created site directory. Throws InstallException on failure.</summary>
        public static async Task<string> InstallAsync(InstallOptions o, Action<string> log, HttpClient? http = null)
        {
            if (!SiteNamePattern.IsMatch(o.SiteName))
                throw new InstallException(
                    $"Invalid site name '{o.SiteName}': use letters, digits, '.', '_' or '-' (must start with a letter or digit).");

            string connectionString = BuildConnectionString(o);

            string root = Path.GetFullPath(o.SitesRoot ?? Directory.GetCurrentDirectory());
            string siteDir = Path.Combine(root, o.SiteName);
            if (Directory.Exists(siteDir) || File.Exists(siteDir))
                throw new InstallException($"Site '{o.SiteName}' already exists at {siteDir}. Remove it or choose another name.");

            if (o.VerifyDatabase)
                await VerifyServerReachable(o.Server, log);

            try
            {
                Directory.CreateDirectory(root);
            }
            catch (Exception e) when (e is UnauthorizedAccessException or IOException)
            {
                throw new InstallException($"Cannot create sites directory {root}: {e.Message}", e);
            }

            string staging = Path.Combine(root, $".{o.SiteName}.installing-{Guid.NewGuid():N}");
            string? downloaded = null;
            try
            {
                string zipPath = await ResolvePackage(o.PackageSource, log, http);
                if (zipPath != o.PackageSource) downloaded = zipPath;

                log($"Extracting {Path.GetFileName(zipPath)} ...");
                Directory.CreateDirectory(staging);
                try
                {
                    ZipFile.ExtractToDirectory(zipPath, staging);
                }
                catch (InvalidDataException e)
                {
                    throw new InstallException($"Package is not a valid zip archive: {e.Message}", e);
                }

                string webConfig = Path.Combine(staging, "web.config");
                if (!File.Exists(webConfig))
                    throw new InstallException("Package does not look like a DNN install package (no web.config at its root).");

                WriteConnectionString(webConfig, connectionString);
                log("Configured SiteSqlServer connection string in web.config.");

                Directory.Move(staging, siteDir);
                return siteDir;
            }
            catch (Exception e) when (e is UnauthorizedAccessException or IOException)
            {
                throw new InstallException($"File system error while installing to {root}: {e.Message}", e);
            }
            finally
            {
                TryDelete(staging);
                if (downloaded != null) TryDeleteFile(downloaded);
            }
        }

        public static string BuildConnectionString(InstallOptions o)
        {
            string db = o.DatabaseType.ToLowerInvariant();
            if (!SupportedDatabases.Contains(db))
                throw new InstallException(
                    $"Unsupported database type '{o.DatabaseType}'. DNN requires SQL Server; supported: {string.Join(", ", SupportedDatabases)}.");

            var b = new DbConnectionStringBuilder();
            if (o.ConnectionString != null)
            {
                try
                {
                    b.ConnectionString = o.ConnectionString;
                }
                catch (ArgumentException e)
                {
                    throw new InstallException($"Invalid --connection-string: {e.Message}", e);
                }
                if (!HasAny(b, "Data Source", "Server", "Address", "Addr", "Network Address"))
                    throw new InstallException("Invalid --connection-string: missing Data Source/Server.");
                if (!HasAny(b, "Initial Catalog", "Database"))
                    throw new InstallException("Invalid --connection-string: missing Initial Catalog/Database.");
                return b.ConnectionString;
            }

            if (string.IsNullOrWhiteSpace(o.Server))
                throw new InstallException("--server must not be empty.");
            if ((o.DbUser == null) != (o.DbPassword == null))
                throw new InstallException("--db-user and --db-password must be given together.");

            b["Data Source"] = o.Server;
            b["Initial Catalog"] = o.DatabaseName ?? o.SiteName;
            if (o.DbUser != null)
            {
                b["User ID"] = o.DbUser;
                b["Password"] = o.DbPassword;
            }
            else
            {
                b["Integrated Security"] = "True";
            }
            return b.ConnectionString;
        }

        static bool HasAny(DbConnectionStringBuilder b, params string[] keys) =>
            keys.Any(k => b.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v?.ToString()));

        /// <summary>Set SiteSqlServer in both connectionStrings and appSettings (DNN reads both).</summary>
        public static void WriteConnectionString(string webConfigPath, string connectionString)
        {
            XDocument doc;
            try
            {
                doc = XDocument.Load(webConfigPath, LoadOptions.PreserveWhitespace);
            }
            catch (System.Xml.XmlException e)
            {
                throw new InstallException($"web.config in package is not valid XML: {e.Message}", e);
            }

            var configuration = doc.Root;
            if (configuration == null || configuration.Name.LocalName != "configuration")
                throw new InstallException("web.config in package has no <configuration> root element.");

            var cs = GetOrAdd(configuration, "connectionStrings");
            var csAdd = cs.Elements("add").FirstOrDefault(e => (string?)e.Attribute("name") == "SiteSqlServer");
            if (csAdd == null)
            {
                csAdd = new XElement("add", new XAttribute("name", "SiteSqlServer"));
                cs.Add(csAdd);
            }
            csAdd.SetAttributeValue("connectionString", connectionString);
            csAdd.SetAttributeValue("providerName", "System.Data.SqlClient");

            var app = GetOrAdd(configuration, "appSettings");
            var appAdd = app.Elements("add").FirstOrDefault(e => (string?)e.Attribute("key") == "SiteSqlServer");
            if (appAdd == null)
            {
                appAdd = new XElement("add", new XAttribute("key", "SiteSqlServer"));
                app.Add(appAdd);
            }
            appAdd.SetAttributeValue("value", connectionString);

            doc.Save(webConfigPath, SaveOptions.DisableFormatting);
        }

        static XElement GetOrAdd(XElement parent, string name)
        {
            var e = parent.Element(name);
            if (e == null)
            {
                e = new XElement(name);
                parent.AddFirst(e);
            }
            return e;
        }

        static async Task<string> ResolvePackage(string source, Action<string> log, HttpClient? http)
        {
            if (Uri.TryCreate(source, UriKind.Absolute, out var uri) && (uri.Scheme == "http" || uri.Scheme == "https"))
            {
                string tmp = Path.Combine(Path.GetTempPath(), $"dnn-installer-{Guid.NewGuid():N}.zip");
                log($"Downloading {uri} ...");
                var client = http ?? new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
                try
                {
                    using var resp = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
                    if (!resp.IsSuccessStatusCode)
                        throw new InstallException($"Download failed: {uri} returned HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}.");
                    await using var fs = File.Create(tmp);
                    await resp.Content.CopyToAsync(fs);
                }
                catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
                {
                    TryDeleteFile(tmp);
                    throw new InstallException($"Download failed: {uri}: {e.Message}", e);
                }
                catch (InstallException)
                {
                    TryDeleteFile(tmp);
                    throw;
                }
                finally
                {
                    if (http == null) client.Dispose();
                }
                return tmp;
            }

            if (!File.Exists(source))
                throw new InstallException($"Package not found: {source}");
            log($"Using local package {source}");
            return source;
        }

        static async Task VerifyServerReachable(string server, Action<string> log)
        {
            // SQL Server "host,port" or "host\instance" forms; instances use SQL Browser so only test the host.
            string host = server;
            int port = 1433;
            int comma = server.IndexOf(',');
            if (comma >= 0)
            {
                host = server[..comma];
                if (!int.TryParse(server[(comma + 1)..].Trim(), out port))
                    throw new InstallException($"Invalid port in --server '{server}'.");
            }
            int slash = host.IndexOf('\\');
            if (slash >= 0) host = host[..slash];
            if (host is "." or "(local)") host = "localhost";

            log($"Checking database server {host}:{port} ...");
            using var tcp = new TcpClient();
            try
            {
                var connect = tcp.ConnectAsync(host, port);
                if (await Task.WhenAny(connect, Task.Delay(TimeSpan.FromSeconds(10))) != connect)
                    throw new InstallException($"Database server {host}:{port} did not respond within 10s.");
                await connect;
            }
            catch (SocketException e)
            {
                throw new InstallException($"Cannot reach database server {host}:{port}: {e.Message}", e);
            }
        }

        static void TryDelete(string dir)
        {
            try { if (Directory.Exists(dir)) Directory.Delete(dir, true); } catch { /* best effort */ }
        }

        static void TryDeleteFile(string file)
        {
            try { if (File.Exists(file)) File.Delete(file); } catch { /* best effort */ }
        }
    }
}
