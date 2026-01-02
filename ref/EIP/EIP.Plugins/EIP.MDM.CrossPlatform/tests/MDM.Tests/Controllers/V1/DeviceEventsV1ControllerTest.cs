using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class DeviceEventsV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void DeviceEventsV1Controller()
        {
            using (var uow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    MdmTester.CleanUpDbTables(uow, "SINFO", "M_EEVE", "M_IEVE");
                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = "0010" }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO("0010"), uow);
                    var ute = UTEDB.Load(new UTEKEY() { IDN = sinfo.IDN, KUT = SampleORM.SampleKUT }, uow) ?? UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mmU = MMUDB.Create(SampleORM.BuildSampleMMU(ute, mse, uow.Context), uow);

                    var repositoryRawData = new DeviceEventRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessingData = new DeviceEventProcessingDataV1DBRepository() { UnitOfWork = uow };
                    var repo = new DeviceEventV1DbRepository() { UnitOfWork = uow };
                    var repoUnknownDeviceExport = new UnknownDeviceEventExportV1DBRepository() { UnitOfWork = uow };
                    var service = new DeviceEventV1Service(repo, repositoryRawData, repositoryProcessingData, repoUnknownDeviceExport) { UnitOfWork = uow };

                    var dataSet = new List<DeviceEventRawDataV1>();
                    {
                        var raw = new DeviceEventRawDataV1();
                        raw.Timestamp = DateTime.Now.AddSeconds(-1);
                        raw.DeviceCommunicationDate = DateTime.Now;
                        raw.DeviceSerialNumber = mse.CODMSE;
                        raw.FurtherInfo = $"FurtherInfo";
                        raw.Id = $"ID";
                        raw.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.Metrological,
                            RawCode = $"RawCode",
                            RawDescription = $"RawDescription",
                            ProgressiveValue = DateTime.Now.ToUnixSeconds(),
                            Timing = MdmDeviceEventTiming.SnapshotDate,
                            Value = MdmDeviceEvent.AuxiliaryNInputActive
                        };
                        raw.RemoteReadingId = mse.IDTLT;
                        dataSet.Add(raw);
                    }
                    {
                        var raw = new DeviceEventRawDataV1();
                        raw.Timestamp = DateTime.Now.AddSeconds(-1);
                        raw.DeviceCommunicationDate = DateTime.Now;
                        raw.DeviceSerialNumber = mse.CODMSE;
                        raw.FurtherInfo = $"FurtherInfo2";
                        raw.Id = $"ID2";
                        raw.Info = new DeviceEventInfoV1()
                        {
                            Queue = MdmDeviceEventQueue.NonMetrological,
                            RawCode = $"RawCode2",
                            RawDescription = $"RawDescription2",
                            Timing = MdmDeviceEventTiming.Start,
                            Value = MdmDeviceEvent.AtmosphericPressureSensorError
                        };
                        raw.RemoteReadingId = mse.IDTLT;
                        dataSet.Add(raw);
                    }

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new TrnDataItemOutcomeSettings() { });

                    service.ImportItemsAsync(1000, 100, new CancellationToken()).Wait();
                    service.ProcessNewItemsAsync(1000, 100, new CancellationToken()).Wait();

                    WebDeviceEventV1Controller controller = new WebDeviceEventV1Controller(uow).SetupForTest();

                    DeviceEventV1Filters filters = new DeviceEventV1Filters();
                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();

                    var resultSearch = controller.Search(MdmServiceKind.Electric, filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, resultSearch.StatusCode);
                    List<DeviceEventV1> deviceEvents = resultSearch.Content.Data.ConvertTo<List<DeviceEventV1>>();
                    Assert.True(deviceEvents.Count() >= 2);
                    foreach (var deviceEvent in deviceEvents)
                    {
                        filters.CompanyId = new TrnStringArrayFilter(deviceEvent.Company.Id);
                        filters.DeviceSerialNumber = new TrnStringArrayFilter(deviceEvent.Device.SerialNumber);
                        filters.HesProtocolCode = new TrnStringArrayFilter(deviceEvent.Device.HesProtocol.Code);
                        filters.SupplyPointCode = new TrnStringArrayFilter(deviceEvent.SupplyPoint.Code);
                        filters.Timestamp = new TrnDateTimeFilter(deviceEvent.Timestamp, deviceEvent.Timestamp);
                        filters.Timing = new TrnEnumArrayFilter<MdmDeviceEventTiming>(deviceEvent.Timing.Value.Value);
                        filters.Value = new TrnEnumArrayFilter<MdmDeviceEvent>((MdmDeviceEvent)deviceEvent.Value);

                        resultSearch = controller.Search(MdmServiceKind.Electric, filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                        responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;
                        Assert.Equal(HttpStatusCode.OK, resultSearch.StatusCode);
                        var deviceEventsS = resultSearch.Content.Data.ConvertTo<List<DeviceEventV1>>();
                        Assert.True(deviceEventsS.Count() == 1);
                    }
                    inTransaction.Cancel = true;
                });
            }
        }
    }
}