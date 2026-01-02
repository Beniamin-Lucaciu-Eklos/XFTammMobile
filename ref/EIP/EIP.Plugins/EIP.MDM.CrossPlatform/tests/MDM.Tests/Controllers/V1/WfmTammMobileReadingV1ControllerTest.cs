using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WfmTammMobileReadingV1ControllerTest : MdmNonParallelTester
    {
        private static readonly Random _random = new();

        [Theory]
        [InlineData(true, false, false)]
        [InlineData(false, true, false)]
        [InlineData(false, true, true)]
        public void WfmTammMobileReadingV1Controller_EnqueueForDataSet(bool isGasProxyEnabled, bool isWaterProxyEnabled, bool isCoduteNull)
        {
            using var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                CleanUpDbTables(uow, "M_EREA", "M_UREAT", "M_SCFG");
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

                List<TammMobileReadingRawDataV1> requests = new()
                {
                    new TammMobileReadingRawDataV1()
                    {
                        Id = "ID1",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        ValidationStatus = MdmReadingValidity.Null,
                        ValidationDetail = "Status1",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmReadingMeasureType.Tot_Volume_Measured,
                        ReadingType = MdmReadingType.BillingPeriod,
                        Origin = MdmReadingOrigin.AccountTransfer,
                        Value = _random.NextDouble(),
                        ValueRate1 = _random.NextDouble(),
                        ValueRate2 = _random.NextDouble(),
                        ValueRate3 = _random.NextDouble(),
                        ValueRate4 = _random.NextDouble(),
                        ValueRate5 = _random.NextDouble(),
                        ValueRate6 = _random.NextDouble(),
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        Service = MdmServiceKind.Gas,
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode1"
                    },
                    new TammMobileReadingRawDataV1()
                    {
                        Id = "ID2",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        ValidationStatus = MdmReadingValidity.Ok,
                        ValidationDetail = "Status2",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmReadingMeasureType.MinFlow_Corrected,
                        ReadingType = MdmReadingType.Instantaneous,
                        Origin = MdmReadingOrigin.DataReading,
                        Value = _random.NextDouble(),
                        ValueRate1 = _random.NextDouble(),
                        ValueRate2 = _random.NextDouble(),
                        ValueRate3 = _random.NextDouble(),
                        ValueRate4 = _random.NextDouble(),
                        ValueRate5 = _random.NextDouble(),
                        ValueRate6 = _random.NextDouble(),
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        Service = MdmServiceKind.Water,
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode2"
                    },
                    new TammMobileReadingRawDataV1()
                    {
                        Id = "ID3",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        ValidationStatus = MdmReadingValidity.Invalid,
                        ValidationDetail = "Status3",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmReadingMeasureType.PeakPower_Active_Wit,
                        ReadingType = MdmReadingType.Daily,
                        Origin = MdmReadingOrigin.Spontaneous,
                        Value = _random.NextDouble(),
                        ValueRate1 = _random.NextDouble(),
                        ValueRate2 = _random.NextDouble(),
                        ValueRate3 = _random.NextDouble(),
                        ValueRate4 = _random.NextDouble(),
                        ValueRate5 = _random.NextDouble(),
                        ValueRate6 = _random.NextDouble(),
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        Service = MdmServiceKind.Electric,
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode3"
                    }
                };

                WfmTammMobileReadingV1Controller controller = new WfmTammMobileReadingV1Controller(uow).SetupForTest();

                var result = controller.EnqueueForDataSet(requests, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<ReadingRawDataV1>>>;

                _ = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                Assert.Equal(TrnDataOutcomeStatus.Success, result.Content.Info.Status);
                Assert.Equal(3, result.Content.Data.Count);

                int enabledProxyIndex = isGasProxyEnabled ? 0 : 1;

                List<M_UREAT> ureatItems = M_UREATDB.Search(uow);
                Assert.Single(ureatItems);
                Assert.Equal(ureatItems[0].KS, requests[enabledProxyIndex].Service);
                Assert.Equal(ureatItems[0].DTCL.ToShortTimeString(), requests[enabledProxyIndex].Timestamp.Value.ToShortTimeString());

                List<M_EREA> ereaItems = M_EREADB.Search(uow);
                Assert.Equal(2, ereaItems.Count);

                foreach (var erea in ereaItems)
                {
                    if (erea.FVALD == requests[2].ValidationDetail)
                    {
                        Assert.Equal(erea.DTE.ToShortTimeString(), requests[2].Timestamp.Value.ToShortTimeString());
                    }
                    else if (erea.FVALD == requests[enabledProxyIndex].ValidationDetail)
                    {
                        Assert.Equal(erea.DTE.ToShortTimeString(), requests[enabledProxyIndex].Timestamp.Value.ToShortTimeString());
                    }
                }

                inTransaction.Cancel = true;
            });
        }

        [Fact]
        public void WfmTammMobileReadingV1Controller_EnqueueForDataSet_OldDto()
        {
            var isGasProxyEnabled = false;
            var isWaterProxyEnabled = false;

            using var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                CleanUpDbTables(uow, "M_EREA", "M_UREAT", "M_SCFG");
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

                List<TammMobileReadingRawDataV1> requests = new()
                {
                    new TammMobileReadingRawDataV1()
                    {
                        Id = "ID1",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        ValidationStatus = MdmReadingValidity.Null,
                        ValidationDetail = "Status1",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmReadingMeasureType.Tot_Volume_Measured,
                        ReadingType = MdmReadingType.BillingPeriod,
                        Origin = MdmReadingOrigin.AccountTransfer,
                        Value = _random.NextDouble(),
                        ValueRate1 = _random.NextDouble(),
                        ValueRate2 = _random.NextDouble(),
                        ValueRate3 = _random.NextDouble(),
                        ValueRate4 = _random.NextDouble(),
                        ValueRate5 = _random.NextDouble(),
                        ValueRate6 = _random.NextDouble()
                    },
                    new TammMobileReadingRawDataV1()
                    {
                        Id = "ID2",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        ValidationStatus = MdmReadingValidity.Ok,
                        ValidationDetail = "Status2",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmReadingMeasureType.MinFlow_Corrected,
                        ReadingType = MdmReadingType.Instantaneous,
                        Origin = MdmReadingOrigin.DataReading,
                        Value = _random.NextDouble(),
                        ValueRate1 = _random.NextDouble(),
                        ValueRate2 = _random.NextDouble(),
                        ValueRate3 = _random.NextDouble(),
                        ValueRate4 = _random.NextDouble(),
                        ValueRate5 = _random.NextDouble(),
                        ValueRate6 = _random.NextDouble()
                    },
                    new TammMobileReadingRawDataV1()
                    {
                        Id = "ID3",
                        DeviceSerialNumber = SampleORM.SampleCODMSE,
                        RemoteReadingId = SampleORM.SampleIDTLT,
                        ValidationStatus = MdmReadingValidity.Invalid,
                        ValidationDetail = "Status3",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        PhysicalQuantity = MdmReadingMeasureType.PeakPower_Active_Wit,
                        ReadingType = MdmReadingType.Daily,
                        Origin = MdmReadingOrigin.Spontaneous,
                        Value = _random.NextDouble(),
                        ValueRate1 = _random.NextDouble(),
                        ValueRate2 = _random.NextDouble(),
                        ValueRate3 = _random.NextDouble(),
                        ValueRate4 = _random.NextDouble(),
                        ValueRate5 = _random.NextDouble(),
                        ValueRate6 = _random.NextDouble()
                    }
                };

                WfmTammMobileReadingV1Controller controller = new WfmTammMobileReadingV1Controller(uow).SetupForTest();

                var result = controller.EnqueueForDataSet(requests, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<ReadingRawDataV1>>>;

                _ = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                Assert.Equal(TrnDataOutcomeStatus.Success, result.Content.Info.Status);
                Assert.Equal(3, result.Content.Data.Count);

                int enabledProxyIndex = isGasProxyEnabled ? 0 : 1;

                List<M_UREAT> ureatItems = M_UREATDB.Search(uow);
                Assert.Empty(ureatItems);

                List<M_EREA> ereaItems = M_EREADB.Search(uow);
                Assert.Equal(3, ereaItems.Count);

                foreach (var erea in ereaItems)
                {
                    if (erea.FVALD == requests[0].ValidationDetail)
                    {
                        Assert.Equal(erea.DTE.ToShortTimeString(), requests[0].Timestamp.Value.ToShortTimeString());
                    }
                    else if (erea.FVALD == requests[1].ValidationDetail)
                    {
                        Assert.Equal(erea.DTE.ToShortTimeString(), requests[1].Timestamp.Value.ToShortTimeString());
                    }
                    else if (erea.FVALD == requests[2].ValidationDetail)
                    {
                        Assert.Equal(erea.DTE.ToShortTimeString(), requests[2].Timestamp.Value.ToShortTimeString());
                    }
                }

                inTransaction.Cancel = true;
            });
        }

    }
}
