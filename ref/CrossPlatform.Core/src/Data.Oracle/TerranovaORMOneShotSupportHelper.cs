using System;
using System.Diagnostics.CodeAnalysis;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data.Oracle
{
    [ExcludeFromCodeCoverage]
    internal static class TerranovaORMOneShotSupportHelper
    {
        private static readonly Lazy<bool> _oracleSupport = new Lazy<bool>(() =>
        {
            DataExtensions.Options.AddOracleSupport();
            return true;
        });

        public static void AddOracleSupport()
        {
            _ = _oracleSupport.Value;
        }
    }
}