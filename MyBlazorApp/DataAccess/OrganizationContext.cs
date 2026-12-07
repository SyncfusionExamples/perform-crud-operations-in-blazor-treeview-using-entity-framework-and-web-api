using Microsoft.EntityFrameworkCore;
using MyBlazorApp.Data;

namespace MyBlazorApp.DataAccess
{
    public class OrganizationContext : DbContext
    {
        public virtual DbSet<OrganizationDetails> Organization { get; set; }

        public OrganizationContext(DbContextOptions<OrganizationContext> options)
            : base(options) { }

        // Set the "TreeViewConnectionString" environment variable to use a different SQL Server
        // (for example SQL Server in Docker) instead of the LocalDB default.
        public static string GetConnectionString()
        {
            var connectionString = Environment.GetEnvironmentVariable("TreeViewConnectionString");
            return string.IsNullOrEmpty(connectionString) ? GetLocalDbConnectionString() : connectionString;
        }

        // Attaches the NORTHWND.MDF file shipped in the server project's App_Data folder to LocalDB.
        static string GetLocalDbConnectionString()
        {
            var mdfPath = Path.Combine("App_Data", "NORTHWND.MDF");
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            {
                var candidate = Path.Combine(dir.FullName, mdfPath);
                if (File.Exists(candidate))
                {
                    mdfPath = candidate;
                    break;
                }
            }
            return $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename='{mdfPath}';Integrated Security=True;Connect Timeout=30";
        }
    }
}
