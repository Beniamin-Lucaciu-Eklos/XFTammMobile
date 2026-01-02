using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Tests.Configuration;

namespace Terranova.CrossPlatform.Core.Tests
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            //new DbSupportTester().ExtractUserIdFromConnctionString();
            //new DbSupportTester().TestSqliteIsUniqueConstraintViolatedException();
            //new QueryBuilderTester().TestContainsClauseWithStringArray();
            //await new QueryBuilderTester().TestExecuteAsync();
            //new Diagnostics.Metrics.OpenTelemetryTester().BasicExportMetrics();
            //new Diagnostics.Metrics.OpenTelemetryTester().RawMetrics();
            //new Diagnostics.Metrics.OpenTelemetryTester().RawAggregatedMetrics();
            //new OpenTelemetryTester().TestMetrics();
            //new RandomTester().UniqueRandomNumbers();

            //new ExtensionsTester().CanConvertIsoCodeToTrnLanguage("en-US", Abstractions.TrnLanguage.EN);
            //new LoggerTester().TestTags();

            //new ConfigurationTester().ConfigureFlagDictionary();
            //new ConfigurationTester().ClassicConfigurationManagerAppConfig();

            //new ConfigurationTester().ConfigureNamedOptions();
            //new ConfigurationTester().ConfigureSacSectionManually();
            //new ConfigurationTester().ConfigureSacSectionFromAppConfig();
            //new ConfigurationTester().ConfigurationManagerWithMemoryProvider();
            //new ConfigurationTester().MemoryConfigurationProviderWithReload();
            //new ConfigurationTester().CustomConfigurationProviderSimpleValue();
            //new ConfigurationTester().JsonStreamWithPrivatePropertiesChangeAfterBuild();

            //new ConfigurationTester().InMemoryJsonWithPrivateProperties();
            //new ConfigurationTester().SettingsOnDatabase();
            //new ConfigurationTester().MultipleSources();
            //new ConfigurationTester().MultipleConfigurationManager();
            //new ConfigurationTester().DbAppSettingsConfiguration();
            //new ConfigurationTester().FileWritableOptionsChange();
            //new ConfigurationTester().WritableOptionsChange();

            //new UnitsOfWork.UnitOfWorkTester().CreateUnitOfWorkWithOracleByName();
            //new UnitsOfWork.UnitOfWorkTester().ConnectionIsLost();

            //new UnitsOfWork.UnitOfWorkTester().TestConnnectionRecover(1000, 5000);
            //new ExtensionsTester().TestXmlGetElementsByNamespace((XmlExtensionsTesterDataItem)new XmlExtensionsTesterData().First()[0]);
            //new TapTester().TestTaskTimeout();
            //new JsonSerializationTester().TestConvertJsonStringToCamelCaseStringByExpando();
            //new Serialization.JsonSerializationTester().TestTimeSpanJsonDeserialize();
            new DependencyInjection.IocTester().DisposeScope();
            //new DependencyInjection.IocTester().DisposeTransientCreatedByTrnDILazyFactory();
            //SampleEntity sampleEntity = new SampleEntity();

            //var a = sampleEntity.GetPropertyNameAndValue(x => x.Name);
            await Task.Delay(0);
        }
    }
}
