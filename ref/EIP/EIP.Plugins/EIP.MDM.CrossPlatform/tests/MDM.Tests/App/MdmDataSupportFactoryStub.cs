using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public class MdmDataSupportFactoryStub : MdmDataSupportFactory
    {
        public Lazy<ITrnDataSupport> Create()
        {
            return Create(SampleORM.TestIDN);
        }

        public override Lazy<ITrnDataSupport> Create(string idn)
        {
            return new Lazy<ITrnDataSupport>(() =>
            {
                string connectionString;

                //connectionString = "Data Source=172.31.60.68;Initial Catalog=TMdmDevelop;User Id=mdmapp;Password=t3rran0va!;";
                //connectionString = "Data Source=10.0.0.59;Initial Catalog=twsURAGelsia_DEV_MDM;User Id=retapp;Password=rasapi;";
                //connectionString = "Data Source=.;Initial Catalog=TDevOps_TMdmDevelop_TestComplete;User Id=testcomplete;Password=Testc@mplete!33;";
                //connectionString = "Data Source=10.60.110.86;Initial Catalog=twsURA_TEST;User Id=retapp;Password=rasapi;";
                //connectionString = "Data Source=172.31.60.68,1433;Initial Catalog=TDevOps_TMdmDevelop_TestComplete;User Id=testcomplete;Password=Testc@mplete!33;";
                connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TDevOps_TMdmDevelop_TestComplete; Max Pool Size=200";
                //connectionString = "Data Source=10.0.0.249;Initial connectionString=twsURA_SMAT;User Id=sa;Password=Terranova96;";
                //connectionString = "Data Source=10.0.0.59;Initial Catalog=twsURAGelsia;User Id=sa;Password=terranova96;";
                //connectionString = "Data Source=180.169.51.182;Initial Catalog=twsURA;User Id=sa;Password=SF@5858;";
                //connectionString = "Data Source=10.0.120.138,1433;Initial Catalog=twsURA_TEST;User Id=retapp;Password=rasapi;";
                //connectionString = "Data Source=10.0.124.10;Initial Catalog=twsURA;User Id=retapp;Password=rasapi;";
                //connectionString = "Data Source=172.16.105.112;Initial Catalog=twsURA_TEST;User Id=retapp;Password=rasapi;";                 
                //ORACLE ConnectionString
                //connectionString = "Data Source = (DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = 10.0.0.45)(PORT = 1521))(CONNECT_DATA = (SERVICE_NAME = TWSEIPWFM02))); User Id = MDM3_Ora_Test; Password = TerranovaORA99999;";

                var settings = new TrnDataSupportSettings
                {
                    Idn = idn,
                    AppCode = PluginSettings.TAMMPluginCode,
                    DatabaseKind = TrnDatabaseKind.SqlServer,
                    //DatabaseKind = TrnDatabaseKind.Oracle,
                    DatabaseName = "EIPMDM", //Oracle
                    ConnectionIdn = null,
                    ConnectionString = connectionString,
                    MapperBehaviourKind = PluginSettings.MapperBehaviourKind,
                    Dto = PluginSettings.Dto,
                };

                return CreateCore(settings);
            });
        }
    }
}