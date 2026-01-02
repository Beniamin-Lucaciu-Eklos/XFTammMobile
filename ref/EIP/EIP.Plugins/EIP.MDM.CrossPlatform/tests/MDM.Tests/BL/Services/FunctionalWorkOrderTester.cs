using HesTerranova;
using Moq;
using Moq.Protected;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.TestData;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalWorkOrderTester : MdmNonParallelTester
    {
        [Fact(DisplayName = "0002 - Test Case Data esecuzione locale in contenuto comando di Creazione anagrafica in Hes")]
        public void FunctionalTest_0002_AddDeviceToHesExecutionTimestamp()
        {
            var tammMobileOutcome = TammMobileOutcome.Outcome(TestContext.Data.Settings.Dto).InstallationForEnelSecondGenerationDevice(SampleStorage.SampleORM.SampleCODMSE).Value.First();

            var content = new AddDeviceToHesElectricCommandContentExtendedV1();
            DateTime? erpInstallationDate = new DateTime(1980, 03, 03, 10, 18, 0);
            tammMobileOutcome.ExecutionTimestamp = new DateTime(1980, 03, 03, 9, 0, 0);

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpInstallationDate);

            Validate(content.WorkForceExecutionTimestamp, erpInstallationDate, true);

            content = new AddDeviceToHesElectricCommandContentExtendedV1();
            erpInstallationDate = null;

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpInstallationDate);

            Validate(content.WorkForceExecutionTimestamp, tammMobileOutcome.ExecutionTimestamp, true);

            content = new AddDeviceToHesElectricCommandContentExtendedV1();
            tammMobileOutcome.ExecutionTimestamp = null;

            DateTime dtNow = DateTime.Now;
            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpInstallationDate);

            Assert.True(content.WorkForceExecutionTimestamp.HasValue && content.WorkForceExecutionTimestamp.Value >= dtNow);

            content = new AddDeviceToHesElectricCommandContentExtendedV1();
            tammMobileOutcome.ExecutionTimestamp = null;
            erpInstallationDate = new DateTime(1980, 03, 03, 10, 18, 0);

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpInstallationDate);

            Validate(content.WorkForceExecutionTimestamp, erpInstallationDate, true);
        }

        [Fact(DisplayName = "0002 - Test Case Data esecuzione locale in contenuto comando di Rimozione anagrafica da Hes")]
        public void FunctionalTest_0002_RemoveDeviceFromHesExecutionTimestamp()
        {
            var tammMobileOutcome = TammMobileOutcome.Outcome(TestContext.Data.Settings.Dto).RemovalForEnelSecondGenerationDevice(SampleStorage.SampleORM.SampleCODMSE).Value.First();

            var content = new RemoveDeviceFromHesElectricCommandContentExtendedV1();
            DateTime? erpRemovalDate = new DateTime(1980, 03, 03, 10, 18, 0);
            tammMobileOutcome.ExecutionTimestamp = new DateTime(1980, 03, 03, 9, 0, 0);

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpRemovalDate);

            Validate(content.WorkForceExecutionTimestamp, erpRemovalDate, true);

            content = new RemoveDeviceFromHesElectricCommandContentExtendedV1();
            erpRemovalDate = null;

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpRemovalDate);

            Validate(content.WorkForceExecutionTimestamp, tammMobileOutcome.ExecutionTimestamp, true);

            content = new RemoveDeviceFromHesElectricCommandContentExtendedV1();
            tammMobileOutcome.ExecutionTimestamp = null;

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpRemovalDate);

            Validate(content.WorkForceExecutionTimestamp, DateTime.Today, true);

            content = new RemoveDeviceFromHesElectricCommandContentExtendedV1();
            tammMobileOutcome.ExecutionTimestamp = null;
            erpRemovalDate = new DateTime(1980, 03, 03, 10, 18, 0);

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpRemovalDate);

            Validate(content.WorkForceExecutionTimestamp, erpRemovalDate, true);
        }

        [Fact(DisplayName = "0002 - Test Case Creazione comando Creazione anagrafica in Hes e Rimozione anagrafica da Hes")]
        public async Task FunctionalTest_0002_TerranovaWorkForceMainSubstitutionWorkForceOrderAsync()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    WorkOrderRequestV1 request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionForSecondGenerationDeviceOfElectricService();

                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.ExternalCompanyCode = setupSinfo.IDNEX;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;
                    request.CreationStrategy = MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    string removedDeviceSerialNumber = request.DeviceSerialNumber;
                    DateTime removalErpExecutionTimestamp = new DateTime(2022, 03, 03, 11, 41, 0);
                    DateTime removalMobExecutionTimestamp = new DateTime(2022, 03, 03, 9, 0, 0);
                    string installedDeviceSerialNumber = "08T4E5J7414012802";
                    DateTime installationErpExecutionTimestamp = new DateTime(2022, 03, 03, 13, 0, 0);
                    DateTime installationMobExecutionTimestamp = new DateTime(2022, 03, 03, 12, 45, 0);

                    var installedMse = SampleORM.BuildSampleMSE(request.Service.Value, uow.Context, woSetup.Sinfo.IDN, installedDeviceSerialNumber);
                    SampleORM.CreateSampleMSE(uow, installedMse);

                    var insTammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto)
                    .InstallationForEnelSecondGenerationDevice(installedDeviceSerialNumber)
                    .Value;
                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).ExecutionTimestamp = installationMobExecutionTimestamp;

                    var remTammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto)
                    .RemovalForEnelSecondGenerationDevice(removedDeviceSerialNumber)
                    .Value;
                    remTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Removal).ExecutionTimestamp = removalMobExecutionTimestamp;

                    var tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                    tammMobileOutcome.AddRange(remTammMobileOutcome);
                    tammMobileOutcome.AddRange(insTammMobileOutcome);

                    var finalize = new WorkOrderFinalizeActionContentV1()
                    {
                        RemovedDeviceSerialNumber = removedDeviceSerialNumber,
                        DeviceRemovalDate = removalErpExecutionTimestamp,
                        InstalledDeviceSerialNumber = installedDeviceSerialNumber,
                        DeviceInstallationDate = installationErpExecutionTimestamp,
                        FinalizeDate = DateTime.Now,
                        EndDate = DateTime.Now,
                        Outcome = true,
                        Note = "Erp note",
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                    };

                    string rawFinalize = finalize.SerializeAsJson(uow.Context);
                    var finalizeRequest = new WorkOrderActionRequestV1()
                    {
                        Action = MdmWorkOrderActionKind.Finalize,
                        ErpCode = request.ErpCode,
                        Id = wo.Id,
                        RequestId = "IDFINALIZE",
                        Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                    };

                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.RemoveDeviceFromHes);
                    var cmdWoMseEnterMeterRemove = commands.First(x => x.Command.Code == MdmCommandCode.RemoveDeviceFromHes).Command;
                    var enqueueCmdWoMseEnterMeter = commands.First(y => y.Command.Id == cmdWoMseEnterMeterRemove.Id).Command;
                    var cmdContentEnterMeterRemove = enqueueCmdWoMseEnterMeter.Content.DeserializeJson<RemoveDeviceFromHesElectricCommandContentExtendedV1>(uow.Context);

                    Validate(cmdContentEnterMeterRemove.WorkForceExecutionTimestamp, finalize.DeviceRemovalDate, true);

                    var cmdWoMseEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoMseEnterMeter.Id, RawContent = "sentrawcontent", Ticket = enqueueCmdWoMseEnterMeter.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMseEnterMeterSentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    var cmdWoMsePendingEnterMeterRemove = cmdsWo.First(x => x.Code == MdmCommandCode.RemoveDeviceFromHes);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    cmdWoMsePendingEnterMeterRemove.Status = MdmCommandStatus.Completed;

                    repoCommands.Update(cmdWoMsePendingEnterMeterRemove);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);
                    var cmdWoMseEnterMeterInstall = commands.First(x => x.Command.Code == MdmCommandCode.AddDeviceToHes).Command;
                    enqueueCmdWoMseEnterMeter = commands.First(y => y.Command.Id == cmdWoMseEnterMeterInstall.Id).Command;
                    var cmdContentEnterMeterInstall = enqueueCmdWoMseEnterMeter.Content.DeserializeJson<AddDeviceToHesElectricCommandContentExtendedV1>(uow.Context);

                    Validate(cmdContentEnterMeterInstall.WorkForceExecutionTimestamp, finalize.DeviceInstallationDate, true);

                    inTransaction.Cancel = true;
                }).ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0006 - Test Case Processi Dettaglio errore - Test 1"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0006_FailureInfoForTerranovaDataReadingMassiveDataReadingRemoteWorkOrderWithFailedCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var requestContent = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    };

                    var request = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddDays(3),
                        ErpCode = MdmErpCode.TerranovaReadings,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CA1",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = DateTime.Today,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveExternalApi(request);

                    var mwoFilters = new MassiveWorkOrderV1Filters();

                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());
                    M_CAMKEY mcamKey = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey.IDN}' and kcam='{mcamKey.KCAM}'");
                    qb.Execute();

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    StringBuilder _sb = new StringBuilder();
                    string errorMessage = _sb.Append("Y".PadLeft(252, 'Y')).ToString();
                    string fstd = $"X|{errorMessage}";

                    qb.Append($"update M_PROCD set FST = 'K', FSTD='{fstd}'");
                    qb.Execute();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var wo = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1()).First();

                    AssertTrue(wo.FailureInfo.Code == MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed);
                    AssertTrue(wo.FailureInfo.Message == errorMessage);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0006 - Test Case Processi Dettaglio errore - Test 2"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0006_FailureInfoForTammMassiveDataReadingRemoteWorkOrderWithFailedCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var requestContent = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    };

                    var request = new WebMassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddDays(3),
                        ErpCode = MdmErpCode.Tamm,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CA1",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = DateTime.Today,
                        CompanyId = setupCompany.Id,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveWebApi(request);

                    var mwoFilters = new MassiveWorkOrderV1Filters();

                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());
                    M_CAMKEY mcamKey = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey.IDN}' and kcam='{mcamKey.KCAM}'");
                    qb.Execute();

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    StringBuilder _sb = new StringBuilder();
                    string errorMessage = _sb.Append("Y".PadLeft(252, 'Y')).ToString();
                    string fstd = $"X|{errorMessage}";

                    qb.Append($"update M_PROCD set FST = 'K', FSTD='{fstd}'");
                    qb.Execute();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var wo = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1()).First();

                    AssertTrue(wo.FailureInfo.Code == MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed);
                    AssertTrue(wo.FailureInfo.Message == errorMessage);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0006 - Test Case Processi Dettaglio errore - Test 3"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0006_FailureInfoForTerranovaDataReadingMassiveDataReadingWorkForceWorkOrderWithFailedCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var requestContent = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    };

                    var request = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddDays(3),
                        ErpCode = MdmErpCode.TerranovaReadings,
                        ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CA1",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = DateTime.Today,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveExternalApi(request);

                    var mwoFilters = new MassiveWorkOrderV1Filters();

                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());
                    M_CAMKEY mcamKey = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey.IDN}' and kcam='{mcamKey.KCAM}'");
                    qb.Execute();

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    StringBuilder _sb = new StringBuilder();
                    string errorMessage = _sb.Append("Y".PadLeft(252, 'Y')).ToString();
                    string fstd = $"X|{errorMessage}";

                    qb.Append($"update M_PROCD set FST = 'K', FSTD='{fstd}'");
                    qb.Execute();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var wo = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1()).First();

                    AssertTrue(wo.FailureInfo.Code == MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed);
                    AssertTrue(wo.FailureInfo.Message == errorMessage);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0006 - Test Case Processi Dettaglio errore - Test 4"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0006_FailureInfoForTerranovaDataReadingMassiveDataReadingRemoteExpiredWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var requestContent = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    };

                    var request = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddDays(3),
                        ErpCode = MdmErpCode.TerranovaReadings,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CA1",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = DateTime.Today,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveExternalApi(request);

                    var mwoFilters = new MassiveWorkOrderV1Filters();

                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());
                    M_CAMKEY mcamKey = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey.IDN}' and kcam='{mcamKey.KCAM}'");
                    qb.Execute();

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    StringBuilder _sb = new StringBuilder();
                    string errorMessage = _sb.Append("Y".PadLeft(252, 'Y')).ToString();
                    string fstd = $"X|{errorMessage}";

                    qb.Append($"update M_PROC set DTE = @DTE, FSTD='{fstd}'");
                    qb.AddParam("DTE", DateTime.Now.AddDays(-30).GetDbValue(StringDateMode.yyyyMMddHHmmss));
                    qb.Execute();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var wo = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1()).First();

                    AssertTrue(wo.FailureInfo.Code == MdmWorkOrderErrorCode.Expired);
                    AssertTrue(wo.FailureInfo.Message == errorMessage);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0006 - Test Case Processi Dettaglio errore - Test 5"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0006_FailureInfoForTerranovaDataReadingMassiveDataReadingWorkForceExpiredWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var requestContent = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    };

                    var request = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddDays(3),
                        ErpCode = MdmErpCode.TerranovaReadings,
                        ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CA1",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = DateTime.Today,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveExternalApi(request);

                    var mwoFilters = new MassiveWorkOrderV1Filters();

                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());
                    M_CAMKEY mcamKey = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey.IDN}' and kcam='{mcamKey.KCAM}'");
                    qb.Execute();

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    StringBuilder _sb = new StringBuilder();
                    string errorMessage = _sb.Append("Y".PadLeft(252, 'Y')).ToString();
                    string fstd = $"X|{errorMessage}";

                    qb.Append($"update M_PROC set DTE = @DTE, FSTD='{fstd}'");
                    qb.AddParam("DTE", DateTime.Now.AddDays(-100).GetDbValue(StringDateMode.yyyyMMddHHmmss));
                    qb.Execute();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var wo = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1()).First();

                    AssertTrue(wo.FailureInfo.Code == MdmWorkOrderErrorCode.Expired);
                    AssertTrue(wo.FailureInfo.Message == errorMessage);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0006 - Test Case Processi Dettaglio errore - Test 6"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0006_FailureInfoForTammMassiveSupplyACtivationRemoteExpiredWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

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

                    var request = new WebMassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.SupplyActivation,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddDays(3),
                        ErpCode = MdmErpCode.Tamm,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CA1",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = DateTime.Today,
                        CompanyId = setupCompany.Id,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveWebApi(request);

                    var mwoFilters = new MassiveWorkOrderV1Filters();

                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());
                    M_CAMKEY mcamKey = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey.IDN}' and kcam='{mcamKey.KCAM}'");
                    qb.Execute();

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    StringBuilder _sb = new StringBuilder();
                    string errorMessage = _sb.Append("Y".PadLeft(252, 'Y')).ToString();
                    string fstd = $"X|{errorMessage}";

                    qb.Append($"update M_PROC set DTE = @DTE, FSTD='{fstd}'");
                    qb.AddParam("DTE", DateTime.Now.AddDays(-1).GetDbValue(StringDateMode.yyyyMMddHHmmss));
                    qb.Execute();

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var wo = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1()).First();

                    AssertTrue(wo.FailureInfo.Code == MdmWorkOrderErrorCode.Expired);
                    AssertTrue(wo.FailureInfo.Message == errorMessage);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0014 - Test case Creazione Processo di tipo Configurazione finestra di chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0014_TammOutboundCallingSlotsConfigurationWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_CMD", "M_PROCLOG", "M_IUTD", "M_PLG", "M_PLGMSE", "M_MSEEX");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", "123456789", setupMmuDmon, setupDmof, setupPlugin, null, null, "ACTARIS");

                    SINFO setupSinfo = woSetup.Sinfo;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;
                    var setupUTE = woSetup.Ute;
                    var setupDevice = woSetup.Device;

                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.Tamm;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    var content = new WorkOrderOutboundCallingSlotsConfigurationElectricContentV1()
                    {
                        StartTime = 10,
                        EndTime = 12,
                        AttemptCallWindow = 1,
                        InterruptWindow = 0,
                    };
                    WebWorkOrderRequestV1 request = WorkOrders
                                    .WebRequest(MdmServiceKind.Electric, woSetup.SupplyPoint.Id, woSetup.SupplyPoint.Code, woSetup.Device.Id, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .OutboundCallingSlotsConfigurationForElectricService(content);

                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.CompanyId = setupCompany.Id;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;
                    request.CreationStrategy = MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForWebApi(request, true);
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    var createdWo = result.Data;
                    var woFilters = new WorkOrderV1Filters { Id = new TrnStringFilter(createdWo.Id) };

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        var inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());
                        AssertTrue(inProgressWo.Count() == 1);
                        return inProgressWo.First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    //Creazione comando
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                                    .ConfigureAwait(false);


                    wo = loadWorkOrder();

                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    //Verifica nessun cambiamento
                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1()).First();

                    string expectedTrnHesCommandCode = "OUTBOUNDWINDOW";
                    string expectedTrnHesCommandValue = $"{content.StartTime};{content.EndTime};{content.AttemptCallWindow};{content.InterruptWindow}";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.OutboundCallingSlotsConfiguration);
                    AssertTrue(sentCommands.Count() == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == setupDevice.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == cmdWo.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_PROCD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    CommandV1HesResolver.SetRepository(MdmHesPluginKind.Terranova,
                    (InternalHesPluginMainInfoV1 plugin, ITrnUnitOfWork uow) =>
                    {
                        var channelISacService = new Mock<HesTerranova.ISACService>();

                        channelISacService.Setup(tt => tt.ConfiguraPdrMultipli(It.IsAny<ConfiguraPdrMultipliRequest>())).Returns((HesTerranova.ConfiguraPdrMultipliRequest request) =>
                        {
                            HesTerranova.ConfiguraPdrMultipliResponse response = new ConfiguraPdrMultipliResponse();

                            List<HesTerranova.CommandRequestResult> tmp = new List<CommandRequestResult>();
                            foreach (var item in request.requests)
                            {
                                tmp.Add(new CommandRequestResult() { TKT = item.requestedTicket, error_code = 0 });
                            }

                            response.ConfiguraPdrMultipliResult = tmp.ToArray();
                            return response;
                        });

                        var mockHesTerranovaRepo = MockUtils.CreateCommandV1HesTerranovaRepositoryMock(plugin, uow, channelISacService);
                        return mockHesTerranovaRepo.Object;
                    });

                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    cmdWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1()).First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.Received);
                    AssertTrue(cmdWo.OutcomeDate.HasValue);
                    AssertTrue(cmdWo.OutcomeContent.Source == MdmCommandOutcomeSource.TammHesResponse);
                    var tammHesResponse = cmdWo.OutcomeContent.Raw.DeserializeJson<TammHesCommandResponseV1>(uow.Context);
                    AssertTrue(tammHesResponse.Ticket == cmdWo.HesTicket);
                    AssertTrue(tammHesResponse.ErrorCode == 0);
                    AssertTrue(tammHesResponse.ExecutionDate.HasValue);

                    var cmdParameter = cmdWo.RequestContent.Raw.DeserializeJson<CommandRequestParameter>(uow.Context);
                    AssertTrue(cmdParameter.idtlt == setupDevice.RemoteReadingId);
                    AssertTrue(cmdParameter.requestedTicket == cmdWo.HesTicket.Value);
                    AssertTrue(cmdParameter.parametro.Nome == expectedTrnHesCommandCode);
                    AssertTrue(cmdParameter.parametro.Valore == expectedTrnHesCommandValue);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);
                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);

                    cmdWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1()).First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);

                    var current = M_IUTDDB.LoadCurrent(setupUTE.IDN, setupUTE.KUT, MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration, uow);
                    var data = SupplyPointRawDataV1MappingHelper.ExtractOutboundCallingSlotsConfigurationFromRawInfo(current.VAL, uow.Context);
                    AssertObjectsEqual(data, content);
                    AssertTrue(current.TSRC == MdmDataSourceKind.Assumed);
                    AssertTrue(current.RSRC == MdmExternalDataSource.Hes);
                    AssertTrue(current.CODE == MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration);

                    inTransaction.Cancel = true;
                }).ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0015 - Test case Creazione Campagna di tipo Configurazione finestra di chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0015_TammOutboundCallingSlotsConfigurationMassiveWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_CMD", "M_PROCLOG", "M_IUTD", "M_PLG", "M_PLGMSE", "M_MSEEX");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var notExistingSerialNumber = "XXXXX";
                    var notExistingSupplyPointCode = "YYYYYY ";

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "123456", "123456789", setupMmuDmon, setupDmof, setupPlugin, null, null, "ACTARIS");

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;
                    var setupUTE1 = woSetup1.Ute;
                    var setupDevice1 = woSetup1.Device;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "7891011", "10111213", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg, "CEWE");

                    var setupUTE2 = woSetup2.Ute;
                    var setupDevice2 = woSetup2.Device;

                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.Tamm;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId = "CA1";

                    var requestContent = new WorkOrderOutboundCallingSlotsConfigurationElectricContentV1()
                    {
                        StartTime = 10,
                        EndTime = 12,
                        AttemptCallWindow = 1,
                        InterruptWindow = 1,
                    };

                    var request = new WebMassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.OutboundCallingSlotsConfiguration,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        CompanyId = setupCompany.Id,
                        ExternalId = requestExternalId,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                    new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                    new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code},
                    new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = notExistingSerialNumber, SupplyPointCode = notExistingSupplyPointCode},
                }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveWebApi(request);
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result.Info.Count == request.WorkOrderRequests.Count());
                    AssertTrue(result.Data.Count(x => x.Status == TrnDataOutcomeStatus.Success) == request.WorkOrderRequests.Count());
                    AssertTrue(result.Data.Count(x => x.Id == request.WorkOrderRequests[0].RequestId) == 1);
                    AssertTrue(result.Data.Count(x => x.Id == request.WorkOrderRequests[1].RequestId) == 1);

                    var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    //Forza l'orario di creazione della campagna per attivare le statistiche
                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId).First().Id, uow.Encryptor);
                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}'");
                    int affectedRowsCount = qb.Execute();

                    int totWo = request.WorkOrderRequests.Count();
                    AssertTrue(affectedRowsCount == totWo);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId).Count() == 1);

                    var mwo = inProgressMWo.Where(x => x.ExternalId == requestExternalId).First();

                    AssertTrue(mwo.SupplyPointsInvolvedCounter == totWo);
                    AssertTrue(mwo.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var mse1 = woSetup1.Mse;
                    var mse2 = woSetup2.Mse;

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo = inProgressMWo.First(x => x.ExternalId == requestExternalId);

                    var mwoItems = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo.SupplyPointsInvolvedCounter == totWo);
                    AssertTrue(mwo.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo - 1);
                    AssertTrue(mwo.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    var woMse1 = mwoItems.First(x => x.DeviceSerialNumber == mse1.CODMSE);
                    var woMse2 = mwoItems.First(x => x.DeviceSerialNumber == mse2.CODMSE);
                    var woMseNotExisting = mwoItems.First(x => x.DeviceSerialNumber == notExistingSerialNumber);

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMseNotExisting.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMseNotExisting.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMseNotExisting.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMseNotExisting.Status == MdmWorkOrderStatus.Failed);

                    var cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Code == MdmCommandCode.OutboundCallingSlotsConfiguration && cmdsWoMse1.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Code == MdmCommandCode.OutboundCallingSlotsConfiguration && cmdsWoMse2.First().Status == MdmCommandStatus.New);

                    var cmdsWoMseNotExisting = repoCommands.SearchForWorkOrder(woMseNotExisting.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMseNotExisting.IsNullOrEmpty());

                    var cmdWoMse1 = cmdsWoMse1.First();
                    var cmdWoMse2 = cmdsWoMse2.First();

                    string expectedTrnHesCommandCode = "OUTBOUNDWINDOW";
                    string expectedTrnHesCommandValue = $"{requestContent.StartTime};{requestContent.EndTime};{requestContent.AttemptCallWindow};{requestContent.InterruptWindow}";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.OutboundCallingSlotsConfiguration);
                    AssertTrue(sentCommands.Count() == 2);

                    var configuraPdrMse1 = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First(x => x.Command.DeviceSerialNumber == cmdWoMse1.DeviceSerialNumber).Command, uow.Context);
                    AssertTrue(configuraPdrMse1.idtlt == setupDevice1.RemoteReadingId);
                    AssertTrue(configuraPdrMse1.requestedTicket.Value == cmdWoMse1.HesTicket.Value);
                    AssertTrue(configuraPdrMse1.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdrMse1.param.Valore == expectedTrnHesCommandValue);

                    var configuraPdrMse2 = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First(x => x.Command.DeviceSerialNumber == cmdWoMse2.DeviceSerialNumber).Command, uow.Context);
                    AssertTrue(configuraPdrMse2.idtlt == setupDevice2.RemoteReadingId);
                    AssertTrue(configuraPdrMse2.requestedTicket.Value == cmdWoMse2.HesTicket.Value);
                    AssertTrue(configuraPdrMse2.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdrMse2.param.Valore == expectedTrnHesCommandValue);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_PROCD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    CommandV1HesResolver.SetRepository(MdmHesPluginKind.Terranova,
                    (InternalHesPluginMainInfoV1 plugin, ITrnUnitOfWork uow) =>
                    {
                        var channelISacService = new Mock<HesTerranova.ISACService>();

                        channelISacService.Setup(tt => tt.ConfiguraPdrMultipli(It.IsAny<ConfiguraPdrMultipliRequest>())).Returns((HesTerranova.ConfiguraPdrMultipliRequest request) =>
                        {
                            HesTerranova.ConfiguraPdrMultipliResponse response = new ConfiguraPdrMultipliResponse();

                            List<HesTerranova.CommandRequestResult> tmp = new List<CommandRequestResult>();
                            foreach (var item in request.requests)
                            {
                                tmp.Add(new CommandRequestResult() { TKT = item.requestedTicket, error_code = 0 });
                            }

                            response.ConfiguraPdrMultipliResult = tmp.ToArray();
                            return response;
                        });

                        var mockHesTerranovaRepo = MockUtils.CreateCommandV1HesTerranovaRepositoryMock(plugin, uow, channelISacService);
                        return mockHesTerranovaRepo.Object;
                    });

                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    cmdWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1()).First();
                    AssertTrue(cmdWoMse1.Status == MdmCommandStatus.Received);
                    AssertTrue(cmdWoMse1.OutcomeDate.HasValue);
                    AssertTrue(cmdWoMse1.OutcomeContent.Source == MdmCommandOutcomeSource.TammHesResponse);
                    var tammHesResponseMse1 = cmdWoMse1.OutcomeContent.Raw.DeserializeJson<TammHesCommandResponseV1>(uow.Context);
                    AssertTrue(tammHesResponseMse1.Ticket == cmdWoMse1.HesTicket);
                    AssertTrue(tammHesResponseMse1.ErrorCode == 0);
                    AssertTrue(tammHesResponseMse1.ExecutionDate.HasValue);

                    var cmdParameterMse1 = cmdWoMse1.RequestContent.Raw.DeserializeJson<CommandRequestParameter>(uow.Context);
                    AssertTrue(cmdParameterMse1.idtlt == woSetup1.Device.RemoteReadingId);
                    AssertTrue(cmdParameterMse1.requestedTicket == cmdWoMse1.HesTicket.Value);
                    AssertTrue(cmdParameterMse1.parametro.Nome == expectedTrnHesCommandCode);
                    AssertTrue(cmdParameterMse1.parametro.Valore == expectedTrnHesCommandValue);

                    cmdWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1()).First();
                    AssertTrue(cmdWoMse2.Status == MdmCommandStatus.Received);
                    AssertTrue(cmdWoMse2.OutcomeDate.HasValue);
                    AssertTrue(cmdWoMse2.OutcomeContent.Source == MdmCommandOutcomeSource.TammHesResponse);
                    var tammHesResponseMse2 = cmdWoMse2.OutcomeContent.Raw.DeserializeJson<TammHesCommandResponseV1>(uow.Context);
                    AssertTrue(tammHesResponseMse2.Ticket == cmdWoMse2.HesTicket);
                    AssertTrue(tammHesResponseMse2.ErrorCode == 0);
                    AssertTrue(tammHesResponseMse2.ExecutionDate.HasValue);

                    var cmdParameterMse2 = cmdWoMse2.RequestContent.Raw.DeserializeJson<CommandRequestParameter>(uow.Context);
                    AssertTrue(cmdParameterMse2.idtlt == woSetup2.Device.RemoteReadingId);
                    AssertTrue(cmdParameterMse2.requestedTicket == cmdWoMse2.HesTicket.Value);
                    AssertTrue(cmdParameterMse2.parametro.Nome == expectedTrnHesCommandCode);
                    AssertTrue(cmdParameterMse2.parametro.Valore == expectedTrnHesCommandValue);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo = inProgressMWo.Where(x => x.ExternalId == requestExternalId).First();

                    mwoItems = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo.SupplyPointsInvolvedCounter == totWo);
                    AssertTrue(mwo.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo.InProgressWorkOrdersInExecutionMacroPhaseCounter == 2);
                    AssertTrue(mwo.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo - 1);
                    AssertTrue(mwo.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    woMse1 = mwoItems.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwoItems.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwo = inProgressMWo.Where(x => x.ExternalId == requestExternalId).First();

                    mwoItems = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwoItems.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwoItems.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Received);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Received);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse1 != null && cmdsWoMse1.Count == 1 && cmdsWoMse1.First().Status == MdmCommandStatus.Completed);

                    cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse2 != null && cmdsWoMse2.Count == 1 && cmdsWoMse2.First().Status == MdmCommandStatus.Completed);

                    cmdWoMse1 = cmdsWoMse1.First();
                    cmdWoMse2 = cmdsWoMse2.First();

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwoItems = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwoItems.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwoItems.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    mwoItems = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo.Id) }, new TrnSearchSettingsV1());

                    woMse1 = mwoItems.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwoItems.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.Completed);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.Completed);

                    AssertTrue(woMseNotExisting.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMseNotExisting.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMseNotExisting.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMseNotExisting.Status == MdmWorkOrderStatus.Failed);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    mwoFilters.Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Count == 1 && inProgressMWo[0].Status == MdmMassiveWorkOrderStatus.Finished);

                    mwo = inProgressMWo.First();

                    AssertTrue(mwo.SupplyPointsInvolvedCounter == totWo);
                    AssertTrue(mwo.CompletedWorkOrdersCounter == 2);
                    AssertTrue(mwo.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo - 1);
                    AssertTrue(mwo.CompletedWorkOrdersInExecutionMacroPhaseCounter == totWo - 1);
                    AssertTrue(mwo.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo.EndedWorkOrdersCounter == totWo);
                    AssertTrue(mwo.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo.FailedWorkOrdersInRequestMacroPhaseCounter == 1);


                    var currentMiutd1 = M_IUTDDB.LoadCurrent(setupUTE1.IDN, setupUTE1.KUT, MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration, uow);
                    var dataUte1 = SupplyPointRawDataV1MappingHelper.ExtractOutboundCallingSlotsConfigurationFromRawInfo(currentMiutd1.VAL, uow.Context);
                    AssertObjectsEqual(dataUte1, requestContent);
                    AssertTrue(currentMiutd1.TSRC == MdmDataSourceKind.Assumed);
                    AssertTrue(currentMiutd1.RSRC == MdmExternalDataSource.Hes);
                    AssertTrue(currentMiutd1.CODE == MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration);

                    var currentMiutd2 = M_IUTDDB.LoadCurrent(setupUTE2.IDN, setupUTE2.KUT, MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration, uow);
                    var dataUte2 = SupplyPointRawDataV1MappingHelper.ExtractOutboundCallingSlotsConfigurationFromRawInfo(currentMiutd2.VAL, uow.Context);
                    AssertObjectsEqual(dataUte2, requestContent);
                    AssertTrue(currentMiutd2.TSRC == MdmDataSourceKind.Assumed);
                    AssertTrue(currentMiutd2.RSRC == MdmExternalDataSource.Hes);
                    AssertTrue(currentMiutd2.CODE == MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration);

                    var service = CreateMockWorkOrderService(uow, () => DateTime.Now);

                    await service.NotifyOutcomeToRetiEnergiaAsync(1000, 10, cancellationToken).ConfigureAwait(false);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }
        private WorkOrderV1Service CreateMockWorkOrderService(IMdmUnitOfWork uow, Func<DateTime> testDate)
        {

            var repoWorkOrder = new WorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var repoMassiveWorkOrder = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoReadingRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
            var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
            var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
            var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock(); // new TerranovaReadingsV1WebApiClient();
            var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
            var repoWorkOrderLog = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
            var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
            var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
            var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
            var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

            var mock = new Mock<WorkOrderV1Service>(repoWorkOrder, repoWorkOrderLog, repoCommands, repoMassiveWorkOrder, repoReadingRawData, repoReading, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml) { CallBase = true };

            mock.Protected().Setup<DateTime>("GetDatetimeNow").Returns(() => testDate());
            var service = mock.Object;

            service.UnitOfWork = uow;

            return service;
        }
        [Fact(DisplayName = "0028 - Test Case Creazione installMeterRequest Enel a seguito di posa misuratore - Test case 1")]
        public async Task FunctionalTest_0028_ThreePhaseEnelInstallMeterRequestAsync_Case1Async()
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string supplyPointCode = "IT017E90000001";
                    string deviceSerialNumber = "08T9M5C2416604029";

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, deviceSerialNumber, supplyPointCode, setupMmuDmon, setupDmof, setupPlugin, null, null, "ENEL_1G_GISS");

                    woSetup.Mplg.EFEAT = "EnterGisDataInput,EMET_REQ_13";
                    M_PLGDB.Update(woSetup.Mplg, uow);

                    SINFO setupSinfo = woSetup.Sinfo;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    WorkOrderRequestV1 request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .InstallationForSecondGenerationDeviceOfElectricService();

                    var content = request.Content.Raw.DeserializeJson<WorkOrderInstallationElectricContentV1>(uow.Context);
                    content.NetworkConnectionKind = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged;
                    request.Content.Raw = content.SerializeAsJson(uow.Context);

                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.ExternalCompanyCode = setupSinfo.IDNEX;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    var tmwo = wo.WorkForceData.SafeDecode(uow.Context);

                    AssertTrue(tmwo.AdditionalExecutionData.ProgrammingParameters.NetworkConnectionKind == content.NetworkConnectionKind);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    string installedDeviceSerialNumber = deviceSerialNumber;
                    DateTime installationErpExecutionTimestamp = new DateTime(2022, 11, 17, 13, 0, 0);
                    DateTime installationMobExecutionTimestamp = new DateTime(2022, 11, 17, 12, 45, 0);
                    var mobileNetworkVoltageKind = MdmNetworkVoltageKind.ThreePhase230VWithNeutralNetwork;

                    var insTammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto)
                    .InstallationForEnelSecondGenerationDevice(installedDeviceSerialNumber)
                    .Value;

                    var tmpp = new TammMobileActivityProgrammingParametersV1();
                    tmpp.NetworkConnectionKind = content.NetworkConnectionKind;

                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).DeviceData.Parameters.NetworkVoltageKind = mobileNetworkVoltageKind;
                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).ProgrammingParameters = tmpp;
                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).ExecutionTimestamp = installationMobExecutionTimestamp;

                    var tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                    tammMobileOutcome.AddRange(insTammMobileOutcome);

                    var finalize = new WorkOrderFinalizeActionContentV1()
                    {
                        InstalledDeviceSerialNumber = installedDeviceSerialNumber,
                        DeviceInstallationDate = installationErpExecutionTimestamp,
                        FinalizeDate = DateTime.Now,
                        EndDate = DateTime.Now,
                        Outcome = true,
                        Note = "Erp note",
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                    };

                    string rawFinalize = finalize.SerializeAsJson(uow.Context);
                    var finalizeRequest = new WorkOrderActionRequestV1()
                    {
                        Action = MdmWorkOrderActionKind.Finalize,
                        ErpCode = request.ErpCode,
                        Id = wo.Id,
                        RequestId = "IDFINALIZE",
                        Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                    };

                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    //Obsolete scheduler
                    var command = serviceWo.EnqueueForHes()?.First(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);
                    var cmdContentEnterMeterInstall = command.Command.Content.DeserializeJson<AddDeviceToHesElectricCommandContentExtendedV1>(uow.Context);

                    string expectedInstallationTypeParameter = "installationType=\"3Q\"";

                    AssertTrue(cmdContentEnterMeterInstall.NetworkConnectionKind == content.NetworkConnectionKind);
                    AssertTrue(cmdContentEnterMeterInstall.NetworkVoltageKind == mobileNetworkVoltageKind);

                    Assert.Contains(expectedInstallationTypeParameter, command.EnqueuingResponse.HesQueueMessage.Value);

                    //new strategy from db
                    int enqueued = uowQueues.PopulateSendQueueFromDb(1000);

                    var enterMeterCmds = sendQueue.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);
                    AssertTrue(enterMeterCmds.Count() == 1);

                    Assert.Contains(expectedInstallationTypeParameter, enterMeterCmds.First().EnqueuingResponse.HesQueueMessage.Value);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact(DisplayName = "0028 - Test Case Creazione installMeterRequest Enel a seguito di posa misuratore - Test case 2")]
        public async Task FunctionalTest_0028_ThreePhaseEnelInstallMeterRequestAsync_Case2Async()
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string supplyPointCode = "IT017E90000001";
                    string deviceSerialNumber = "08T9M5C2416604029";

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, deviceSerialNumber, supplyPointCode, setupMmuDmon, setupDmof, setupPlugin, null, null, "ENEL_1G_GISS");

                    woSetup.Mplg.EFEAT = "EnterGisDataInput,EMET_REQ_13";
                    M_PLGDB.Update(woSetup.Mplg, uow);

                    SINFO setupSinfo = woSetup.Sinfo;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    WorkOrderRequestV1 request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .InstallationForSecondGenerationDeviceOfElectricService();

                    var content = request.Content.Raw.DeserializeJson<WorkOrderInstallationElectricContentV1>(uow.Context);
                    content.NetworkConnectionKind = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged;
                    request.Content.Raw = content.SerializeAsJson(uow.Context);

                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.ExternalCompanyCode = setupSinfo.IDNEX;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    var tmwo = wo.WorkForceData.SafeDecode(uow.Context);

                    AssertTrue(tmwo.AdditionalExecutionData.ProgrammingParameters.NetworkConnectionKind == content.NetworkConnectionKind);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    string installedDeviceSerialNumber = deviceSerialNumber;
                    DateTime installationErpExecutionTimestamp = new DateTime(2022, 11, 17, 13, 0, 0);
                    DateTime installationMobExecutionTimestamp = new DateTime(2022, 11, 17, 12, 45, 0);

                    var insTammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto)
                    .InstallationForEnelSecondGenerationDevice(installedDeviceSerialNumber)
                    .Value;

                    var tmpp = new TammMobileActivityProgrammingParametersV1();
                    tmpp.NetworkConnectionKind = content.NetworkConnectionKind;

                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).DeviceData.Parameters.NetworkVoltageKind = null;
                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).ProgrammingParameters = tmpp;
                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).ExecutionTimestamp = installationMobExecutionTimestamp;

                    var tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                    tammMobileOutcome.AddRange(insTammMobileOutcome);

                    var finalize = new WorkOrderFinalizeActionContentV1()
                    {
                        InstalledDeviceSerialNumber = installedDeviceSerialNumber,
                        DeviceInstallationDate = installationErpExecutionTimestamp,
                        FinalizeDate = DateTime.Now,
                        EndDate = DateTime.Now,
                        Outcome = true,
                        Note = "Erp note",
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                    };

                    string rawFinalize = finalize.SerializeAsJson(uow.Context);
                    var finalizeRequest = new WorkOrderActionRequestV1()
                    {
                        Action = MdmWorkOrderActionKind.Finalize,
                        ErpCode = request.ErpCode,
                        Id = wo.Id,
                        RequestId = "IDFINALIZE",
                        Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                    };

                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    //Obsolete scheduler
                    var command = serviceWo.EnqueueForHes()?.First(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);
                    var cmdContentEnterMeterInstall = command.Command.Content.DeserializeJson<AddDeviceToHesElectricCommandContentExtendedV1>(uow.Context);

                    string expectedInstallationTypeParameter = "installationType=\"3C\"";

                    AssertTrue(cmdContentEnterMeterInstall.NetworkConnectionKind == content.NetworkConnectionKind);
                    AssertTrue(cmdContentEnterMeterInstall.NetworkVoltageKind == null);

                    Assert.Contains(expectedInstallationTypeParameter, command.EnqueuingResponse.HesQueueMessage.Value);

                    //new strategy from db
                    int enqueued = uowQueues.PopulateSendQueueFromDb(1000);

                    var enterMeterCmds = sendQueue.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);
                    AssertTrue(enterMeterCmds.Count() == 1);

                    Assert.Contains(expectedInstallationTypeParameter, enterMeterCmds.First().EnqueuingResponse.HesQueueMessage.Value);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact(DisplayName = "0028 - Test Case Creazione installMeterRequest Enel a seguito di posa misuratore - Test case 3")]
        public async Task FunctionalTest_0028_ThreePhaseEnelInstallMeterRequestAsync_Case3Async()
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    string supplyPointCode = "IT017E90000001";
                    string deviceSerialNumber = "08T9M5A2416604029";

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, deviceSerialNumber, supplyPointCode, setupMmuDmon, setupDmof, setupPlugin, null, null, "ENEL_1G_GISM");

                    woSetup.Mplg.EFEAT = "EnterGisDataInput,EMET_REQ_13";
                    M_PLGDB.Update(woSetup.Mplg, uow);

                    SINFO setupSinfo = woSetup.Sinfo;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    WorkOrderRequestV1 request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .InstallationForSecondGenerationDeviceOfElectricService();

                    var content = request.Content.Raw.DeserializeJson<WorkOrderInstallationElectricContentV1>(uow.Context);
                    content.NetworkConnectionKind = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged;
                    request.Content.Raw = content.SerializeAsJson(uow.Context);

                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.ExternalCompanyCode = setupSinfo.IDNEX;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    var tmwo = wo.WorkForceData.SafeDecode(uow.Context);

                    AssertTrue(tmwo.AdditionalExecutionData.ProgrammingParameters.NetworkConnectionKind == content.NetworkConnectionKind);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    string installedDeviceSerialNumber = deviceSerialNumber;
                    DateTime installationErpExecutionTimestamp = new DateTime(2022, 11, 17, 13, 0, 0);
                    DateTime installationMobExecutionTimestamp = new DateTime(2022, 11, 17, 12, 45, 0);

                    var insTammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto)
                    .InstallationForEnelSecondGenerationDevice(installedDeviceSerialNumber)
                    .Value;

                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).DeviceData.Parameters.NetworkVoltageKind = null;
                    insTammMobileOutcome.First(x => x.ActivityCode == MdmCommandCode.Installation).ExecutionTimestamp = installationMobExecutionTimestamp;

                    var tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                    tammMobileOutcome.AddRange(insTammMobileOutcome);

                    var finalize = new WorkOrderFinalizeActionContentV1()
                    {
                        InstalledDeviceSerialNumber = installedDeviceSerialNumber,
                        DeviceInstallationDate = installationErpExecutionTimestamp,
                        FinalizeDate = DateTime.Now,
                        EndDate = DateTime.Now,
                        Outcome = true,
                        Note = "Erp note",
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                    };

                    string rawFinalize = finalize.SerializeAsJson(uow.Context);
                    var finalizeRequest = new WorkOrderActionRequestV1()
                    {
                        Action = MdmWorkOrderActionKind.Finalize,
                        ErpCode = request.ErpCode,
                        Id = wo.Id,
                        RequestId = "IDFINALIZE",
                        Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                    };

                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    await serviceWo.WorkFlowManagerAsync(0, 0, CancellationToken.None).ConfigureAwait(false);

                    //Obsolete scheduler
                    var command = serviceWo.EnqueueForHes()?.First(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);
                    var cmdContentEnterMeterInstall = command.Command.Content.DeserializeJson<AddDeviceToHesElectricCommandContentExtendedV1>(uow.Context);

                    string installationTypeParameter = "installationType";

                    AssertTrue(cmdContentEnterMeterInstall.NetworkConnectionKind == content.NetworkConnectionKind);
                    AssertTrue(cmdContentEnterMeterInstall.NetworkVoltageKind == null);

                    Assert.DoesNotContain(installationTypeParameter, command.EnqueuingResponse.HesQueueMessage.Value);

                    //new strategy from db
                    int enqueued = uowQueues.PopulateSendQueueFromDb(1000);

                    var enterMeterCmds = sendQueue.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);
                    AssertTrue(enterMeterCmds.Count() == 1);

                    Assert.DoesNotContain(installationTypeParameter, enterMeterCmds.First().EnqueuingResponse.HesQueueMessage.Value);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0035 - Test case duplicazione RRO remote MDMM - Test 1"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0035_MDMMRemoteDataReadingWorkOrdersDuplication_Case1Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "00001", "12345", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "00002", "678910", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup3 = new WorkOrderEnvironmentSetup();
                    woSetup3.Create(uow, setupService, setupIdn, setupIdnex, "00003", "111213", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);

                    var woSetup4 = new WorkOrderEnvironmentSetup();
                    woSetup4.Create(uow, setupService, setupIdn, setupIdnex, "00004", "141516", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg);


                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var requestContent = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    };

                    var request = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddDays(3),
                        ErpCode = MdmErpCode.TerranovaReadings,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CAM01",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = DateTime.Today,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveExternalApi(request);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    request.WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                     new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.3", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                     new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.4", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                     new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.5", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code },
                     new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.6", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code },
                     new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.7", DeviceSerialNumber = woSetup3.Device.SerialNumber, SupplyPointCode = woSetup3.SupplyPoint.Code },}).ToList();


                    result = serviceWo.EnqueueForMassiveExternalApi(request);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);


                    request.ExternalId = "CAM02";
                    request.WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                      new WorkOrderRequestMainInfoV1 { RequestId = "REQ2.1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                      new WorkOrderRequestMainInfoV1 { RequestId = "REQ2.2", DeviceSerialNumber = woSetup4.Device.SerialNumber, SupplyPointCode = woSetup4.SupplyPoint.Code },}).ToList();


                    result = serviceWo.EnqueueForMassiveExternalApi(request);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var woItems = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1());

                    var woreq11 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.1");
                    var woreq12 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.2");
                    var woreq13 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.3");
                    var woreq14 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.4");
                    var woreq15 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.5");
                    var woreq16 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.6");
                    var woreq17 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.7");
                    var woreq21 = woItems.FirstOrDefault(x => x.RequestId == "REQ2.1");
                    var woreq22 = woItems.FirstOrDefault(x => x.RequestId == "REQ2.2");

                    AssertTrue(woreq11.Status == MdmWorkOrderStatus.InProgress);
                    AssertTrue(woreq11.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woreq11.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq11.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    AssertTrue(woreq12.Status == MdmWorkOrderStatus.InProgress);
                    AssertTrue(woreq12.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woreq12.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq12.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    AssertTrue(woreq13.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woreq13.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woreq13.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woreq13.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq13.FailureInfo.Code == MdmWorkOrderErrorCode.DuplicateWorkOrder);

                    AssertTrue(woreq14.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woreq14.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woreq14.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woreq14.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq14.FailureInfo.Code == MdmWorkOrderErrorCode.DuplicateWorkOrder);

                    AssertTrue(woreq15.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woreq15.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woreq15.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woreq15.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq15.FailureInfo.Code == MdmWorkOrderErrorCode.DuplicateWorkOrder);

                    AssertTrue(woreq16.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woreq16.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woreq16.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woreq16.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq16.FailureInfo.Code == MdmWorkOrderErrorCode.DuplicateWorkOrder);

                    AssertTrue(woreq17.Status == MdmWorkOrderStatus.InProgress);
                    AssertTrue(woreq17.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woreq17.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq17.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    AssertTrue(woreq21.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woreq21.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woreq21.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woreq21.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq21.FailureInfo.Code == MdmWorkOrderErrorCode.DuplicateWorkOrder);

                    AssertTrue(woreq22.Status == MdmWorkOrderStatus.InProgress);
                    AssertTrue(woreq22.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woreq22.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq22.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var woreq13Res = serviceWo.GetReadingsData(woreq13, requestContent);
                    var woreq14Res = serviceWo.GetReadingsData(woreq13, requestContent);
                    var woreq15Res = serviceWo.GetReadingsData(woreq13, requestContent);
                    var woreq16Res = serviceWo.GetReadingsData(woreq13, requestContent);
                    var woreq21Res = serviceWo.GetReadingsData(woreq13, requestContent);

                    Action<WorkOrderReadingsDataResult> validateReadingsResult = (res) =>
                    {
                        Assert.False(res.WorkOrderResult);
                        Assert.True(res.ReadingsData.Count() == 1);
                        var rd = res.ReadingsData.First();
                        Assert.True(rd.Esito == Esito.TentativoFallito.GetDbValue());
                        Assert.True(rd.ErrorReason == "D");
                    };

                    validateReadingsResult(woreq13Res);
                    validateReadingsResult(woreq14Res);
                    validateReadingsResult(woreq15Res);
                    validateReadingsResult(woreq16Res);
                    validateReadingsResult(woreq21Res);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0035 - Test case duplicazione RRO remote MDMM - Test 2"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0035_MDMMRemoteDataReadingWorkOrdersDuplication_Case2Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "00001", "12345", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var request = WorkOrders.Request(MdmServiceKind.Electric, woSetup1.SupplyPoint.Code, woSetup1.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                .SupplyActivationForSecondGenerationDeviceOfElectricService();
                    request.Value.ExternalCompanyCode = setupSinfo.IDNEX;
                    request.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    request.Value.ExecutionMode = MdmWorkOrderExecutionMode.Remote;
                    request.Value.RequestId = "REQ1";
                    request.Value.CreationStrategy = null;

                    var result = serviceWo.EnqueueForExternalApi(request, false);

                    request.Value.RequestId = "REQ2";

                    result = serviceWo.EnqueueForExternalApi(request, false);

                    request.Value.RequestId = "REQ1";

                    result = serviceWo.EnqueueForExternalApi(request, false);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var woItems = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1());

                    AssertTrue(woItems.All(x => x.Status == MdmWorkOrderStatus.InProgress));
                    AssertTrue(woItems.All(x => x.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed));
                    AssertTrue(woItems.All(x => x.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New));
                    AssertTrue(woItems.All(x => x.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled));

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0036 - Test case RRO remote MDMM con errore di validazione Pdm-Meter - Test 1"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0036_MDMMRemoteDataReadingWorkOrdersWIthMasterfilesValidationInError_Case1Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "00001", "12345", DateTime.Now.AddDays(-10), DateTime.Now.AddDays(-10), setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var requestContent = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    };

                    var request = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddDays(3),
                        ErpCode = MdmErpCode.TerranovaReadings,
                        ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CAM01",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = DateTime.Today,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveExternalApi(request);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var woItems = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1());

                    var woreq11 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.1");

                    AssertTrue(woreq11.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woreq11.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woreq11.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woreq11.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq11.FailureInfo.Code == MdmWorkOrderErrorCode.MasterfilesValidationFailed);

                    var woreq13Res = serviceWo.GetReadingsData(woreq11, requestContent);
                    var woreq14Res = serviceWo.GetReadingsData(woreq11, requestContent);
                    var woreq15Res = serviceWo.GetReadingsData(woreq11, requestContent);
                    var woreq16Res = serviceWo.GetReadingsData(woreq11, requestContent);
                    var woreq21Res = serviceWo.GetReadingsData(woreq11, requestContent);

                    Action<WorkOrderReadingsDataResult> validateReadingsResult = (res) =>
                    {
                        Assert.False(res.WorkOrderResult);
                        Assert.True(res.ReadingsData.Count() == 1);
                        var rd = res.ReadingsData.First();
                        Assert.True(rd.Esito == Esito.TentativoFallito.GetDbValue());
                        Assert.True(rd.ErrorReason == "M");
                    };

                    validateReadingsResult(woreq13Res);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Test case filtro Data Readings su campo")]
        [InlineData(MdmDataReadingFilterMode.Billing, MdmDataReadingBillingPeriod.Last, 1, null, null, null)]
        [InlineData(MdmDataReadingFilterMode.Billing, MdmDataReadingBillingPeriod.Last, 2, null, null, null)]
        [InlineData(MdmDataReadingFilterMode.Billing, MdmDataReadingBillingPeriod.Previous, 1, null, null, null)]
        [InlineData(MdmDataReadingFilterMode.Billing, MdmDataReadingBillingPeriod.Previous, 2, null, null, null)]
        [InlineData(MdmDataReadingFilterMode.Equal, null, 1, 0, 1, null)]
        [InlineData(MdmDataReadingFilterMode.Equal, null, 2, 0, 1, null)]
        [InlineData(MdmDataReadingFilterMode.Equal, null, 1, -1, 1, null)]
        //[InlineData(MdmDataReadingFilterMode.Equal, null, 1, 0, 4, null)] // This UT case can fail if run at the beginning of the month
        //[InlineData(MdmDataReadingFilterMode.First, null, 3, 0, 7, 10)] // This UT case can fail if run at the beginning of the month
        //[InlineData(MdmDataReadingFilterMode.Last, null, 3, 0, 6, 8)] // This UT case can fail if run at the beginning of the month
        public async Task FunctionalTest_0037_MDMMWorkForceDataReadingWorkOrdersAsync(MdmDataReadingFilterMode readingCriteria, MdmDataReadingBillingPeriod? billingPeriod, int firstDayOfMonthWithData, int? searchMonthDelta, int? firstSearchDay, int? lastSearchDay)
        {
            string CMOPublishContent = WorkOrdersTestData.ParametricCustomerManagementOrderPublish;

            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var cancellationToken = CancellationToken.None;
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD");

                    var now = DateTime.Now;
                    int currentMonth = now.Month;
                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddYears(-20);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var serialNumber = "00001";
                    var supplyPointCode = "12345";
                    var firstReadingsSuffix = "1$2$3$4$5$6";
                    var firstReadingsOneMonthBeforeSuffix = "11$12$13$14$15$16";
                    CMOPublishContent = CMOPublishContent.Replace("FIRST_READINGS_SUFFIX", $"{firstReadingsSuffix}");
                    CMOPublishContent = CMOPublishContent.Replace("FIRST_READINGS_ONE_MONTH_BEFORE_SUFFIX", $"{firstReadingsOneMonthBeforeSuffix}");
                    CMOPublishContent = CMOPublishContent.Replace("SERIAL_NUMBER", $"{serialNumber}");
                    CMOPublishContent = CMOPublishContent.Replace("SUPPLY_POINT_CODE", $"{supplyPointCode}");
                    var val = now.AddMonths(-2).ToString("yyyy-MM"); // $"{currentMonth - 2}".PadLeft(2, '0');
                    CMOPublishContent = CMOPublishContent.Replace("YYYY-TWO_MONTHS_BEFORE", val);
                    val = now.AddMonths(-1).ToString("yyyy-MM"); // $"{currentMonth - 1}".PadLeft(2, '0');
                    CMOPublishContent = CMOPublishContent.Replace("YYYY-ONE_MONTH_BEFORE", val);
                    val = now.ToString("yyyy-MM"); // $"{currentMonth}".PadLeft(2, '0');
                    CMOPublishContent = CMOPublishContent.Replace("YYYY-CURRENT_MONTH", val);
                    val = $"{firstDayOfMonthWithData}".PadLeft(2, '0');
                    CMOPublishContent = CMOPublishContent.Replace("FIRST_DAY", val);

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, serialNumber, supplyPointCode, setupMmuDmon, setupDmof, setupPlugin, null, null);

                    ActivateModule(uow, woSetup1.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var requestContent = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = readingCriteria,
                        BillingPeriod = billingPeriod,
                    };
                    if (readingCriteria == MdmDataReadingFilterMode.Equal)
                    {
                        if (searchMonthDelta == null || firstSearchDay == null)
                            throw new Exception("Unexpected test data");
                        var deltaDate = now.AddMonths(searchMonthDelta.Value);
                        requestContent.Day = new DateTime(deltaDate.Year, deltaDate.Month, firstSearchDay.Value);
                    }
                    else if (readingCriteria == MdmDataReadingFilterMode.First || readingCriteria == MdmDataReadingFilterMode.Last)
                    {
                        if (searchMonthDelta == null || firstSearchDay == null || lastSearchDay == null)
                            throw new Exception("Unexpected test data");
                        var deltaDate = now.AddMonths(searchMonthDelta.Value);
                        requestContent.FromPeriod = new DateTime(deltaDate.Year, deltaDate.Month, firstSearchDay.Value);
                        requestContent.ToPeriod = new DateTime(deltaDate.Year, deltaDate.Month, lastSearchDay.Value);
                    }

                    var request = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent.SerializeAsJson(uow.Context) },
                        DueDate = DateTime.Today.AddYears(30),
                        ErpCode = MdmErpCode.TerranovaReadings,
                        ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "CAM01",
                        OperatorDescription = "UT",
                        Service = setupService,
                        StartDate = new DateTime(now.Year, currentMonth, 28, 06, 00, 00),
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1.1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                        }).ToList(),
                    };

                    var result = serviceWo.EnqueueForMassiveExternalApi(request);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    var woItems = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1());
                    var woreq11 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.1");

                    AssertTrue(woreq11.Status == MdmWorkOrderStatus.InProgress);
                    AssertTrue(woreq11.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woreq11.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woreq11.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append("update m_proc set fstp2=@FSTP2 where kproc=@KPROC");
                    var woId = TrnModelKey.FromId<M_PROCKEY>(woreq11.Id, uow.Encryptor);
                    qb.AddParam("IDN", woId.IDN);
                    qb.AddParam("KPROC", woId.KPROC);
                    qb.AddParam("FSTP2", MdmWorkOrderMacroPhaseStatus.InProgress);
                    var affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    var outcomeContent = new CommandOutcomeContentV1()
                    {
                        Address = "fakeAddress",
                        Raw = CMOPublishContent,
                        Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishCustomerManagementOrder
                    };
                    qb.Append("update m_procd set fst=@FST, DTAR=@DTAR, DTOR=@DTOR, DATOR=@DATOR where kproc=@KPROC");
                    qb.AddParam("IDN", woId.IDN);
                    qb.AddParam("KPROC", woId.KPROC);
                    qb.AddParam("FST", MdmCommandStatus.Received);
                    qb.AddParam("DTAR", DateTime.Now.AddSeconds(-5), StringDateMode.yyyyMMddHHmmss);
                    qb.AddParam("DTOR", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                    qb.AddParam("DATOR", outcomeContent.SerializeAsJson(uow.Context));
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(10, 10, cancellationToken);

                    woItems = serviceWo.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1());
                    woreq11 = woItems.FirstOrDefault(x => x.RequestId == "REQ1.1");

                    var readings = serviceWo.GetReadingsData(woreq11, requestContent);

                    if (readingCriteria == MdmDataReadingFilterMode.Billing && billingPeriod == MdmDataReadingBillingPeriod.Last)
                    {
                        if (firstDayOfMonthWithData == 1)
                        {
                            Assert.Equal(2, readings.ReadingsData.Count);

                            Assert.Equal(new DateTime(now.Year, currentMonth, 1).ToString("yyyyMMddHHmmss"), readings.ReadingsData.ElementAt(0).DataEsecuzione.Value.ToString("yyyyMMddHHmmss"));
                            Assert.Equal(new DateTime(now.Year, currentMonth, 1).ToString("yyyyMMddHHmmss"), readings.ReadingsData.ElementAt(1).DataEsecuzione.Value.ToString("yyyyMMddHHmmss"));

                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.001 && x.Fascia1Reattiva == 0.001 && x.Fascia2Attiva == 0.002 && x.Fascia2Reattiva == 0.002 && x.Fascia3Attiva == 0.003 && x.Fascia3Reattiva == 0.003 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.001 && x.Fascia1Reattiva == 0.001 && x.Fascia2Attiva == 0.002 && x.Fascia2Reattiva == 0.002 && x.Fascia3Attiva == 0.003 && x.Fascia3Reattiva == 0.003 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                        }
                        else
                        {
                            Assert.Equal(2, readings.ReadingsData.Count);

                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == null && x.Fascia1Reattiva == null && x.Fascia2Attiva == null && x.Fascia2Reattiva == null && x.Fascia3Attiva == null && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == null && x.Fascia1Reattiva == null && x.Fascia2Attiva == null && x.Fascia2Reattiva == null && x.Fascia3Attiva == null && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                        }
                    }
                    else if (readingCriteria == MdmDataReadingFilterMode.Billing && billingPeriod == MdmDataReadingBillingPeriod.Previous)
                    {
                        if (firstDayOfMonthWithData == 1)
                        {
                            Assert.Equal(2, readings.ReadingsData.Count);

                            var oneMonthBefore = now.AddMonths(-1);
                            Assert.Equal(new DateTime(oneMonthBefore.Year, oneMonthBefore.Month, 1).ToString("yyyyMMddHHmmss"), readings.ReadingsData.ElementAt(0).DataEsecuzione.Value.ToString("yyyyMMddHHmmss"));
                            Assert.Equal(new DateTime(oneMonthBefore.Year, oneMonthBefore.Month, 1).ToString("yyyyMMddHHmmss"), readings.ReadingsData.ElementAt(1).DataEsecuzione.Value.ToString("yyyyMMddHHmmss"));

                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.011 && x.Fascia1Reattiva == 0.011 && x.Fascia2Attiva == 0.012 && x.Fascia2Reattiva == 0.012 && x.Fascia3Attiva == 0.013 && x.Fascia3Reattiva == 0.013 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.011 && x.Fascia1Reattiva == 0.011 && x.Fascia2Attiva == 0.012 && x.Fascia2Reattiva == 0.012 && x.Fascia3Attiva == 0.013 && x.Fascia3Reattiva == 0.013 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                        }
                        else
                        {
                            Assert.Equal(2, readings.ReadingsData.Count);

                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == null && x.Fascia1Reattiva == null && x.Fascia2Attiva == null && x.Fascia2Reattiva == null && x.Fascia3Attiva == null && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == null && x.Fascia1Reattiva == null && x.Fascia2Attiva == null && x.Fascia2Reattiva == null && x.Fascia3Attiva == null && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                        }
                    }
                    else if (readingCriteria == MdmDataReadingFilterMode.Equal)
                    {
                        if (firstSearchDay < firstDayOfMonthWithData)
                        {
                            Assert.Equal(2, readings.ReadingsData.Count);

                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == null && x.Fascia1Reattiva == null && x.Fascia2Attiva == null && x.Fascia2Reattiva == null && x.Fascia3Attiva == null && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                            Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == null && x.Fascia1Reattiva == null && x.Fascia2Attiva == null && x.Fascia2Reattiva == null && x.Fascia3Attiva == null && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                        }
                        else
                        {
                            if (searchMonthDelta == 0)
                            {
                                if (firstSearchDay == 1)
                                {
                                    Assert.Equal(2, readings.ReadingsData.Count);

                                    Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.001 && x.Fascia1Reattiva == 0.001 && x.Fascia2Attiva == 0.002 && x.Fascia2Reattiva == 0.002 && x.Fascia3Attiva == 0.003 && x.Fascia3Reattiva == 0.003 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                                    Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.001 && x.Fascia1Reattiva == 0.001 && x.Fascia2Attiva == 0.002 && x.Fascia2Reattiva == 0.002 && x.Fascia3Attiva == 0.003 && x.Fascia3Reattiva == 0.003 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                                }
                                else if (firstSearchDay == 4)
                                {
                                    Assert.Equal(2, readings.ReadingsData.Count);

                                    Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.401 && x.Fascia1Reattiva == 0.401 && x.Fascia2Attiva == 0.402 && x.Fascia2Reattiva == 0.402 && x.Fascia3Attiva == 0.403 && x.Fascia3Reattiva == 0.403 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                                    Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.411 && x.Fascia1Reattiva == 0.411 && x.Fascia2Attiva == 0.412 && x.Fascia2Reattiva == 0.412 && x.Fascia3Attiva == 0.413 && x.Fascia3Reattiva == 0.413 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                                }
                                else throw new Exception("Unexpected test data");
                            }
                            else
                            if (searchMonthDelta == -1)
                            {
                                if (firstSearchDay == 1)
                                {
                                    Assert.Equal(2, readings.ReadingsData.Count);

                                    Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.011 && x.Fascia1Reattiva == 0.011 && x.Fascia2Attiva == 0.012 && x.Fascia2Reattiva == 0.012 && x.Fascia3Attiva == 0.013 && x.Fascia3Reattiva == 0.013 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                                    Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.011 && x.Fascia1Reattiva == 0.011 && x.Fascia2Attiva == 0.012 && x.Fascia2Reattiva == 0.012 && x.Fascia3Attiva == 0.013 && x.Fascia3Reattiva == 0.013 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                                }
                                else if (firstSearchDay == 4)
                                {
                                    Assert.Equal(2, readings.ReadingsData.Count);

                                    Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.300 && x.Fascia1Reattiva == 0.300 && x.Fascia2Attiva == 0.400 && x.Fascia2Reattiva == 0.400 && x.Fascia3Attiva == 0.500 && x.Fascia3Reattiva == 0.500 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                                    Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.301 && x.Fascia1Reattiva == 0.301 && x.Fascia2Attiva == 0.401 && x.Fascia2Reattiva == 0.401 && x.Fascia3Attiva == 0.501 && x.Fascia3Reattiva == 0.501 && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                                }
                                else throw new Exception("Unexpected test data");
                            }
                            else throw new Exception("Unexpected test data");
                        }
                    }
                    else if (readingCriteria == MdmDataReadingFilterMode.First)
                    {
                        if (searchMonthDelta == 0)
                        {
                            if (firstDayOfMonthWithData == 3 && firstSearchDay == 7 && lastSearchDay == 10)
                            {
                                Assert.Equal(2, readings.ReadingsData.Count);

                                Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == null && x.Fascia1Reattiva == null && x.Fascia2Attiva == null && x.Fascia2Reattiva == null && x.Fascia3Attiva == null && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                                Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.006 && x.Fascia1Reattiva == null && x.Fascia2Attiva == 0.005 && x.Fascia2Reattiva == null && x.Fascia3Attiva == 0.004 && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                            }
                            else throw new Exception("Unexpected test data");
                        }
                        else throw new Exception("Unexpected test data");
                    }
                    else if (readingCriteria == MdmDataReadingFilterMode.Last)
                    {
                        if (searchMonthDelta == 0)
                        {
                            if (firstDayOfMonthWithData == 3 && firstSearchDay == 6 && lastSearchDay == 8)
                            {
                                Assert.Equal(2, readings.ReadingsData.Count);

                                Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == 0.005 && x.Fascia1Reattiva == null && x.Fascia2Attiva == 0.006 && x.Fascia2Reattiva == null && x.Fascia3Attiva == 0.007 && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Positive));
                                Assert.Single(readings.ReadingsData.Where(x => x.Fascia1Attiva == null && x.Fascia1Reattiva == null && x.Fascia2Attiva == null && x.Fascia2Reattiva == null && x.Fascia3Attiva == null && x.Fascia3Reattiva == null && x.SignOfMeasure == MDMM.Domain.V1.ReadingData.FSMValue.Negative));
                            }
                            else throw new Exception("Unexpected test data");
                        }
                        else throw new Exception("Unexpected test data");
                    }
                    else throw new Exception("Unexpected test data");

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }
    }
}
