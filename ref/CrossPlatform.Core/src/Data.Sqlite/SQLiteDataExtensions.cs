using Microsoft.Data.Sqlite;
using System.Diagnostics.CodeAnalysis;

namespace TUFramework.TerranovaORM
{
    /// <summary>
    /// Adds SQLite <see cref="SqliteConnection"/> support to TerranovaORM DataExtensions
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class SqliteDataExtensions
    {
        /// <summary>
        /// Adds SQLite <see cref="SqliteConnection"/> support to TerranovaORM DataExtensions
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        public static DataExtensions.DataExtensionsOptions AddSqliteSupport(this DataExtensions.DataExtensionsOptions options)
        {
            options.SetAdapterFactory(typeof(SqliteConnection), conn => new SqliteDatabaseProviderAdapter());
            return options;
        }
    }
}