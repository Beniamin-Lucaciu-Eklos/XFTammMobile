using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data.Oracle;
using Terranova.CrossPlatform.Core.Data.PostgreSQL;
using Terranova.CrossPlatform.Core.Data.SqlServer;
using Terranova.WebApi;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.App
{
    public interface IMdmDataSupportFactory: ITrnDataSupportFactory
    {
    }

    public class MdmDataSupportFactory : IMdmDataSupportFactory
    {
        public virtual Lazy<ITrnDataSupport> Create(string idn)
        {
            return new Lazy<ITrnDataSupport>(() =>
            {
                var settings = new TrnDataSupportSettings
                {
                    Idn = idn,
                    AppCode = PluginSettings.TAMMPluginCode,
                    MapperBehaviourKind = PluginSettings.MapperBehaviourKind,
                    Dto = PluginSettings.Dto
                };

                using (var registry = new TrnECDataProviderRegistry(settings.AppCode))
                {
                    settings.ConnectionIdn = registry.GetApplicationIDN(idn);
                    settings.ConnectionString = registry.DPApplication.ActiveConnectionString;
                    settings.DatabaseKind = registry.DPApplication.DBType.ToDatabaseKind();
                }

                return CreateCore(settings);
            });
        }

        public virtual Lazy<ITrnDataSupport> Create(ITrnDataSupportSettings settings)
        {
            return new Lazy<ITrnDataSupport>(() => CreateCore(settings));
        }

        protected virtual ITrnDataSupport CreateCore(ITrnDataSupportSettings settings)
        {
            ITrnDataSupport dataSupport;

            switch (settings.DatabaseKind)
            {
                case TrnDatabaseKind.SqlServer:
                    var sqlSettings = new TrnSqlServerDataSettings().Acquire(settings);
                    dataSupport = new TrnSqlServerSupport(sqlSettings);
                    break;

                case TrnDatabaseKind.Oracle:
                    var oracleSettings = new TrnOracleDataSettings().Acquire(settings);
                    dataSupport = new TrnOracleSupport(oracleSettings);
                    break;

                case TrnDatabaseKind.PostgreSQL:
                    var postgresSettings = new TrnPostgreSQLDataSettings().Acquire(settings);
                    dataSupport = new TrnPostgreSQLSupport(postgresSettings);
                    break;

                case TrnDatabaseKind.Undefined:
                    dataSupport = new TrnUndefinedDataSupport();
                    break;

                default:
                    throw new TrnNotSupportedException($"Unsupported database: {settings.DatabaseKind}");
            }

            return dataSupport;
        }
    }
}