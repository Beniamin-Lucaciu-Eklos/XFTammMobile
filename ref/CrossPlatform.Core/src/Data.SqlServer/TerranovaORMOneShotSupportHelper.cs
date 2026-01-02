using System;
using System.Diagnostics.CodeAnalysis;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data.SqlServer
{
    [ExcludeFromCodeCoverage]
    internal static class TerranovaORMOneShotSupportHelper
    {
        private static readonly Lazy<bool> _sqlServerSupport = new Lazy<bool>(() =>
        {
            DataExtensions.Options.AddSqlServerSupport();
            return true;
        });

        public static void AddSqlServerSupport()
        {
            _ = _sqlServerSupport.Value;
        }
    }
}