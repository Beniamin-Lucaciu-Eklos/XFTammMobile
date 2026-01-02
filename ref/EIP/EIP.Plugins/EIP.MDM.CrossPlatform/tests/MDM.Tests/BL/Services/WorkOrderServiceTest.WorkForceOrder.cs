using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOHP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Terranova.WebApi;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static EIP.Plugin.MDM.Tests.SampleData.NET46.TammMobile.SampleStorage;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    public partial class WorkOrderServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void WorkOrderService_TammMobileWorkForceOrderDraftAndAssignedWebCreation()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    var serviceWo = BuildWorkOrderService(uow);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string requestWorkOrderCode = MdmWorkOrderCode.SupplyActivation;

                    string deviceSerialNumber = "08T4E5A7414012801";
                    string supplyPointCode = "IT017E90000001";


                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    var requestContent = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = DateTime.Now,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                    };

                    var request = new WebWorkForceOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        Service = setupService,
                        DeviceSerialNumber = deviceSerialNumber,
                        SupplyPointCode = supplyPointCode,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                        CompanyId = wfoSetup.Company.Id,
                        RequestOperatorNote = "Nota operatore",
                        DueDate = DateTime.Now.AddDays(3),
                    };

                    var requests = new List<WebWorkForceOrderRequestV1>();
                    requests.Add(request);

                    uow.Context.User.OperatorId = wfoSetup.Operator.Id;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>>, string> validateAndExtractEnqueueOutcome = (outcome) =>
                    {

                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().Id;
                    };

                    Func<string, InternalWorkForceOrderV1> searchWorkForceOrder = (id) =>
                    {

                        var woFilters = new WorkForceOrderV1Filters { Id = new TrnStringFilter(id) };
                        var wfoItemsFromSearch = serviceWo.SearchForWorkForceOrder(woFilters, new TrnSearchSettingsV1());

                        Assert.True(wfoItemsFromSearch != null && wfoItemsFromSearch.Count == 1 && wfoItemsFromSearch.First().Id == id);

                        var item = wfoItemsFromSearch.First();
                        return item;
                    };

                    Action<DateTime, DateTime> validateDate = (date1, date2) =>
                    {

                        AssertTrue(date1.Year == date2.Year);
                        AssertTrue(date1.Month == date2.Month);
                        AssertTrue(date1.Day == date2.Day);
                        AssertTrue(date1.Hour == date2.Hour);
                        AssertTrue(date1.Minute == date2.Minute);
                        AssertTrue(date1.Second == date2.Second);
                    };

                    var resultWithoutModule = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    AssertTrue(resultWithoutModule.Info.Status == TrnDataOutcomeStatus.Error);

                    wfoSetup.TryActivateModule(uow);

                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    var createdId = validateAndExtractEnqueueOutcome(result);
                    var foundedWfoRequest1 = searchWorkForceOrder(createdId);

                    Assert.True(foundedWfoRequest1.Status == MdmWorkForceOrderStatus.Draft);
                    Assert.True(foundedWfoRequest1.Code == request.Code);
                    Assert.True(foundedWfoRequest1.Service == request.Service);
                    Assert.True(foundedWfoRequest1.DeviceSerialNumber == request.DeviceSerialNumber);
                    Assert.True(foundedWfoRequest1.SupplyPointCode == request.SupplyPointCode);
                    Assert.True(foundedWfoRequest1.Company.Id == request.CompanyId);
                    Assert.True(foundedWfoRequest1.WorkForceOperator?.Id.IsNullOrEmpty());
                    Assert.True(foundedWfoRequest1.RequestOperatorNote == request.RequestOperatorNote);
                    Assert.True(!foundedWfoRequest1.IsWorkForceRequest);
                    validateDate(foundedWfoRequest1.DueDate.Value, request.DueDate.Value);

                    request.WorkForceOperatorId = wfoSetup.Operator.Id;
                    request.Id = createdId;

                    requests = new List<WebWorkForceOrderRequestV1>();
                    requests.Add(request);

                    result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    createdId = validateAndExtractEnqueueOutcome(result);
                    var foundedWfoRequest2 = searchWorkForceOrder(createdId);

                    Assert.True(foundedWfoRequest2.Status == MdmWorkForceOrderStatus.Assigned);
                    Assert.True(foundedWfoRequest2.Code == request.Code);
                    Assert.True(foundedWfoRequest2.Service == request.Service);
                    Assert.True(foundedWfoRequest2.DeviceSerialNumber == request.DeviceSerialNumber);
                    Assert.True(foundedWfoRequest2.SupplyPointCode == request.SupplyPointCode);
                    Assert.True(foundedWfoRequest2.Company.Id == request.CompanyId);
                    Assert.True(foundedWfoRequest2.WorkForceOperator.Id == request.WorkForceOperatorId);
                    Assert.True(foundedWfoRequest2.RequestOperatorNote == request.RequestOperatorNote);
                    Assert.True(!foundedWfoRequest1.IsWorkForceRequest);
                    validateDate(foundedWfoRequest2.DueDate.Value, request.DueDate.Value);

                    Assert.True(foundedWfoRequest2.ExternalId == foundedWfoRequest1.ExternalId);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_TammMobileWorkForceOrderDatasetWebCreation()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    var serviceWo = BuildWorkOrderService(uow);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    string deviceSerialNumberRemoval = "08T4E5A7414012801";
                    string supplyPointCode = "IT017E90000001";


                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    var requestContentRemoval = new WorkOrderRemovalElectricContentV1 { };

                    var requestRemoval = new WebWorkForceOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.Removal,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContentRemoval.SerializeAsJson(uow.Context) },
                        Service = setupService,
                        DeviceSerialNumber = deviceSerialNumberRemoval,
                        SupplyPointCode = supplyPointCode,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfoSetup.Operator.Id,
                    };

                    var requestContentInstallation = new WorkOrderInstallationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = DateTime.Now,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                        ReductionFactor = 100,
                    };

                    var requestInstallation = new WebWorkForceOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.Installation,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContentInstallation.SerializeAsJson(uow.Context) },
                        Service = setupService,
                        SupplyPointCode = supplyPointCode,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfoSetup.Operator.Id,
                    };

                    var requests = new List<WebWorkForceOrderRequestV1>();
                    requests.Add(requestRemoval);
                    requests.Add(requestInstallation);

                    uow.Context.User.OperatorId = wfoSetup.Operator.Id;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    Action<TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>>> validateOutcome = (outcome) =>
                    {

                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 2);
                    };

                    Func<string, InternalWorkForceOrderV1> searchWorkForceOrder = (id) =>
                    {

                        var woFilters = new WorkForceOrderV1Filters { Id = new TrnStringFilter(id) };
                        var wfoItemsFromSearch = serviceWo.SearchForWorkForceOrder(woFilters, new TrnSearchSettingsV1());

                        Assert.True(wfoItemsFromSearch != null && wfoItemsFromSearch.Count == 1 && wfoItemsFromSearch.First().Id == id);

                        var item = wfoItemsFromSearch.First();
                        return item;
                    };

                    Action<InternalWorkForceOrderV1, WebWorkForceOrderRequestV1, bool> validateWorkForceOrder = (wfo, request, isNullOrEmptyDeviceSerialNumber) =>
                    {

                        AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Assigned);
                        AssertTrue(wfo.Code == request.Code);
                        AssertTrue(wfo.Service == request.Service);
                        if (!isNullOrEmptyDeviceSerialNumber)
                            AssertTrue(wfo.DeviceSerialNumber == request.DeviceSerialNumber);
                        else
                            AssertTrue(wfo.DeviceSerialNumber.IsNullOrEmpty());
                        AssertTrue(wfo.SupplyPointCode == request.SupplyPointCode);
                        AssertTrue(wfo.Company.Id == request.CompanyId);
                        AssertTrue(wfo.WorkForceOperator.Id == request.WorkForceOperatorId);
                        AssertTrue(!wfo.IsWorkForceRequest);
                    };

                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    validateOutcome(result);

                    var foundedRemovalWfo = searchWorkForceOrder(result.Data.Where(x => x.DataItem?.Code == requestRemoval.Code).Select(y => y.DataItem).FirstOrDefault().Id);
                    var foundedInstallationWfo = searchWorkForceOrder(result.Data.Where(x => x.DataItem?.Code == requestInstallation.Code).Select(y => y.DataItem).FirstOrDefault().Id);

                    validateWorkForceOrder(foundedRemovalWfo, requestRemoval, false);
                    validateWorkForceOrder(foundedInstallationWfo, requestInstallation, true);

                    AssertTrue(foundedInstallationWfo.LinkedExternalId == foundedRemovalWfo.ExternalId);

                    requests = new List<WebWorkForceOrderRequestV1>();
                    requestInstallation.Id = foundedInstallationWfo.Id;
                    requests.Add(requestInstallation);

                    result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    foundedInstallationWfo = searchWorkForceOrder(result.Data.Where(x => x.DataItem?.Code == requestInstallation.Code).Select(y => y.DataItem).FirstOrDefault().Id);

                    validateWorkForceOrder(foundedRemovalWfo, requestRemoval, false);
                    validateWorkForceOrder(foundedInstallationWfo, requestInstallation, true);

                    AssertTrue(foundedInstallationWfo.LinkedExternalId == foundedRemovalWfo.ExternalId);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TammMobileWorkForceOrderSupplyActivationWorkFlowAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var serviceWo = BuildWorkOrderService(uow);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string requestWorkOrderCode = MdmWorkOrderCode.SupplyActivation;

                    string deviceSerialNumber = "08T4E5A7414012801";
                    string supplyPointCode = "IT017E90000001";

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    var requestContent = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = DateTime.Now,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                    };

                    DateTime requestDueDate = DateTime.Today.AddDays(10);

                    var request = new WebWorkForceOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        Service = setupService,
                        DeviceSerialNumber = deviceSerialNumber,
                        SupplyPointCode = supplyPointCode,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfoSetup.Operator.Id,
                        RequestOperatorNote = "Operator note",
                        DueDate = requestDueDate,
                    };

                    var requests = new List<WebWorkForceOrderRequestV1>();
                    requests.Add(request);

                    uow.Context.User.OperatorId = wfoSetup.Operator.Id;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>>, string> validateAndExtractEnqueueOutcome = (outcome) =>
                    {
                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().Id;
                    };

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>, string> validateAndExtractUpdateOutcome = (outcome) =>
                    {
                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().Id;
                    };

                    Func<string, InternalWorkForceOrderV1> searchWorkForceOrder = (id) =>
                    {
                        var woFilters = new WorkForceOrderV1Filters { Id = new TrnStringFilter(id) };
                        var wfoItemsFromSearch = serviceWo.SearchForWorkForceOrder(woFilters, new TrnSearchSettingsV1());

                        Assert.True(wfoItemsFromSearch != null && wfoItemsFromSearch.Count == 1 && wfoItemsFromSearch.First().Id == id);

                        var item = wfoItemsFromSearch.First();
                        return item;
                    };

                    Action<DateTime, DateTime> validateDate = (date1, date2) =>
                    {
                        AssertTrue(date1.Year == date2.Year);
                        AssertTrue(date1.Month == date2.Month);
                        AssertTrue(date1.Day == date2.Day);
                        AssertTrue(date1.Hour == date2.Hour);
                        AssertTrue(date1.Minute == date2.Minute);
                        AssertTrue(date1.Second == date2.Second);
                    };

                    Action<InternalWorkForceOrderV1, WebWorkForceOrderRequestV1, MdmWorkForceOrderStatus?> validateWorkForceOrder = (wfo, wfoRequest, expectedStatus) =>
                    {
                        if (!expectedStatus.HasValue)
                        {
                            if (wfoRequest.WorkForceOperatorId.IsNullOrEmpty())
                                AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Draft);
                            else
                                AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Assigned);
                        }
                        else
                            AssertTrue(wfo.Status == expectedStatus.Value);

                        AssertTrue(wfo.Code == wfoRequest.Code);
                        AssertTrue(wfo.Service == wfoRequest.Service);
                        AssertTrue(wfo.DeviceSerialNumber == wfoRequest.DeviceSerialNumber);
                        AssertTrue(wfo.SupplyPointCode == wfoRequest.SupplyPointCode);
                        AssertTrue(wfo.Company.Id == wfoRequest.CompanyId);
                        AssertTrue(wfo.WorkForceOperator.Id == wfoRequest.WorkForceOperatorId);
                        AssertTrue(!wfo.ExternalId.IsNullOrEmpty());
                        AssertTrue(wfo.OperatorAssignmentDate.HasValue);
                        AssertTrue(wfo.RequestOperatorNote == wfoRequest.RequestOperatorNote);
                        validateDate(wfo.DueDate.Value, wfoRequest.DueDate.Value);
                    };

                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    var createdId = validateAndExtractEnqueueOutcome(result);
                    var foundedWfoRequest = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoRequest, request, null);

                    var handHeldInfo = new HandHeldInfoV1
                    {
                        Brand = "Brand",
                        Description = "Description",
                        Imei = "Imei",
                        Model = "Model",
                        OsVersion = "OsVersion",
                        SerialNumber = "SerialNumber",
                    };

                    var tammMobileUpdateStatusRequestContent = new WorkForceOrderUpdateStatusActionContentV1
                    {
                        Status = MdmWorkForceOrderRequestedStatus.DownloadedOnHandheld,
                        DownloadDate = DateTime.Now,
                        Note = "Work force Note",
                    };

                    var tammMobileUpdateStatusRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = foundedWfoRequest.Id,
                        Action = MdmWorkForceOrderActionKind.UpdateStatus,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileUpdateStatusRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileUpdateStatusRequests = new List<WorkForceOrderActionRequestV1>();
                    tammMobileUpdateStatusRequests.Add(tammMobileUpdateStatusRequest);

                    var updateOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedWfoRequest.WorkForceOperator?.Id, tammMobileUpdateStatusRequests, new TrnDataItemOutcomeSettings());
                    var updatedId = validateAndExtractUpdateOutcome(updateOutcome);
                    var foundedWfoUpdated = searchWorkForceOrder(updatedId);
                    validateWorkForceOrder(foundedWfoUpdated, request, MdmWorkForceOrderStatus.DownloadedOnHandheld);
                    AssertTrue(foundedWfoUpdated.OperatorAssignmentDate.HasValue);
                    AssertTrue(foundedWfoUpdated.WorkForceOperatorNote == tammMobileUpdateStatusRequestContent.Note);

                    DateTime executionTimestamp = DateTime.Now;

                    List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                    var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
                    tammMobileActivityOutcome.ActivityCode = request.Code;
                    tammMobileActivityOutcome.ExecutionTimestamp = executionTimestamp;
                    tammMobileActivityOutcome.Result = 1;

                    tammMobileActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
                    tammMobileActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1();

                    tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                    {
                        Format = TammMobileStatusWordStringRawContentFormat.Enel,
                        Value = "000000000",
                    };
                    tammMobileActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
                    {
                        Format = TammMobileStatusWordStringRawContentFormat.Enel,
                        Value = "000000000",
                    };
                    var tammMobileDeviceCommunications = new List<TammMobileDeviceCommunicationV1>();
                    tammMobileDeviceCommunications.Add(new TammMobileDeviceCommunicationV1()
                    {
                        RequestRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                        {
                            Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                            Value = "Bundle[{K2_BUNDLE=Bundle[{FIELD_K2=MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==}], JWT_TOKEN=eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg4NDE1MDA1LCJpYXQiOjE1ODQwOTUwMDV9.Q09bucnivqQBnr-kVuqj-a1gVsf9E0RjbJrAdKjjQegfF3bbkqLBBWhKYl-VMhD4U9q_eKtdC8WesQ-0fzW1glp-npSyTGNNcKa4Hi-GwAIzSiB4ItCo48gt5-fEtGW0F9UOWPxptMjVy9kpUBlBbrGlmBQaWysn4lxsoNbvjvufmZHTjo3sAYb6dKS_Bsyg9wHhWOaanBKlu09Rjpvi_lbmWeDKRnMwSjSP3542w27ZFKxtIrWK8xOe_WvJs0yBzO5WjHlh1mGn_McEman_yuCBav3MMxcm-8Djk7XGERHlNtQCL1B1ZkuXdDJDg7iQeWmrLGqahqtf_yUl9Rp8HLvogsK0vuB49UucmhjfVBw9B8E-sOV8lPcIFVX4U5JsSTEfdNyxxG07hVxBvfTM1tFSkl_9TMwZEnpkvh_ulocjwe1RdhELDxbANMeRr38-IcOomq1A6WGLRMThmIgQJOhTDZVja1P-eUBp0M504S2cvJD4ymR2ie7MHys1UGYdlaIuPtgBab2CUi_rvw525b2n78YZA5KwgT_A9GCM94dLrlhEQ_MdLPCNSMxMak2sxV4UdXEiTloSIA5iwrRh1tUKLJV5I-OWewVsfrxLf4SDj6SNcxDtiPF5rfIhipEP8-stE89o4BK5xTV1zEfWkUclWhx_aOn4dWpv0olQqnA, COMMAND=RIM, METER_EXT=Bundle[{METER_SERIAL_NUMBER=14091854, METER_CODE=08T4E5A24}], SEND_DATA_TO=eu.terranovasoftware.tammmobile.enel.smpr.receiver}]",
                        },
                        ResponseRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                        {
                            Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                            Value = "Bundle[mParcelledData.dataSize=532]",
                        }
                    });
                    tammMobileActivityOutcome.DeviceCommunicationSession = new TammMobileDeviceCommunicationSessionV1()
                    {
                        Protocol = TammMobileDeviceProtocolKind.EnelSmpr,
                        DeviceCommunications = tammMobileDeviceCommunications,
                    };
                    tammMobileOutcome.Add(tammMobileActivityOutcome);

                    var tammMobileFinalizeRequestContent = new WorkForceOrderFinalizeActionContentV1
                    {
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context.Data.Settings.Dto.Json)),
                        Note = "Finalize note",
                    };

                    var tammMobileFinalizeRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = foundedWfoRequest.Id,
                        Action = MdmWorkForceOrderActionKind.Finalize,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileFinalizeRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileFinalizeRequests = new List<WorkForceOrderActionRequestV1>();
                    tammMobileFinalizeRequests.Add(tammMobileFinalizeRequest);

                    var finalizeOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedWfoRequest.WorkForceOperator?.Id, tammMobileFinalizeRequests, new TrnDataItemOutcomeSettings());
                    var finalizeId = validateAndExtractUpdateOutcome(finalizeOutcome);
                    var foundedWfoFinalized = searchWorkForceOrder(finalizeId);
                    validateWorkForceOrder(foundedWfoFinalized, request, MdmWorkForceOrderStatus.OutcomeReceived);
                    AssertTrue(foundedWfoFinalized.WorkForceResult == MdmWorkForceOrderPhaseResult.Received);
                    AssertTrue(foundedWfoFinalized.WorkForceOperatorNote == tammMobileFinalizeRequestContent.Note);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    var foundedWfoEnded = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoEnded, request, MdmWorkForceOrderStatus.Completed);
                    AssertTrue(foundedWfoEnded.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(foundedWfoEnded.WorkForceOutcomeDate.HasValue);

                    validateDate(foundedWfoEnded.WorkForceExecutionDate.Value, executionTimestamp);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TammMobileWorkForceOrderInstallationEdynaWorkFlowAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands, repoEnelTwoBeatXml);

                    string idnEdyna = "00D4";

                    string setupIdn = idnEdyna;
                    string setupIdnex = idnEdyna;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string requestWorkOrderCode = MdmWorkOrderCode.Installation;

                    string supplyPointCode = "IT017E90000001";

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    var requestContent = new WorkOrderInstallationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = DateTime.Now,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                        ReductionFactor = 100,
                    };

                    var request = new WebWorkForceOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        Service = setupService,
                        SupplyPointCode = supplyPointCode,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfoSetup.Operator.Id,
                    };

                    var requests = new List<WebWorkForceOrderRequestV1>();
                    requests.Add(request);

                    uow.Context.User.OperatorId = wfoSetup.Operator.Id;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>>, string> validateAndExtractEnqueueOutcome = (outcome) =>
                    {
                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().Id;
                    };

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>, string> validateAndExtractUpdateOutcome = (outcome) =>
                    {
                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().Id;
                    };

                    Func<string, InternalWorkForceOrderV1> searchWorkForceOrder = (id) =>
                    {
                        var woFilters = new WorkForceOrderV1Filters { Id = new TrnStringFilter(id) };
                        var wfoItemsFromSearch = serviceWo.SearchForWorkForceOrder(woFilters, new TrnSearchSettingsV1());

                        Assert.True(wfoItemsFromSearch != null && wfoItemsFromSearch.Count == 1 && wfoItemsFromSearch.First().Id == id);

                        var item = wfoItemsFromSearch.First();
                        return item;
                    };

                    Action<InternalWorkForceOrderV1, WebWorkForceOrderRequestV1, MdmWorkForceOrderStatus?> validateWorkForceOrder = (wfo, wfoRequest, expectedStatus) =>
                    {
                        if (!expectedStatus.HasValue)
                        {
                            if (wfoRequest.WorkForceOperatorId.IsNullOrEmpty())
                                AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Draft);
                            else
                                AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Assigned);
                        }
                        else
                            AssertTrue(wfo.Status == expectedStatus.Value);

                        AssertTrue(wfo.Code == wfoRequest.Code);
                        AssertTrue(wfo.Service == wfoRequest.Service);
                        AssertTrue(wfo.SupplyPointCode == wfoRequest.SupplyPointCode);
                        AssertTrue(wfo.Company.Id == wfoRequest.CompanyId);
                        AssertTrue(wfo.WorkForceOperator.Id == wfoRequest.WorkForceOperatorId);
                        AssertTrue(!wfo.ExternalId.IsNullOrEmpty());
                        AssertTrue(wfo.OperatorAssignmentDate.HasValue);

                    };

                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    var createdId = validateAndExtractEnqueueOutcome(result);
                    var foundedWfoRequest = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoRequest, request, null);

                    var handHeldInfo = new HandHeldInfoV1
                    {
                        Brand = "Brand",
                        Description = "Description",
                        Imei = "Imei",
                        Model = "Model",
                        OsVersion = "OsVersion",
                        SerialNumber = "SerialNumber",
                    };

                    var tammMobileUpdateStatusRequestContent = new WorkForceOrderUpdateStatusActionContentV1
                    {
                        Status = MdmWorkForceOrderRequestedStatus.DownloadedOnHandheld,
                        DownloadDate = DateTime.Now,
                        Note = "Note",
                    };

                    var tammMobileUpdateStatusRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = foundedWfoRequest.Id,
                        Action = MdmWorkForceOrderActionKind.UpdateStatus,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileUpdateStatusRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileUpdateStatusRequests = new List<WorkForceOrderActionRequestV1>();
                    tammMobileUpdateStatusRequests.Add(tammMobileUpdateStatusRequest);

                    var updateOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedWfoRequest.WorkForceOperator?.Id, tammMobileUpdateStatusRequests, new TrnDataItemOutcomeSettings());
                    var updatedId = validateAndExtractUpdateOutcome(updateOutcome);
                    var foundedWfoUpdated = searchWorkForceOrder(updatedId);
                    validateWorkForceOrder(foundedWfoUpdated, request, MdmWorkForceOrderStatus.DownloadedOnHandheld);
                    AssertTrue(foundedWfoUpdated.OperatorAssignmentDate.HasValue);

                    DateTime executionTimestamp = DateTime.Now;
                    string installedDeviceSerialNumber = "123456";

                    List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                    var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
                    tammMobileActivityOutcome.ActivityCode = request.Code;
                    tammMobileActivityOutcome.ExecutionTimestamp = executionTimestamp;
                    tammMobileActivityOutcome.Result = 1;

                    DateTime currentReadingsTimestamp = DateTime.Now;
                    DateTime lastBillingReadings = DateTime.Now;

                    tammMobileActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
                    tammMobileActivityOutcome.DeviceData.Data = new TammMobileDeviceDataV1
                    {
                        CurrentReadings = new TammMobileDeviceCurrentReadingsV1
                        {
                            Timestamp = currentReadingsTimestamp,
                            ActiveEnergy = 1,
                            ActiveEnergyOutput = 2,
                            ActiveEnergyOutputT1 = 3,
                            ActiveEnergyOutputT2 = 4,
                            ActiveEnergyOutputT3 = 5,
                            ActiveEnergyOutputT4 = 6,
                            ActiveEnergyOutputT5 = 7,
                            ActiveEnergyOutputT6 = 8,
                            ActiveEnergyT1 = 9,
                            ActiveEnergyT2 = 10,
                            ActiveEnergyT3 = 11,
                            ActiveEnergyT4 = 12,
                            ActiveEnergyT5 = 13,
                            ActiveEnergyT6 = 14,
                            ActivePeakPower = 15,
                            ActivePeakPowerOutput = 16,
                            ActivePeakPowerOutputT1 = 17,
                            ActivePeakPowerOutputT2 = 18,
                            ActivePeakPowerOutputT1Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT2Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT3 = 19,
                            ActivePeakPowerOutputT3Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT4 = 20,
                            ActivePeakPowerOutputT4Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT5 = 21,
                            ActivePeakPowerOutputT5Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT6 = 22,
                            ActivePeakPowerOutputT6Timestamp = DateTime.Now,
                            ActivePeakPowerOutputTimestamp = DateTime.Now,
                            ActivePeakPowerT1 = 23,
                            ActivePeakPowerT1Timestamp = DateTime.Now,
                            ActivePeakPowerT2 = 24,
                            ActivePeakPowerT2Timestamp = DateTime.Now,
                            ActivePeakPowerT3 = 25,
                            ActivePeakPowerT3Timestamp = DateTime.Now,
                            ActivePeakPowerT4 = 26,
                            ActivePeakPowerT4Timestamp = DateTime.Now,
                            ActivePeakPowerT5 = 27,
                            ActivePeakPowerT5Timestamp = DateTime.Now,
                            ActivePeakPowerT6 = 28,
                            ActivePeakPowerT6Timestamp = DateTime.Now,
                            ActivePeakPowerTimestamp = DateTime.Now,
                            ReactiveEnergy = 29,
                            ReactiveEnergyOutput = 30,
                            ReactiveEnergyOutputT1 = 31,
                            ReactiveEnergyOutputT2 = 32,
                            ReactiveEnergyOutputT3 = 33,
                            ReactiveEnergyOutputT4 = 34,
                            ReactiveEnergyOutputT5 = 35,
                            ReactiveEnergyOutputT6 = 36,
                            ReactiveEnergyT1 = 37,
                            ReactiveEnergyT2 = 38,
                            ReactiveEnergyT3 = 39,
                            ReactiveEnergyT4 = 40,
                            ReactiveEnergyT5 = 41,
                            ReactiveEnergyT6 = 42,
                        },
                        LastBillingReadings = new TammMobileDeviceBillingReadingsV1
                        {
                            Timestamp = lastBillingReadings,
                            ActiveEnergy = 11,
                            ActiveEnergyOutput = 12,
                            ActiveEnergyOutputT1 = 13,
                            ActiveEnergyOutputT2 = 14,
                            ActiveEnergyOutputT3 = 15,
                            ActiveEnergyOutputT4 = 16,
                            ActiveEnergyOutputT5 = 17,
                            ActiveEnergyOutputT6 = 18,
                            ActiveEnergyT1 = 19,
                            ActiveEnergyT2 = 110,
                            ActiveEnergyT3 = 111,
                            ActiveEnergyT4 = 112,
                            ActiveEnergyT5 = 113,
                            ActiveEnergyT6 = 114,
                            ActivePeakPower = 115,
                            ActivePeakPowerOutput = 116,
                            ActivePeakPowerOutputT1 = 117,
                            ActivePeakPowerOutputT2 = 118,
                            ActivePeakPowerOutputT1Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT2Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT3 = 119,
                            ActivePeakPowerOutputT3Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT4 = 120,
                            ActivePeakPowerOutputT4Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT5 = 121,
                            ActivePeakPowerOutputT5Timestamp = DateTime.Now,
                            ActivePeakPowerOutputT6 = 122,
                            ActivePeakPowerOutputT6Timestamp = DateTime.Now,
                            ActivePeakPowerOutputTimestamp = DateTime.Now,
                            ActivePeakPowerT1 = 123,
                            ActivePeakPowerT1Timestamp = DateTime.Now,
                            ActivePeakPowerT2 = 124,
                            ActivePeakPowerT2Timestamp = DateTime.Now,
                            ActivePeakPowerT3 = 125,
                            ActivePeakPowerT3Timestamp = DateTime.Now,
                            ActivePeakPowerT4 = 126,
                            ActivePeakPowerT4Timestamp = DateTime.Now,
                            ActivePeakPowerT5 = 127,
                            ActivePeakPowerT5Timestamp = DateTime.Now,
                            ActivePeakPowerT6 = 128,
                            ActivePeakPowerT6Timestamp = DateTime.Now,
                            ActivePeakPowerTimestamp = DateTime.Now,
                            ReactiveEnergy = 129,
                            ReactiveEnergyOutput = 130,
                            ReactiveEnergyOutputT1 = 131,
                            ReactiveEnergyOutputT2 = 132,
                            ReactiveEnergyOutputT3 = 133,
                            ReactiveEnergyOutputT4 = 134,
                            ReactiveEnergyOutputT5 = 135,
                            ReactiveEnergyOutputT6 = 136,
                            ReactiveEnergyT1 = 137,
                            ReactiveEnergyT2 = 138,
                            ReactiveEnergyT3 = 139,
                            ReactiveEnergyT4 = 140,
                            ReactiveEnergyT5 = 141,
                            ReactiveEnergyT6 = 142,
                        }
                    };
                    tammMobileActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1()
                    {
                        DeviceId = "DeviceId",
                        HwVersion = "1.1",
                        FixedSwVersion = "1.2",
                        SwVersion = "1.3",
                        SerialNumber = installedDeviceSerialNumber,
                    };

                    tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                    {
                        Format = TammMobileStatusWordStringRawContentFormat.Enel,
                        Value = "0000000000000000",
                    };
                    tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord2 = new TammMobileStatusWordStringRawContentV1()
                    {
                        Format = TammMobileStatusWordStringRawContentFormat.Enel,
                        Value = "1000000000000000",
                    };
                    tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord3 = new TammMobileStatusWordStringRawContentV1()
                    {
                        Format = TammMobileStatusWordStringRawContentFormat.Enel,
                        Value = "0000000000000001",
                    };
                    tammMobileActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
                    {
                        Format = TammMobileStatusWordStringRawContentFormat.Enel,
                        Value = "000000000",
                    };
                    var tammMobileDeviceCommunications = new List<TammMobileDeviceCommunicationV1>();
                    tammMobileDeviceCommunications.Add(new TammMobileDeviceCommunicationV1()
                    {
                        RequestRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                        {
                            Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                            Value = "Bundle[{K2_BUNDLE=Bundle[{FIELD_K2=MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==}], JWT_TOKEN=eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg4NDE1MDA1LCJpYXQiOjE1ODQwOTUwMDV9.Q09bucnivqQBnr-kVuqj-a1gVsf9E0RjbJrAdKjjQegfF3bbkqLBBWhKYl-VMhD4U9q_eKtdC8WesQ-0fzW1glp-npSyTGNNcKa4Hi-GwAIzSiB4ItCo48gt5-fEtGW0F9UOWPxptMjVy9kpUBlBbrGlmBQaWysn4lxsoNbvjvufmZHTjo3sAYb6dKS_Bsyg9wHhWOaanBKlu09Rjpvi_lbmWeDKRnMwSjSP3542w27ZFKxtIrWK8xOe_WvJs0yBzO5WjHlh1mGn_McEman_yuCBav3MMxcm-8Djk7XGERHlNtQCL1B1ZkuXdDJDg7iQeWmrLGqahqtf_yUl9Rp8HLvogsK0vuB49UucmhjfVBw9B8E-sOV8lPcIFVX4U5JsSTEfdNyxxG07hVxBvfTM1tFSkl_9TMwZEnpkvh_ulocjwe1RdhELDxbANMeRr38-IcOomq1A6WGLRMThmIgQJOhTDZVja1P-eUBp0M504S2cvJD4ymR2ie7MHys1UGYdlaIuPtgBab2CUi_rvw525b2n78YZA5KwgT_A9GCM94dLrlhEQ_MdLPCNSMxMak2sxV4UdXEiTloSIA5iwrRh1tUKLJV5I-OWewVsfrxLf4SDj6SNcxDtiPF5rfIhipEP8-stE89o4BK5xTV1zEfWkUclWhx_aOn4dWpv0olQqnA, COMMAND=RIM, METER_EXT=Bundle[{METER_SERIAL_NUMBER=14091854, METER_CODE=08T4E5A24}], SEND_DATA_TO=eu.terranovasoftware.tammmobile.enel.smpr.receiver}]",
                        },
                        ResponseRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                        {
                            Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                            Value = "Bundle[mParcelledData.dataSize=532]",
                        }
                    });
                    tammMobileActivityOutcome.DeviceCommunicationSession = new TammMobileDeviceCommunicationSessionV1()
                    {
                        Protocol = TammMobileDeviceProtocolKind.EnelSmpr,
                        DeviceCommunications = tammMobileDeviceCommunications,
                    };
                    tammMobileOutcome.Add(tammMobileActivityOutcome);

                    var tammMobileFinalizeRequestContent = new WorkForceOrderFinalizeActionContentV1
                    {
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context.Data.Settings.Dto.Json))
                    };

                    var tammMobileFinalizeRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = foundedWfoRequest.Id,
                        Action = MdmWorkForceOrderActionKind.Finalize,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileFinalizeRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileFinalizeRequests = new List<WorkForceOrderActionRequestV1>();
                    tammMobileFinalizeRequests.Add(tammMobileFinalizeRequest);

                    var finalizeOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedWfoRequest.WorkForceOperator?.Id, tammMobileFinalizeRequests, new TrnDataItemOutcomeSettings());
                    var finalizeId = validateAndExtractUpdateOutcome(finalizeOutcome);

                    var foundedWfoFinalized = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoFinalized, request, MdmWorkForceOrderStatus.OutcomeReceived);
                    AssertTrue(foundedWfoFinalized.WorkForceResult == MdmWorkForceOrderPhaseResult.Received);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    var foundedWfoToSendHes = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoToSendHes, request, MdmWorkForceOrderStatus.HesCommandToBeSent);
                    AssertTrue(foundedWfoToSendHes.Id == createdId);
                    AssertTrue(foundedWfoToSendHes.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(foundedWfoToSendHes.WorkForceOutcomeDate.HasValue);
                    AssertTrue(foundedWfoToSendHes.DeviceSerialNumber == installedDeviceSerialNumber);

                    Action<DateTime, DateTime> validateDate = (date1, date2) =>
                    {
                        AssertTrue(date1.Year == date2.Year);
                        AssertTrue(date1.Month == date2.Month);
                        AssertTrue(date1.Day == date2.Day);
                        AssertTrue(date1.Hour == date2.Hour);
                        AssertTrue(date1.Minute == date2.Minute);
                        AssertTrue(date1.Second == date2.Second);
                    };

                    validateDate(foundedWfoToSendHes.WorkForceExecutionDate.Value, executionTimestamp);

                    var wfoCommand = repoCommands.SearchForWorkForceOrder(createdId, new TrnSearchSettingsV1()).First();
                    AssertTrue(wfoCommand.Code == MdmCommandCode.AddDeviceToHes);
                    AssertTrue(wfoCommand.Status == MdmCommandStatus.New);

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);

                    var queueCommand = commands.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes).FirstOrDefault();

                    var cmdWoEnterMeter = queueCommand.Command;

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id)?.Count() == 1);

                    var enqueueCmdWoEnterMeter = commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id).First().Command;

                    var cmdWoEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoEnterMeter.Id, RawContent = (new CommandRequestContentV1 { Address = "", Raw = "sentrawcontent", Target = MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest }).TrySerializeAsJson(uow.Context), Ticket = enqueueCmdWoEnterMeter.HesTicket };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoEnterMeterSentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    wfoCommand = repoCommands.SearchForWorkForceOrder(createdId, new TrnSearchSettingsV1()).First();
                    AssertTrue(wfoCommand.Status == MdmCommandStatus.Pending);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    var foundedWfoHesSent = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoHesSent, request, MdmWorkForceOrderStatus.HesCommandSent);
                    AssertTrue(foundedWfoToSendHes.Id == createdId);

                    string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{cmdWoEnterMeter.HesTicket.Value.ToString()}\" d1p1:result=\"OK\" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                    var parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlResponse);
                    parsedCommands.ForEach(x =>
                        repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
                    );

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    var foundedWfoEnded = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoEnded, request, MdmWorkForceOrderStatus.Completed);
                    AssertTrue(foundedWfoEnded.Id == createdId);
                    AssertTrue(foundedWfoEnded.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(foundedWfoEnded.HesCommunicationRequestDate.HasValue);
                    AssertTrue(foundedWfoEnded.HesCommunicationOutcomeDate.HasValue);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private async Task<string> CreateAndTestTammMobileWorkForceOrderRemovalWorkFlowAsync(IWorkOrderV1UnitOfWork uow, IEnelTwoBeatQueuesV1UnitOfWork uowEnelTB, IWorkOrderV1Service serviceWo, ICommandV1Repository repoCommands, IEnelTwoBeatCommandV1Repository repoEnelTwoBeatXml, WorkForceOrderEnvironmentSetup wfoSetup, string supplyPointCode, string deviceSerialNumber, bool hesCommunicationResult, CancellationToken cancellationToken)
        {
            string requestWorkOrderCode = MdmWorkOrderCode.Removal;
            SINFO setupSinfo = wfoSetup.Sinfo;
            M_PLG setupMplg = wfoSetup.Mplg;
            OPE setupOpe = wfoSetup.Ope;
            CompanyMainInfoV1 setupCompany = wfoSetup.Company;
            OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

            var requestContent = new WorkOrderRemovalElectricContentV1 { };

            var request = new WebWorkForceOrderRequestV1
            {
                Code = requestWorkOrderCode,
                Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                Service = wfoSetup.Service,
                SupplyPointCode = supplyPointCode,
                DeviceSerialNumber = deviceSerialNumber,
                CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                CompanyId = wfoSetup.Company.Id,
                WorkForceOperatorId = wfoSetup.Operator.Id,
                RequestOperatorNote = "Request note",
                DueDate = DateTime.Today.AddDays(4),
            };

            var requests = new List<WebWorkForceOrderRequestV1>();
            requests.Add(request);

            uow.Context.User.OperatorId = wfoSetup.Operator.Id;
            uow.Context.User.CompanyIdItems.Clear();
            uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

            var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
            var createdId = ValidateAndExtractEnqueueOutcome(result);

            var extendedItem = LoadWebForkForceOrderExtended(serviceWo, createdId);
            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);

            var foundedWfoRequest = SearchWorkForceOrder(serviceWo, createdId);
            ValidateWorkForceOrder(foundedWfoRequest, request, null);
            ValidateDate(request.DueDate.Value, foundedWfoRequest.DueDate.Value);

            var wfmOrder = DownloadWfmWorkForceOrder(serviceWo, createdId, request.WorkForceOperatorId);
            ValidateWfmOrder(wfmOrder, request);

            var handHeldInfo = new HandHeldInfoV1
            {
                Brand = "Brand",
                Description = "Description",
                Imei = "Imei",
                Model = "Model",
                OsVersion = "OsVersion",
                SerialNumber = "SerialNumber",
            };

            var tammMobileUpdateStatusRequestContent = new WorkForceOrderUpdateStatusActionContentV1
            {
                Status = MdmWorkForceOrderRequestedStatus.DownloadedOnHandheld,
                DownloadDate = DateTime.Now,
                Note = "Note",
            };

            var tammMobileUpdateStatusRequest = new WorkForceOrderActionRequestV1
            {
                Id = foundedWfoRequest.Id,
                Action = MdmWorkForceOrderActionKind.UpdateStatus,
                HandHeldInfo = handHeldInfo,
                Content = new WorkOrderContentV1 { Raw = tammMobileUpdateStatusRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
            };

            var tammMobileUpdateStatusRequests = new List<WorkForceOrderActionRequestV1>();
            tammMobileUpdateStatusRequests.Add(tammMobileUpdateStatusRequest);

            var updateOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedWfoRequest.WorkForceOperator?.Id, tammMobileUpdateStatusRequests, new TrnDataItemOutcomeSettings());
            var updatedId = ValidateAndExtractUpdateOutcome(updateOutcome);
            var foundedWfoUpdated = SearchWorkForceOrder(serviceWo, updatedId);
            ValidateWorkForceOrder(foundedWfoUpdated, request, MdmWorkForceOrderStatus.DownloadedOnHandheld);
            AssertTrue(foundedWfoUpdated.OperatorAssignmentDate.HasValue);

            wfmOrder = DownloadWfmWorkForceOrder(serviceWo, createdId, request.WorkForceOperatorId);
            AssertTrue(wfmOrder == null);

            extendedItem = LoadWebForkForceOrderExtended(serviceWo, createdId);
            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);
            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HandheldDownload, true);

            DateTime executionTimestamp = DateTime.Now;

            List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
            var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
            tammMobileActivityOutcome.ActivityCode = request.Code;
            tammMobileActivityOutcome.ExecutionTimestamp = executionTimestamp;
            tammMobileActivityOutcome.Result = 1;

            DateTime currentReadingsTimestamp = DateTime.Now;
            DateTime lastBillingReadings = DateTime.Now;

            tammMobileActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
            tammMobileActivityOutcome.DeviceData.Data = new TammMobileDeviceDataV1
            {
                CurrentReadings = new TammMobileDeviceCurrentReadingsV1
                {
                    Timestamp = currentReadingsTimestamp,
                    ActiveEnergy = 1,
                    ActiveEnergyOutput = 2,
                    ActiveEnergyOutputT1 = 3,
                    ActiveEnergyOutputT2 = 4,
                    ActiveEnergyOutputT3 = 5,
                    ActiveEnergyOutputT4 = 6,
                    ActiveEnergyOutputT5 = 7,
                    ActiveEnergyOutputT6 = 8,
                    ActiveEnergyT1 = 9,
                    ActiveEnergyT2 = 10,
                    ActiveEnergyT3 = 11,
                    ActiveEnergyT4 = 12,
                    ActiveEnergyT5 = 13,
                    ActiveEnergyT6 = 14,
                    ActivePeakPower = 15,
                    ActivePeakPowerOutput = 16,
                    ActivePeakPowerOutputT1 = 17,
                    ActivePeakPowerOutputT2 = 18,
                    ActivePeakPowerOutputT1Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT2Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT3 = 19,
                    ActivePeakPowerOutputT3Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT4 = 20,
                    ActivePeakPowerOutputT4Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT5 = 21,
                    ActivePeakPowerOutputT5Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT6 = 22,
                    ActivePeakPowerOutputT6Timestamp = DateTime.Now,
                    ActivePeakPowerOutputTimestamp = DateTime.Now,
                    ActivePeakPowerT1 = 23,
                    ActivePeakPowerT1Timestamp = DateTime.Now,
                    ActivePeakPowerT2 = 24,
                    ActivePeakPowerT2Timestamp = DateTime.Now,
                    ActivePeakPowerT3 = 25,
                    ActivePeakPowerT3Timestamp = DateTime.Now,
                    ActivePeakPowerT4 = 26,
                    ActivePeakPowerT4Timestamp = DateTime.Now,
                    ActivePeakPowerT5 = 27,
                    ActivePeakPowerT5Timestamp = DateTime.Now,
                    ActivePeakPowerT6 = 28,
                    ActivePeakPowerT6Timestamp = DateTime.Now,
                    ActivePeakPowerTimestamp = DateTime.Now,
                    ReactiveEnergy = 29,
                    ReactiveEnergyOutput = 30,
                    ReactiveEnergyOutputT1 = 31,
                    ReactiveEnergyOutputT2 = 32,
                    ReactiveEnergyOutputT3 = 33,
                    ReactiveEnergyOutputT4 = 34,
                    ReactiveEnergyOutputT5 = 35,
                    ReactiveEnergyOutputT6 = 36,
                    ReactiveEnergyT1 = 37,
                    ReactiveEnergyT2 = 38,
                    ReactiveEnergyT3 = 39,
                    ReactiveEnergyT4 = 40,
                    ReactiveEnergyT5 = 41,
                    ReactiveEnergyT6 = 42,
                },
                LastBillingReadings = new TammMobileDeviceBillingReadingsV1
                {
                    Timestamp = lastBillingReadings,
                    ActiveEnergy = 11,
                    ActiveEnergyOutput = 12,
                    ActiveEnergyOutputT1 = 13,
                    ActiveEnergyOutputT2 = 14,
                    ActiveEnergyOutputT3 = 15,
                    ActiveEnergyOutputT4 = 16,
                    ActiveEnergyOutputT5 = 17,
                    ActiveEnergyOutputT6 = 18,
                    ActiveEnergyT1 = 19,
                    ActiveEnergyT2 = 110,
                    ActiveEnergyT3 = 111,
                    ActiveEnergyT4 = 112,
                    ActiveEnergyT5 = 113,
                    ActiveEnergyT6 = 114,
                    ActivePeakPower = 115,
                    ActivePeakPowerOutput = 116,
                    ActivePeakPowerOutputT1 = 117,
                    ActivePeakPowerOutputT2 = 118,
                    ActivePeakPowerOutputT1Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT2Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT3 = 119,
                    ActivePeakPowerOutputT3Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT4 = 120,
                    ActivePeakPowerOutputT4Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT5 = 121,
                    ActivePeakPowerOutputT5Timestamp = DateTime.Now,
                    ActivePeakPowerOutputT6 = 122,
                    ActivePeakPowerOutputT6Timestamp = DateTime.Now,
                    ActivePeakPowerOutputTimestamp = DateTime.Now,
                    ActivePeakPowerT1 = 123,
                    ActivePeakPowerT1Timestamp = DateTime.Now,
                    ActivePeakPowerT2 = 124,
                    ActivePeakPowerT2Timestamp = DateTime.Now,
                    ActivePeakPowerT3 = 125,
                    ActivePeakPowerT3Timestamp = DateTime.Now,
                    ActivePeakPowerT4 = 126,
                    ActivePeakPowerT4Timestamp = DateTime.Now,
                    ActivePeakPowerT5 = 127,
                    ActivePeakPowerT5Timestamp = DateTime.Now,
                    ActivePeakPowerT6 = 128,
                    ActivePeakPowerT6Timestamp = DateTime.Now,
                    ActivePeakPowerTimestamp = DateTime.Now,
                    ReactiveEnergy = 129,
                    ReactiveEnergyOutput = 130,
                    ReactiveEnergyOutputT1 = 131,
                    ReactiveEnergyOutputT2 = 132,
                    ReactiveEnergyOutputT3 = 133,
                    ReactiveEnergyOutputT4 = 134,
                    ReactiveEnergyOutputT5 = 135,
                    ReactiveEnergyOutputT6 = 136,
                    ReactiveEnergyT1 = 137,
                    ReactiveEnergyT2 = 138,
                    ReactiveEnergyT3 = 139,
                    ReactiveEnergyT4 = 140,
                    ReactiveEnergyT5 = 141,
                    ReactiveEnergyT6 = 142,
                }
            };
            tammMobileActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1()
            {
                DeviceId = "DeviceId",
                HwVersion = "1.1",
                FixedSwVersion = "1.2",
                SwVersion = "1.3",
                SerialNumber = deviceSerialNumber,
            };

            tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
            {
                Format = TammMobileStatusWordStringRawContentFormat.Enel,
                Value = "000000000",
            };
            tammMobileActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
            {
                Format = TammMobileStatusWordStringRawContentFormat.Enel,
                Value = "000000000",
            };
            var tammMobileDeviceCommunications = new List<TammMobileDeviceCommunicationV1>();
            tammMobileDeviceCommunications.Add(new TammMobileDeviceCommunicationV1()
            {
                RequestRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                {
                    Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                    Value = "Bundle[{K2_BUNDLE=Bundle[{FIELD_K2=MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==}], JWT_TOKEN=eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg4NDE1MDA1LCJpYXQiOjE1ODQwOTUwMDV9.Q09bucnivqQBnr-kVuqj-a1gVsf9E0RjbJrAdKjjQegfF3bbkqLBBWhKYl-VMhD4U9q_eKtdC8WesQ-0fzW1glp-npSyTGNNcKa4Hi-GwAIzSiB4ItCo48gt5-fEtGW0F9UOWPxptMjVy9kpUBlBbrGlmBQaWysn4lxsoNbvjvufmZHTjo3sAYb6dKS_Bsyg9wHhWOaanBKlu09Rjpvi_lbmWeDKRnMwSjSP3542w27ZFKxtIrWK8xOe_WvJs0yBzO5WjHlh1mGn_McEman_yuCBav3MMxcm-8Djk7XGERHlNtQCL1B1ZkuXdDJDg7iQeWmrLGqahqtf_yUl9Rp8HLvogsK0vuB49UucmhjfVBw9B8E-sOV8lPcIFVX4U5JsSTEfdNyxxG07hVxBvfTM1tFSkl_9TMwZEnpkvh_ulocjwe1RdhELDxbANMeRr38-IcOomq1A6WGLRMThmIgQJOhTDZVja1P-eUBp0M504S2cvJD4ymR2ie7MHys1UGYdlaIuPtgBab2CUi_rvw525b2n78YZA5KwgT_A9GCM94dLrlhEQ_MdLPCNSMxMak2sxV4UdXEiTloSIA5iwrRh1tUKLJV5I-OWewVsfrxLf4SDj6SNcxDtiPF5rfIhipEP8-stE89o4BK5xTV1zEfWkUclWhx_aOn4dWpv0olQqnA, COMMAND=RIM, METER_EXT=Bundle[{METER_SERIAL_NUMBER=14091854, METER_CODE=08T4E5A24}], SEND_DATA_TO=eu.terranovasoftware.tammmobile.enel.smpr.receiver}]",
                },
                ResponseRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                {
                    Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                    Value = "Bundle[mParcelledData.dataSize=532]",
                }
            });

            tammMobileActivityOutcome.DeviceCommunicationSession = new TammMobileDeviceCommunicationSessionV1()
            {
                Protocol = TammMobileDeviceProtocolKind.EnelSmpr,
                DeviceCommunications = tammMobileDeviceCommunications,
            };
            tammMobileOutcome.Add(tammMobileActivityOutcome);

            var tammMobileFinalizeRequestContent = new WorkForceOrderFinalizeActionContentV1
            {
                WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context.Data.Settings.Dto.Json)),
                Note = "Work force note"
            };

            var tammMobileFinalizeRequest = new WorkForceOrderActionRequestV1
            {
                Id = foundedWfoRequest.Id,
                Action = MdmWorkForceOrderActionKind.Finalize,
                HandHeldInfo = handHeldInfo,
                Content = new WorkOrderContentV1 { Raw = tammMobileFinalizeRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
            };

            var tammMobileFinalizeRequests = new List<WorkForceOrderActionRequestV1>();
            tammMobileFinalizeRequests.Add(tammMobileFinalizeRequest);

            var finalizeOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedWfoRequest.WorkForceOperator?.Id, tammMobileFinalizeRequests, new TrnDataItemOutcomeSettings());
            var finalizeId = ValidateAndExtractUpdateOutcome(finalizeOutcome);

            var foundedWfoFinalized = SearchWorkForceOrder(serviceWo, createdId);
            ValidateWorkForceOrder(foundedWfoFinalized, request, MdmWorkForceOrderStatus.OutcomeReceived);
            AssertTrue(foundedWfoFinalized.WorkForceResult == MdmWorkForceOrderPhaseResult.Received);

            await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

            InternalWorkForceOrderV1 foundedWfoEnded = null;

            bool hasPlugin = wfoSetup.Plugin != null;

            if (hasPlugin)
            {
                var foundedWfoToSendHes = SearchWorkForceOrder(serviceWo, createdId);
                ValidateWorkForceOrder(foundedWfoToSendHes, request, MdmWorkForceOrderStatus.HesCommandToBeSent);
                AssertTrue(foundedWfoToSendHes.Id == createdId);
                AssertTrue(foundedWfoToSendHes.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                AssertTrue(foundedWfoToSendHes.WorkForceOutcomeDate.HasValue);

                extendedItem = LoadWebForkForceOrderExtended(serviceWo, createdId);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HandheldDownload, true);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, foundedWfoToSendHes.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);

                ValidateDate(foundedWfoToSendHes.WorkForceExecutionDate.Value, executionTimestamp);

                var wfoCommand = repoCommands.SearchForWorkForceOrder(createdId, new TrnSearchSettingsV1()).First();
                AssertTrue(wfoCommand.Code == MdmCommandCode.RemoveDeviceFromHes);
                AssertTrue(wfoCommand.Status == MdmCommandStatus.New);

                var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.RemoveDeviceFromHes);

                var queueCommand = commands.Where(x => x.Command.Code == MdmCommandCode.RemoveDeviceFromHes).FirstOrDefault();

                var cmdWoEnterMeter = queueCommand.Command;

                AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id)?.Count() == 1);

                var enqueueCmdWoEnterMeter = commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id).First().Command;

                var cmdWoEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoEnterMeter.Id, RawContent = (new CommandRequestContentV1 { Address = "", Raw = "sentrawcontent", Target = MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest }).TrySerializeAsJson(uow.Context), Ticket = enqueueCmdWoEnterMeter.HesTicket };

                var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                commandsSentInfo.Add(cmdWoEnterMeterSentInfo);

                var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                wfoCommand = repoCommands.SearchForWorkForceOrder(createdId, new TrnSearchSettingsV1()).First();
                AssertTrue(wfoCommand.Status == MdmCommandStatus.Pending);

                await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                var foundedWfoHesSent = SearchWorkForceOrder(serviceWo, createdId);
                ValidateWorkForceOrder(foundedWfoHesSent, request, MdmWorkForceOrderStatus.HesCommandSent);
                AssertTrue(foundedWfoToSendHes.Id == createdId);

                extendedItem = LoadWebForkForceOrderExtended(serviceWo, createdId);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HandheldDownload, true);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, foundedWfoHesSent.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HesCommunicationSent, true);


                string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{cmdWoEnterMeter.HesTicket.Value.ToString()}\" d1p1:result=\"{(hesCommunicationResult ? "OK" : "FAILED")}\" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                var parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlResponse);
                parsedCommands.ForEach(x =>
                    repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
                );

                await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                foundedWfoEnded = SearchWorkForceOrder(serviceWo, createdId);

                AssertTrue(foundedWfoEnded.Id == createdId);
                AssertTrue(foundedWfoEnded.HesCommunicationRequestDate.HasValue);
                AssertTrue(foundedWfoEnded.HesCommunicationOutcomeDate.HasValue);

                if (hesCommunicationResult)
                {
                    ValidateWorkForceOrder(foundedWfoEnded, request, MdmWorkForceOrderStatus.Completed);
                    AssertTrue(foundedWfoEnded.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Completed);
                }
                else
                {
                    ValidateWorkForceOrder(foundedWfoEnded, request, MdmWorkForceOrderStatus.Failed);
                    AssertTrue(foundedWfoEnded.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Failed);
                }
            }
            else
            {
                foundedWfoEnded = SearchWorkForceOrder(serviceWo, createdId);
                ValidateWorkForceOrder(foundedWfoEnded, request, MdmWorkForceOrderStatus.Completed);
                AssertTrue(foundedWfoEnded.Id == createdId);
                AssertTrue(foundedWfoEnded.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                AssertTrue(foundedWfoEnded.WorkForceOutcomeDate.HasValue);
                AssertTrue(foundedWfoEnded.EndDate.HasValue);
            }

            extendedItem = LoadWebForkForceOrderExtended(serviceWo, createdId);

            AssertTrue(!extendedItem.WorkForceCommandInfo.RequestRawContent.IsNullOrEmpty() && !extendedItem.WorkForceCommandInfo.OutcomeRawContent.IsNullOrEmpty());
            if (hasPlugin)
                AssertTrue(!extendedItem.HesCommandInfo.RequestRawContent.IsNullOrEmpty() && !extendedItem.HesCommandInfo.OutcomeRawContent.IsNullOrEmpty());

            ValidateDate(extendedItem.DueDate.Value, request.DueDate.Value);
            if (request.RequestOperatorNote.IsNullOrEmpty())
                AssertTrue(extendedItem.RequestOperatorNote.IsNullOrEmpty());
            else
                AssertTrue(extendedItem.RequestOperatorNote == request.RequestOperatorNote);
            if (tammMobileFinalizeRequestContent.Note.IsNullOrEmpty())
                AssertTrue(extendedItem.WorkForceOperatorNote.IsNullOrEmpty());
            else
                AssertTrue(extendedItem.WorkForceOperatorNote == tammMobileFinalizeRequestContent.Note);

            AssertTrue(extendedItem.Readings != null);

            Action<ReadingBaseInfoV1, TammMobileDeviceReadingsV1> validateActiveEnergyReading = (webApiReading, tammMobileReading) =>
            {
                AssertTrue(webApiReading.Value == tammMobileReading.ActiveEnergy &&
               webApiReading.ValueRate1 == tammMobileReading.ActiveEnergyT1 &&
               webApiReading.ValueRate2 == tammMobileReading.ActiveEnergyT2 &&
               webApiReading.ValueRate3 == tammMobileReading.ActiveEnergyT3 &&
               webApiReading.ValueRate4 == tammMobileReading.ActiveEnergyT4 &&
               webApiReading.ValueRate5 == tammMobileReading.ActiveEnergyT5 &&
               webApiReading.ValueRate6 == tammMobileReading.ActiveEnergyT6);
            };

            Action<ReadingBaseInfoV1, TammMobileDeviceReadingsV1> validateReactiveEnergyReading = (webApiReading, tammMobileReading) =>
            {
                AssertTrue(webApiReading.Value == tammMobileReading.ReactiveEnergy &&
               webApiReading.ValueRate1 == tammMobileReading.ReactiveEnergyT1 &&
               webApiReading.ValueRate2 == tammMobileReading.ReactiveEnergyT2 &&
               webApiReading.ValueRate3 == tammMobileReading.ReactiveEnergyT3 &&
               webApiReading.ValueRate4 == tammMobileReading.ReactiveEnergyT4 &&
               webApiReading.ValueRate5 == tammMobileReading.ReactiveEnergyT5 &&
               webApiReading.ValueRate6 == tammMobileReading.ReactiveEnergyT6);
            };

            var tammMobileCurrentData = tammMobileActivityOutcome.DeviceData.Data.CurrentReadings;
            var tammMobileLastBillingData = tammMobileActivityOutcome.DeviceData.Data.LastBillingReadings;

            var instantaneousActiveEnergyWit = extendedItem.Readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Wit && x.Origin.Value == MdmReadingOrigin.Removal && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
            validateActiveEnergyReading(instantaneousActiveEnergyWit, tammMobileCurrentData);

            var billingActiveEnergyWit = extendedItem.Readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Wit && x.Origin.Value == MdmReadingOrigin.Removal && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();
            validateActiveEnergyReading(billingActiveEnergyWit, tammMobileLastBillingData);

            var instantaneousReactiveEnergyWit = extendedItem.Readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Wit && x.Origin.Value == MdmReadingOrigin.Removal && x.ReadingType.Value == MdmReadingType.Instantaneous).First();
            validateReactiveEnergyReading(instantaneousReactiveEnergyWit, tammMobileCurrentData);

            var billingReactiveEnergyWit = extendedItem.Readings.Where(x => x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_IndReactiveEn_Wit && x.Origin.Value == MdmReadingOrigin.Removal && x.ReadingType.Value == MdmReadingType.BillingPeriod).First();
            validateReactiveEnergyReading(billingReactiveEnergyWit, tammMobileLastBillingData);

            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);
            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HandheldDownload, true);
            ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, foundedWfoEnded.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
            if (hasPlugin)
            {
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HesCommunicationSent, true);
                ValidateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HesOutcomeReceived, foundedWfoEnded.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Completed);
            }

            return createdId;
        }

        public static IEnumerable<object[]> GetTammMobileWorkForceOrderRemovalEdynaWorkFlowData()
        {
            yield return new object[] { true, CancellationToken.None };
            yield return new object[] { false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTammMobileWorkForceOrderRemovalEdynaWorkFlowData))]
        public async Task WorkOrderService_TammMobileWorkForceOrderRemovalEdynaWorkFlowAsync(bool hesCommunicationResult, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands, repoEnelTwoBeatXml);

                    string idnEdyna = "00D4";

                    string setupIdn = idnEdyna;
                    string setupIdnex = idnEdyna;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    string supplyPointCode = "IT017E90000001";
                    string deviceSerialNumber = "123456";

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    await CreateAndTestTammMobileWorkForceOrderRemovalWorkFlowAsync(uow, uowEnelTB, serviceWo, repoCommands, repoEnelTwoBeatXml, wfoSetup, supplyPointCode, deviceSerialNumber, hesCommunicationResult, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TammMobileWorkForceOrderRemovalWithResetHesCommunicationPhaseWorkFlowAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands, repoEnelTwoBeatXml);

                    Func<string, InternalWorkForceOrderExtendedV1> loadWorkForceOrderExtended = (id) =>
                    {
                        var iwfo = serviceWo.LoadForWorkForceOrderExtended(id);
                        return iwfo;
                    };

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    string supplyPointCode = "IT017E90000001";
                    string deviceSerialNumber = "123456";

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    string createdWorkForceId = await CreateAndTestTammMobileWorkForceOrderRemovalWorkFlowAsync(uow, uowEnelTB, serviceWo, repoCommands, repoEnelTwoBeatXml, wfoSetup, supplyPointCode, deviceSerialNumber, false, cancellationToken)
                                                    .ConfigureAwait(false);

                    var actionRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = createdWorkForceId,
                        Action = MdmWorkForceOrderActionKind.UpdateStatus,
                        Content = new WorkOrderContentV1
                        {
                            Raw = new WorkForceOrderUpdateStatusActionContentV1
                            {
                                Status = MdmWorkForceOrderRequestedStatus.HesCommandToBeSent
                            }.SerializeAsJson(uow.Context)
                        }
                    };
                    serviceWo.Update(actionRequest, MdmWebApiInterface.Web);

                    var foundedWfo = loadWorkForceOrderExtended(createdWorkForceId);

                    AssertTrue(foundedWfo.Status == MdmWorkForceOrderStatus.HesCommandToBeSent);
                    AssertTrue(!foundedWfo.HesCommunicationOutcomeDate.HasValue);
                    AssertTrue(!foundedWfo.HesCommunicationRequestDate.HasValue);
                    AssertTrue(!foundedWfo.HesCommunicationResult.HasValue);
                    AssertTrue(!foundedWfo.EndDate.HasValue);
                    AssertTrue(foundedWfo.HesCommand.Status == MdmCommandStatus.New);
                    AssertTrue(!foundedWfo.HesCommand.ExecutionDate.HasValue);
                    AssertTrue(foundedWfo.HesCommand.FailureInfo?.Code.IsNullOrEmpty() ?? true);
                    AssertTrue(foundedWfo.HesCommand.OutcomeContent == null);
                    AssertTrue(!foundedWfo.HesCommand.OutcomeDate.HasValue);
                    AssertTrue(!foundedWfo.HesCommand.RequestAnswerDate.HasValue);
                    AssertTrue(foundedWfo.HesCommand.RequestAnswerContent == null);
                    AssertTrue(!foundedWfo.HesCommand.RequestSentDate.HasValue);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TammMobileWorkForceOrderRemovalWorkFlowWithoutHesPluginAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    string supplyPointCode = "IT017E90000001";
                    string deviceSerialNumber = "123456";

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    await CreateAndTestTammMobileWorkForceOrderRemovalWorkFlowAsync(uow, uowEnelTB, serviceWo, repoCommands, repoEnelTwoBeatXml, wfoSetup, supplyPointCode, deviceSerialNumber, true, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact]
        public void WorkOrderService_TammMobileWorkForceOrderValidateKeyRules()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                var serviceWo = BuildWorkOrderService(uow);

                var request = SampleDto.BuildSampleWebWorkForceOrderRequestV1(uow.Context);
                var tmmwo = new InternalTammMobileWorkOrderV1
                {
                    HasKeys = false,
                    KeysSearchOutcome = new Abstractions.V1.Devices.Security.DeviceSecurityKeysSearchOutcomeV1
                    {
                        Result = false,
                        FailureInfo = new FailureInfoV1
                        {
                            Message = "key not found"
                        }
                    },
                    WorkOrder = new TammMobileWorkOrderV1(),
                };

                Action<WebWorkForceOrderRequestV1, InternalTammMobileWorkOrderV1, bool> validate = (requestCase, tmmwoCase, expectedResult) =>
                {
                    if (expectedResult)
                    {
                        try
                        {
                            serviceWo.ValidateWorkForceOrderKeysRules(request, tmmwo);
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                            AssertTrue(false, $"Expected successfully validation with strategy {request.CreationStrategy} and Tamm Mobile Has keys {tmmwo.HasKeys}");
                        }
                    }
                    else
                    {
                        try
                        {
                            serviceWo.ValidateWorkForceOrderKeysRules(request, tmmwo);
                            AssertTrue(false, $"Expected failed validation with strategy {request.CreationStrategy} and Tamm Mobile Has keys {tmmwo.HasKeys}");
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                        }
                    }

                };

                validate(request, tmmwo, false);

                tmmwo.HasKeys = null;
                validate(request, tmmwo, false);

                tmmwo.HasKeys = true;
                tmmwo.KeysSearchOutcome = new Abstractions.V1.Devices.Security.DeviceSecurityKeysSearchOutcomeV1
                {
                    Result = true,
                };
                validate(request, tmmwo, true);

                request.CreationStrategy = null;
                validate(request, tmmwo, true);

                tmmwo.HasKeys = null;
                validate(request, tmmwo, false);

                tmmwo.HasKeys = false;
                tmmwo.KeysSearchOutcome = new Abstractions.V1.Devices.Security.DeviceSecurityKeysSearchOutcomeV1
                {
                    Result = false,
                    FailureInfo = new FailureInfoV1
                    {
                        Message = "key not found"
                    }
                };
                validate(request, tmmwo, false);

                tmmwo.HasKeys = true;
                tmmwo.KeysSearchOutcome = new Abstractions.V1.Devices.Security.DeviceSecurityKeysSearchOutcomeV1
                {
                    Result = true,
                };
                validate(request, tmmwo, true);

                request.CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent;
                tmmwo.HasKeys = null;
                validate(request, tmmwo, true);

                tmmwo.HasKeys = false;
                tmmwo.KeysSearchOutcome = new Abstractions.V1.Devices.Security.DeviceSecurityKeysSearchOutcomeV1
                {
                    Result = false,
                    FailureInfo = new FailureInfoV1
                    {
                        Message = "key not found"
                    }
                };
                validate(request, tmmwo, true);

                tmmwo.HasKeys = true;
                tmmwo.KeysSearchOutcome = new Abstractions.V1.Devices.Security.DeviceSecurityKeysSearchOutcomeV1
                {
                    Result = true,
                };
                validate(request, tmmwo, true);
            }
        }

        [Fact]
        public void WorkOrderService_TammMobileWorkForceOrderWithNoKey()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var serviceWo = BuildWorkOrderService(uow);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string requestWorkOrderCode = MdmWorkOrderCode.Removal;

                    string supplyPointCode = "IT017E90000001";
                    string deviceSerialNumber = "FAKESRN";

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    var requestContent = new WorkOrderRemovalElectricContentV1 { };

                    var request = new WebWorkForceOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        Service = setupService,
                        SupplyPointCode = supplyPointCode,
                        DeviceSerialNumber = deviceSerialNumber,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.Default,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfoSetup.Operator.Id,
                    };

                    var requests = new List<WebWorkForceOrderRequestV1>();
                    requests.Add(request);

                    uow.Context.User.OperatorId = wfoSetup.Operator.Id;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    Action<MdmWorkForceOrderCreationStrategy?, TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>>> validate = (strategy, outcome) =>
                    {
                        string res = outcome.TrySerializeAsJson(uow.Context);
                        string req = requests.TrySerializeAsJson(uow.Context);

                        if (strategy == MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent)
                        {
                            AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success, $"Unexpected Outcome Status {outcome.Info.Status}. Strategy{strategy} - Outcome: {res} - Requests {req}");
                            AssertTrue(outcome.Data.First().Status == TrnDataOutcomeStatus.Success, $"Unexpected Data Status {outcome.Data.First().Status}");
                        }
                        else
                        {
                            AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Error, $"Unexpected Outcome Status {outcome.Info.Status}. Strategy{strategy} - Outcome: {res} - Requests {req}");
                            AssertTrue(outcome.Data.First().Status == TrnDataOutcomeStatus.Error, $"Unexpected Data Status {outcome.Data.First().Status}");
                        }

                        AssertTrue(outcome.Data.Count() == 1, $"Unexpected Data Count {outcome.Data.Count()}");
                    };

                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    validate(request.CreationStrategy,result);

                    requests = new List<WebWorkForceOrderRequestV1>();
                    request.CreationStrategy = null;
                    requests.Add(request);
                    result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    validate(request.CreationStrategy, result);

                    requests = new List<WebWorkForceOrderRequestV1>();
                    request.CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent;
                    requests.Add(request);
                    result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    validate(request.CreationStrategy, result);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TammMobileWorkForceOrderEmergencyInstallationMobileSourceWorkFlowAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string requestWorkOrderCode = MdmWorkOrderCode.EmergencyInstallation;
                    string tmmActivityCode = MdmCommandCode.Installation;
                    string installedDeviceSerialNumber = "123456";
                    string supplyPointCode = "IT017E90000001";
                    DateTime executionTimestamp = DateTime.Now;

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var tmmWo = new TammMobileWorkOrderV1()
                    {
                        ActivityCodes = new string[] { tmmActivityCode }.ToList(),
                        SupplyPointCode = supplyPointCode,
                        Code = requestWorkOrderCode,
                        ExternalId = "EXTID",
                        Service = setupService,
                    };

                    var tammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto).InstallationForEnelSecondGenerationDevice(installedDeviceSerialNumber).Value;
                    tammMobileOutcome[0].ExecutionTimestamp = executionTimestamp;
                    tammMobileOutcome[0].Result = 1;
                    tammMobileOutcome[0].ProgrammingParameters = new TammMobileActivityProgrammingParametersV1()
                    {
                        AutomaticSupplyBreak = true,
                        SupplyPointCode = supplyPointCode,
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = DateTime.Today,
                        CalendarCode = "it_cal",
                        DeviceDisplayCode = "dcode",
                        PegiCode = "pegi",
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        Tsen = 255,
                        TariffCode = "EDY"
                    };

                    tammMobileOutcome[0].DeviceData.Parameters.SerialNumber = installedDeviceSerialNumber;
                    tammMobileOutcome[0].DeviceData.Parameters.SupplyPointCode = tmmWo.SupplyPointCode;

                    var request = new WfmWorkForceOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Service = tmmWo.Service,
                        SupplyPointCode = supplyPointCode,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfoSetup.Operator.Id,
                        DeviceSerialNumber = installedDeviceSerialNumber,
                        ExternalId = tmmWo.ExternalId,
                        Note = "wfm note",
                        WorkForceData = tmmWo.SafeEncode(uow.Context.Data.Settings.Dto),
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context.Data.Settings.Dto.Json)),
                    };

                    var requests = new List<WfmWorkForceOrderRequestV1>();
                    requests.Add(request);

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>, string> validateAndExtractEnqueueOutcome = (outcome) =>
                    {
                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().DataItem.Id;
                    };

                    Func<string, InternalWorkForceOrderV1> searchWorkForceOrder = (id) =>
                    {
                        var woFilters = new WorkForceOrderV1Filters { Id = new TrnStringFilter(id) };
                        var wfoItemsFromSearch = serviceWo.SearchForWorkForceOrder(woFilters, new TrnSearchSettingsV1());

                        Assert.True(wfoItemsFromSearch != null && wfoItemsFromSearch.Count == 1 && wfoItemsFromSearch.First().Id == id);

                        var item = wfoItemsFromSearch.First();
                        return item;
                    };

                    Action<InternalWorkForceOrderV1, WfmWorkForceOrderRequestV1, MdmWorkForceOrderStatus> validateWorkForceOrder = (wfo, wfoRequest, expectedStatus) =>
                    {
                        AssertTrue(wfo.Status == expectedStatus);
                        AssertTrue(wfo.Code == wfoRequest.Code);
                        AssertTrue(wfo.Service == wfoRequest.Service);
                        AssertTrue(wfo.SupplyPointCode == wfoRequest.SupplyPointCode);
                        AssertTrue(wfo.Company.Id == wfoRequest.CompanyId);
                        AssertTrue(wfo.WorkForceOperator.Id == wfoRequest.WorkForceOperatorId);
                        AssertTrue(wfo.RequestOperator.Id == wfoRequest.WorkForceOperatorId);
                        AssertTrue(!wfo.ExternalId.IsNullOrEmpty() && wfo.ExternalId != wfoRequest.ExternalId);
                        AssertTrue(wfo.LinkedExternalId == wfoRequest.ExternalId);
                        AssertTrue(wfo.OperatorAssignmentDate.HasValue);
                        AssertTrue(wfo.IsWorkForceRequest);
                    };

                    Action<DateTime, DateTime> validateDate = (date1, date2) =>
                    {
                        AssertTrue(date1.Year == date2.Year);
                        AssertTrue(date1.Month == date2.Month);
                        AssertTrue(date1.Day == date2.Day);
                        AssertTrue(date1.Hour == date2.Hour);
                        AssertTrue(date1.Minute == date2.Minute);
                        AssertTrue(date1.Second == date2.Second);
                    };

                    Func<string, WebWorkForceOrderExtendedV1> loadWebForkForceOrderExtended = (id) =>
                    {
                        var res = serviceWo.LoadForWorkForceOrderExtendedWebApi(id, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
                        var dto = res.Data.ConvertTo<WebWorkForceOrderExtendedV1>();

                        return dto;
                    };

                    Action<List<WorkForceOrderLogV1>, MdmWorkForceOrderPhaseKind, bool> validateLog = (webApiLogs, phase, expectedResult) =>
                    {
                        var log = webApiLogs.Where(x => x.PhaseKind.Value == phase).First();
                        AssertTrue(log.Result == expectedResult);
                        AssertTrue(!log.Description.IsNullOrEmpty());
                        if (expectedResult)
                            AssertTrue(log.FailureInfo == null || log.FailureInfo.Message.IsNullOrEmpty());
                    };

                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWfmApi(requests, new TrnDataItemOutcomeSettings());
                    var createdId = validateAndExtractEnqueueOutcome(result);
                    var foundedWfoRequest = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoRequest, request, MdmWorkForceOrderStatus.OutcomeReceived);
                    AssertTrue(foundedWfoRequest.WorkForceResult.Value == MdmWorkForceOrderPhaseResult.Received);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    var foundedWfoToSendHes = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoToSendHes, request, MdmWorkForceOrderStatus.HesCommandToBeSent);
                    AssertTrue(foundedWfoToSendHes.Id == createdId);
                    AssertTrue(foundedWfoToSendHes.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(foundedWfoToSendHes.WorkForceOutcomeDate.HasValue);
                    AssertTrue(foundedWfoToSendHes.DeviceSerialNumber == installedDeviceSerialNumber);
                    validateDate(foundedWfoToSendHes.WorkForceExecutionDate.Value, executionTimestamp);

                    var wfoCommand = repoCommands.SearchForWorkForceOrder(createdId, new TrnSearchSettingsV1()).First();
                    AssertTrue(wfoCommand.Code == MdmCommandCode.AddDeviceToHes);
                    AssertTrue(wfoCommand.Status == MdmCommandStatus.New);

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);

                    var queueCommand = commands.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes).FirstOrDefault();

                    var cmdWoEnterMeter = queueCommand.Command;

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id)?.Count() == 1);

                    var enqueueCmdWoEnterMeter = commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id).First().Command;

                    var cmdWoEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoEnterMeter.Id, RawContent = (new CommandRequestContentV1 { Address = "", Raw = "sentrawcontent", Target = MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest }).TrySerializeAsJson(uow.Context), Ticket = enqueueCmdWoEnterMeter.HesTicket };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoEnterMeterSentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    wfoCommand = repoCommands.SearchForWorkForceOrder(createdId, new TrnSearchSettingsV1()).First();
                    AssertTrue(wfoCommand.Status == MdmCommandStatus.Pending);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    var foundedWfoHesSent = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoHesSent, request, MdmWorkForceOrderStatus.HesCommandSent);
                    AssertTrue(foundedWfoToSendHes.Id == createdId);

                    string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{cmdWoEnterMeter.HesTicket.Value.ToString()}\" d1p1:result=\"OK\" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                    var parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlResponse);
                    parsedCommands.ForEach(x =>
                        repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
                    );

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    var foundedWfoEnded = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoEnded, request, MdmWorkForceOrderStatus.Completed);
                    AssertTrue(foundedWfoEnded.Id == createdId);
                    AssertTrue(foundedWfoEnded.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(foundedWfoEnded.HesCommunicationRequestDate.HasValue);
                    AssertTrue(foundedWfoEnded.HesCommunicationOutcomeDate.HasValue);

                    var extendedItem = loadWebForkForceOrderExtended(createdId);

                    AssertTrue(!extendedItem.WorkForceCommandInfo.RequestRawContent.IsNullOrEmpty() && !extendedItem.WorkForceCommandInfo.OutcomeRawContent.IsNullOrEmpty());
                    AssertTrue(!extendedItem.HesCommandInfo.RequestRawContent.IsNullOrEmpty() && !extendedItem.HesCommandInfo.OutcomeRawContent.IsNullOrEmpty());
                    AssertTrue(extendedItem.WorkForceOperatorNote == request.Note);

                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.Configuration).Count() == 0);
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.Assignment).Count() == 0);
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.HandheldDownload).Count() == 0);
                    validateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, foundedWfoEnded.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    validateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HesCommunicationSent, true);
                    validateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HesOutcomeReceived, foundedWfoEnded.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Completed);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TammMobileWorkForceOrderDeviceReprogrammingDiagnosticResetMobileSourceWorkFlowAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string requestWorkOrderCode = MdmWorkOrderCode.DeviceReprogramming;
                    string tmmActivityCode = MdmCommandCode.DiagnosticsReset;
                    string deviceSerialNumber = "123456";
                    string supplyPointCode = "IT017E90000001";
                    DateTime executionTimestamp = DateTime.Now;

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var tmmWo = new TammMobileWorkOrderV1()
                    {
                        ActivityCodes = new string[] { tmmActivityCode }.ToList(),
                        SupplyPointCode = supplyPointCode,
                        Code = requestWorkOrderCode,
                        ExternalId = "EXTID",
                        Service = setupService,
                    };

                    List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                    var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
                    tammMobileActivityOutcome.ActivityCode = tmmActivityCode;
                    tammMobileActivityOutcome.ExecutionTimestamp = executionTimestamp;
                    tammMobileActivityOutcome.Result = 1;
                    tammMobileActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
                    tammMobileActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1()
                    {
                        DeviceId = "DeviceId",
                        HwVersion = "1.1",
                        FixedSwVersion = "1.2",
                        SwVersion = "1.3",
                        SerialNumber = deviceSerialNumber,
                        SupplyPointCode = tmmWo.SupplyPointCode,
                    };
                    tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                    {
                        Format = TammMobileStatusWordStringRawContentFormat.Enel,
                        Value = "000000000",
                    };
                    tammMobileActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
                    {
                        Format = TammMobileStatusWordStringRawContentFormat.Enel,
                        Value = "000000000",
                    };
                    var tammMobileDeviceCommunications = new List<TammMobileDeviceCommunicationV1>();
                    tammMobileDeviceCommunications.Add(new TammMobileDeviceCommunicationV1()
                    {
                        RequestRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                        {
                            Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                            Value = "Bundle[{K2_BUNDLE=Bundle[{FIELD_K2=MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==}], JWT_TOKEN=eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg4NDE1MDA1LCJpYXQiOjE1ODQwOTUwMDV9.Q09bucnivqQBnr-kVuqj-a1gVsf9E0RjbJrAdKjjQegfF3bbkqLBBWhKYl-VMhD4U9q_eKtdC8WesQ-0fzW1glp-npSyTGNNcKa4Hi-GwAIzSiB4ItCo48gt5-fEtGW0F9UOWPxptMjVy9kpUBlBbrGlmBQaWysn4lxsoNbvjvufmZHTjo3sAYb6dKS_Bsyg9wHhWOaanBKlu09Rjpvi_lbmWeDKRnMwSjSP3542w27ZFKxtIrWK8xOe_WvJs0yBzO5WjHlh1mGn_McEman_yuCBav3MMxcm-8Djk7XGERHlNtQCL1B1ZkuXdDJDg7iQeWmrLGqahqtf_yUl9Rp8HLvogsK0vuB49UucmhjfVBw9B8E-sOV8lPcIFVX4U5JsSTEfdNyxxG07hVxBvfTM1tFSkl_9TMwZEnpkvh_ulocjwe1RdhELDxbANMeRr38-IcOomq1A6WGLRMThmIgQJOhTDZVja1P-eUBp0M504S2cvJD4ymR2ie7MHys1UGYdlaIuPtgBab2CUi_rvw525b2n78YZA5KwgT_A9GCM94dLrlhEQ_MdLPCNSMxMak2sxV4UdXEiTloSIA5iwrRh1tUKLJV5I-OWewVsfrxLf4SDj6SNcxDtiPF5rfIhipEP8-stE89o4BK5xTV1zEfWkUclWhx_aOn4dWpv0olQqnA, COMMAND=RIM, METER_EXT=Bundle[{METER_SERIAL_NUMBER=14091854, METER_CODE=08T4E5A24}], SEND_DATA_TO=eu.terranovasoftware.tammmobile.enel.smpr.receiver}]",
                        },
                        ResponseRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                        {
                            Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                            Value = "Bundle[mParcelledData.dataSize=532]",
                        }
                    });
                    tammMobileActivityOutcome.DeviceCommunicationSession = new TammMobileDeviceCommunicationSessionV1()
                    {
                        Protocol = TammMobileDeviceProtocolKind.EnelSmpr,
                        DeviceCommunications = tammMobileDeviceCommunications,
                    };
                    tammMobileOutcome.Add(tammMobileActivityOutcome);

                    var request = new WfmWorkForceOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Service = tmmWo.Service,
                        SupplyPointCode = supplyPointCode,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfoSetup.Operator.Id,
                        DeviceSerialNumber = deviceSerialNumber,
                        ExternalId = tmmWo.ExternalId,
                        Note = "wfm note",
                        WorkForceData = tmmWo.SafeEncode(uow.Context.Data.Settings.Dto),
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context.Data.Settings.Dto.Json)),
                    };

                    var requests = new List<WfmWorkForceOrderRequestV1>();
                    requests.Add(request);

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>, string> validateAndExtractEnqueueOutcome = (outcome) =>
                    {

                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().DataItem.Id;
                    };

                    Func<string, InternalWorkForceOrderV1> searchWorkForceOrder = (id) =>
                    {
                        var woFilters = new WorkForceOrderV1Filters { Id = new TrnStringFilter(id) };
                        var wfoItemsFromSearch = serviceWo.SearchForWorkForceOrder(woFilters, new TrnSearchSettingsV1());

                        Assert.True(wfoItemsFromSearch != null && wfoItemsFromSearch.Count == 1 && wfoItemsFromSearch.First().Id == id);

                        var item = wfoItemsFromSearch.First();
                        return item;
                    };

                    Action<InternalWorkForceOrderV1, WfmWorkForceOrderRequestV1, MdmWorkForceOrderStatus> validateWorkForceOrder = (wfo, wfoRequest, expectedStatus) =>
                    {
                        AssertTrue(wfo.Status == expectedStatus);
                        AssertTrue(wfo.Code == wfoRequest.Code);
                        AssertTrue(wfo.Service == wfoRequest.Service);
                        AssertTrue(wfo.SupplyPointCode == wfoRequest.SupplyPointCode);
                        AssertTrue(wfo.Company.Id == wfoRequest.CompanyId);
                        AssertTrue(wfo.WorkForceOperator.Id == wfoRequest.WorkForceOperatorId);
                        AssertTrue(wfo.RequestOperator.Id == wfoRequest.WorkForceOperatorId);
                        AssertTrue(!wfo.ExternalId.IsNullOrEmpty() && wfo.ExternalId != wfoRequest.ExternalId);
                        AssertTrue(wfo.LinkedExternalId == wfoRequest.ExternalId);
                        AssertTrue(wfo.OperatorAssignmentDate.HasValue);
                        AssertTrue(wfo.IsWorkForceRequest);
                    };

                    Action<DateTime, DateTime> validateDate = (date1, date2) =>
                    {
                        AssertTrue(date1.Year == date2.Year);
                        AssertTrue(date1.Month == date2.Month);
                        AssertTrue(date1.Day == date2.Day);
                        AssertTrue(date1.Hour == date2.Hour);
                        AssertTrue(date1.Minute == date2.Minute);
                        AssertTrue(date1.Second == date2.Second);
                    };

                    Func<string, WebWorkForceOrderExtendedV1> loadWebForkForceOrderExtended = (id) =>
                    {
                        var res = serviceWo.LoadForWorkForceOrderExtendedWebApi(id, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
                        var dto = res.Data.ConvertTo<WebWorkForceOrderExtendedV1>();

                        return dto;
                    };

                    Action<List<WorkForceOrderLogV1>, MdmWorkForceOrderPhaseKind, bool> validateLog = (webApiLogs, phase, expectedResult) =>
                    {
                        var log = webApiLogs.Where(x => x.PhaseKind.Value == phase).First();
                        AssertTrue(log.Result == expectedResult);
                        AssertTrue(!log.Description.IsNullOrEmpty());
                        if (expectedResult)
                            AssertTrue(log.FailureInfo == null || log.FailureInfo.Message.IsNullOrEmpty());
                    };

                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWfmApi(requests, new TrnDataItemOutcomeSettings());
                    var createdId = validateAndExtractEnqueueOutcome(result);
                    var foundedWfoRequest = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoRequest, request, MdmWorkForceOrderStatus.OutcomeReceived);
                    AssertTrue(foundedWfoRequest.WorkForceResult.Value == MdmWorkForceOrderPhaseResult.Received);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    var foundedWfoEnded = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoEnded, request, MdmWorkForceOrderStatus.Completed);
                    AssertTrue(foundedWfoEnded.Id == createdId);
                    AssertTrue(foundedWfoEnded.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(foundedWfoEnded.WorkForceOutcomeDate.HasValue);
                    AssertTrue(foundedWfoEnded.DeviceSerialNumber == deviceSerialNumber);
                    validateDate(foundedWfoEnded.WorkForceExecutionDate.Value, executionTimestamp);
                    AssertTrue(foundedWfoEnded.HesCommunicationResult == null);
                    AssertTrue(!foundedWfoEnded.HesCommunicationRequestDate.HasValue);
                    AssertTrue(!foundedWfoEnded.HesCommunicationOutcomeDate.HasValue);

                    var extendedItem = loadWebForkForceOrderExtended(createdId);

                    AssertTrue(!extendedItem.WorkForceCommandInfo.RequestRawContent.IsNullOrEmpty() && !extendedItem.WorkForceCommandInfo.OutcomeRawContent.IsNullOrEmpty());
                    AssertTrue(extendedItem.HesCommandInfo.RequestRawContent.IsNullOrEmpty() && extendedItem.HesCommandInfo.OutcomeRawContent.IsNullOrEmpty());
                    AssertTrue(extendedItem.WorkForceOperatorNote == request.Note);

                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.Configuration).Count() == 0);
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.Assignment).Count() == 0);
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.HandheldDownload).Count() == 0);
                    validateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, foundedWfoEnded.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.HesCommunicationSent).Count() == 0);
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.HesOutcomeReceived).Count() == 0);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetTammMobileWorkForceOrderSubstitutionWorkFlowData()
        {
            yield return new object[] { true, true, CancellationToken.None };
            yield return new object[] { false, true, CancellationToken.None };
            yield return new object[] { false, false, CancellationToken.None };
            yield return new object[] { true, false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTammMobileWorkForceOrderSubstitutionWorkFlowData))]
        public async Task WorkOrderService_TammMobileWorkForceOrderSubstitutionWorkFlowAsync(bool installationHesCommunicationResult, bool removalHesCommunicationResult, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_WFO", "M_CMD");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    string deviceSerialNumberRemoval = "08T4E5A7414012801";
                    string supplyPointCode = "IT017E90000001";

                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    var requestContentRemoval = new WorkOrderRemovalElectricContentV1 { };

                    var requestRemoval = new WebWorkForceOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.Removal,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContentRemoval.SerializeAsJson(uow.Context) },
                        Service = wfoSetup.Service,
                        DeviceSerialNumber = deviceSerialNumberRemoval,
                        SupplyPointCode = supplyPointCode,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfmOperator.Id,
                    };

                    var requestContentInstallation = new WorkOrderInstallationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = DateTime.Now,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                        ReductionFactor = 100,
                    };

                    var requestInstallation = new WebWorkForceOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.Installation,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContentInstallation.SerializeAsJson(uow.Context) },
                        Service = wfoSetup.Service,
                        SupplyPointCode = supplyPointCode,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfmOperator.Id,
                    };

                    var requests = new List<WebWorkForceOrderRequestV1>();
                    requests.Add(requestRemoval);
                    requests.Add(requestInstallation);

                    uow.Context.User.OperatorId = wfoSetup.Operator.Id;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);


                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    ValidateOutcome(result);

                    var foundedRemovalWfo = SearchWorkForceOrder(serviceWo, result.Data.Where(x => x.DataItem?.Code == requestRemoval.Code).Select(y => y.DataItem).FirstOrDefault().Id);
                    var foundedInstallationWfo = SearchWorkForceOrder(serviceWo, result.Data.Where(x => x.DataItem?.Code == requestInstallation.Code).Select(y => y.DataItem).FirstOrDefault().Id);

                    string removalId = foundedRemovalWfo.Id;
                    string installationId = foundedInstallationWfo.Id;

                    ValidateWorkForceOrder(foundedRemovalWfo, requestRemoval, false);
                    ValidateWorkForceOrder(foundedInstallationWfo, requestInstallation, true);

                    AssertTrue(foundedInstallationWfo.LinkedExternalId == foundedRemovalWfo.ExternalId);

                    var wfmRemovalOrder = DownloadWfmWorkForceOrder(serviceWo, removalId, foundedRemovalWfo.WorkForceOperator.Id);
                    var wfmInstallationOrder = DownloadWfmWorkForceOrder(serviceWo, installationId, foundedInstallationWfo.WorkForceOperator.Id);

                    var handHeldInfo = new HandHeldInfoV1
                    {
                        Brand = "Brand",
                        Description = "Description",
                        Imei = "Imei",
                        Model = "Model",
                        OsVersion = "OsVersion",
                        SerialNumber = "SerialNumber",
                    };

                    var tammMobileUpdateStatusRequestContent = new WorkForceOrderUpdateStatusActionContentV1
                    {
                        Status = MdmWorkForceOrderRequestedStatus.DownloadedOnHandheld,
                        DownloadDate = DateTime.Now,
                        Note = "Note",
                    };

                    var tammMobileRemovalUpdateStatusRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = removalId,
                        Action = MdmWorkForceOrderActionKind.UpdateStatus,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileUpdateStatusRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileInstallationUpdateStatusRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = installationId,
                        Action = MdmWorkForceOrderActionKind.UpdateStatus,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileUpdateStatusRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileUpdateStatusRequests = new List<WorkForceOrderActionRequestV1>();
                    tammMobileUpdateStatusRequests.Add(tammMobileRemovalUpdateStatusRequest);
                    tammMobileUpdateStatusRequests.Add(tammMobileInstallationUpdateStatusRequest);

                    var updateOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedRemovalWfo.WorkForceOperator.Id, tammMobileUpdateStatusRequests, new TrnDataItemOutcomeSettings());
                    AssertTrue(updateOutcome.Info.Status == TrnDataOutcomeStatus.Success);

                    DateTime removalExecutionTimestamp = DateTime.Now;
                    DateTime installationExecutionTimestamp = removalExecutionTimestamp.AddMinutes(10);
                    string installedDeviceSerialNumber = "34213421421421";

                    var removalOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto).RemovalForEnelSecondGenerationDevice(requestRemoval.DeviceSerialNumber).Value;
                    var installationOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto).InstallationForEnelSecondGenerationDevice(installedDeviceSerialNumber).Value;

                    removalOutcome.Where(x => x.ActivityCode == requestRemoval.Code).First().ExecutionTimestamp = removalExecutionTimestamp;
                    installationOutcome.Where(x => x.ActivityCode == requestInstallation.Code).First().ExecutionTimestamp = installationExecutionTimestamp;

                    var tammMobileRemovalFinalizeRequestContent = new WorkForceOrderFinalizeActionContentV1
                    {
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(removalOutcome.SerializeAsJson(uow.Context.Data.Settings.Dto.Json)),
                        Note = "Work force note"
                    };

                    var tammMobileRemovalFinalizeRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = removalId,
                        Action = MdmWorkForceOrderActionKind.Finalize,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileRemovalFinalizeRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileInstallationFinalizeRequestContent = new WorkForceOrderFinalizeActionContentV1
                    {
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(installationOutcome.SerializeAsJson(uow.Context.Data.Settings.Dto.Json)),
                        Note = "Work force note"
                    };

                    var tammMobileInstallationFinalizeRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = installationId,
                        Action = MdmWorkForceOrderActionKind.Finalize,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileInstallationFinalizeRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileFinalizeRequests = new List<WorkForceOrderActionRequestV1>();
                    tammMobileFinalizeRequests.Add(tammMobileRemovalFinalizeRequest);
                    tammMobileFinalizeRequests.Add(tammMobileInstallationFinalizeRequest);

                    var finalizeOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(wfmOperator.Id, tammMobileFinalizeRequests, new TrnDataItemOutcomeSettings());

                    foundedRemovalWfo = SearchWorkForceOrder(serviceWo, removalId);
                    foundedInstallationWfo = SearchWorkForceOrder(serviceWo, installationId);

                    AssertTrue(foundedRemovalWfo.Status == MdmWorkForceOrderStatus.OutcomeReceived);
                    AssertTrue(foundedRemovalWfo.WorkForceResult == MdmWorkForceOrderPhaseResult.Received);
                    AssertTrue(foundedInstallationWfo.Status == MdmWorkForceOrderStatus.OutcomeReceived);
                    AssertTrue(foundedInstallationWfo.WorkForceResult == MdmWorkForceOrderPhaseResult.Received);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    foundedRemovalWfo = SearchWorkForceOrder(serviceWo, removalId);
                    foundedInstallationWfo = SearchWorkForceOrder(serviceWo, installationId);

                    AssertTrue(foundedRemovalWfo.Status == MdmWorkForceOrderStatus.HesCommandToBeSent);
                    AssertTrue(foundedRemovalWfo.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(foundedInstallationWfo.Status == MdmWorkForceOrderStatus.WaitingForLinkedOrderOutcome);
                    AssertTrue(foundedInstallationWfo.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);

                    var commands = serviceWo.EnqueueForHes();

                    AssertTrue(commands.Count() == 1);
                    AssertTrue(commands[0].Command.Code == MdmCommandCode.RemoveDeviceFromHes);

                    // Removal - Hes communication

                    var queueCommand = commands.Where(x => x.Command.Code == MdmCommandCode.RemoveDeviceFromHes).FirstOrDefault();

                    var cmdWoEnterMeter = queueCommand.Command;

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id)?.Count() == 1);

                    var enqueueCmdWoEnterMeter = commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id).First().Command;

                    var cmdWoEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoEnterMeter.Id, RawContent = (new CommandRequestContentV1 { Address = "", Raw = "sentrawcontent", Target = MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest }).TrySerializeAsJson(uow.Context), Ticket = enqueueCmdWoEnterMeter.HesTicket };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoEnterMeterSentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    var wfoCommand = repoCommands.SearchForWorkForceOrder(removalId, new TrnSearchSettingsV1()).First();
                    AssertTrue(wfoCommand.Status == MdmCommandStatus.Pending);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    foundedRemovalWfo = SearchWorkForceOrder(serviceWo, removalId);
                    foundedInstallationWfo = SearchWorkForceOrder(serviceWo, installationId);

                    AssertTrue(foundedRemovalWfo.Status == MdmWorkForceOrderStatus.HesCommandSent);
                    AssertTrue(foundedInstallationWfo.Status == MdmWorkForceOrderStatus.WaitingForLinkedOrderOutcome);

                    var extendedRemovalItem = LoadWebForkForceOrderExtended(serviceWo, removalId);
                    ValidateLog(extendedRemovalItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
                    ValidateLog(extendedRemovalItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);
                    ValidateLog(extendedRemovalItem.Logs, MdmWorkForceOrderPhaseKind.HandheldDownload, true);
                    ValidateLog(extendedRemovalItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, foundedRemovalWfo.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    ValidateLog(extendedRemovalItem.Logs, MdmWorkForceOrderPhaseKind.HesCommunicationSent, true);

                    var extendedInstallationItem = LoadWebForkForceOrderExtended(serviceWo, installationId);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.HandheldDownload, true);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, foundedRemovalWfo.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    AssertTrue(extendedInstallationItem.Logs.Where(x => x.PhaseKind.Value == MdmWorkForceOrderPhaseKind.HesCommunicationSent).Count() == 0);

                    string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{cmdWoEnterMeter.HesTicket.Value.ToString()}\" d1p1:result=\"{(removalHesCommunicationResult ? "OK" : "FAILED")}\" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                    var parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlResponse);
                    parsedCommands.ForEach(x =>
                        repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
                    );

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    foundedRemovalWfo = SearchWorkForceOrder(serviceWo, removalId);
                    foundedInstallationWfo = SearchWorkForceOrder(serviceWo, installationId);

                    AssertTrue(foundedRemovalWfo.Id == removalId);
                    AssertTrue(foundedRemovalWfo.HesCommunicationRequestDate.HasValue);
                    AssertTrue(foundedRemovalWfo.HesCommunicationOutcomeDate.HasValue);

                    if (removalHesCommunicationResult)
                    {
                        AssertTrue(foundedRemovalWfo.Status == MdmWorkForceOrderStatus.Completed);
                        AssertTrue(foundedRemovalWfo.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Completed);
                    }
                    else
                    {
                        AssertTrue(foundedRemovalWfo.Status == MdmWorkForceOrderStatus.Failed);
                        AssertTrue(foundedRemovalWfo.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Failed);
                    }

                    AssertTrue(foundedInstallationWfo.Status == MdmWorkForceOrderStatus.HesCommandToBeSent);

                    commands = serviceWo.EnqueueForHes();

                    AssertTrue(commands.Count() == 1);
                    AssertTrue(commands[0].Command.Code == MdmCommandCode.AddDeviceToHes);

                    // Installation - Hes communication

                    queueCommand = commands.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes).FirstOrDefault();

                    cmdWoEnterMeter = queueCommand.Command;

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id)?.Count() == 1);

                    enqueueCmdWoEnterMeter = commands.Where(y => y.Command.Id == cmdWoEnterMeter.Id).First().Command;

                    cmdWoEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoEnterMeter.Id, RawContent = (new CommandRequestContentV1 { Address = "", Raw = "sentrawcontent", Target = MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest }).TrySerializeAsJson(uow.Context), Ticket = enqueueCmdWoEnterMeter.HesTicket };

                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoEnterMeterSentInfo);

                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    wfoCommand = repoCommands.SearchForWorkForceOrder(installationId, new TrnSearchSettingsV1()).First();
                    AssertTrue(wfoCommand.Status == MdmCommandStatus.Pending);

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    foundedInstallationWfo = SearchWorkForceOrder(serviceWo, installationId);

                    AssertTrue(foundedInstallationWfo.Status == MdmWorkForceOrderStatus.HesCommandSent);

                    extendedInstallationItem = LoadWebForkForceOrderExtended(serviceWo, installationId);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.HandheldDownload, true);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, foundedRemovalWfo.WorkForceResult == MdmWorkForceOrderPhaseResult.Completed);
                    ValidateLog(extendedInstallationItem.Logs, MdmWorkForceOrderPhaseKind.HesCommunicationSent, true);

                    xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{cmdWoEnterMeter.HesTicket.Value.ToString()}\" d1p1:result=\"{(installationHesCommunicationResult ? "OK" : "FAILED")}\" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                    parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlResponse);
                    parsedCommands.ForEach(x =>
                        repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
                    );

                    await serviceWo.WorkForceOrdersWorkFlowManagerAsync(1000, cancellationToken).ConfigureAwait(false);

                    foundedInstallationWfo = SearchWorkForceOrder(serviceWo, installationId);

                    AssertTrue(foundedInstallationWfo.Id == installationId);
                    AssertTrue(foundedInstallationWfo.HesCommunicationRequestDate.HasValue);
                    AssertTrue(foundedInstallationWfo.HesCommunicationOutcomeDate.HasValue);

                    if (installationHesCommunicationResult)
                    {
                        AssertTrue(foundedInstallationWfo.Status == MdmWorkForceOrderStatus.Completed);
                        AssertTrue(foundedInstallationWfo.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Completed);
                    }
                    else
                    {
                        AssertTrue(foundedInstallationWfo.Status == MdmWorkForceOrderStatus.Failed);
                        AssertTrue(foundedInstallationWfo.HesCommunicationResult == MdmWorkForceOrderPhaseResult.Failed);
                    }

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact]
        public void WorkOrderService_TammMobileWorkForceOrderCancelWorkFlow()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    var serviceWo = BuildWorkOrderService(uow);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string requestWorkOrderCode = MdmWorkOrderCode.SupplyActivation;

                    string deviceSerialNumber = "08T4E5A7414012801";
                    string supplyPointCode = "IT017E90000001";


                    var wfoSetup = new WorkForceOrderEnvironmentSetup();
                    wfoSetup.Create(uow, setupService, setupIdn, setupIdnex, setupPlugin, null, null, null, false);
                    wfoSetup.TryActivateModule(uow);

                    SINFO setupSinfo = wfoSetup.Sinfo;
                    M_PLG setupMplg = wfoSetup.Mplg;
                    OPE setupOpe = wfoSetup.Ope;
                    CompanyMainInfoV1 setupCompany = wfoSetup.Company;
                    OperatorMainInfoV1 wfmOperator = wfoSetup.Operator;

                    var requestContent = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = DateTime.Now,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                    };

                    DateTime requestDueDate = DateTime.Today.AddDays(10);

                    var request = new WebWorkForceOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        Service = setupService,
                        DeviceSerialNumber = deviceSerialNumber,
                        SupplyPointCode = supplyPointCode,
                        CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                        CompanyId = wfoSetup.Company.Id,
                        WorkForceOperatorId = wfoSetup.Operator.Id,
                        RequestOperatorNote = "Operator note",
                        DueDate = requestDueDate,
                    };

                    var requests = new List<WebWorkForceOrderRequestV1>();
                    requests.Add(request);

                    uow.Context.User.OperatorId = wfoSetup.Operator.Id;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>>, string> validateAndExtractEnqueueOutcome = (outcome) =>
                    {

                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().Id;
                    };

                    Func<TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>, string> validateAndExtractUpdateOutcome = (outcome) =>
                    {

                        AssertTrue(outcome.Info.Status == TrnDataOutcomeStatus.Success);
                        AssertTrue(outcome.Data.Count() == 1);

                        return outcome.Data.First().Id;
                    };

                    Func<string, InternalWorkForceOrderV1> searchWorkForceOrder = (id) =>
                    {

                        var woFilters = new WorkForceOrderV1Filters { Id = new TrnStringFilter(id) };
                        var wfoItemsFromSearch = serviceWo.SearchForWorkForceOrder(woFilters, new TrnSearchSettingsV1());

                        Assert.True(wfoItemsFromSearch != null && wfoItemsFromSearch.Count == 1 && wfoItemsFromSearch.First().Id == id);

                        var item = wfoItemsFromSearch.First();
                        return item;
                    };

                    Action<DateTime, DateTime> validateDate = (date1, date2) =>
                    {

                        AssertTrue(date1.Year == date2.Year);
                        AssertTrue(date1.Month == date2.Month);
                        AssertTrue(date1.Day == date2.Day);
                        AssertTrue(date1.Hour == date2.Hour);
                        AssertTrue(date1.Minute == date2.Minute);
                        AssertTrue(date1.Second == date2.Second);
                    };

                    Action<InternalWorkForceOrderV1, WebWorkForceOrderRequestV1, MdmWorkForceOrderStatus?> validateWorkForceOrder = (wfo, wfoRequest, expectedStatus) =>
                    {

                        if (!expectedStatus.HasValue)
                        {
                            if (wfoRequest.WorkForceOperatorId.IsNullOrEmpty())
                                AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Draft);
                            else
                                AssertTrue(wfo.Status == MdmWorkForceOrderStatus.Assigned);
                        }
                        else
                            AssertTrue(wfo.Status == expectedStatus.Value);

                        AssertTrue(wfo.Code == wfoRequest.Code);
                        AssertTrue(wfo.Service == wfoRequest.Service);
                        AssertTrue(wfo.DeviceSerialNumber == wfoRequest.DeviceSerialNumber);
                        AssertTrue(wfo.SupplyPointCode == wfoRequest.SupplyPointCode);
                        AssertTrue(wfo.Company.Id == wfoRequest.CompanyId);
                        AssertTrue(wfo.WorkForceOperator.Id == wfoRequest.WorkForceOperatorId);
                        AssertTrue(!wfo.ExternalId.IsNullOrEmpty());
                        AssertTrue(wfo.OperatorAssignmentDate.HasValue);
                        AssertTrue(wfo.RequestOperatorNote == wfoRequest.RequestOperatorNote);
                        validateDate(wfo.DueDate.Value, wfoRequest.DueDate.Value);
                    };

                    Func<string, WebWorkForceOrderExtendedV1> loadWebForkForceOrderExtended = (id) =>
                    {
                        var res = serviceWo.LoadForWorkForceOrderExtendedWebApi(id, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
                        var dto = res.Data.ConvertTo<WebWorkForceOrderExtendedV1>();

                        return dto;
                    };

                    Action<List<WorkForceOrderLogV1>, MdmWorkForceOrderPhaseKind, bool> validateLog = (webApiLogs, phase, expectedResult) =>
                    {
                        var log = webApiLogs.Where(x => x.PhaseKind.Value == phase).First();
                        AssertTrue(log.Result == expectedResult);
                        AssertTrue(!log.Description.IsNullOrEmpty());
                        if (expectedResult)
                            AssertTrue(log.FailureInfo == null || log.FailureInfo.Message.IsNullOrEmpty());
                    };

                    var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(requests, uow.Context.User.OperatorId, new TrnDataItemOutcomeSettings());
                    var createdId = validateAndExtractEnqueueOutcome(result);
                    var foundedWfoRequest = searchWorkForceOrder(createdId);
                    validateWorkForceOrder(foundedWfoRequest, request, null);

                    var handHeldInfo = new HandHeldInfoV1
                    {
                        Brand = "Brand",
                        Description = "Description",
                        Imei = "Imei",
                        Model = "Model",
                        OsVersion = "OsVersion",
                        SerialNumber = "SerialNumber",
                    };

                    var tammMobileUpdateStatusRequestContent = new WorkForceOrderUpdateStatusActionContentV1
                    {
                        Status = MdmWorkForceOrderRequestedStatus.DownloadedOnHandheld,
                        DownloadDate = DateTime.Now,
                        Note = "Work force Note",
                    };

                    var tammMobileUpdateStatusRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = foundedWfoRequest.Id,
                        Action = MdmWorkForceOrderActionKind.UpdateStatus,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileUpdateStatusRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    var tammMobileUpdateStatusRequests = new List<WorkForceOrderActionRequestV1>();
                    tammMobileUpdateStatusRequests.Add(tammMobileUpdateStatusRequest);

                    var updateOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedWfoRequest.WorkForceOperator?.Id, tammMobileUpdateStatusRequests, new TrnDataItemOutcomeSettings());
                    var updatedId = validateAndExtractUpdateOutcome(updateOutcome);
                    var foundedWfoUpdated = searchWorkForceOrder(updatedId);
                    validateWorkForceOrder(foundedWfoUpdated, request, MdmWorkForceOrderStatus.DownloadedOnHandheld);
                    AssertTrue(foundedWfoUpdated.OperatorAssignmentDate.HasValue);
                    AssertTrue(foundedWfoUpdated.WorkForceOperatorNote == tammMobileUpdateStatusRequestContent.Note);
                    AssertTrue(!foundedWfoUpdated.WorkForceOutcomeDate.HasValue);
                    AssertTrue(!foundedWfoUpdated.EndDate.HasValue);

                    tammMobileUpdateStatusRequestContent = new WorkForceOrderUpdateStatusActionContentV1
                    {
                        Status = MdmWorkForceOrderRequestedStatus.Cancel,
                        Note = "Work force cancel Note",
                    };

                    tammMobileUpdateStatusRequest = new WorkForceOrderActionRequestV1
                    {
                        Id = foundedWfoRequest.Id,
                        Action = MdmWorkForceOrderActionKind.UpdateStatus,
                        HandHeldInfo = handHeldInfo,
                        Content = new WorkOrderContentV1 { Raw = tammMobileUpdateStatusRequestContent.SerializeAsJson(uow.Context), Format = TrnStringRawContentFormat.Json }
                    };

                    tammMobileUpdateStatusRequests = new List<WorkForceOrderActionRequestV1>();
                    tammMobileUpdateStatusRequests.Add(tammMobileUpdateStatusRequest);

                    updateOutcome = serviceWo.UpdateForWorkForceOrderDatasetWfmApi(foundedWfoRequest.WorkForceOperator?.Id, tammMobileUpdateStatusRequests, new TrnDataItemOutcomeSettings());
                    updatedId = validateAndExtractUpdateOutcome(updateOutcome);
                    foundedWfoUpdated = searchWorkForceOrder(updatedId);
                    validateWorkForceOrder(foundedWfoUpdated, request, MdmWorkForceOrderStatus.Canceled);
                    AssertTrue(foundedWfoUpdated.WorkForceOutcomeDate.HasValue);
                    AssertTrue(foundedWfoUpdated.WorkForceOperatorNote == tammMobileUpdateStatusRequestContent.Note);
                    AssertTrue(foundedWfoUpdated.EndDate.HasValue);

                    var extendedItem = loadWebForkForceOrderExtended(createdId);

                    AssertTrue(extendedItem.WorkForceCommandInfo.RequestRawContent.IsNullOrEmpty() && extendedItem.WorkForceCommandInfo.OutcomeRawContent.IsNullOrEmpty());
                    AssertTrue(extendedItem.HesCommandInfo.RequestRawContent.IsNullOrEmpty() && extendedItem.HesCommandInfo.OutcomeRawContent.IsNullOrEmpty());

                    validateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Configuration, true);
                    validateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.Assignment, true);
                    validateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.HandheldDownload, true);
                    validateLog(extendedItem.Logs, MdmWorkForceOrderPhaseKind.WorkForceExecution, false);
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.WorkForceExecution).Count() == 1 && !extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.WorkForceExecution).First().FailureInfo.Message.IsNullOrWhiteSpace());
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.HesCommunicationSent).Count() == 0);
                    AssertTrue(extendedItem.Logs.Where(x => x.PhaseKind == MdmWorkForceOrderPhaseKind.HesOutcomeReceived).Count() == 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        private InternalSwMassiveOperationInfoV1 EnqueueWorkForceOrderMassiveOperation(string code, IWorkOrderV1UnitOfWork uow, ISwMassiveOperationV1UnitOfWork uowFile, bool makeEmptyExcel = false)
        {
            MemoryStream msTempWorkbook;
            
            if (makeEmptyExcel)
            {
                msTempWorkbook = new MemoryStream();
            }
            else
            {
                msTempWorkbook = MassiveImport.BuildImportMassiveWorkForceOrder(code);
            }

            Dictionary<string, byte[]> attachments = new();

            using (msTempWorkbook)
            {
                attachments.Add("DSO.xlsx", msTempWorkbook.ToArray());
            }

            var outcome = uowFile.UserFileV1Service.UploadForApi(attachments);
            outcome.Data[0].TryGetValue("id", out object idFile);

            string requestOperatorId = uow.Context.User.OperatorId;

            var fileInfo = new UploadedUserFileInfoV1
            {
                File = new WebApi.IO.TrnWebApiFileInfo
                {
                    Kind = WebApi.IO.TrnWebApiFileKind.Excel,
                    Name = "Sample"
                },
                Id = idFile.ToString(),
                UploadTimestamp = DateTime.Now,
                UserId = uow.Context.User.Id,
            };

            var dsoImported = uow.Framework.EnqueueSoftwareMassiveOperation(PluginSettings.TAMMPluginCode, TrnOperationKind.Import, TrnOperationTarget.NewData,
                                                            fileInfo,
                                                            MdmOperationDataType.ImportMassiveWorkForceOrder, MdmServiceKind.Electric,
                                                            fileInfo.UserId, requestOperatorId);
            return dsoImported;
        }

        [Fact]
        public void WorkOrderService_ImportMassiveWorkForceOrder_FakeExcel()
        {
            using (var uowMassive = new SwMassiveOperationVirtualServiceUnitOfWork(TestContext))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowMassive))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uowMassive))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "LGMOH", "LGMOHP", "CFGNEG");

                    var dsoImported = EnqueueWorkForceOrderMassiveOperation(MdmWorkOrderCode.Installation, uow, uowFile, true);

                    var operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, 1).FirstOrDefault();

                    AssertTrue(operationFile != null);

                    OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(operationFile.OperatorId, uow.Context.Encryptor);
                    SampleORM.CreateSampleCFGNEG(keyOpe.IDN, MdmSwSettingConstants.ModuleCodeForBackofficeCommandsManagementUsingSmprIntegration, "X", uow);

                    try
                    {
                        uowFile.SwMassiveOperationV1Service.ImportFileAndMoveToProcessingStatus(operationFile);
                    }
                    catch (Exception ex)
                    {
                        uowFile.SwMassiveOperationV1Service.ChangeStatusInfo(operationFile.Id, operationFile.Status.Value, TrnOperationStatus.ProcessedWithError, ex.Message);

                    }

                    var result = uowFile.SwMassiveOperationV1Service.Load(operationFile.Id);
                    AssertTrue(result.Status.Value == TrnOperationStatus.ProcessedWithError);
                    FileStorageV1FileSystemRepository cleanDirectory = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
                    cleanDirectory.Delete(dsoImported.GetUploadedFileInfo(uow.Context).Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_ImportMassiveWorkForceOrder_Error_Generation_Report()
        {
            using (var uowMassive = new SwMassiveOperationVirtualServiceUnitOfWork(TestContext))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowMassive))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uowMassive))
            {
                uow.Transactional(inTransaction =>
                {
                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    MSE mse = SampleORM.BuildSampleMSE(SampleORM.SampleKSE);
                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);

                    CleanUpDbTables(uow, "LGMOH", "LGMOHP", "CFGNEG");

                    var dsoImported = EnqueueWorkForceOrderMassiveOperation(MdmWorkOrderCode.Installation, uow, uowFile);

                    var operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, 1).FirstOrDefault();

                    OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(operationFile.OperatorId, uow.Context.Encryptor);
                    SampleORM.CreateSampleCFGNEG(keyOpe.IDN, MdmSwSettingConstants.ModuleCodeForBackofficeCommandsManagementUsingSmprIntegration, "X", uow);

                    AssertTrue(operationFile != null);

                    uowFile.SwMassiveOperationV1Service.ImportFileAndMoveToProcessingStatus(operationFile);

                    operationFile = uowFile.SwMassiveOperationV1Service.GetFirstWithElementInProgress();
                    if (operationFile == null)
                    {
                        throw new TrnResourceNotFoundException(uowFile.Resources, nameof(TrnOperationStatus).ToKvp(TrnOperationStatus.Waiting));

                        throw new Exception("Operation file not exist");
                    }

                    var cancellationTokenSource = new CancellationTokenSource();
                    uowMassive.ProcessInProgressOperation(operationFile, uowFile,
                        (a, b, c) =>
                        {
                            uow.WorkOrderV1Service.AppendMassiveOperationPreProcessData(a, b, c);
                        },
                        (a, b, c) =>
                        {

                            InternalSwMassiveOperationInfoImportItemV1 elaborated = uow.WorkOrderV1Service.ElaborateMassiveOperation(a, b, c);
                            return elaborated;
                        }
                    , 1, 1, cancellationTokenSource.Token);

                    operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Processing, 1).FirstOrDefault();

                    LGMOHKEY key = TrnModelKey.FromId<LGMOHKEY>(operationFile.Id, uow.Context.Encryptor);

                    LGMOHPKEY keyLGMOHP = new LGMOHPKEY() { DTC = key.DTC, IDH = key.IDH, KLGN = key.KLGN, IDR = 0 };
                    var lgmohp = LGMOHPDB.Load(keyLGMOHP, uow);
                    lgmohp.ROW = "Null";
                    LGMOHPDB.Update(keyLGMOHP, lgmohp, uow);

                    AssertTrue(operationFile != null);

                    try
                    {
                        uowFile.SwMassiveOperationV1Service.GenerateReportAndCompleteOperation(operationFile);
                    }
                    catch (Exception ex)
                    {
                        uowFile.SwMassiveOperationV1Service.ChangeStatusInfo(operationFile.Id, operationFile.Status.Value, TrnOperationStatus.ProcessedWithError, ex.Message);
                    }

                    FileStorageV1FileSystemRepository cleanDirectory = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
                    cleanDirectory.Delete(dsoImported.GetUploadedFileInfo(uow.Context).Id);

                    var result = uowFile.SwMassiveOperationV1Service.Load(operationFile.Id);
                    AssertTrue(result.Status.Value == TrnOperationStatus.ProcessedWithError);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_ImportMassiveWorkForceOrder_Check_Unmark()
        {
            using (var uowMassive = new SwMassiveOperationVirtualServiceUnitOfWork(TestContext))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowMassive))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uowMassive))
            {
                uow.Transactional(inTransaction =>
                {
                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    MSE mse = SampleORM.BuildSampleMSE(SampleORM.SampleKSE);
                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);

                    CleanUpDbTables(uow, "LGMOH", "LGMOHP", "CFGNEG");

                    var dsoImported = EnqueueWorkForceOrderMassiveOperation(MdmWorkOrderCode.Installation, uow, uowFile);

                    var operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, 1).FirstOrDefault();

                    OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(operationFile.OperatorId, uow.Context.Encryptor);
                    SampleORM.CreateSampleCFGNEG(keyOpe.IDN, MdmSwSettingConstants.ModuleCodeForBackofficeCommandsManagementUsingSmprIntegration, "X", uow);

                    if (operationFile == null)
                    {
                        throw new Exception("Operation file not exist");
                    }

                    uowFile.SwMassiveOperationV1Service.ImportFileAndMoveToProcessingStatus(operationFile);

                    operationFile.CreationDate = DateTime.Now.AddDays(-360);
                    LGMOHKEY keyLGMOH = TrnModelKey.FromId<LGMOHKEY>(operationFile.Id, uow.Context.Encryptor);
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"UPDATE LGMOHP set PTAG = {SampleORM.SampleMarker} where 1=1 ");
                    qb.AddFilterClause(keyLGMOH);
                    qb.Execute();

                    uowFile.SwMassiveOperationV1Service.CleanupMassiveOperations();

                    qb.Append("Select count(*) from LGMOHP where PTAG is null  ");
                    qb.AddFilterClause(keyLGMOH);
                    int countPtag = (qb.ExecuteScalar() as int?).Value;

                    if (uowFile.SwMassiveOperationV1Service.IsExpired(operationFile, 1))
                    {
                        if (uowFile.SwMassiveOperationV1Service.ChangeStatusInfo(operationFile.Id, operationFile.Status.Value, TrnOperationStatus.Canceled, "Timeout"))
                            uowFile.SwMassiveOperationV1Service.DeleteProcessingItems(operationFile.Id);
                    }

                    FileStorageV1FileSystemRepository cleanDirectory = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
                    cleanDirectory.Delete(dsoImported.GetUploadedFileInfo(uow.Context).Id);

                    var result = uowFile.SwMassiveOperationV1Service.Load(operationFile.Id);
                    AssertTrue(countPtag == 1);
                    AssertTrue(result.Status.Value == TrnOperationStatus.Canceled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WorkOrderService_ImportMassiveWorkForceOrder_Full_Process()
        {
            using (var uowMassive = new SwMassiveOperationVirtualServiceUnitOfWork(TestContext))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowMassive))
            using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uowMassive))
            {
                uow.Transactional(inTransaction =>
                {
                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    MSE mse = SampleORM.BuildSampleMSE(SampleORM.SampleKSE);
                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);

                    CleanUpDbTables(uow, "LGMOH", "LGMOHP", "CFGNEG");

                    var dsoImported = EnqueueWorkForceOrderMassiveOperation(MdmWorkOrderCode.Installation, uow, uowFile);

                    var operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, 1).FirstOrDefault();

                    OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(operationFile.OperatorId, uow.Context.Encryptor);
                    SampleORM.CreateSampleCFGNEG(keyOpe.IDN, MdmSwSettingConstants.ModuleCodeForBackofficeCommandsManagementUsingSmprIntegration, "X", uow);

                    if (operationFile == null)
                    {
                        throw new Exception("Operation file not exist");
                    }

                    uowFile.SwMassiveOperationV1Service.ImportFileAndMoveToProcessingStatus(operationFile);

                    operationFile = uowFile.SwMassiveOperationV1Service.GetFirstWithElementInProgress();
                    if (operationFile == null)
                    {
                        throw new Exception("Operation file not exist");
                    }

                    var cancellationTokenSource = new CancellationTokenSource();
                    uowMassive.ProcessInProgressOperation(operationFile, uowFile,
                        (a, b, c) =>
                        {
                            uow.WorkOrderV1Service.AppendMassiveOperationPreProcessData(a, b, c);
                        },
                        (a, b, c) =>
                        {

                            InternalSwMassiveOperationInfoImportItemV1 elaborated = uow.WorkOrderV1Service.ElaborateMassiveOperation(a, b, c);
                            return elaborated;
                        }
                    , 1, 1, cancellationTokenSource.Token);


                    operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Processing, 1).FirstOrDefault();

                    if (operationFile == null)
                    {
                        throw new Exception("Operation file not exist");
                    }

                    LGMOHKEY key = TrnModelKey.FromId<LGMOHKEY>(operationFile.Id, uow.Context.Encryptor);
                    var list = LGMOHPDB.SearchByMassiveOperation(key, uow);

                    uowFile.SwMassiveOperationV1Service.GenerateReportAndCompleteOperation(operationFile);

                    FileStorageV1FileSystemRepository cleanDirectory = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
                    cleanDirectory.Delete(dsoImported.GetUploadedFileInfo(uow.Context).Id);
                    cleanDirectory.Delete(operationFile.Id);

                    var result = uowFile.SwMassiveOperationV1Service.Load(operationFile.Id);
                    AssertTrue(result.Status.Value == TrnOperationStatus.ProcessedWithSuccess);

                    AssertTrue(list.Count == 1 && list[0].FSL == MdmMassiveOperationImportDataFileStatusKind.Completed);

                    inTransaction.Cancel = true;
                });
            }
        }

        #region Skip

        [Fact(Skip = "For debug use only")]
        public void WorkOrderService_BuildTammMobileEmergencySubstitutionWorkOrder()
        {
            TammMobileWorkOrderV1 mobWorkOrder = new TammMobileWorkOrderV1();
            TammMobileWorkOrderDeviceV1 mobAdditionalDevice = new TammMobileWorkOrderDeviceV1();
            TammMobileDeviceSecurityKeysV1 mobAdditionalSecurityKeys = new TammMobileDeviceSecurityKeysV1
            {
                Token = "TOKEN PRESO DAL DB",
            };

            mobWorkOrder.CompanyId = "ID AZIENDA OPERATORE LOGGATO";

            mobWorkOrder.ExternalActivityCode = null;
            mobWorkOrder.Code = MdmWorkOrderCode.EmergencySubstitution;
            mobWorkOrder.Service = MdmServiceKind.Electric;


            mobAdditionalDevice.SecurityKeys = mobAdditionalSecurityKeys;
            mobWorkOrder.AdditionalDevice = mobAdditionalDevice;

            //Convertire mobWorkOrder in byte[]
        }


        [Fact(Skip = "For debug use only: the transaction is disabled!!!!!")]
        public void WorkOrderService_CreateTammMobileWorkForceDeviceLanguageReprogrammingOrder()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                string idn = "0025";
                var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                .DeviceReprogrammingWithDeviceDisplayLanguageReprogrammingCommandForSecondGenerationDeviceOfElectricService(false, false);

                var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                var request = new WebWorkForceOrderRequestV1()
                {
                    Code = sampleRequest.Value.Code,
                    CompanyId = new SINFOKEY { IDN = idn }.GetId(uow.Encryptor),
                    Content = sampleRequest.Value.Content,
                    CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                    DeviceSerialNumber = sampleRequest.Value.DeviceSerialNumber,
                    DueDate = DateTime.Today.AddDays(100),
                    Service = sampleRequest.Value.Service,
                    SupplyPointCode = sampleRequest.Value.SupplyPointCode,
                    WorkForceOperatorId = new OPEKEY()
                    {
                        IDN = idn,
                        KOP = "EMA",
                    }.GetId(uow.Encryptor),
                };

                var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(new WebWorkForceOrderRequestV1[] { request }.ToList(), new OPEKEY() { IDN = idn, KOP = "SIS" }.GetId(uow.Encryptor), new TrnDataItemOutcomeSettings());
            }
        }

        [Fact(Skip = "For debug use only: the transaction is disabled!!!!!")]
        public void WorkOrderService_CreateTammMobileWorkForceDeviceDisplayReprogrammingOrder()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                string idn = "0025";
                var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                .DeviceReprogrammingWithDeviceDisplayReprogrammingCommandForSecondGenerationDeviceOfElectricService(false, false);

                var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                var request = new WebWorkForceOrderRequestV1()
                {
                    Code = sampleRequest.Value.Code,
                    CompanyId = new SINFOKEY { IDN = idn }.GetId(uow.Encryptor),
                    Content = sampleRequest.Value.Content,
                    CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                    DeviceSerialNumber = sampleRequest.Value.DeviceSerialNumber,
                    DueDate = DateTime.Today.AddDays(100),
                    Service = sampleRequest.Value.Service,
                    SupplyPointCode = sampleRequest.Value.SupplyPointCode,
                    WorkForceOperatorId = new OPEKEY()
                    {
                        IDN = idn,
                        KOP = "EMA",
                    }.GetId(uow.Encryptor),
                };

                var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(new WebWorkForceOrderRequestV1[] { request }.ToList(), new OPEKEY() { IDN = idn, KOP = "SIS" }.GetId(uow.Encryptor), new TrnDataItemOutcomeSettings());
            }
        }

        [Fact(Skip = "For debug use only: the transaction is disabled!!!!!")]
        public void WorkOrderService_CreateTammMobileWorkForceTariffReprogrammingOrder()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                string idn = "0025";
                var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                .DeviceReprogrammingWithTariffReprogrammingCommandForSecondGenerationDeviceOfElectricService();

                var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                var request = new WebWorkForceOrderRequestV1()
                {
                    Code = sampleRequest.Value.Code,
                    CompanyId = new SINFOKEY { IDN = idn }.GetId(uow.Encryptor),
                    Content = sampleRequest.Value.Content,
                    CreationStrategy = MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent,
                    DeviceSerialNumber = sampleRequest.Value.DeviceSerialNumber,
                    DueDate = DateTime.Today.AddDays(100),
                    Service = sampleRequest.Value.Service,
                    SupplyPointCode = sampleRequest.Value.SupplyPointCode,
                    WorkForceOperatorId = new OPEKEY()
                    {
                        IDN = idn,
                        KOP = "EMA",
                    }.GetId(uow.Encryptor),
                };

                var result = serviceWo.EnqueueForDataSetWorkForceOrderWebApi(new WebWorkForceOrderRequestV1[] { request }.ToList(), new OPEKEY() { IDN = idn, KOP = "SIS" }.GetId(uow.Encryptor), new TrnDataItemOutcomeSettings());
            }
        }

        #endregion
    }
}
