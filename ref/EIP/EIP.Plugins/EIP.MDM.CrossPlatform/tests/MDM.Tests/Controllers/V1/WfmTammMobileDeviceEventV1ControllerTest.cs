using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Abstractions;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.DeviceEvents;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using System.Threading;
using System.Net;
using Terranova.WebApi.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Newtonsoft.Json;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WfmTammMobileDeviceEventV1ControllerTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData(true, false, false)]
        [InlineData(false, true, false)]
        [InlineData(false, true, true)]
        public void WfmTammMobileDeviceEventV1Controller_EnqueueForDataSet(bool isGasProxyEnabled, bool isWaterProxyEnabled, bool isCoduteNull)
        {
            using var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                CleanUpDbTables(uow, "M_EEVE", "M_UEVET", "M_SCFG");
                var sinfo = SINFODB.Load(new SINFOKEY { IDN = "0010" }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO("0010"), uow);
                var ute = UTEDB.Load(new UTEKEY() { IDN = sinfo.IDN, KUT = SampleORM.SampleKUT }, uow) ?? UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context, sinfo.IDN), uow);
                var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context, sinfo.IDN), uow);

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

                List<TammMobileDeviceEventRawDataV1> requests = new()
                {
                    new TammMobileDeviceEventRawDataV1()
                    {
                        Id = "ID1",
                        DeviceSerialNumber = mse.CODMSE,
                        RemoteReadingId = mse.IDTLT,
                        Info = new DeviceEventInfoV1()
                        {
                            Value = MdmDeviceEvent.Generic,
                            RawCode = "RawCode1",
                            RawDescription = "RawDescription1",
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Queue = MdmDeviceEventQueue.Metrological,
                            ProgressiveValue = DateTime.Now.ToUnixSeconds()
                        },
                        FurtherInfo = "FurtherInfo1",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        DeviceCommunicationDate = DateTime.Now,
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        Service = MdmServiceKind.Gas,
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode1"
                    },
                    new TammMobileDeviceEventRawDataV1()
                    {
                        Id = "ID2",
                        DeviceSerialNumber = mse.CODMSE,
                        RemoteReadingId = mse.IDTLT,
                        Info = new DeviceEventInfoV1()
                        {
                            Value = MdmDeviceEvent.ElectronicComponentAccess,
                            RawCode = "RawCode2",
                            RawDescription = "RawDescription2",
                            Timing = MdmDeviceEventTiming.Start,
                            Queue = MdmDeviceEventQueue.NonMetrological
                        },
                        FurtherInfo = "FurtherInfo2",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        DeviceCommunicationDate = DateTime.Now,
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        Service = MdmServiceKind.Electric,
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode2"
                    },
                    new TammMobileDeviceEventRawDataV1()
                    {
                        Id = "ID3",
                        DeviceSerialNumber = mse.CODMSE,
                        RemoteReadingId = mse.IDTLT,
                        Info = new DeviceEventInfoV1()
                        {
                            Value = MdmDeviceEvent.PINWrong,
                            RawCode = "RawCode3",
                            RawDescription = "RawDescription3",
                            Timing = MdmDeviceEventTiming.End,
                            Queue = MdmDeviceEventQueue.NonMetrological
                        },
                        FurtherInfo = "FurtherInfo3",
                        Timestamp = DateTime.Now.AddSeconds(-1),
                        DeviceCommunicationDate = DateTime.Now,
                        CompanyId = sinfo.GetId(uow.Context.Encryptor),
                        Service = MdmServiceKind.Water,
                        SupplyPointCode = isCoduteNull ? null : "SupplyPointCode3"
                    }
                };

                WfmTammMobileDeviceEventV1Controller controller = new WfmTammMobileDeviceEventV1Controller(uow).SetupForTest();

                var result = controller.EnqueueForDataSet(requests, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceEventRawDataV1>>>;

                _ = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                Assert.Equal(TrnDataOutcomeStatus.Success, result.Content.Info.Status);
                Assert.Equal(3, result.Content.Data.Count);

                int enabledProxyIndex = isGasProxyEnabled ? 0 : 2;

                List<M_UEVET> uevetItems = M_UEVETDB.Search(uow);
                Assert.Single(uevetItems);
                Assert.Equal(uevetItems[0].KS, requests[enabledProxyIndex].Service);
                Assert.Equal(uevetItems[0].DTE.ToLongTimeString(), requests[enabledProxyIndex].Timestamp.Value.ToLongTimeString());

                List<M_EEVE> eeveItems = M_EEVEDB.Search(uow);
                Assert.Equal(2, eeveItems.Count);

                foreach (var eeve in eeveItems)
                {
                    if (eeve.FINFO == requests[1].FurtherInfo)
                    {
                        Assert.Equal(eeve.DTE.ToLongTimeString(), requests[1].Timestamp.Value.ToLongTimeString());
                    }
                    else if (eeve.FINFO == requests[enabledProxyIndex].FurtherInfo)
                    {
                        Assert.Equal(eeve.DTE.ToLongTimeString(), requests[enabledProxyIndex].Timestamp.Value.ToLongTimeString());
                    }
                }

                inTransaction.Cancel = true;
            });
        }
    }
}
