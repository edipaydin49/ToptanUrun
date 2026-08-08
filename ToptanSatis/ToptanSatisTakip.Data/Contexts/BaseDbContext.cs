using System.Data.Entity;
using System.Data.Entity.Migrations;

namespace ToptanSatisTakip.Data.Contexts
{
    public class BaseDbContext<TDb, TConfig> : DbContext
        where TDb : DbContext
        where TConfig : DbMigrationsConfiguration<TDb>, new()
    {
        private static string _nameOrConnectionString = typeof(TDb).Name;

        static BaseDbContext()
        {
            // Parametresiz constructor'da da migration çalışsın
            Database.SetInitializer(
                new MigrateDatabaseToLatestVersion<TDb, TConfig>());
        }

        public BaseDbContext() : base(_nameOrConnectionString) { }

        public BaseDbContext(string connectionString) : base(connectionString)
        {
            _nameOrConnectionString = connectionString;
        }
    }
}