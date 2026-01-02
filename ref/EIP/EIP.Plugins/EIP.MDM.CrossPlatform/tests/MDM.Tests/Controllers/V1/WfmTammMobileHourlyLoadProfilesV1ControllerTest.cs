using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WfmTammMobileHourlyLoadProfilesV1ControllerTest : MdmNonParallelTester
    {
        private static readonly Random _random = new();
        private const int _loadProfileMaxLength = 25;

        [Theory]
        [InlineData(true, false, false)]
        [InlineData(false, true, false)]
        [InlineData(false, true, true)]
        public void WfmTammMobileHourlyLoadProfilesV1Controller_EnqueueForDataSet(bool isGasProxyEnabled, bool isWaterProxyEnabled, bool isCoduteNull)
        {
            static double?[] GenerateValues()
            {
                double?[] values = new double?[_loadProfileMaxLength];
                for (int i = 0; i < _loadProfileMaxLength; i++)
                {
                    values[i] = _random.NextDouble();
                }

                return values;
            }

            static MdmLoadProfileValidityRawData?[] GenerateChecks()
            {
                MdmLoadProfileValidityRawData?[] checks = new MdmLoadProfileValidityRawData?[_loadProfileMaxLength];
                for (int i = 0; i < _loadProfileMaxLength; i++)
                {
                    checks[i] = (MdmLoadProfileValidityRawData?)_random.Next(6);
                }

                return checks;
            }

            using var uow = DependencyResolverV1.GetHourlyLoadProfileV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                CleanUpDbTables(uow, "M_ULPOT", "M_SCFG");
                var sinfo = SINFODB.Load(new SINFOKEY { IDN = "0010" }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO("0010"), uow);

                var proxySettings = new RetiAmmProxySettingsV1()
                {
                    IsTammMobileGasKeyRequestProxyEnabled = isGasProxyEnabled,
                    IsTammMobileWaterKeyRequestProxyEnabled = isWaterProxyEnabled,
                    IsTammMobileGasDataProxyEnabled = isGasProxyEnabled,
                    IsTammMobileWaterDataProxyEnabled = isWaterProxyEnabled,
                    Url = "SAMPLE_URL"
                };

                var scfg = new M_SCFG(sinfo.IDN, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                M_SCFGDB.Create(scfg, uow);

                List<TammMobileHourlyLoadProfileRawDataV1> requests = new()
                {
                    new TammMobileHourlyLoadProfileRawDataV1()
                    {
                        ExternalId = "ExternalId1",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmHourlyLoadProfilePhysicalQuantity.CompensatedVolumeTotalizer,
                        Values = GenerateValues(),
                        Checks = GenerateChecks(),
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode1",
                        Service = MdmServiceKind.Gas
                    },
                    new TammMobileHourlyLoadProfileRawDataV1()
                    {
                        ExternalId = "ExternalId2",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmHourlyLoadProfilePhysicalQuantity.Pressure,
                        Values = GenerateValues(),
                        Checks = GenerateChecks(),
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode2",
                        Service = MdmServiceKind.Water
                    },
                    new TammMobileHourlyLoadProfileRawDataV1()
                    {
                        ExternalId = "ExternalId3",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmHourlyLoadProfilePhysicalQuantity.MeasuredFlow,
                        Values = GenerateValues(),
                        Checks = GenerateChecks(),
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode3",
                        Service = MdmServiceKind.Electric
                    }
                };

                WfmTammMobileHourlyLoadProfilesV1Controller controller = new WfmTammMobileHourlyLoadProfilesV1Controller(uow).SetupForTest();

                var result = controller.EnqueueForDataset(requests, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<HourlyLoadProfileRawDataV1>>>;

                _ = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                Assert.Equal(TrnDataOutcomeStatus.PartialSuccess, result.Content.Info.Status);
                Assert.Equal(2, result.Content.Data.Count);

                int enabledProxyIndex = isGasProxyEnabled ? 0 : 1;

                List<M_ULPOT> ulpotItems = M_ULPOTDB.Search(uow);
                Assert.Single(ulpotItems);
                Assert.Equal(ulpotItems[0].KS, requests[enabledProxyIndex].Service);
                Assert.Equal(ulpotItems[0].DTO.ToShortDateString(), requests[enabledProxyIndex].Timestamp.Value.ToShortDateString());

                inTransaction.Cancel = true;
            });
        }
    }
}
