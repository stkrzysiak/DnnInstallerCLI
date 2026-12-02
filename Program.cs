using System;
using System.Reflection;
using System.Threading.Tasks;

namespace DnnInstallerCLI
{
    class Program
    {
        static Task<int> Main(string[] args) => Cli.Run(args);
    }

    public static class Cli
    {
        public static async Task<int> Run(string[] args)
        {
            Console.WriteLine("DNN Site Installer CLI");
            Console.WriteLine("=======================");

            if (args.Length == 0)
            {
                ShowHelp();
                return 0;
            }

            var command = args[0].ToLower();

            switch (command)
            {
                case "install":
                    return await InstallSite(args);
                case "list":
                    return ListSites();
                case "remove":
                    return RemoveSite(args);
                case "version":
                case "--version":
                    Console.WriteLine(Version);
                    return 0;
                case "help":
                case "-h":
                case "--help":
                    ShowHelp();
                    return 0;
                default:
                    Console.Error.WriteLine($"Unknown command: {command}");
                    ShowHelp();
                    return 1;
            }
        }

        public static string Version =>
            Assembly.GetExecutingAssembly()
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                .InformationalVersion.Split('+')[0]
            ?? "unknown";

        const string InstallUsage = "Usage: install <site-name> [--database <type>] [--server <name>] [options]  (see 'help')";

        static async Task<int> InstallSite(string[] args)
        {
            if (args.Length < 2 || args[1].StartsWith("-"))
            {
                Console.Error.WriteLine(InstallUsage);
                return 1;
            }

            var o = new InstallOptions { SiteName = args[1] };

            for (int i = 2; i < args.Length; i++)
            {
                string opt = args[i];
                if (opt == "--verify-db")
                {
                    o.VerifyDatabase = true;
                    continue;
                }
                if (!opt.StartsWith("--"))
                {
                    Console.Error.WriteLine($"Unexpected argument: {opt}");
                    Console.Error.WriteLine(InstallUsage);
                    return 1;
                }
                if (i + 1 >= args.Length)
                {
                    Console.Error.WriteLine($"Missing value for {opt}");
                    return 1;
                }
                string value = args[++i];
                switch (opt)
                {
                    case "--database": o.DatabaseType = value; break;
                    case "--server": o.Server = value; break;
                    case "--db-name": o.DatabaseName = value; break;
                    case "--db-user": o.DbUser = value; break;
                    case "--db-password": o.DbPassword = value; break;
                    case "--connection-string": o.ConnectionString = value; break;
                    case "--package": o.Package = value; break;
                    case "--dnn-version": o.DnnVersion = value; break;
                    case "--path": o.SitesRoot = value; break;
                    default:
                        Console.Error.WriteLine($"Unknown option: {opt}");
                        Console.Error.WriteLine(InstallUsage);
                        return 1;
                }
            }

            Console.WriteLine($"Installing DNN site: {o.SiteName}");
            Console.WriteLine($"Database type: {o.DatabaseType}");
            Console.WriteLine($"Server: {o.Server}");

            try
            {
                string siteDir = await Installer.InstallAsync(o, Console.WriteLine);
                Console.WriteLine($"Site installed at {siteDir}");
                Console.WriteLine("Point IIS at that directory and browse to /Install/Install.aspx to finish the DNN setup wizard.");
                return 0;
            }
            catch (InstallException e)
            {
                Console.Error.WriteLine($"Error: {e.Message}");
                return 1;
            }
        }

        static int ListSites()
        {
            Console.WriteLine("Listing DNN sites...");
            // TODO: Implement site listing logic
            Console.WriteLine("No sites found.");
            return 0;
        }

        static int RemoveSite(string[] args)
        {
            if (args.Length < 2)
            {
                Console.Error.WriteLine("Usage: remove <site-name>");
                return 1;
            }

            string siteName = args[1];
            Console.WriteLine($"Removing DNN site: {siteName}");
            // TODO: Implement removal logic
            return 0;
        }

        static void ShowHelp()
        {
            Console.WriteLine("DNN Site Installer CLI");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  install <site-name> [--database <type>] [--server <name>] [options]");
            Console.WriteLine("  list");
            Console.WriteLine("  remove <site-name>");
            Console.WriteLine("  version");
            Console.WriteLine("  help");
            Console.WriteLine();
            Console.WriteLine("Install options:");
            Console.WriteLine("  --database <type>          Database type (default: sqlserver; the only type DNN supports)");
            Console.WriteLine("  --server <name>            SQL Server host, host,port or host\\instance (default: localhost)");
            Console.WriteLine("  --db-name <name>           Database name (default: the site name)");
            Console.WriteLine("  --db-user <user>           SQL login (with --db-password); default is Integrated Security");
            Console.WriteLine("  --db-password <password>   Password for --db-user");
            Console.WriteLine("  --connection-string <cs>   Full connection string; overrides --server/--db-* options");
            Console.WriteLine("  --verify-db                Fail unless the database server accepts TCP connections");
            Console.WriteLine($"  --dnn-version <version>    DNN release to download (default: {InstallOptions.DefaultDnnVersion})");
            Console.WriteLine("  --package <path|url>       Install zip to use instead of downloading the release");
            Console.WriteLine("  --path <dir>               Parent directory for the site (default: current directory)");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  dnn-installer install mysite --database sqlserver --server localhost");
            Console.WriteLine("  dnn-installer install mysite --server db01,1433 --db-user sa --db-password secret --verify-db");
            Console.WriteLine("  dnn-installer install mysite --package ./DNN_Platform_9.13.7_Install.zip --path /srv/sites");
            Console.WriteLine("  dnn-installer list");
            Console.WriteLine("  dnn-installer remove mysite");
        }
    }
}
