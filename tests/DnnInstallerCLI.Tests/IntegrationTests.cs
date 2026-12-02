using System.Diagnostics;
using Xunit;

namespace DnnInstallerCLI.Tests;

/// <summary>Integration tests: run the built CLI end-to-end and assert on
/// stdout and exit codes. The app assembly is copied next to the tests by the
/// project reference, so we run it with the same dotnet that runs the tests.</summary>
public class IntegrationTests
{
    static (int ExitCode, string Stdout, string Stderr) RunCli(params string[] args)
    {
        var appDll = Path.Combine(AppContext.BaseDirectory, "DnnInstallerCLI.dll");
        Assert.True(File.Exists(appDll), $"missing {appDll}");
        var psi = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Path.Combine(Path.GetTempPath(),
                Path.GetFileNameWithoutExtension(Path.GetRandomFileName())),
        };
        Directory.CreateDirectory(psi.WorkingDirectory);
        psi.ArgumentList.Add(appDll);
        foreach (var a in args) psi.ArgumentList.Add(a);

        using var proc = Process.Start(psi)!;
        string stdout = proc.StandardOutput.ReadToEnd();
        string stderr = proc.StandardError.ReadToEnd();
        proc.WaitForExit();
        return (proc.ExitCode, stdout, stderr);
    }

    [Fact]
    public void Help_ExitsZero_ListsCommands()
    {
        var r = RunCli("help");
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("install <site-name>", r.Stdout);
        Assert.Contains("remove <site-name>", r.Stdout);
    }

    [Fact]
    public void Install_CreatesConfiguredSite()
    {
        using var t = new TestPackage();
        var r = RunCli("install", "demo", "--database", "sqlserver", "--server", "web01",
            "--package", t.Zip, "--path", t.Root);
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("Installing DNN site: demo", r.Stdout);
        Assert.Contains("Server: web01", r.Stdout);
        Assert.True(File.Exists(Path.Combine(t.Root, "demo", "Default.aspx")));
        Assert.Contains("Data Source=web01", t.SiteConnectionString("demo"));
    }

    [Fact]
    public void Install_Duplicate_ExitsOne()
    {
        using var t = new TestPackage();
        Assert.Equal(0, RunCli("install", "demo", "--package", t.Zip, "--path", t.Root).ExitCode);
        var r = RunCli("install", "demo", "--package", t.Zip, "--path", t.Root);
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("already exists", r.Stderr);
    }

    [Fact]
    public void List_ExitsZero()
    {
        var r = RunCli("list");
        Assert.Equal(0, r.ExitCode);
        Assert.Contains("No sites found.", r.Stdout);
    }

    [Fact]
    public void Remove_MissingName_ExitsOne()
    {
        var r = RunCli("remove");
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Usage: remove", r.Stderr);
    }

    [Fact]
    public void UnknownCommand_ExitsOne()
    {
        var r = RunCli("bogus");
        Assert.Equal(1, r.ExitCode);
        Assert.Contains("Unknown command: bogus", r.Stderr);
    }
}
