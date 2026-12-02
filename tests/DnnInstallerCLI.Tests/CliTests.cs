using System.Xml.Linq;
using System.Text.RegularExpressions;
using DnnInstallerCLI;
using Xunit;

namespace DnnInstallerCLI.Tests;

/// <summary>Unit tests: command dispatch and argument parsing via Cli.Run.</summary>
[Collection("console")]
public class CliTests
{
    static async Task<(int ExitCode, string Stdout, string Stderr)> Run(params string[] args)
    {
        var stdout = new StringWriter();
        var stderr = new StringWriter();
        var oldOut = Console.Out;
        var oldErr = Console.Error;
        Console.SetOut(stdout);
        Console.SetError(stderr);
        try
        {
            int code = await Cli.Run(args);
            return (code, stdout.ToString(), stderr.ToString());
        }
        finally
        {
            Console.SetOut(oldOut);
            Console.SetError(oldErr);
        }
    }

    [Fact]
    public async Task NoArguments_ShowsHelp_ExitsZero()
    {
        var r = await Run();
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("Usage:", r.Stdout);
    }

    [Theory]
    [InlineData("help")]
    [InlineData("-h")]
    [InlineData("--help")]
    public async Task HelpAliases_ShowHelp_ExitZero(string alias)
    {
        var r = await Run(alias);
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("install <site-name>", r.Stdout);
    }

    [Fact]
    public async Task UnknownCommand_ExitsNonZero_WithError()
    {
        var r = await Run("frobnicate");
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Unknown command: frobnicate", r.Stderr);
    }

    [Fact]
    public async Task Install_WithoutSiteName_ExitsNonZero()
    {
        var r = await Run("install");
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Usage: install", r.Stderr);
    }

    [Fact]
    public async Task Install_DefaultsDatabaseAndServer()
    {
        using var t = new TestPackage();
        var r = await Run("install", "mysite", "--package", t.Zip, "--path", t.Root);
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("Installing DNN site: mysite", r.Stdout);
        Assert.Contains("Database type: sqlserver", r.Stdout);
        Assert.Contains("Server: localhost", r.Stdout);
        string cs = t.SiteConnectionString("mysite");
        Assert.Contains("Data Source=localhost", cs);
        Assert.Contains("Initial Catalog=mysite", cs);
        Assert.Contains("Integrated Security=True", cs);
    }

    [Fact]
    public async Task Install_ExtractsPayloadIntoSiteDirectory()
    {
        using var t = new TestPackage();
        var r = await Run("install", "mysite", "--package", t.Zip, "--path", t.Root);
        Assert.Equal(0, r.ExitCode);
        Assert.True(File.Exists(Path.Combine(t.Root, "mysite", "Default.aspx")));
        Assert.True(File.Exists(Path.Combine(t.Root, "mysite", "bin", "DotNetNuke.dll")));
        Assert.Empty(Directory.GetDirectories(t.Root, ".mysite.installing-*"));
    }

    [Fact]
    public async Task Install_HonorsServerAndWritesBothConfigEntries()
    {
        using var t = new TestPackage();
        var r = await Run("install", "mysite", "--server", "db01,1500", "--db-name", "dnn_db",
            "--db-user", "sa", "--db-password", "pw", "--package", t.Zip, "--path", t.Root);
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("Server: db01,1500", r.Stdout);
        var doc = System.Xml.Linq.XDocument.Load(Path.Combine(t.Root, "mysite", "web.config"));
        var cs = doc.Descendants("connectionStrings").Elements("add")
            .Single(e => (string?)e.Attribute("name") == "SiteSqlServer");
        var app = doc.Descendants("appSettings").Elements("add")
            .Single(e => (string?)e.Attribute("key") == "SiteSqlServer");
        string value = (string)cs.Attribute("connectionString")!;
        Assert.Equal(value, (string)app.Attribute("value")!);
        Assert.Contains("Data Source=db01,1500;", value);
        Assert.Contains("Initial Catalog=dnn_db", value);
        Assert.Contains("User ID=sa", value);
        Assert.DoesNotContain("Integrated Security", value);
    }

    [Fact]
    public async Task Install_ConnectionStringOverride_IsWritten()
    {
        using var t = new TestPackage();
        var r = await Run("install", "mysite", "--connection-string", "Server=x;Database=y;Trusted_Connection=True",
            "--package", t.Zip, "--path", t.Root);
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("database=y", t.SiteConnectionString("mysite"), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Install_InvalidConnectionString_ExitsNonZero()
    {
        using var t = new TestPackage();
        var r = await Run("install", "mysite", "--connection-string", "Server=x", "--package", t.Zip, "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("missing Initial Catalog/Database", r.Stderr);
        Assert.False(Directory.Exists(Path.Combine(t.Root, "mysite")));
    }

    [Fact]
    public async Task Install_UnsupportedDatabase_ExitsNonZero()
    {
        using var t = new TestPackage();
        var r = await Run("install", "mysite", "--database", "postgres", "--server", "db01", "--package", t.Zip, "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Database type: postgres", r.Stdout);
        Assert.Contains("Unsupported database type 'postgres'", r.Stderr);
    }

    [Fact]
    public async Task Install_DuplicateSite_ExitsNonZero()
    {
        using var t = new TestPackage();
        Assert.Equal(0, (await Run("install", "mysite", "--package", t.Zip, "--path", t.Root)).ExitCode);
        var r = await Run("install", "mysite", "--package", t.Zip, "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("already exists", r.Stderr);
    }

    [Fact]
    public async Task Install_MissingPackage_ExitsNonZero()
    {
        using var t = new TestPackage();
        var r = await Run("install", "mysite", "--package", Path.Combine(t.Root, "nope.zip"), "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Package not found", r.Stderr);
    }

    [Fact]
    public async Task Install_CorruptPackage_ExitsNonZero_AndCleansUp()
    {
        using var t = new TestPackage();
        string bad = Path.Combine(t.Root, "bad.zip");
        File.WriteAllText(bad, "not a zip");
        var r = await Run("install", "mysite", "--package", bad, "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("not a valid zip", r.Stderr);
        Assert.False(Directory.Exists(Path.Combine(t.Root, "mysite")));
        Assert.Empty(Directory.GetDirectories(t.Root, ".mysite.installing-*"));
    }

    [Fact]
    public async Task Install_NetworkFailure_ExitsNonZero()
    {
        using var t = new TestPackage();
        // Port 9 on loopback is closed, so the download fails fast without real network access.
        var r = await Run("install", "mysite", "--package", "http://127.0.0.1:9/dnn.zip", "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Download failed", r.Stderr);
        Assert.False(Directory.Exists(Path.Combine(t.Root, "mysite")));
    }

    [Fact]
    public async Task Install_VerifyDb_UnreachableServer_ExitsNonZero()
    {
        using var t = new TestPackage();
        var r = await Run("install", "mysite", "--server", "127.0.0.1,9", "--verify-db", "--package", t.Zip, "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Cannot reach database server 127.0.0.1:9", r.Stderr);
    }

    [Theory]
    [InlineData("../evil")]
    [InlineData("a/b")]
    public async Task Install_InvalidSiteName_ExitsNonZero(string name)
    {
        using var t = new TestPackage();
        var r = await Run("install", name, "--package", t.Zip, "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Invalid site name", r.Stderr);
    }

    [Fact]
    public async Task Install_UnknownOption_ExitsNonZero()
    {
        var r = await Run("install", "mysite", "--bogus", "x");
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Unknown option: --bogus", r.Stderr);
    }

    [Fact]
    public async Task Help_ListsInstallOptions()
    {
        var r = await Run("help");
        foreach (var opt in new[] { "--database", "--server", "--db-name", "--db-user", "--db-password",
                     "--connection-string", "--verify-db", "--dnn-version", "--package", "--path" })
            Assert.Contains(opt, r.Stdout);
    }

    [Fact]
    public async Task List_PrintsEmptyState()
    {
        var r = await Run("list");
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("No sites found.", r.Stdout);
    }

    [Fact]
    public async Task Remove_WithoutSiteName_ExitsNonZero()
    {
        var r = await Run("remove");
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Usage: remove", r.Stderr);
    }

    [Fact]
    public async Task Remove_WithSiteName_ExitsZero()
    {
        var r = await Run("remove", "mysite");
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("Removing DNN site: mysite", r.Stdout);
    }

    [Theory]
    [InlineData("version")]
    [InlineData("--version")]
    public async Task Version_PrintsSemanticVersion(string alias)
    {
        var r = await Run(alias);
        Assert.Equal(0, r.ExitCode);
        Assert.Matches(new Regex(@"^\d+\.\d+\.\d+"), r.Stdout.Split('\n')[^2].Trim());
    }
}
