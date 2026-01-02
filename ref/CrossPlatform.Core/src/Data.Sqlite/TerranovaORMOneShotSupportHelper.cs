using System;
using System.Diagnostics.CodeAnalysis;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data.Sqlite
{
    [ExcludeFromCodeCoverage]
    internal static class TerranovaORMOneShotSupportHelper
    {
        private static readonly Lazy<bool> _sqliteSupport = new Lazy<bool>(() =>
        {
            DataExtensions.Options.AddSqliteSupport();
            return true;
        });

        public static void AddSQLiteSupport()
        {
            _ = _sqliteSupport.Value;
        }
    }
}