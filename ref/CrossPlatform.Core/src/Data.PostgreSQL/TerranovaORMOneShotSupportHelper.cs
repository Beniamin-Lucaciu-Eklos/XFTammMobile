using System;
using System.Diagnostics.CodeAnalysis;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data.PostgreSQL
{
    [ExcludeFromCodeCoverage]
    internal static class TerranovaORMOneShotSupportHelper
    {
        private static readonly Lazy<bool> _postgreSQLSupport = new Lazy<bool>(() =>
        {
            DataExtensions.Options.AddPostgreSQLSupport();
            return true;
        });

        public static void AddPostgreSQLSupport()
        {
            _ = _postgreSQLSupport.Value;
        }
    }
}