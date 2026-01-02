using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Log;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class TammMobileLogV1DbRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void CreateAndSearchLogBySearchDeviceKeysEvent()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MOBLOG");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var dtoStandAlone = new TammMobileDeviceSecurityKeysLogRawDataV1(new DeviceSecurityKeysWfmSearchInfoV1()
                    {
                        Service = MdmServiceKind.Electric,
                        Filters = new DeviceSecurityKeysV1WfmFilters(),
                        HesOutcome = new DeviceSecurityKeysSearchOnHesOutcomeV1() { Result = true },
                        Request = new TammMobileDeviceSecurityKeysRequestExtendedV1()
                        {
                            Source = TammMobileHandHeldRequestSource.StandAlone,
                            HandHeldId = new M_MOBHHTKEY { IDN = SampleORM.SampleIDN, KHHT = "001" }.GetId(),
                            HandHeldInfo = BuildSampleHandHeldInfoV1(),
                            OperatorId = uow.Context.User.OperatorId,
                            ApplicationVersion = "1.1.1.1",
                            DeviceId = "DeviceIdStandAlone",
                            DeviceKind = TammMobileDeviceKind.GdM,
                            Platform = TammMobilePlatform.Android,
                            DeviceSerialNumber = "322342323",
                        },
                    });

                    var dtoWorkOrder = new TammMobileDeviceSecurityKeysLogRawDataV1(new DeviceSecurityKeysWfmSearchInfoV1()
                    {
                        Service = MdmServiceKind.Electric,
                        Filters = new DeviceSecurityKeysV1WfmFilters(),
                        HesOutcome = new DeviceSecurityKeysSearchOnHesOutcomeV1() { Result = true },
                        Request = new TammMobileDeviceSecurityKeysRequestExtendedV1()
                        {
                            Source = TammMobileHandHeldRequestSource.WorkOrder,
                            HandHeldId = new M_MOBHHTKEY { IDN = SampleORM.SampleIDN, KHHT = "002" }.GetId(),
                            HandHeldInfo = BuildSampleHandHeldInfoV1(),
                            SourceCode = MdmWorkOrderCode.DeviceReprogramming,
                            SourceActivityCode = MdmCommandCode.DiagnosticsReset,
                            ApplicationVersion = "1.1.1.1",
                            DeviceId = "DeviceIdWorkOrder",
                            DeviceKind = TammMobileDeviceKind.GdM,
                            Platform = TammMobilePlatform.Android,
                            DeviceSerialNumber = "SRN",
                            SourceId = "23423re23e23e23",
                            SourceExternalId = "EXTID",
                            SupplyPointCode = "PDM",
                            OperatorId = uow.Context.User.OperatorId
                        },
                    });

                    var repo = new TammMobileLogV1DbRepository() { UnitOfWork = uow };

                    repo.Create(dtoStandAlone);
                    repo.Create(dtoWorkOrder);

                    var logsForSearchDeviceKeysEvent = repo.Search(new TammMobileLogV1Filters(), new TrnSearchSettingsV1());

                    Assert.True(logsForSearchDeviceKeysEvent.Count == 2, $"The search method found {logsForSearchDeviceKeysEvent.Count} items instand of 2");
                    Assert.True(logsForSearchDeviceKeysEvent.Exists(x => x.Source.Value == TammMobileHandHeldRequestSource.StandAlone), $"does not exist item with a Source equal to {TammMobileHandHeldRequestSource.StandAlone}");
                    Assert.True(logsForSearchDeviceKeysEvent.Exists(x => x.Source.Value == TammMobileHandHeldRequestSource.WorkOrder), $"does not exist item with a Source equal to {TammMobileHandHeldRequestSource.WorkOrder}");

                    var logStandAlone = logsForSearchDeviceKeysEvent.Find(x => x.Source.Value == TammMobileHandHeldRequestSource.StandAlone);

                    Assert.True(logStandAlone.LogKind.Value == TammMobileLogKind.DeviceSecurityKeys, $"unexpected LogKind value {logStandAlone.LogKind.Value}");
                    Assert.True(logStandAlone.ActivityKind.Value == TammMobileActivityKind.DeviceSecurityKeysDownload, $"unexpected ActivityKind value {logStandAlone.ActivityKind.Value}");

                    bool correctSourceAndActivityCode = logStandAlone.SourceCode.IsNullOrWhiteSpace() && logStandAlone.SourceCodeDescription.IsNullOrWhiteSpace() && logStandAlone.SourceActivityCode.IsNullOrWhiteSpace() && logStandAlone.SourceActivityCodeDescription.IsNullOrWhiteSpace();
                    Assert.True(correctSourceAndActivityCode, "invalid source code or activity code");

                    var logWorkOrder = logsForSearchDeviceKeysEvent.Find(x => x.Source.Value == TammMobileHandHeldRequestSource.WorkOrder);

                    Assert.True(logWorkOrder.LogKind.Value == TammMobileLogKind.DeviceSecurityKeys, $"unexpected LogKind value {logStandAlone.LogKind.Value}");
                    Assert.True(logWorkOrder.ActivityKind.Value == TammMobileActivityKind.DeviceSecurityKeysDownload, $"unexpected ActivityKind value {logStandAlone.ActivityKind.Value}");
                    correctSourceAndActivityCode = !logWorkOrder.SourceCode.IsNullOrWhiteSpace() && !logWorkOrder.SourceCodeDescription.IsNullOrWhiteSpace() && !logWorkOrder.SourceActivityCode.IsNullOrWhiteSpace() && !logWorkOrder.SourceActivityCodeDescription.IsNullOrWhiteSpace();
                    Assert.True(correctSourceAndActivityCode, "invalid source code or activity code");

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
