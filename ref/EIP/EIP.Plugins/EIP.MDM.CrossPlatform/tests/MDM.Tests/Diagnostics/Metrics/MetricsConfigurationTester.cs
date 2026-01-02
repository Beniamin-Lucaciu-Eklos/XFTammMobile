using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Diagnostics.Metrics
{
    [Collection(NonParallelCollection)]
    public class MetricsConfigurationTester : MdmNonParallelTester
    {
        [Fact]
        public async Task TestLoadConfigurationAsync()
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_SCFG", "M_MDMCFG");

                        var idn1 = "IDN1";
                        var mode1 = "M001";
                        var idn2 = "IDN2";
                        var mode2 = "M002";
                        var wrongIdn = "ABCD";

                        var sinfo1 = SINFODB.Load(new SINFOKEY { IDN = idn1 }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn1), uow);
                        var sinfo2 = SINFODB.Load(new SINFOKEY { IDN = idn2 }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn2), uow);

                        uow.Framework.CreateOrUpdateCompanySwSetting(sinfo1.GetId(uow.Encryptor), MdmSwSettingConstants.ParamCodeForMetricsEipMode, mode1);

                        uow.Framework.CreateOrUpdateCompanySwSetting(sinfo2.GetId(uow.Encryptor), MdmSwSettingConstants.ParamCodeForMetricsEipMode, mode2);

                        uow.Framework.SaveMetricsSettings(new Abstractions.Diagnostics.MdmMetricsSettings() { MetricsDefaultIDN = sinfo2.IDN }, "ALL");

                        var metricSettings = uow.Framework.LoadMetricsSettings();
                        Assert.Equal(sinfo2.IDN, metricSettings.MetricsDefaultIDN);

                        var companyInternalIdEipModeMapping = new ConcurrentDictionary<string, string>();
                        uow.Framework.LoadCompanyModes(companyInternalIdEipModeMapping);

                        Assert.Equal(2, companyInternalIdEipModeMapping.Count);

                        string mode;
                        Assert.True(companyInternalIdEipModeMapping.TryGetValue(sinfo1.IDN, out mode));
                        Assert.Equal(mode1, mode);

                        Assert.True(companyInternalIdEipModeMapping.TryGetValue(sinfo2.IDN, out mode));
                        Assert.Equal(mode2, mode);

                        Assert.False(companyInternalIdEipModeMapping.TryGetValue(wrongIdn, out mode));

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }

        }
    }
}
