using System.IO.Compression;
using System.Xml.Linq;

namespace DnnInstallerCLI.Tests;

/// <summary>A temp sites root plus a minimal fake DNN install zip (web.config,
/// Default.aspx, bin/DotNetNuke.dll) so install runs offline. Deleted on dispose.</summary>
sealed class TestPackage : IDisposable
{
    public string Root { get; }
    public string Zip { get; }

    public TestPackage()
    {
        Root = Path.Combine(Path.GetTempPath(), "dnn-installer-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Root);
        Zip = Path.Combine(Root, "DNN_Platform_Test_Install.zip");
        using var zip = ZipFile.Open(Zip, ZipArchiveMode.Create);
        Write(zip, "web.config", """
            <?xml version="1.0" encoding="utf-8"?>
            <configuration>
              <connectionStrings>
                <add name="SiteSqlServer" connectionString="Data Source=.\SQLExpress;Integrated Security=True;User Instance=True;AttachDBFilename=|DataDirectory|Database.mdf;" providerName="System.Data.SqlClient" />
              </connectionStrings>
              <appSettings>
                <add key="SiteSqlServer" value="Data Source=.\SQLExpress;Integrated Security=True;User Instance=True;AttachDBFilename=|DataDirectory|Database.mdf;" />
                <add key="InstallTemplate" value="DotNetNuke.install.config" />
              </appSettings>
            </configuration>
            """);
        Write(zip, "Default.aspx", "<%@ Page %>");
        Write(zip, "bin/DotNetNuke.dll", "fake");
    }

    static void Write(ZipArchive zip, string name, string content)
    {
        using var w = new StreamWriter(zip.CreateEntry(name).Open());
        w.Write(content);
    }

    public string SiteConnectionString(string site)
    {
        var doc = XDocument.Load(Path.Combine(Root, site, "web.config"));
        return (string)doc.Descendants("connectionStrings").Elements("add")
            .Single(e => (string?)e.Attribute("name") == "SiteSqlServer").Attribute("connectionString")!;
    }

    public void Dispose()
    {
        try { Directory.Delete(Root, true); } catch { }
    }
}
