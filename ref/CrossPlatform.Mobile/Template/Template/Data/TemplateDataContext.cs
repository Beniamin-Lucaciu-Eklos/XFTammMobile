using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data.Sqlite;
using Terranova.CrossPlatform.Mobile.Core.Data;

namespace Terranova.CrossPlatform.Mobile.Template.Data
{
    public interface ITemplateDataContext : ITrnMobileDataContext
    {
    }

    public class TemplateDataContext : TrnMobileDataContext<ITemplateErrorOutcomeResolver>, ITemplateDataContext
    {
        public TemplateDataContext(string connectionString, string databaseName)
            : base(null, BuildSQLiteSupport(connectionString, databaseName), new TemplateErrorOutcomeResolver())
        {
        }

        private static ITrnDbSupport BuildSQLiteSupport(string connectionString, string databaseName)
        {
            var dbSupport = new TrnSqliteSupport(new TrnSQLiteDataSettings(null, connectionString, databaseName, TrnMapperBehaviourKind.TerranovaMapperBehaviour, TrnDtoSettings.Default));
            return dbSupport;
        }
    }
}
