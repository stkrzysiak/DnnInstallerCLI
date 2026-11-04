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
        var r = await Run("install", "mysite");
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("Installing DNN site: mysite", r.Stdout);
        Assert.Contains("Database type: sqlserver", r.Stdout);
        Assert.Contains("Server: localhost", r.Stdout);
    }

    [Fact]
    public async Task Install_ParsesDatabaseAndServerOptions()
    {
        var r = await Run("install", "mysite", "--database", "postgres", "--server", "db01");
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("Database type: postgres", r.Stdout);
        Assert.Contains("Server: db01", r.Stdout);
    }

    [Fact]
    public async Task Install_CommandIsCaseInsensitive()
    {
        var r = await Run("INSTALL", "mysite");
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("Installing DNN site: mysite", r.Stdout);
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
