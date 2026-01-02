using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Data.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static EIP.Plugin.MDM.Tests.SampleData.NET46.TammMobile.SampleStorage;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using static Terranova.EIP.Plugin.MDMM.Domain.V1.ReadingData;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    public partial class WorkOrderServiceTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> GetWorkForceWorkOrderWithDirectionalityChangeCaseResultDataSet()
        {
            yield return new object[] { true, false, CancellationToken.None };
            yield return new object[] { false, false, CancellationToken.None };

            yield return new object[] { true, true, CancellationToken.None };
            yield return new object[] { false, true, CancellationToken.None };
        }

        public static IEnumerable<object[]> GetWorkForceWorkOrderWithMeasurementConfigChangeCaseResultDataSet()
        {
            yield return new object[] { true, false, false, false, false, false, CancellationToken.None };
            yield return new object[] { false, false, false, false, false, false, CancellationToken.None };

            yield return new object[] { true, true, false, false, false, false, CancellationToken.None };
            yield return new object[] { false, true, false, false, false, false, CancellationToken.None };

            yield return new object[] { false, false, true, false, false, false, CancellationToken.None };
            yield return new object[] { false, false, false, true, false, false, CancellationToken.None };
            yield return new object[] { false, false, false, false, true, false, CancellationToken.None };
            yield return new object[] { false, false, false, false, false, true, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetWorkForceWorkOrderWithMeasurementConfigChangeCaseResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceSupplyActivationWorkForceOrderAsync(bool isDirectionalityChanged, bool simulateAnomalousStatus, bool isAvailablePowerChanged, bool isEngagedPowerChanged, bool isDeviceSizeClassChanged, bool isSupplyPointRoleChanged, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                    .SupplyActivationForSecondGenerationDeviceOfElectricService(isDirectionalityChanged, false, availablePowerChanged: isAvailablePowerChanged, engagedPowerChanged: isEngagedPowerChanged, deviceSizeClassChanged: isDeviceSizeClassChanged, supplyPointRoleChanged: isSupplyPointRoleChanged);

                    sampleRequest.Value.ExecutionMode = MdmWorkOrderExecutionMode.WorkForce;
                    sampleRequest.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest.Value.ExternalCompanyCode = setupIdnex;
                    sampleRequest.Value.StartDate = DateTime.Today;

                    var changeMeasurementConfiguration = isDirectionalityChanged || isAvailablePowerChanged || isEngagedPowerChanged || isDeviceSizeClassChanged || isSupplyPointRoleChanged;

                    await TerranovaWorkForceMonoCommandEnelTBCMOWorkForceOrderWorkFlowAsync(uow, sampleRequest.Value, setupIdn, setupIdnex, cancellationToken, null, changeMeasurementConfiguration, false, simulateAnomalousStatus);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetWorkForceWorkOrderWithDirectionalityChangeCaseResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceSupplyActivationWithoutWorkForceResultWorkForceOrderAsync(bool isDirectionalityChanged, bool simulateAnomalousStatus, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                    .SupplyActivationForSecondGenerationDeviceOfElectricService(isDirectionalityChanged, false);

                    sampleRequest.Value.ExecutionMode = MdmWorkOrderExecutionMode.WorkForce;
                    sampleRequest.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest.Value.ExternalCompanyCode = setupIdnex;
                    sampleRequest.Value.StartDate = DateTime.Today;

                    await TerranovaWorkForceMonoCommandEnelTBCMOWorkForceOrderWorkFlowAsync(uow, sampleRequest.Value, setupIdn, setupIdnex, cancellationToken, null, isDirectionalityChanged, true, simulateAnomalousStatus);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetWorkForceWorkOrderWithDirectionalityChangeCaseResultDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceDeviceReprogrammingWorkForceOrderAsync(bool isDirectionalityChanged, bool simulateAnomalousStatus, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                    .DeviceReprogrammingWithDeviceReprogrammingCommandForSecondGenerationDeviceOfElectricService(isDirectionalityChanged, false);

                    sampleRequest.Value.ExecutionMode = MdmWorkOrderExecutionMode.WorkForce;
                    sampleRequest.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest.Value.ExternalCompanyCode = setupIdnex;
                    sampleRequest.Value.StartDate = DateTime.Today;

                    await TerranovaWorkForceMonoCommandEnelTBCMOWorkForceOrderWorkFlowAsync(uow, sampleRequest.Value, setupIdn, setupIdnex, cancellationToken, null, isDirectionalityChanged, false, simulateAnomalousStatus);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private async Task<WorkOrderEnvironmentSetup> TerranovaWorkForceMonoCommandEnelTBCMOWorkForceOrderWorkFlowAsync(IWorkOrderV1UnitOfWork uow, WorkOrderRequestV1 request, string idn, string idnex, CancellationToken cancellationToken, WorkOrderEnvironmentSetup woSetupReq = null, bool changeMeasurementConfiguration = false, bool withoutWorkForceResult = false, bool simulateAnomalousStatus = false, Dictionary<string, object> tammMobileLoadProfiles = null)
        {
            WorkOrderEnvironmentSetup woSetup = woSetupReq != null ? woSetupReq : null;

            await uow.TransactionalAsync(async inTransaction =>
            {
                var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                string primaryCommandCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(request.Service.Value, request.Code, request.Content, uow.Context);

                DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                DateTime? setupDmof = null;
                string setupIdn = idn;
                string setupIdnex = idnex;
                MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                MdmServiceKind setupService = MdmServiceKind.Electric;

                if (woSetup == null)
                {
                    woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, request.DeviceSerialNumber, request.SupplyPointCode, setupMmuDmon, setupDmof, setupPlugin, null, null);
                }

                SINFO setupSinfo = woSetup.Sinfo;
                M_PLG setupMplg = woSetup.Mplg;
                CompanyMainInfoV1 setupCompany = woSetup.Company;

                uow.Context.User.CompanyIdItems.Clear();
                uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                var result = serviceWo.EnqueueForExternalApi(request, true);
                AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                var woFilters = new WorkOrderV1Filters { ExternalId = new TrnStringFilter(request.ExternalId) };
                var inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                AssertTrue(inProgressWo.Count() == 1);

                var wo = inProgressWo.First();

                Func<List<InternalWorkOrderV1>> searchWorkOrders = () => { return serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1()); };
                Func<InternalWorkOrderV1> loadWorkOrder = () =>
                {
                    var woItems = searchWorkOrders();
                    return woItems.First(x => x.ExternalId == request.ExternalId);
                };

                AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                    .ConfigureAwait(false);

                wo = loadWorkOrder();

                AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                    .ConfigureAwait(false);

                wo = loadWorkOrder();

                AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                AssertTrue(cmdsWo != null && cmdsWo.Count == 1 && cmdsWo.First().Code == primaryCommandCode && cmdsWo.First().Status == MdmCommandStatus.Pending);

                var cmdWoMse = cmdsWo.First();

                List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
                tammMobileActivityOutcome.ActivityCode = cmdWoMse.Code;
                tammMobileActivityOutcome.ExecutionTimestamp = DateTime.Now;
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

                if (tammMobileLoadProfiles != null)
                {
                    tammMobileActivityOutcome.DeviceData.Data = new TammMobileDeviceDataV1();
                    tammMobileActivityOutcome.DeviceData.Data.LoadProfiles = new TammMobileDeviceLoadProfilesV1()
                    {
                        Format = TammMobileLoadProfilesRawContentFormat.Compact,
                        QuarterHourSamplesCompact = tammMobileLoadProfiles,
                    };
                }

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

                var finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    Outcome = true,
                    Note = "Erp note",
                    WorkForceResult = !withoutWorkForceResult ? ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)) : null,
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

                wo = loadWorkOrder();

                if (simulateAnomalousStatus)
                {
                    wo.Status = MdmWorkOrderStatus.New;
                    repoWorkOrders.Update(wo);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                        .ConfigureAwait(false);
                }

                await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                    .ConfigureAwait(false);

                cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                AssertTrue(cmdsWo != null && cmdsWo.Count == 2);
                AssertTrue(cmdsWo.Where(x => x.Code == primaryCommandCode && x.Status == MdmCommandStatus.Completed).Count() == 1);

                Func<string, int, Task> newCommandWorkFlow = async (code, expectedCmds) =>
                {
                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == code);

                    if (withoutWorkForceResult && code == MdmCommandCode.UpdateDeviceToHes)
                    {
                        AssertTrue(commands.IsNullOrEmpty());

                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                        AssertTrue(cmdsWo.Where(x => x.Code == code && x.Status == MdmCommandStatus.Failed).Count() == 1);
                    }
                    else
                    {
                        var cmdWoMseEnterMeter = commands.Where(x => x.Command.Code == code).FirstOrDefault().Command;

                        AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoMseEnterMeter.Id)?.Count() == 1);

                        var enqueueCmdWoMseEnterMeter = commands.Where(y => y.Command.Id == cmdWoMseEnterMeter.Id).First().Command;

                        var cmdWoMseEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoMseEnterMeter.Id, RawContent = "sentrawcontent", Ticket = enqueueCmdWoMseEnterMeter.HesTicket };

                        var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                        commandsSentInfo.Add(cmdWoMseEnterMeterSentInfo);

                        var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                        AssertTrue(updatedCmds == 1);

                        var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                        AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds);
                        AssertTrue(cmdsWo.Where(x => x.Code != code && x.Status == MdmCommandStatus.Completed).Count() == (expectedCmds == 1 ? expectedCmds : expectedCmds - 1));
                        AssertTrue(cmdsWo.Where(x => x.Code == code && x.Status == MdmCommandStatus.Pending).Count() == 1);

                        var cmdWoMseEnterMeterUpdate = cmdsWo.Where(x => x.Code == code).First();


                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                                .ConfigureAwait(false);

                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                                .ConfigureAwait(false);

                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                                .ConfigureAwait(false);


                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                                .ConfigureAwait(false);

                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken)
                                .ConfigureAwait(false);

                        wo = loadWorkOrder();

                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                        cmdWoMseEnterMeterUpdate.Status = MdmCommandStatus.Completed;

                        repoCommands.Update(cmdWoMseEnterMeterUpdate);

                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                         .ConfigureAwait(false);

                        cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                        AssertTrue(cmdsWo.Where(x => x.Code == code && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    }
                };

                int expectedCmds = 2;

                if (changeMeasurementConfiguration)
                {
                    await newCommandWorkFlow(MdmCommandCode.MeasurementReprogramming, expectedCmds).ConfigureAwait(false);

                    ++expectedCmds;

                    await newCommandWorkFlow(MdmCommandCode.UpdateDeviceToHes, expectedCmds).ConfigureAwait(false);
                }
                else
                {
                    await newCommandWorkFlow(MdmCommandCode.UpdateDeviceToHes, expectedCmds).ConfigureAwait(false);
                }

                wo = loadWorkOrder();

                cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                if (!withoutWorkForceResult)
                {
                    AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds && cmdsWo.Where(x => x.Status == MdmCommandStatus.Completed).Count() == expectedCmds);

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                }
                else
                {
                    AssertTrue(cmdsWo != null && cmdsWo.Count == expectedCmds && cmdsWo.Where(x => x.Status == MdmCommandStatus.Completed).Count() == expectedCmds - 1 && cmdsWo.Where(x => x.Status == MdmCommandStatus.Failed).Count() == 1);

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);
                }

                inTransaction.Cancel = true;
            })
            .ConfigureAwait(false);

            return woSetup;
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_TerranovaWorkForceInstallationWorkForceOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IUTD", "M_EDED", "M_IDED");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    string requestWorkOrderCode = MdmWorkOrderCode.Installation;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    var requestContent1 = new WorkOrderInstallationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = dtNow,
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
                        CalendarCode = "324",
                        ReductionFactor = 100,
                        TariffCode = "TAR",
                        TariffConfigurations = BuildSampleDayTariffConfigurations(true),
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                    };

                    var request = new WorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = "EXT",
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        SupplyPointCode = woSetup.SupplyPoint.Code,
                        CreationStrategy = MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated,
                    };

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    var woFilters = new WorkOrderV1Filters { ExternalId = new TrnStringFilter(request.ExternalId) };
                    var inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressWo.Count() == 1);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    var wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1 && cmdsWo.First().Code == MdmCommandCode.Installation && cmdsWo.First().Status == MdmCommandStatus.Pending);

                    var cmdWoMse = cmdsWo.First();
                    string installedDeviceSerialNumber = "08T4E5J7414012802";
                    DateTime installationExecutionTimestamp = DateTime.Now.AddHours(-2);

                    var installedMse = SampleORM.BuildSampleMSE(request.Service.Value, uow.Context, woSetup.Sinfo.IDN, installedDeviceSerialNumber);
                    SampleORM.CreateSampleMSE(uow, installedMse);

                    var tammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto).InstallationForEnelSecondGenerationDevice(installedDeviceSerialNumber).Value;
                    tammMobileOutcome.Where(x => x.ActivityCode == MdmCommandCode.Installation).First().ExecutionTimestamp = installationExecutionTimestamp;

                    var finalize = new WorkOrderFinalizeActionContentV1()
                    {
                        InstalledDeviceSerialNumber = installedDeviceSerialNumber,
                        DeviceInstallationDate = DateTime.Now,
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

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREA inner join MSE on M_IREA.IDN=MSE.IDN and M_IREA.KSE=MSE.KSE where MSE.CODMSE='{installedDeviceSerialNumber}'");
                    var mireas = qb.Search<M_IREA>();

                    AssertTrue(!mireas.IsNullOrEmpty());
                    AssertTrue(mireas.Where(x => x.TLE != MdmReadingType.BillingPeriod).Count() == 0);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 2);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes && x.Status == MdmCommandStatus.New).Count() == 1);

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);

                    var cmdWoMseEnterMeter = commands.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes).FirstOrDefault().Command;

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoMseEnterMeter.Id)?.Count() == 1);

                    var enqueueCmdWoMseEnterMeter = commands.Where(y => y.Command.Id == cmdWoMseEnterMeter.Id).First().Command;

                    var cmdWoMseEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoMseEnterMeter.Id, RawContent = "sentrawcontent", Ticket = enqueueCmdWoMseEnterMeter.HesTicket };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMseEnterMeterSentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 2);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes && x.Status == MdmCommandStatus.Pending).Count() == 1);

                    var cmdWoMseEnterMeterUpdate = cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes).First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    cmdWoMseEnterMeterUpdate.Status = MdmCommandStatus.Completed;

                    repoCommands.Update(cmdWoMseEnterMeterUpdate);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 3);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.MeasurementReprogramming && x.Status == MdmCommandStatus.New).Count() == 1);

                    commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.MeasurementReprogramming);

                    var cmdWoMseLoadProfileReprogramming = commands.Where(x => x.Command.Code == MdmCommandCode.MeasurementReprogramming).FirstOrDefault().Command;

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoMseLoadProfileReprogramming.Id)?.Count() == 1);

                    var enqueueCmdWoMseLoadProfileReprogramming = commands.Where(y => y.Command.Id == cmdWoMseLoadProfileReprogramming.Id).First().Command;

                    var cmdWoMseLoadProfileReprogrammingSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoMseLoadProfileReprogramming.Id, RawContent = "sentrawcontent", Ticket = enqueueCmdWoMseLoadProfileReprogramming.HesTicket };

                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMseLoadProfileReprogrammingSentInfo);

                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 3);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.MeasurementReprogramming && x.Status == MdmCommandStatus.Pending).Count() == 1);

                    var cmdWoMseLoadProfileReprogrammingUpdate = cmdsWo.Where(x => x.Code == MdmCommandCode.MeasurementReprogramming).First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    cmdWoMseLoadProfileReprogrammingUpdate.Status = MdmCommandStatus.Completed;

                    repoCommands.Update(cmdWoMseLoadProfileReprogrammingUpdate);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 3 && cmdsWo.Where(x => x.Status == MdmCommandStatus.Completed).Count() == 3);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);

                    var storedTariffConfiguration = uow.SupplyPointInformations.Load(request.Service.Value, request.SupplyPointCode, SupplyPointTariffConfigurationPeriod.Current, false, null);
                    var storedWeekConfiguration = new WeekTariffConfigurationV1();
                    storedWeekConfiguration.Acquire(storedTariffConfiguration);

                    var requestWeekConfiguration = new WeekTariffConfigurationV1();
                    requestWeekConfiguration.Acquire(requestContent1);

                    AssertObjectsEqual(storedWeekConfiguration, requestWeekConfiguration);

                    var ededItems = GetEdedItems(uow);
                    AssertTrue(ededItems.Count() == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetTerranovaWorkForceMainSubstitutionWorkForceOrderData()
        {
            yield return new object[] { MdmWorkOrderCode.Substitution, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceMainSubstitutionWorkForceOrderData))]
        public async Task WorkOrderService_TerranovaWorkForceMainSubstitutionWorkForceOrderAsync(string workOrderCode, CancellationToken cancellationToken)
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
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    WorkOrderRequestV1 request = null;

                    switch (workOrderCode)
                    {
                        case MdmWorkOrderCode.Substitution:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionForSecondGenerationDeviceOfElectricService();
                            }
                            break;

                        case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionWithoutReprogrammingForSecondGenerationDeviceOfElectricService();
                            }
                            break;

                        case MdmWorkOrderCode.UnplannedSubstitution:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .UnplannedSubstitutionForSecondGenerationDeviceOfElectricService();
                            }
                            break;
                    }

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
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    var woFilters = new WorkOrderV1Filters { ExternalId = new TrnStringFilter(request.ExternalId) };
                    var inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressWo.Count() == 1);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    var wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 2);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Removal).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation).Count() == 1);

                    var remCmd = cmdsWo.Where(x => x.Code == MdmCommandCode.Removal).First();
                    var insCmd = cmdsWo.Where(x => x.Code == MdmCommandCode.Installation).First();

                    AssertTrue(remCmd.Status == MdmCommandStatus.Pending);
                    AssertTrue(insCmd.Status == MdmCommandStatus.Pending);

                    string removedDeviceSerialNumber = request.DeviceSerialNumber;
                    DateTime removalErpExecutionTimestamp = DateTime.Now.AddHours(-3);
                    DateTime removalMobExecutionTimestamp = removalErpExecutionTimestamp.AddMinutes(10);
                    string installedDeviceSerialNumber = "08T4E5J7414012802";
                    DateTime installationErpExecutionTimestamp = DateTime.Now.AddHours(-2);
                    DateTime installationMobExecutionTimestamp = installationErpExecutionTimestamp.AddMinutes(10);

                    var installedMse = SampleORM.BuildSampleMSE(request.Service.Value, uow.Context, woSetup.Sinfo.IDN, installedDeviceSerialNumber);
                    SampleORM.CreateSampleMSE(uow, installedMse);

                    var insTammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto)
                    .InstallationForEnelSecondGenerationDevice(installedDeviceSerialNumber)
                    .Value;
                    insTammMobileOutcome.Where(x => x.ActivityCode == MdmCommandCode.Installation).First().ExecutionTimestamp = installationMobExecutionTimestamp;

                    var remTammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto)
                    .RemovalForEnelSecondGenerationDevice(removedDeviceSerialNumber)
                    .Value;
                    remTammMobileOutcome.Where(x => x.ActivityCode == MdmCommandCode.Removal).First().ExecutionTimestamp = removalMobExecutionTimestamp;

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

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);

                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREA inner join MSE on M_IREA.IDN=MSE.IDN and M_IREA.KSE=MSE.KSE where MSE.CODMSE='{installedDeviceSerialNumber}'");
                    var mireas = qb.Search<M_IREA>();

                    AssertTrue(!mireas.IsNullOrEmpty());
                    AssertTrue(mireas.Where(x => x.TLE != MdmReadingType.BillingPeriod).Count() == 0);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 3);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Removal && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes && x.Status == MdmCommandStatus.New).Count() == 1);

                    var commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.RemoveDeviceFromHes);
                    var cmdWoMseEnterMeterRemove = commands.Where(x => x.Command.Code == MdmCommandCode.RemoveDeviceFromHes).FirstOrDefault().Command;
                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoMseEnterMeterRemove.Id)?.Count() == 1);
                    var enqueueCmdWoMseEnterMeter = commands.Where(y => y.Command.Id == cmdWoMseEnterMeterRemove.Id).First().Command;
                    var cmdContentEnterMeterRemove = enqueueCmdWoMseEnterMeter.Content.DeserializeJson<RemoveDeviceFromHesElectricCommandContentExtendedV1>(uow.Context);
                    Validate(cmdContentEnterMeterRemove.WorkForceExecutionTimestamp, finalize.DeviceRemovalDate, true);

                    var cmdWoMseEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoMseEnterMeter.Id, RawContent = "sentrawcontent", Ticket = enqueueCmdWoMseEnterMeter.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMseEnterMeterSentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 3);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Removal && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes && x.Status == MdmCommandStatus.Pending).Count() == 1);

                    var cmdWoMsePendingEnterMeterRemove = cmdsWo.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes).First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    cmdWoMsePendingEnterMeterRemove.Status = MdmCommandStatus.Completed;

                    repoCommands.Update(cmdWoMsePendingEnterMeterRemove);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 4);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Removal && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes && x.Status == MdmCommandStatus.New).Count() == 1);


                    commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes);
                    var cmdWoMseEnterMeterInstall = commands.Where(x => x.Command.Code == MdmCommandCode.AddDeviceToHes).FirstOrDefault().Command;
                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoMseEnterMeterInstall.Id)?.Count() == 1);
                    enqueueCmdWoMseEnterMeter = commands.Where(y => y.Command.Id == cmdWoMseEnterMeterInstall.Id).First().Command;
                    var cmdContentEnterMeterInstall = enqueueCmdWoMseEnterMeter.Content.DeserializeJson<AddDeviceToHesElectricCommandContentExtendedV1>(uow.Context);
                    Validate(cmdContentEnterMeterInstall.WorkForceExecutionTimestamp, finalize.DeviceInstallationDate, true);

                    cmdWoMseEnterMeterSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoMseEnterMeter.Id, RawContent = "sentrawcontent", Ticket = enqueueCmdWoMseEnterMeter.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMseEnterMeterSentInfo);

                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 4);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Removal && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes && x.Status == MdmCommandStatus.Pending).Count() == 1);

                    var cmdWoMsePendingEnterMeterInstall = cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes).First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    cmdWoMsePendingEnterMeterInstall.Status = MdmCommandStatus.Completed;

                    repoCommands.Update(cmdWoMsePendingEnterMeterInstall);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 5);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Removal && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.MeasurementReprogramming && x.Status == MdmCommandStatus.New).Count() == 1);

                    commands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == MdmCommandCode.MeasurementReprogramming);

                    var cmdWoMseLoadProfileReprogramming = commands.Where(x => x.Command.Code == MdmCommandCode.MeasurementReprogramming).FirstOrDefault().Command;

                    AssertTrue(commands != null && commands.Count() >= 1 && commands.Where(y => y.Command.Id == cmdWoMseLoadProfileReprogramming.Id)?.Count() == 1);

                    var enqueueCmdWoMseLoadProfileReprogramming = commands.Where(y => y.Command.Id == cmdWoMseLoadProfileReprogramming.Id).First().Command;

                    var cmdWoMseLoadProfileReprogrammingSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = enqueueCmdWoMseLoadProfileReprogramming.Id, RawContent = "sentrawcontent", Ticket = enqueueCmdWoMseLoadProfileReprogramming.HesTicket };

                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdWoMseLoadProfileReprogrammingSentInfo);

                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 5);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Removal && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.Installation && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes && x.Status == MdmCommandStatus.Completed).Count() == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == MdmCommandCode.MeasurementReprogramming && x.Status == MdmCommandStatus.Pending).Count() == 1);

                    var cmdWoMseLoadProfileReprogrammingUpdate = cmdsWo.Where(x => x.Code == MdmCommandCode.MeasurementReprogramming).First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    cmdWoMseLoadProfileReprogrammingUpdate.Status = MdmCommandStatus.Completed;

                    repoCommands.Update(cmdWoMseLoadProfileReprogrammingUpdate);

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWo != null && cmdsWo.Count == 5 && cmdsWo.Where(x => x.Status == MdmCommandStatus.Completed).Count() == 5);

                    inProgressWo = serviceWo.SearchForExtended(woFilters, new TrnSearchSettingsV1());

                    wo = inProgressWo.Where(x => x.ExternalId == request.ExternalId).First();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetTerranovaWorkForceMainSubstitutionWorkForceOrder_ExternalHesFlow_Data()
        {
            yield return new object[] { MdmWorkOrderCode.Substitution, false, true, true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, true, true, true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, false, true, true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, true, true, true, CancellationToken.None };

            yield return new object[] { MdmWorkOrderCode.Substitution, false, true, false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, true, true, false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, false, true, false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, true, true, false, CancellationToken.None };

            yield return new object[] { MdmWorkOrderCode.Substitution, false, false, false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, true, false, false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, false, false, false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, true, false, false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceMainSubstitutionWorkForceOrder_ExternalHesFlow_Data))]
        public async Task WorkOrderService_TerranovaWorkForceMainSubstitutionWorkForceOrder_Atlantica_Async(string workOrderCode, bool is1G2G, bool hesCommandResult, bool includePublishWithProgrammingParameters, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IUTD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    string removalHesProtocolCode = null;
                    string expectedInstallationMeterCode = null;

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    if (is1G2G)
                    {
                        removalHesProtocolCode = "ENEL_1G_GISM";
                        expectedInstallationMeterCode = MdmElectricMeterCode.GEMIS;
                    }
                    else
                    {
                        removalHesProtocolCode = "ENEL_2G_GEMIS";
                        expectedInstallationMeterCode = MdmElectricMeterCode.GEMIS;
                    }

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, removalHesProtocolCode, null);
                    var toInstallMse = SampleORM.BuildSampleMSE(setupService, uow.Context, setupIdn, "00000000001");
                    toInstallMse = SampleORM.CreateSampleMSE(uow, toInstallMse);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;
                    string removalCause = "CAUSALERIM";
                    string tariffCode = "TARIFFCODE";
                    uint primaryElementRatioTransformer = 125;
                    uint secondaryElementRatioTransformer = 5;

                    BuildDefaultCommandSettings(uow, setupCompany.Id);

                    WorkOrderRequestV1 request = null;
                    string expectedCommandCode = null;

                    switch (workOrderCode)
                    {
                        case MdmWorkOrderCode.Substitution:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionForSecondGenerationDeviceOfElectricService(expectedInstallationMeterCode, tariffCode);

                                expectedCommandCode = MdmCommandCode.Substitution;
                            }
                            break;

                        case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionWithoutReprogrammingForSecondGenerationDeviceOfElectricService(expectedInstallationMeterCode, tariffCode);

                                expectedCommandCode = MdmCommandCode.SubstitutionWithoutReprogramming;
                            }
                            break;
                    }

                    request.SupplyPointGroup = "SUPGRP0001";
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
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
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);
                    AssertTrue(enqueueResult.Item1 == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand.Command.HesTicket.Value == cmdWo.HesTicket.Value);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    var xmlReEquest = hesQueueMessage.Value.DeserializeXml<CustomerManagementOrderRequest>();

                    var cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.Substitution;

                    if (is1G2G)
                    {
                        cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.Substitution1G2G;
                        AssertTrue(xmlReEquest.Create.WorkOrderCode == cmoCode);
                        AssertTrue(xmlReEquest.Create.Substitution1G2G.MeterSerialNumber == request.DeviceSerialNumber);
                    }
                    else
                    {
                        cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.Substitution;
                        AssertTrue(xmlReEquest.Create.WorkOrderCode == cmoCode);
                        AssertTrue(xmlReEquest.Create.Substitution.MeterSerialNumber == request.DeviceSerialNumber);
                    }

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = queueCommand.Command.Id, RawContent = null, Ticket = queueCommand.Command.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                        sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(cmdWo.HesTicket.Value.ToString(), hesCommandResult, hesCommandResult ? null : new FailureInfoV1() { Code = "GE01", Message = "Non-compliant XML" }),
                    };
                    uow.AtlanticaService.ParseResponse(response);

                    cmdWo = loadPrimaryCommand();

                    if (hesCommandResult)
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Pending);
                    }
                    else
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Failed);
                    }

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    if (hesCommandResult)
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                        var wfoInfo = new WorkForceOrderInfoV1()
                        {
                            OperationalUnitExternalId = request.WorkForceInfo.OperationalUnitExternalId,
                            OperatorExternalId = request.WorkForceInfo.OperatorExternalId,
                        };

                        var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(cmdWo.HesTicket.Value.ToString(), true, null, cmoCode, includePublishWithProgrammingParameters, toInstallMse.CODMSE, request.DeviceSerialNumber, wfoInfo, removalCause, primaryElementRatioTransformer, secondaryElementRatioTransformer);

                        var publish = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                            Value = publishItem.SerializeAsXml(Encoding.UTF8)
                        };

                        uow.AtlanticaService.ParsePublish(publish);

                        cmdWo = loadPrimaryCommand();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Received);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        cmdWo = loadPrimaryCommand();
                        wo = loadWorkOrder();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);

                        AssertTrue(cmdWo.AdditionalDeviceId == toInstallMse.GetId(uow.Encryptor));
                        AssertTrue(cmdWo.AdditionalDeviceSerialNumber == toInstallMse.CODMSE);

                        var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

                        AssertTrue(mdmwOutcome.Esito == "P");
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                        AssertTrue(mdmwOutcome.OperatorExternalId == request.WorkForceInfo.OperatorExternalId);
                        AssertTrue(mdmwOutcome.OperationalUnitExternalId == request.WorkForceInfo.OperationalUnitExternalId);
                        AssertTrue(mdmwOutcome.Removal.RemovalCause == removalCause);
                        AssertTrue(!mdmwOutcome.Removal.Readings.IsNullOrEmpty());
                        AssertTrue(!mdmwOutcome.Installation.Readings.IsNullOrEmpty());
                        AssertTrue(mdmwOutcome.Installation.MeterCode == toInstallMse.CODMSE);

                        if (includePublishWithProgrammingParameters)
                        {
                            AssertTrue(mdmwOutcome.Installation.PrimaryElementRatioTransformer == primaryElementRatioTransformer);
                            AssertTrue(mdmwOutcome.Installation.SecondaryElementRatioTransformer == secondaryElementRatioTransformer);
                        }

                        var cmdInfo = serviceCmd.SearchForApi(new CommandV1Constraints() { WorkOrderId = wo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1()).Data.First().ConvertTo<CommandInfoV1>();
                        AssertTrue(cmdInfo.AdditionalDeviceSerialNumber == toInstallMse.CODMSE);
                        AssertTrue(cmdInfo.AdditionalDeviceId == toInstallMse.GetId(uow.Encryptor));

                        if (includePublishWithProgrammingParameters)
                        {
                            var currentIutd = M_IUTDDB.LoadCurrent(setupIdn, woSetup.Ute.KUT, MdmSupplyPointDataCode.TariffConfiguration, uow);
                            var valIutd = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(currentIutd.VAL, uow.Context);

                            AssertTrue(tariffCode == valIutd.TariffCode);
                        }
                    }
                    else
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);

                        var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

                        AssertTrue(mdmwOutcome.Esito == "N");
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                    }

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                    {
                        Id = wo.Id,
                        CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                        Result = true,
                        Status = wo.Status,
                        EndDate = DateTime.Now,
                        LastEditingDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeRawContent = "ORC",
                        SentDate = DateTime.Now,
                        SentRawContent = "SRC",
                    });

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }


        public static IEnumerable<object[]> GetCheckModuleForStandardHesIntegrationKitMainSubstitutionCommandSenderData()
        {
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };

            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };

            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };

            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };

            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };

            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GESIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };

        }

        [Theory, MemberData(nameof(GetCheckModuleForStandardHesIntegrationKitMainSubstitutionCommandSenderData))]
        public async Task WorkOrderService_CheckModuleForStandardHesIntegrationKitMainSubstitutionCommandSender_Async(string workOrderCode, MdmHesPluginKind hesPlugin, IEnumerable<string> enabledModules, string removedSerialNumber, string removedHesProtocolCode, string expectedMeterCode, bool expectedEnqueuedCommand, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "CFGNEG", "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IUTD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    foreach (string module in enabledModules)
                        ActivateModule(uow, setupIdn, module);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, removedSerialNumber, "IT017E90000001", setupMmuDmon, setupDmof, hesPlugin, null, null, removedHesProtocolCode, null);
                    var toInstallMse = SampleORM.BuildSampleMSE(setupService, uow.Context, setupIdn, "00000000001");
                    toInstallMse = SampleORM.CreateSampleMSE(uow, toInstallMse);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;
                    string tariffCode = "TARIFFCODE";

                    BuildDefaultCommandSettings(uow, setupCompany.Id);

                    WorkOrderRequestV1 request = null;
                    string expectedCommandCode = null;

                    switch (workOrderCode)
                    {
                        case MdmWorkOrderCode.Substitution:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionForSecondGenerationDeviceOfElectricService(expectedMeterCode, tariffCode);

                                expectedCommandCode = MdmCommandCode.Substitution;
                            }
                            break;

                        case MdmWorkOrderCode.UnplannedSubstitution:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .UnplannedSubstitutionForSecondGenerationDeviceOfElectricService(expectedMeterCode);

                                expectedCommandCode = MdmCommandCode.UnplannedSubstitution;
                            }
                            break;

                        case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionWithoutReprogrammingForSecondGenerationDeviceOfElectricService(expectedMeterCode, tariffCode);

                                expectedCommandCode = MdmCommandCode.SubstitutionWithoutReprogramming;
                            }
                            break;
                    }

                    request.SupplyPointGroup = "SUPGRP0001";
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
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
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    var wo = loadWorkOrder();
                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    var queueCommands = uow.Telemanagement.MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(hesPlugin, 1000);
                    AssertTrue(queueCommands.Count == 1);
                    AssertTrue(queueCommands.First().Command.HesTicket.Value == cmdWo.HesTicket.Value);

                    var enqueuingResponse = queueCommands.First().EnqueuingResponse;
                    if (expectedEnqueuedCommand)
                    {
                        AssertTrue(enqueuingResponse.Status == MdmCommandRequestedStatus.Delivered);
                    }
                    else
                    {
                        AssertTrue(enqueuingResponse.Status == MdmCommandRequestedStatus.Failed);
                    }

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetCheckModuleForStandardHesIntegrationKitInstallationCommandSenderData()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };

            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", true, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISM", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GIST", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, "08T4E5A7414012801", "ENEL_1G_GISM", "GISS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GEMIS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GETIS", false, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, "08T4E5Y7414012801", "ENEL_2G_GEMIS", "GESIS", false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetCheckModuleForStandardHesIntegrationKitInstallationCommandSenderData))]
        public async Task WorkOrderService_CheckModuleForStandardHesIntegrationKitInstallationCommandSender_Async(MdmHesPluginKind hesPlugin, IEnumerable<string> enabledModules, string expectedSerialNumber, string expectedHesProtocolCode, string expectedMeterCode, bool expectedEnqueuedCommand, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "CFGNEG", "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IUTD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    foreach (string module in enabledModules)
                        ActivateModule(uow, setupIdn, module);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, expectedSerialNumber, "IT017E90000001", setupMmuDmon, setupDmof, hesPlugin, null, null, expectedHesProtocolCode, null);
                    var toInstallMse = SampleORM.BuildSampleMSE(setupService, uow.Context, setupIdn, "00000000001");
                    toInstallMse = SampleORM.CreateSampleMSE(uow, toInstallMse);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;
                    string tariffCode = "TARIFFCODE";

                    BuildDefaultCommandSettings(uow, setupCompany.Id);

                    WorkOrderRequestV1 request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .InstallationForSecondGenerationDeviceOfElectricService(expectedMeterCode);

                    string expectedCommandCode = MdmCommandCode.Installation;

                    request.SupplyPointGroup = "SUPGRP0001";
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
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
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    var wo = loadWorkOrder();
                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    var queueCommands = uow.Telemanagement.MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(hesPlugin, 1000);
                    AssertTrue(queueCommands.Count == 1);
                    AssertTrue(queueCommands.First().Command.HesTicket.Value == cmdWo.HesTicket.Value);

                    var enqueuingResponse = queueCommands.First().EnqueuingResponse;
                    if (expectedEnqueuedCommand)
                    {
                        AssertTrue(enqueuingResponse.Status == MdmCommandRequestedStatus.Delivered);
                    }
                    else
                    {
                        AssertTrue(enqueuingResponse.Status == MdmCommandRequestedStatus.Failed);
                    }

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }


        public static IEnumerable<object[]> GetAtlanticaUnplannedOrder_Data()
        {
            yield return new object[] { true, CancellationToken.None };
            yield return new object[] { false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetAtlanticaUnplannedOrder_Data))]
        public async Task WorkOrderService_HesUnplannedEmergencySubstitutionOrder_Atlantica_Async(bool unplannedOrderResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCACTH", "M_IUTD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, null, null);
                    var toInstallMse = SampleORM.BuildSampleMSE(setupService, uow.Context, setupIdn, "00000000001");
                    toInstallMse = SampleORM.CreateSampleMSE(uow, toInstallMse);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime executionTimestamp = DateTime.Now.AddHours(-12);
                    string unplannedOrderRequestId = Guid.NewGuid().ToString();
                    string removalCause = "CAUSALERIM";
                    string tariffCode = "TARIFFCODE";
                    uint primaryElementRatioTransformer = 125;
                    uint secondaryElementRatioTransformer = 5;

                    var request = SampleStandardHesIntegration.BuildUnplannedOrderRequest(
                        unplannedOrderRequestId,
                        unplannedOrderResult,
                        MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.WorkOrderCode.EmergencySubstitution,
                        woSetup.SupplyPoint.Code,
                        toInstallMse.CODMSE,
                        woSetup.Device.SerialNumber,
                        setupIdnex,
                        removalCause,
                        MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterType.GISM);

                    if (unplannedOrderResult)
                    {
                        request.Create.EmergencySubstitution.RemovedMeterInventoryStatus = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterInventoryStatusType.Dismissed;
                        request.Create.EmergencySubstitution.Parameters.ReductionFactor = "100";
                        request.Create.EmergencySubstitution.Parameters.Tariffs = new MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.Tariffs() { TariffCode = tariffCode };
                        request.Create.EmergencySubstitution.Parameters.PrimaryElementRatioTransformer = primaryElementRatioTransformer;
                        request.Create.EmergencySubstitution.Parameters.PrimaryElementRatioTransformerSpecified = true;
                        request.Create.EmergencySubstitution.Parameters.SecondaryElementRatioTransformer = secondaryElementRatioTransformer;
                        request.Create.EmergencySubstitution.Parameters.SecondaryElementRatioTransformerSpecified = true;
                    }

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var queuetxtMessage = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.UnplannedOrderRequestQueueName,
                        Value = SampleStandardHesIntegration.ConvertToRawValue(request),
                    };
                    var requestInfo = uow.AtlanticaService.ParseRequest(queuetxtMessage);

                    AssertTrue(requestInfo.RequestResult == unplannedOrderResult);
                    AssertTrue(requestInfo.RequestId == unplannedOrderRequestId);
                    AssertTrue(requestInfo.CompanyCode == request.CompanyCode);
                    AssertTrue(requestInfo.ValidationResult.Value);

                    Func<List<M_PROCACTEx>> searchWorkOrderActions = () =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select M_PROCACT.*, M_PROC.KS as M_PROC_KS from M_PROCACT left join M_PROC on M_PROCACT.IDN=M_PROC.IDN and M_PROCACT.KPROC= M_PROC.KPROC");
                        var procactItems = qb.Search<M_PROCACTEx>();
                        return procactItems;
                    };

                    Func<List<M_PROCACT>> searchProcessedWorkOrderActions = () =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select M_PROCACTH.* from M_PROCACTH");
                        var procactItems = qb.Search<M_PROCACT>();
                        return procactItems;
                    };

                    var actions = searchWorkOrderActions();

                    AssertTrue(actions.IsNullOrEmpty());

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { RequestId = new TrnStringArrayFilter(unplannedOrderRequestId) }, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1()).First();
                    };

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);
                    AssertTrue(wo.ErpCode == MdmWorkOrderSoftwareCode.HesGeneric);
                    AssertTrue(wo.Flow == MdmWorkOrderFlow.Reti);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);
                    AssertTrue(wo.ErpCode == MdmWorkOrderSoftwareCode.HesGeneric);
                    AssertTrue(wo.Flow == MdmWorkOrderFlow.Reti);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    var command = loadPrimaryCommand();

                    AssertTrue(command.RequestAnswerContent?.Raw == null);
                    AssertTrue(command.RequestAnswerDate == null);

                    if (unplannedOrderResult)
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                        AssertTrue(wo.DeviceId == woSetup.Device.Id);
                        AssertTrue(wo.DeviceSerialNumber == woSetup.Device.SerialNumber);
                        AssertTrue(wo.SupplyPointId == woSetup.SupplyPoint.Id);
                        AssertTrue(wo.SupplyPointCode == woSetup.SupplyPoint.Code);

                        AssertTrue(command.Status == MdmCommandStatus.Completed);
                        AssertTrue(command.Code == MdmCommandCode.EmergencySubstitution);
                        AssertTrue(command.DeviceId == woSetup.Device.Id);
                        AssertTrue(command.AdditionalDeviceId == toInstallMse.GetId(uow.Encryptor));

                        var mdmwOutcome = serviceWo.BuildHesUnplannedWorkOrderOutcomeForTerranovaWorkForce(wo);

                        Validate(mdmwOutcome.ExecutionDate, request.Create.ExecutionTimestamp);
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                        AssertTrue(mdmwOutcome.ExternalId == request.RequestId);
                        AssertTrue(mdmwOutcome.OperationalUnitExternalId == request.Create.WorkForceInfo.OperationalUnitId);
                        AssertTrue(mdmwOutcome.OperatorExternalId == request.Create.WorkForceInfo.OperatorId);
                        AssertTrue(mdmwOutcome.Removal.MeterStatusAfterRemoval == Abstractions.V1.Erp.Reti.WorkOrders.MeterStatus.Dismissed);
                        AssertTrue(mdmwOutcome.Removal.RemovalCause == removalCause);
                        AssertTrue(!mdmwOutcome.Installation.Readings.IsNullOrEmpty());
                        AssertTrue(mdmwOutcome.Installation.MeterCode == toInstallMse.CODMSE);
                        AssertTrue(mdmwOutcome.Installation.PrimaryElementRatioTransformer == primaryElementRatioTransformer); ;
                        AssertTrue(mdmwOutcome.Installation.SecondaryElementRatioTransformer == secondaryElementRatioTransformer);
                        AssertTrue(mdmwOutcome.Installation.ExecutedActivation.Value);

                        repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                        {
                            Id = wo.Id,
                            CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                            Result = true,
                            Status = wo.Status,
                            EndDate = DateTime.Now,
                            LastEditingDate = DateTime.Now,
                            OutcomeDate = DateTime.Now,
                            OutcomeRawContent = "ORC",
                            SentDate = DateTime.Now,
                            SentRawContent = "SRC",
                        });

                        wo = loadWorkOrder();

                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                        var currentIutd = M_IUTDDB.LoadCurrent(setupIdn, woSetup.Ute.KUT, MdmSupplyPointDataCode.TariffConfiguration, uow);
                        var valIutd = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(currentIutd.VAL, uow.Context);

                        AssertTrue(tariffCode == valIutd.TariffCode);
                    }
                    else
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);
                    }

                    actions = searchWorkOrderActions();
                    AssertTrue(actions.Count == 1);
                    var action = actions[0];

                    Assert.True(action.TYPA == MdmWorkOrderAction.HesUnplannedOrderResponse);
                    Assert.True(action.TYPPLG == MdmHesPluginKind.Atlantica.GetDbValue());

                    var responseContent = action.DAT.DeserializeJson<WorkOrderResponseV1>(uow.Context);

                    AssertTrue(responseContent.RequestId == unplannedOrderRequestId);
                    AssertTrue(responseContent.WorkOrderId == wo.Id);
                    AssertTrue(!responseContent.ResponseId.IsNullOrEmpty());
                    AssertTrue(responseContent.Result);
                    AssertTrue(responseContent.CompanyCode == request.CompanyCode);
                    AssertTrue(responseContent.FailureInfo == null || responseContent.FailureInfo.Code.IsNullOrEmpty());

                    command = loadPrimaryCommand();
                    AssertTrue(responseContent.CommandId == command.Id);

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);
                    AssertTrue(enqueueResult.Item1 == 1);

                    actions = searchWorkOrderActions();
                    AssertTrue(actions.Count == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));

                    AssertTrue(queueCommand.Command.IsResponse);
                    AssertTrue(queueCommand.Command.Code == MdmCommandResponseCode.UnplannedOrder);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.HesQueueMessage.Value);

                    var orderResponse = queueCommand.EnqueuingResponse.HesQueueMessage.Value.DeserializeXml<UnplannedOrderResponse>();

                    AssertTrue(orderResponse.CompanyCode == request.CompanyCode);
                    AssertTrue(orderResponse.RequestId == unplannedOrderRequestId);
                    AssertTrue(orderResponse.Outcome == MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.OutcomeType.Success);

                    command = loadPrimaryCommand();

                    AssertTrue(queueCommand.Command.LinkedCommandId == command.Id);

                    uow.UpdateAndLogSuccessfulSentCommand(queueCommand);

                    command = loadPrimaryCommand();

                    AssertTrue(!command.RequestAnswerContent.Raw.IsNullOrEmpty());
                    AssertTrue(command.RequestAnswerDate.HasValue);

                    actions = searchWorkOrderActions();
                    AssertTrue(actions.Count == 0);
                    var processedActions = searchProcessedWorkOrderActions();
                    AssertTrue(processedActions.Count == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetAtlanticaUnplannedOrder_Data))]
        public async Task WorkOrderService_NotValidHesUnplannedRequest_Atlantica_Async(bool unplannedOrderResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCACTH");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, null, null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime executionTimestamp = DateTime.Now.AddHours(-12);
                    string unplannedOrderRequestId = Guid.NewGuid().ToString();

                    var request = SampleStandardHesIntegration.BuildUnplannedOrderRequest(
                        unplannedOrderRequestId,
                        unplannedOrderResult,
                        MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.WorkOrderCode.EmergencySubstitution,
                        null,
                        null,
                        null,
                        setupIdnex);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var queuetxtMessage = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.UnplannedOrderRequestQueueName,
                        Value = SampleStandardHesIntegration.ConvertToRawValue(request),
                    };
                    var requestInfo = uow.AtlanticaService.ParseRequest(queuetxtMessage);

                    AssertTrue(requestInfo.RequestResult == unplannedOrderResult);
                    AssertTrue(requestInfo.RequestId == unplannedOrderRequestId);
                    AssertTrue(requestInfo.CompanyCode == request.CompanyCode);
                    AssertTrue(!requestInfo.ValidationResult.Value);

                    Func<List<M_PROCACTEx>> searchWorkOrderActions = () =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select M_PROCACT.*, M_PROC.KS as M_PROC_KS from M_PROCACT left join M_PROC on M_PROCACT.IDN=M_PROC.IDN and M_PROCACT.KPROC= M_PROC.KPROC");
                        var procactItems = qb.Search<M_PROCACTEx>();
                        return procactItems;
                    };

                    Func<List<M_PROCACT>> searchProcessedWorkOrderActions = () =>
                    {
                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select M_PROCACTH.* from M_PROCACTH");
                        var procactItems = qb.Search<M_PROCACT>();
                        return procactItems;
                    };

                    var woItems = serviceWo.SearchForExtended(new WorkOrderV1Filters() { RequestId = new TrnStringArrayFilter(unplannedOrderRequestId) }, new TrnSearchSettingsV1());

                    AssertTrue(woItems.Count == 0);

                    var actions = searchWorkOrderActions();
                    AssertTrue(actions.Count == 1);
                    var action = actions[0];

                    Assert.True(action.TYPA == MdmWorkOrderAction.HesUnplannedOrderResponse);
                    Assert.True(action.TYPPLG == MdmHesPluginKind.Atlantica.GetDbValue());

                    var responseContent = action.DAT.DeserializeJson<WorkOrderResponseV1>(uow.Context);

                    AssertTrue(responseContent.RequestId == unplannedOrderRequestId);
                    AssertTrue(responseContent.WorkOrderId.IsNullOrEmpty());
                    AssertTrue(!responseContent.ResponseId.IsNullOrEmpty());
                    AssertTrue(responseContent.Result == false);
                    AssertTrue(responseContent.CompanyCode == request.CompanyCode);
                    AssertTrue(responseContent.FailureInfo.Code == StandardHesIntegrationV1GenericErrors.GE01Info.Item1);

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);
                    AssertTrue(enqueueResult.Item1 == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));

                    AssertTrue(queueCommand.Command.IsResponse);
                    AssertTrue(queueCommand.Command.Code == MdmCommandResponseCode.UnplannedOrder);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.HesQueueMessage.Value);

                    var orderResponse = queueCommand.EnqueuingResponse.HesQueueMessage.Value.DeserializeXml<UnplannedOrderResponse>();

                    AssertTrue(orderResponse.CompanyCode == request.CompanyCode);
                    AssertTrue(orderResponse.RequestId == unplannedOrderRequestId);
                    AssertTrue(orderResponse.Outcome == MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.OutcomeType.Failed);
                    AssertTrue(queueCommand.Command.LinkedCommandId.IsNullOrEmpty());

                    uow.UpdateAndLogSuccessfulSentCommand(queueCommand);

                    actions = searchWorkOrderActions();
                    AssertTrue(actions.Count == 0);
                    var processedActions = searchProcessedWorkOrderActions();
                    AssertTrue(processedActions.Count == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public async Task WorkOrderService_TerranovaReadingsDataReadingWorkForceOrder_Atlantica_Async(bool hesCommandResult, bool buildMdmmNotificationFromOrder)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IREAP");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, "ENEL_2G_GEMIS", null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;
                    string expectedCommandCode = MdmCommandCode.CompleteMeasuresReading;

                    WorkOrderRequestV1 request = WorkOrders
                        .Request(setupService, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                        .DataReadingLastBillingPeriodElectricService();
                    request.SupplyPointGroup = "SUPGRP0001";
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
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
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);
                    AssertTrue(enqueueResult.Item1 == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand.Command.HesTicket.Value == cmdWo.HesTicket.Value);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    var xmlReEquest = hesQueueMessage.Value.DeserializeXml<CustomerManagementOrderRequest>();

                    var cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.CompleteMeasuresReading;
                    AssertTrue(xmlReEquest.Create.WorkOrderCode == cmoCode);
                    AssertTrue(xmlReEquest.Create.CompleteMeasuresReading.MeterSerialNumber == request.DeviceSerialNumber);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = queueCommand.Command.Id, RawContent = null, Ticket = queueCommand.Command.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                        sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(cmdWo.HesTicket.Value.ToString(), hesCommandResult, hesCommandResult ? null : new FailureInfoV1() { Code = "GE01", Message = "Non-compliant XML" }),
                    };
                    uow.AtlanticaService.ParseResponse(response);

                    cmdWo = loadPrimaryCommand();

                    if (hesCommandResult)
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Pending);
                    }
                    else
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Failed);
                    }

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    if (hesCommandResult)
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                        var wfoInfo = new WorkForceOrderInfoV1()
                        {
                            OperationalUnitExternalId = request.WorkForceInfo.OperationalUnitExternalId,
                            OperatorExternalId = request.WorkForceInfo.OperatorExternalId,
                        };

                        var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(cmdWo.HesTicket.Value.ToString(), true, null, cmoCode, true, request.DeviceSerialNumber, null, wfoInfo);

                        var publish = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                            Value = publishItem.SerializeAsXml(Encoding.UTF8)
                        };

                        uow.AtlanticaService.ParsePublish(publish);

                        cmdWo = loadPrimaryCommand();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Received);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        cmdWo = loadPrimaryCommand();
                        wo = loadWorkOrder();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);
                        AssertTrue(cmdWo.AdditionalDeviceId.IsNullOrEmpty());

                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);
                    }
                    else
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);
                    }

                    if (buildMdmmNotificationFromOrder)
                    {
                        var workOrderNotificationsOutcomes = new List<InternalSentWorkOrderNotificationOutcomeV1>();

                        var workOrderDataReadingContent = wo.ExternalContent.Request.Content.Raw.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(uow.Context);

                        workOrderDataReadingContent.FillSpecializedContentWithDefaultData(wo.RequestedStartDate, wo.StartDate, wo.DueDate);

                        var outcome = serviceWo.GetReadingsData(wo, workOrderDataReadingContent);

                        var workOrderNotificationOutcome = new InternalSentWorkOrderNotificationOutcomeV1
                        {
                            Id = wo.Id,
                            Status = outcome.WorkOrderResult ? MdmWorkOrderStatus.Completed : MdmWorkOrderStatus.Failed,
                            SentRawContent = outcome?.ReadingsData.TrySerializeAsJson(uow.Context),
                        };

                        workOrderNotificationOutcome.LastEditingDate = dtNow;
                        workOrderNotificationOutcome.EndDate = dtNow;
                        workOrderNotificationOutcome.SentDate = dtNow;
                        workOrderNotificationOutcome.OutcomeDate = dtNow;

                        workOrderNotificationOutcome.CommunicationStatus = workOrderNotificationOutcome.HasReadings ?? true ? MdmWorkOrderMacroPhaseStatus.Completed : MdmWorkOrderMacroPhaseStatus.Disabled;
                        workOrderNotificationOutcome.Result = true;

                        if (workOrderNotificationOutcome.Status != MdmWorkOrderStatus.Completed)
                        {
                            workOrderNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1
                            {
                                Code = MdmWorkOrderErrorCode.NoDataRetrieved
                            };
                        }

                        workOrderNotificationsOutcomes.Add(workOrderNotificationOutcome);

                        repoWorkOrders.UpdateForNotificationsOutcomes(workOrderNotificationsOutcomes);

                        wo = loadWorkOrder();

                        if (hesCommandResult)
                        {
                            AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                            AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        }
                        else
                        {
                            AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);
                            AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        }

                        var qb = uow.CreateQueryBuilder();
                        qb.Append("select IDN, KPROC, FST, FSTP3, DATCRS from M_PROC");
                        var notificationInfos = qb.Search<M_PROC_SENT_NOTIFICATION_OUTCOME>();
                        var notificationInfo = notificationInfos.Single();

                        List<ReadingData> readingData = notificationInfo.Datcrs.DeserializeJson<List<ReadingData>>(uow.Context);
                        Assert.Equal(2, readingData.Count);

                        if (hesCommandResult)
                        {
                            var readingDataN = readingData.Where(item => item.Esito == "N" && item.RequestId == wo.RequestId && item.MeterSerialNumber == woSetup.Device.SerialNumber).Single();
                            Assert.Equal(OriginValue.RROCampoTelegestore, readingDataN.Origin);

                            var readingDataP = readingData.Where(item => item.Esito == "P" && item.RequestId == wo.RequestId && item.MeterSerialNumber == woSetup.Device.SerialNumber).Single();
                            Assert.Equal(OriginValue.RROCampoTelegestore, readingDataP.Origin);
                        }
                        else
                        {
                            Assert.Equal(2, readingData.Where(item => item.Esito == "N" && item.RequestId == wo.RequestId && item.MeterSerialNumber == woSetup.Device.SerialNumber).Count());
                        }
                    }
                    else
                    {
                        repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                        {
                            Id = wo.Id,
                            CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                            Result = true,
                            Status = MdmWorkOrderStatus.Completed,
                            EndDate = DateTime.Now,
                            LastEditingDate = DateTime.Now,
                            OutcomeDate = DateTime.Now,
                            OutcomeRawContent = "ORC",
                            SentDate = DateTime.Now,
                            SentRawContent = "SRC",
                        });

                        wo = loadWorkOrder();

                        AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    }

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact]
        public async Task WorkOrderService_TerranovaReadingsDataReadingLoadProfilesWorkForceOrder_Atlantica_Async()
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IREAP", "M_ILPQP");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, "ENEL_2G_GEMIS", null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;
                    string expectedCommandCode = MdmCommandCode.CompleteMeasuresReading;

                    WorkOrderRequestV1 request = WorkOrders
                        .Request(setupService, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                        .DataReadingLastBillingPeriodElectricService();
                    request.SupplyPointGroup = "SUPGRP0001";
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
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
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);
                    AssertTrue(enqueueResult.Item1 == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand.Command.HesTicket.Value == cmdWo.HesTicket.Value);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    var xmlReEquest = hesQueueMessage.Value.DeserializeXml<CustomerManagementOrderRequest>();

                    var cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.CompleteMeasuresReading;
                    AssertTrue(xmlReEquest.Create.WorkOrderCode == cmoCode);
                    AssertTrue(xmlReEquest.Create.CompleteMeasuresReading.MeterSerialNumber == request.DeviceSerialNumber);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = queueCommand.Command.Id, RawContent = null, Ticket = queueCommand.Command.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                        sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(cmdWo.HesTicket.Value.ToString(), true),
                    };
                    uow.AtlanticaService.ParseResponse(response);

                    cmdWo = loadPrimaryCommand();

                    AssertTrue(cmdWo.Status == MdmCommandStatus.Pending);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var wfoInfo = new WorkForceOrderInfoV1()
                    {
                        OperationalUnitExternalId = request.WorkForceInfo.OperationalUnitExternalId,
                        OperatorExternalId = request.WorkForceInfo.OperatorExternalId,
                    };

                    var lpSamples = "357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|1$419|1$433|1$428|1$419|1$417|1$415|1$420|2$429|2$415|2$417|2$417|2$412|2$428|2$424|2$409|3$406|3$400|3$404|3$411|3$403|3$392|3$391|3$413|3$410|3$431|4$421|4$421|5$419|5$426|5$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0$428|0$417|0$415|0$413|0$402|0$451|0$450|0$413|0";
                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(cmdWo.HesTicket.Value.ToString(), true, null, cmoCode, true, request.DeviceSerialNumber, null, wfoInfo, loadProfileSamples: lpSamples);
                    var lpSampleItems = lpSamples.Split('$');
                    var sampleValues = new List<float?>();
                    var sampleChecks = new List<MdmLoadProfileValidityRawData?>();
                    foreach (var item in lpSampleItems)
                    {
                        var itemVals = item.Split('|');
                        sampleValues.Add(itemVals[0].TryParseAsFloat());
                        sampleChecks.Add(StandardHesIntegrationV1XmlMappingHelper.MapLoadProfilesSampleValidity(itemVals[1]));
                    }
                    Assert.True(sampleValues.Count >= 96 && sampleValues.Count == sampleChecks.Count);

                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };

                    uow.AtlanticaService.ParsePublish(publish);

                    cmdWo = loadPrimaryCommand();

                    AssertTrue(cmdWo.Status == MdmCommandStatus.Received);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    cmdWo = loadPrimaryCommand();
                    wo = loadWorkOrder();

                    AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);
                    AssertTrue(cmdWo.AdditionalDeviceId.IsNullOrEmpty());

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                    {
                        Id = wo.Id,
                        CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                        Result = true,
                        Status = MdmWorkOrderStatus.Completed,
                        EndDate = DateTime.Now,
                        LastEditingDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeRawContent = "ORC",
                        SentDate = DateTime.Now,
                        SentRawContent = "SRC",
                    });

                    wo = loadWorkOrder();

                    AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    var qb = uow.CreateQueryBuilder();
                    foreach (var expectedLP in publishItem.Execution.Measures.LoadProfiles)
                    {
                        qb.AppendSelectQuery<M_ILPQP>();
                        qb.AddFilterClause(new TrnStringFilter() { Value = setupSinfo.IDN }, "IDN");
                        qb.AddFilterClause(new TrnStringFilter() { Value = woSetup.Mse.KSE }, "KSE");
                        switch (expectedLP.PhysicalQuantity)
                        {
                            case MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedActiveEnergy:
                                qb.AddFilterClause(new TrnEnumFilter<MdmQuarterHourLoadProfileMeasureType>() { Value = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import }, "TYPQ");
                                break;
                            case MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ExportedActiveEnergy:
                                qb.AddFilterClause(new TrnEnumFilter<MdmQuarterHourLoadProfileMeasureType>() { Value = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export }, "TYPQ");
                                break;
                            case MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy:
                                qb.AddFilterClause(new TrnEnumFilter<MdmQuarterHourLoadProfileMeasureType>() { Value = MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import }, "TYPQ");
                                break;
                        }
                        var ilpqps = qb.Search<M_ILPQP>();
                        var ilpq = ilpqps.Single();

                        var cArr = sampleChecks.ToArray();
                        var vArr = sampleValues.ToArray();
                        Assert.True(
                             cArr[0] == ilpq.C0015 && cArr[1] == ilpq.C0030 && cArr[2] == ilpq.C0045 && cArr[3] == ilpq.C0100 &&
                             cArr[4] == ilpq.C0115 && cArr[5] == ilpq.C0130 && cArr[6] == ilpq.C0145 && cArr[7] == ilpq.C0200 &&
                             cArr[8] == ilpq.C0215 && cArr[9] == ilpq.C0230 && cArr[10] == ilpq.C0245 && cArr[11] == ilpq.C0300 &&
                             cArr[12] == ilpq.C0315 && cArr[13] == ilpq.C0330 && cArr[14] == ilpq.C0345 && cArr[15] == ilpq.C0400 &&
                             cArr[16] == ilpq.C0415 && cArr[17] == ilpq.C0430 && cArr[18] == ilpq.C0445 && cArr[19] == ilpq.C0500 &&
                             cArr[20] == ilpq.C0515 && cArr[21] == ilpq.C0530 && cArr[22] == ilpq.C0545 && cArr[23] == ilpq.C0600 &&
                             cArr[24] == ilpq.C0615 && cArr[25] == ilpq.C0630 && cArr[26] == ilpq.C0645 && cArr[27] == ilpq.C0700 &&
                             cArr[28] == ilpq.C0715 && cArr[29] == ilpq.C0730 && cArr[30] == ilpq.C0745 && cArr[31] == ilpq.C0800 &&
                             cArr[32] == ilpq.C0815 && cArr[33] == ilpq.C0830 && cArr[34] == ilpq.C0845 && cArr[35] == ilpq.C0900 &&
                             cArr[36] == ilpq.C0915 && cArr[37] == ilpq.C0930 && cArr[38] == ilpq.C0945 && cArr[39] == ilpq.C1000 &&
                             cArr[40] == ilpq.C1015 && cArr[41] == ilpq.C1030 && cArr[42] == ilpq.C1045 && cArr[43] == ilpq.C1100 &&
                             cArr[44] == ilpq.C1115 && cArr[45] == ilpq.C1130 && cArr[46] == ilpq.C1145 && cArr[47] == ilpq.C1200 &&
                             cArr[48] == ilpq.C1215 && cArr[49] == ilpq.C1230 && cArr[50] == ilpq.C1245 && cArr[51] == ilpq.C1300 &&
                             cArr[52] == ilpq.C1315 && cArr[53] == ilpq.C1330 && cArr[54] == ilpq.C1345 && cArr[55] == ilpq.C1400 &&
                             cArr[56] == ilpq.C1415 && cArr[57] == ilpq.C1430 && cArr[58] == ilpq.C1445 && cArr[59] == ilpq.C1500 &&
                             cArr[60] == ilpq.C1515 && cArr[61] == ilpq.C1530 && cArr[62] == ilpq.C1545 && cArr[63] == ilpq.C1600 &&
                             cArr[64] == ilpq.C1615 && cArr[65] == ilpq.C1630 && cArr[66] == ilpq.C1645 && cArr[67] == ilpq.C1700 &&
                             cArr[68] == ilpq.C1715 && cArr[69] == ilpq.C1730 && cArr[70] == ilpq.C1745 && cArr[71] == ilpq.C1800 &&
                             cArr[72] == ilpq.C1815 && cArr[73] == ilpq.C1830 && cArr[74] == ilpq.C1845 && cArr[75] == ilpq.C1900 &&
                             cArr[76] == ilpq.C1915 && cArr[77] == ilpq.C1930 && cArr[78] == ilpq.C1945 && cArr[79] == ilpq.C2000 &&
                             cArr[80] == ilpq.C2015 && cArr[81] == ilpq.C2030 && cArr[82] == ilpq.C2045 && cArr[83] == ilpq.C2100 &&
                             cArr[84] == ilpq.C2115 && cArr[85] == ilpq.C2130 && cArr[86] == ilpq.C2145 && cArr[87] == ilpq.C2200 &&
                             cArr[88] == ilpq.C2215 && cArr[89] == ilpq.C2230 && cArr[90] == ilpq.C2245 && cArr[91] == ilpq.C2300 &&
                             cArr[92] == ilpq.C2315 && cArr[93] == ilpq.C2330 && cArr[94] == ilpq.C2345 && cArr[95] == ilpq.C2400);

                        Assert.True(
                            vArr[0] == ilpq.H0015 && vArr[1] == ilpq.H0030 && vArr[2] == ilpq.H0045 && vArr[3] == ilpq.H0100 &&
                            vArr[4] == ilpq.H0115 && vArr[5] == ilpq.H0130 && vArr[6] == ilpq.H0145 && vArr[7] == ilpq.H0200 &&
                            vArr[8] == ilpq.H0215 && vArr[9] == ilpq.H0230 && vArr[10] == ilpq.H0245 && vArr[11] == ilpq.H0300 &&
                            vArr[12] == ilpq.H0315 && vArr[13] == ilpq.H0330 && vArr[14] == ilpq.H0345 && vArr[15] == ilpq.H0400 &&
                            vArr[16] == ilpq.H0415 && vArr[17] == ilpq.H0430 && vArr[18] == ilpq.H0445 && vArr[19] == ilpq.H0500 &&
                            vArr[20] == ilpq.H0515 && vArr[21] == ilpq.H0530 && vArr[22] == ilpq.H0545 && vArr[23] == ilpq.H0600 &&
                            vArr[24] == ilpq.H0615 && vArr[25] == ilpq.H0630 && vArr[26] == ilpq.H0645 && vArr[27] == ilpq.H0700 &&
                            vArr[28] == ilpq.H0715 && vArr[29] == ilpq.H0730 && vArr[30] == ilpq.H0745 && vArr[31] == ilpq.H0800 &&
                            vArr[32] == ilpq.H0815 && vArr[33] == ilpq.H0830 && vArr[34] == ilpq.H0845 && vArr[35] == ilpq.H0900 &&
                            vArr[36] == ilpq.H0915 && vArr[37] == ilpq.H0930 && vArr[38] == ilpq.H0945 && vArr[39] == ilpq.H1000 &&
                            vArr[40] == ilpq.H1015 && vArr[41] == ilpq.H1030 && vArr[42] == ilpq.H1045 && vArr[43] == ilpq.H1100 &&
                            vArr[44] == ilpq.H1115 && vArr[45] == ilpq.H1130 && vArr[46] == ilpq.H1145 && vArr[47] == ilpq.H1200 &&
                            vArr[48] == ilpq.H1215 && vArr[49] == ilpq.H1230 && vArr[50] == ilpq.H1245 && vArr[51] == ilpq.H1300 &&
                            vArr[52] == ilpq.H1315 && vArr[53] == ilpq.H1330 && vArr[54] == ilpq.H1345 && vArr[55] == ilpq.H1400 &&
                            vArr[56] == ilpq.H1415 && vArr[57] == ilpq.H1430 && vArr[58] == ilpq.H1445 && vArr[59] == ilpq.H1500 &&
                            vArr[60] == ilpq.H1515 && vArr[61] == ilpq.H1530 && vArr[62] == ilpq.H1545 && vArr[63] == ilpq.H1600 &&
                            vArr[64] == ilpq.H1615 && vArr[65] == ilpq.H1630 && vArr[66] == ilpq.H1645 && vArr[67] == ilpq.H1700 &&
                            vArr[68] == ilpq.H1715 && vArr[69] == ilpq.H1730 && vArr[70] == ilpq.H1745 && vArr[71] == ilpq.H1800 &&
                            vArr[72] == ilpq.H1815 && vArr[73] == ilpq.H1830 && vArr[74] == ilpq.H1845 && vArr[75] == ilpq.H1900 &&
                            vArr[76] == ilpq.H1915 && vArr[77] == ilpq.H1930 && vArr[78] == ilpq.H1945 && vArr[79] == ilpq.H2000 &&
                            vArr[80] == ilpq.H2015 && vArr[81] == ilpq.H2030 && vArr[82] == ilpq.H2045 && vArr[83] == ilpq.H2100 &&
                            vArr[84] == ilpq.H2115 && vArr[85] == ilpq.H2130 && vArr[86] == ilpq.H2145 && vArr[87] == ilpq.H2200 &&
                            vArr[88] == ilpq.H2215 && vArr[89] == ilpq.H2230 && vArr[90] == ilpq.H2245 && vArr[91] == ilpq.H2300 &&
                            vArr[92] == ilpq.H2315 && vArr[93] == ilpq.H2330 && vArr[94] == ilpq.H2345 && vArr[95] == ilpq.H2400
                            );
                    }

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetTerranovaReadingsDataReadingWorkForceOrder_ExternalHesFlow_Data()
        {
            yield return new object[] { true, CancellationToken.None };
            yield return new object[] { false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTerranovaReadingsDataReadingWorkForceOrder_ExternalHesFlow_Data))]
        public async Task WorkOrderService_TerranovaReadingsMassiveDataReadingWorkForceOrder_Atlantica_Async(bool hesCommandResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IREAP");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, "ENEL_2G_GEMIS", null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;
                    string expectedCommandCode = MdmCommandCode.CompleteMeasuresReading;

                    MassiveWorkOrderRequestV1 request = new MassiveWorkOrderRequestV1();
                    request.Code = MdmWorkOrderCode.DataReading;
                    var content = new WorkOrderDataReadingElectricContentV1()
                    {
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Previous,
                        Code = MdmDataReadingCode.Totalizers,
                    };
                    request.Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(uow.Context),
                    };
                    request.Service = MdmServiceKind.Electric;
                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.ExternalCompanyCode = setupSinfo.IDNEX;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;
                    request.WorkOrderRequests = new List<WorkOrderRequestMainInfoV1>
                    {
                        new WorkOrderRequestMainInfoV1()
                        {
                            DeviceSerialNumber = woSetup.Device.SerialNumber,
                            RequestId = "REQ1",
                            SupplyPointCode = woSetup.SupplyPoint.Code,
                            SupplyPointGroup = "SUPGRP0001",
                            WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo()
                        },
                    };

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForMassiveExternalApi(request);
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data[0].DataItem.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);
                    AssertTrue(enqueueResult.Item1 == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand.Command.HesTicket.Value == cmdWo.HesTicket.Value);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    var xmlReEquest = hesQueueMessage.Value.DeserializeXml<CustomerManagementOrderRequest>();

                    var cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.CompleteMeasuresReading;
                    AssertTrue(xmlReEquest.Create.WorkOrderCode == cmoCode);
                    AssertTrue(xmlReEquest.Create.CompleteMeasuresReading.MeterSerialNumber == request.WorkOrderRequests[0].DeviceSerialNumber);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = queueCommand.Command.Id, RawContent = null, Ticket = queueCommand.Command.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                        sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(cmdWo.HesTicket.Value.ToString(), hesCommandResult, hesCommandResult ? null : new FailureInfoV1() { Code = "GE01", Message = "Non-compliant XML" }),
                    };
                    uow.AtlanticaService.ParseResponse(response);

                    cmdWo = loadPrimaryCommand();

                    if (hesCommandResult)
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Pending);
                    }
                    else
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Failed);
                    }

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    if (hesCommandResult)
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                        var wfoInfo = new WorkForceOrderInfoV1()
                        {
                            OperationalUnitExternalId = request.WorkOrderRequests[0].WorkForceInfo.OperationalUnitExternalId,
                            OperatorExternalId = request.WorkOrderRequests[0].WorkForceInfo.OperatorExternalId,
                        };

                        var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(cmdWo.HesTicket.Value.ToString(), true, null, cmoCode, true, request.WorkOrderRequests[0].DeviceSerialNumber, null, wfoInfo);

                        var publish = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                            Value = publishItem.SerializeAsXml(Encoding.UTF8)
                        };

                        uow.AtlanticaService.ParsePublish(publish);

                        cmdWo = loadPrimaryCommand();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Received);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        cmdWo = loadPrimaryCommand();
                        wo = loadWorkOrder();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);
                        AssertTrue(cmdWo.AdditionalDeviceId.IsNullOrEmpty());

                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);
                    }
                    else
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);
                    }

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                    {
                        Id = wo.Id,
                        CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                        Result = true,
                        Status = MdmWorkOrderStatus.Completed,
                        EndDate = DateTime.Now,
                        LastEditingDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeRawContent = "ORC",
                        SentDate = DateTime.Now,
                        SentRawContent = "SRC",
                    });

                    wo = loadWorkOrder();

                    AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetDeviceDataReadingForTotalizersWorkForceOrderResultEnelDataSet()
        {
            yield return new object[] { true, true, CancellationToken.None };
            yield return new object[] { false, true, CancellationToken.None };

            yield return new object[] { true, false, CancellationToken.None };
            yield return new object[] { false, false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetDeviceDataReadingForTotalizersWorkForceOrderResultEnelDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceDeviceDataReadingWorkForceOrderForInstantaneousReadingWithEnelTBAsync(bool cmoResult, bool useTariffConfig, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    string tariffCodeForRequest = null;
                    List<DayTariffConfigurationV1> tariffConfigurationsForRequest = null;

                    if (useTariffConfig)
                    {
                        tariffCodeForRequest = "TAR1";
                        var confForRequest = new List<TariffConfigurationV1>();
                        confForRequest.Add(new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(12, 0, 0) });
                        confForRequest.Add(new TariffConfigurationV1 { Code = "2", EndTime = new TimeSpan(23, 59, 59) });

                        tariffConfigurationsForRequest = new List<DayTariffConfigurationV1>();
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Tuesday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Wednesday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Thursday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Friday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Saturday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Sunday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Holiday, Configurations = confForRequest });
                    }

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                        .DeviceDataReadingTotalizersElectricService(MdmDeviceDataReadingTotalizersKind.Instantaneous, null, tariffCodeForRequest, tariffConfigurationsForRequest);

                    sampleRequest.Value.ExecutionMode = MdmWorkOrderExecutionMode.WorkForce;
                    sampleRequest.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest.Value.ExternalCompanyCode = setupIdnex;
                    sampleRequest.Value.StartDate = DateTime.Today;

                    await TerranovaWorkForceMonoCommandEnelTBCMOWorkForceOrderWorkFlowAsync(uow, sampleRequest.Value, setupIdn, setupIdnex, cancellationToken, null, false, false, false);

                    ValidateNullFinalTariffConfiguration(uow, sampleRequest.Value);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }


        public static IEnumerable<object[]> GetDeviceDataReadingForLoadProfilesWorkForceOrderResultEnelDataSet()
        {
            yield return new object[] { null, null, null, null, CancellationToken.None };
            yield return new object[] { null, new DateTime(2025, 3, 1), new DateTime(2025, 3, 31), null, CancellationToken.None };
            yield return new object[] { null, null, null, (uint?)10, CancellationToken.None };
            yield return new object[] { new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import }, null, null, null, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetDeviceDataReadingForLoadProfilesWorkForceOrderResultEnelDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceDeviceDataReadingWorkForceOrderForLoadProfilesWithEnelTBAsync(List<MdmQuarterHourLoadProfileMeasureType> types, DateTime? from, DateTime? to, uint? depth, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_ELPQ", "M_ELPQR", "M_ILPQP", "M_ILPQPH", "M_ILPQ");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    uint defaultDepth = 38;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                        .DeviceDataReadingLoadProfilesElectricService(types, from, to, depth);

                    sampleRequest.Value.ExecutionMode = MdmWorkOrderExecutionMode.WorkForce;
                    sampleRequest.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest.Value.ExternalCompanyCode = setupIdnex;
                    sampleRequest.Value.StartDate = DateTime.Today;

                    uow.Framework.CreateDefaultCommandSettings((new SINFOKEY() { IDN = setupIdn }).GetId(uow.Encryptor), new Abstractions.V1.SwSettings.DefaultWorkOrderCommandSettingsV1()
                    {
                        LoadProfilesDepthDays = 38,
                    });

                    Dictionary<string, object> tammMobileLoadProfiles = TammMobileOutcome.BuildTammMobileLoadProfiles(DateTime.Today, depth ?? defaultDepth, types);

                    await TerranovaWorkForceMonoCommandEnelTBCMOWorkForceOrderWorkFlowAsync(uow, sampleRequest.Value, setupIdn, setupIdnex, cancellationToken, null, false, false, false, tammMobileLoadProfiles);

                    var wo = uow.WorkOrderV1Service.SearchForExtended(new WorkOrderV1Filters(), new TrnSearchSettingsV1()).First();

                    var tammMobileParameters = wo.ExternalContent.WorkForceOrder.ExecutionData.ReadingParameters.Informations.First(x => x.Code == MdmDataReadingCode.LoadProfiles);

                    AssertTrue(tammMobileParameters.Code == MdmDataReadingCode.LoadProfiles);

                    if (from == null && to == null && depth == null)
                        AssertTrue(tammMobileParameters.Depth == defaultDepth);
                    else
                    {
                        if (depth != null)
                            AssertTrue(tammMobileParameters.Depth == depth);

                        if (from != null)
                        {
                            AssertTrue(tammMobileParameters.From.Value.Year == from.Value.Year);
                            AssertTrue(tammMobileParameters.From.Value.Month == from.Value.Month);
                            AssertTrue(tammMobileParameters.From.Value.Day == from.Value.Day);
                        }

                        if (to != null)
                        {
                            AssertTrue(tammMobileParameters.To.Value.Year == to.Value.Year);
                            AssertTrue(tammMobileParameters.To.Value.Month == to.Value.Month);
                            AssertTrue(tammMobileParameters.To.Value.Day == to.Value.Day);
                        }
                    }

                    AssertObjectsEqual<List<MdmQuarterHourLoadProfileMeasureType>>(tammMobileParameters.QuarterHourLoadProfilePhysicalQuantities, types);

                    var settings = new MdmMassiveProcessingMarkerSettings() { MinValue = 0, MaxValue = 100, CleanupHours = 0, };
                    var massiveProcessorMarker = new MdmMassiveProcessingMarker(settings);
                    var marker = massiveProcessorMarker.GetNextNumeric();
                    var markedItems = M_ILPQPDB.MarkItems(MdmLoadProfileStatus.New, marker, 10000, uow);

                    int tmmDepth = (int)(depth ?? defaultDepth) * (!types.IsNullOrEmpty() ? types.Count : 6);

                    AssertTrue(markedItems == tmmDepth);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetDeviceDataReadingForTotalizersWorkForceOrderResultEnelDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceDeviceDataReadingWorkForceOrderForLastBillingReadingWithEnelTBAsync(bool cmoResult, bool useTariffConfig, CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IUTD", "M_EDED");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    string tariffCodeForRequest = null;
                    List<DayTariffConfigurationV1> tariffConfigurationsForRequest = null;

                    if (useTariffConfig)
                    {
                        tariffCodeForRequest = "TAR1";
                        var confForRequest = new List<TariffConfigurationV1>();
                        confForRequest.Add(new TariffConfigurationV1 { Code = "1", EndTime = new TimeSpan(12, 0, 0) });
                        confForRequest.Add(new TariffConfigurationV1 { Code = "2", EndTime = new TimeSpan(23, 59, 59) });

                        tariffConfigurationsForRequest = new List<DayTariffConfigurationV1>();
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Monday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Tuesday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Wednesday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Thursday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Friday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Saturday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Sunday, Configurations = confForRequest });
                        tariffConfigurationsForRequest.Add(new DayTariffConfigurationV1 { Day = MdmTariffDay.Holiday, Configurations = confForRequest });
                    }

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, "IT017E90000001", "08T4E5K7414012801", uow.Context.Data.Settings.Dto)
                                    .DeviceDataReadingTotalizersElectricService(MdmDeviceDataReadingTotalizersKind.LastBillingPeriod, null, tariffCodeForRequest, tariffConfigurationsForRequest);

                    sampleRequest.Value.ExecutionMode = MdmWorkOrderExecutionMode.WorkForce;
                    sampleRequest.Value.DueDate = DateTime.Today.AddDays(3);
                    sampleRequest.Value.ErpCode = MdmErpCode.TerranovaWorkForce;
                    sampleRequest.Value.ExternalCompanyCode = setupIdnex;
                    sampleRequest.Value.StartDate = DateTime.Today;

                    await TerranovaWorkForceMonoCommandEnelTBCMOWorkForceOrderWorkFlowAsync(uow, sampleRequest.Value, setupIdn, setupIdnex, cancellationToken, null, false, false, false);

                    ValidateNullFinalTariffConfiguration(uow, sampleRequest.Value);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private void ValidateNullFinalTariffConfiguration(IWorkOrderV1UnitOfWork uow, WorkOrderRequestV1 sampleRequest)
        {
            var storedTariffConfiguration = uow.SupplyPointInformations.Load(sampleRequest.Service.Value, sampleRequest.SupplyPointCode, SupplyPointTariffConfigurationPeriod.Current, false, null);
            AssertTrue(storedTariffConfiguration == null);
            var ededItems = GetEdedItems(uow);
            AssertTrue(ededItems.Count() == 0);
        }

        public static IEnumerable<object[]> GetDeviceDataReadingWorkForceOrderResultHesFlowDataSet()
        {
            yield return new object[] { true, CancellationToken.None };
            yield return new object[] { false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetDeviceDataReadingWorkForceOrderResultHesFlowDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceDeviceDataReadingWorkForceOrderForInstantaneousReading_Atlantica_Async(bool hesCommandResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IUTD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, null, null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    BuildDefaultCommandSettings(uow, setupCompany.Id);

                    string expectedCommandCode = MdmCommandCode.CompleteMeasuresReading;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                        .DeviceDataReadingTotalizersElectricService(MdmDeviceDataReadingTotalizersKind.Instantaneous, null);

                    var request = sampleRequest.Value;

                    request.SupplyPointGroup = "SUPGRP0001";
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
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
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);
                    AssertTrue(enqueueResult.Item1 == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand.Command.HesTicket.Value == cmdWo.HesTicket.Value);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    var xmlReEquest = hesQueueMessage.Value.DeserializeXml<CustomerManagementOrderRequest>();

                    var cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.CompleteMeasuresReading;
                    AssertTrue(xmlReEquest.Create.WorkOrderCode == cmoCode);
                    AssertTrue(xmlReEquest.Create.CompleteMeasuresReading.MeterSerialNumber == request.DeviceSerialNumber);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = queueCommand.Command.Id, RawContent = null, Ticket = queueCommand.Command.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                        sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(cmdWo.HesTicket.Value.ToString(), hesCommandResult, hesCommandResult ? null : new FailureInfoV1() { Code = "GE01", Message = "Non-compliant XML" }),
                    };
                    uow.AtlanticaService.ParseResponse(response);

                    cmdWo = loadPrimaryCommand();

                    if (hesCommandResult)
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Pending);
                    }
                    else
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Failed);
                    }

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    if (hesCommandResult)
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                        var wfoInfo = new WorkForceOrderInfoV1()
                        {
                            OperationalUnitExternalId = request.WorkForceInfo.OperationalUnitExternalId,
                            OperatorExternalId = request.WorkForceInfo.OperatorExternalId,
                        };

                        var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(cmdWo.HesTicket.Value.ToString(), true, null, cmoCode, false, request.DeviceSerialNumber, null, wfoInfo);

                        var publish = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                            Value = publishItem.SerializeAsXml(Encoding.UTF8)
                        };

                        uow.AtlanticaService.ParsePublish(publish);

                        cmdWo = loadPrimaryCommand();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Received);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        cmdWo = loadPrimaryCommand();
                        wo = loadWorkOrder();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);

                        var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

                        AssertTrue(mdmwOutcome.Esito == "P");
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                        AssertTrue(mdmwOutcome.OperatorExternalId == request.WorkForceInfo.OperatorExternalId);
                        AssertTrue(mdmwOutcome.OperationalUnitExternalId == request.WorkForceInfo.OperationalUnitExternalId);
                        AssertTrue(!mdmwOutcome.Letture.IsNullOrEmpty());
                    }
                    else
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);

                        var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

                        AssertTrue(mdmwOutcome.Esito == "N");
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                        AssertTrue(mdmwOutcome.Letture.IsNullOrEmpty());
                    }

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                    {
                        Id = wo.Id,
                        CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                        Result = true,
                        Status = wo.Status,
                        EndDate = DateTime.Now,
                        LastEditingDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeRawContent = "ORC",
                        SentDate = DateTime.Now,
                        SentRawContent = "SRC",
                    });

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    ValidateNullFinalTariffConfiguration(uowMain, sampleRequest.Value);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetDeviceDataReadingWorkForceOrderResultHesFlowDataSet))]
        public async Task WorkOrderService_TerranovaWorkForceDeviceDataReadingWorkForceOrderForLastBillingReading_Atlantica_Async(bool hesCommandResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IUTD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, null, null);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    BuildDefaultCommandSettings(uow, setupCompany.Id);

                    string expectedCommandCode = MdmCommandCode.CompleteMeasuresReading;

                    var sampleRequest = WorkOrders.Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                        .DeviceDataReadingTotalizersElectricService(MdmDeviceDataReadingTotalizersKind.LastBillingPeriod, null);

                    var request = sampleRequest.Value;

                    request.SupplyPointGroup = "SUPGRP0001";
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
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
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var enqueueResult = await uow.ApplyPopulateQueueFromDbStrategyAsync(uow.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);
                    AssertTrue(enqueueResult.Item1 == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand.Command.HesTicket.Value == cmdWo.HesTicket.Value);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    var xmlReEquest = hesQueueMessage.Value.DeserializeXml<CustomerManagementOrderRequest>();

                    var cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.CompleteMeasuresReading;
                    AssertTrue(xmlReEquest.Create.WorkOrderCode == cmoCode);
                    AssertTrue(xmlReEquest.Create.CompleteMeasuresReading.MeterSerialNumber == request.DeviceSerialNumber);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = queueCommand.Command.Id, RawContent = null, Ticket = queueCommand.Command.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                        sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(cmdWo.HesTicket.Value.ToString(), hesCommandResult, hesCommandResult ? null : new FailureInfoV1() { Code = "GE01", Message = "Non-compliant XML" }),
                    };
                    uow.AtlanticaService.ParseResponse(response);

                    cmdWo = loadPrimaryCommand();

                    if (hesCommandResult)
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Pending);
                    }
                    else
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Failed);
                    }

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    if (hesCommandResult)
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                        var wfoInfo = new WorkForceOrderInfoV1()
                        {
                            OperationalUnitExternalId = request.WorkForceInfo.OperationalUnitExternalId,
                            OperatorExternalId = request.WorkForceInfo.OperatorExternalId,
                        };

                        var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(cmdWo.HesTicket.Value.ToString(), true, null, cmoCode, false, request.DeviceSerialNumber, null, wfoInfo);

                        var publish = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                            Value = publishItem.SerializeAsXml(Encoding.UTF8)
                        };

                        uow.AtlanticaService.ParsePublish(publish);

                        cmdWo = loadPrimaryCommand();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Received);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        cmdWo = loadPrimaryCommand();
                        wo = loadWorkOrder();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);

                        var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

                        AssertTrue(mdmwOutcome.Esito == "P");
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                        AssertTrue(mdmwOutcome.OperatorExternalId == request.WorkForceInfo.OperatorExternalId);
                        AssertTrue(mdmwOutcome.OperationalUnitExternalId == request.WorkForceInfo.OperationalUnitExternalId);
                        AssertTrue(!mdmwOutcome.Letture.IsNullOrEmpty());
                    }
                    else
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);

                        var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

                        AssertTrue(mdmwOutcome.Esito == "N");
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                        AssertTrue(mdmwOutcome.Letture.IsNullOrEmpty());
                    }

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                    {
                        Id = wo.Id,
                        CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                        Result = true,
                        Status = wo.Status,
                        EndDate = DateTime.Now,
                        LastEditingDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeRawContent = "ORC",
                        SentDate = DateTime.Now,
                        SentRawContent = "SRC",
                    });

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    ValidateNullFinalTariffConfiguration(uowMain, sampleRequest.Value);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetHesUnplannedOrderCheckModuleDataSet()
        {
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5L7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5M7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5Y7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5L7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5M7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5Y7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencySubstitution, "08T4E5L7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencySubstitution, "08T4E5M7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencySubstitution, "08T4E5Y7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencySubstitution, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencySubstitution, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", true, CancellationToken.None };


            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5L7414012801", MdmElectricMeterCode.GEMIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5M7414012801", MdmElectricMeterCode.GETIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5Y7414012801", MdmElectricMeterCode.GESIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GISM, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5B7414012801", MdmElectricMeterCode.GIST, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5C7414012801", MdmElectricMeterCode.GISS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5L7414012801", MdmElectricMeterCode.GEMIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5M7414012801", MdmElectricMeterCode.GETIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5Y7414012801", MdmElectricMeterCode.GESIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GISM, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5B7414012801", MdmElectricMeterCode.GIST, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5C7414012801", MdmElectricMeterCode.GISS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyInstallation, "08T4E5L7414012801", MdmElectricMeterCode.GEMIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyInstallation, "08T4E5M7414012801", MdmElectricMeterCode.GETIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyInstallation, "08T4E5Y7414012801", MdmElectricMeterCode.GESIS, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GISM, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyInstallation, "08T4E5B7414012801", MdmElectricMeterCode.GIST, null, true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyInstallation, "08T4E5C7414012801", MdmElectricMeterCode.GISS, null, true, CancellationToken.None };

            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5A7414012801", null, "08T4E5A7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5B7414012801", null, "08T4E5B7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5C7414012801", null, "08T4E5C7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5A7414012801", null, "08T4E5A7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5B7414012801", null, "08T4E5B7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5C7414012801", null, "08T4E5C7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyRemoval, "08T4E5A7414012801", null, "08T4E5A7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyRemoval, "08T4E5B7414012801", null, "08T4E5B7414012801", true, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem }, MdmHesPluginKind.IBM, MdmWorkOrderCode.EmergencyRemoval, "08T4E5C7414012801", null, "08T4E5C7414012801", true, CancellationToken.None };

            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencySubstitution, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencySubstitution, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", false, CancellationToken.None };


            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyInstallation, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GEMIS, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GETIS, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GESIS, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5A7414012801", MdmElectricMeterCode.GISM, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5B7414012801", MdmElectricMeterCode.GIST, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyInstallation, "08T4E5C7414012801", MdmElectricMeterCode.GISS, "08T4E5C7414012801", false, CancellationToken.None };


            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5A7414012801", null, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5B7414012801", null, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem }, MdmHesPluginKind.Atlantica, MdmWorkOrderCode.EmergencyRemoval, "08T4E5C7414012801", null, "08T4E5C7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5A7414012801", null, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5B7414012801", null, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5C7414012801", null, "08T4E5C7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5L7414012801", null, "08T4E5L7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5M7414012801", null, "08T4E5M7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5Y7414012801", null, "08T4E5Y7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5A7414012801", null, "08T4E5A7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5B7414012801", null, "08T4E5B7414012801", false, CancellationToken.None };
            yield return new object[] { new string[] { MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem }, MdmHesPluginKind.Zecca, MdmWorkOrderCode.EmergencyRemoval, "08T4E5C7414012801", null, "08T4E5C7414012801", false, CancellationToken.None };


        }

        [Theory, MemberData(nameof(GetHesUnplannedOrderCheckModuleDataSet))]
        public async Task WorkOrderService_HesUnplannedOrderCheckModule_Async(IEnumerable<string> enabledModules, MdmHesPluginKind hesPlugin, string code, string deviceSerialNumber, string meterCode, string removedDeviceSerialNumber, bool expectedEnqueueResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCACTH", "M_IUTD");

                    var serviceWo = BuildWorkOrderService(uow);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    enabledModules.Each(x =>
                    {
                        ActivateModule(uow, setupIdn, x);
                    });

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.CreateSINFO(uow, setupIdn, setupIdnex);

                    SINFO setupSinfo = woSetup.Sinfo;
                    string companyId = setupSinfo.GetId(uow.Context.Encryptor);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(companyId);

                    var request = BuildSampleUnplannedWorkOrderRequestV1(code, hesPlugin, deviceSerialNumber, removedDeviceSerialNumber, meterCode, "IT017E90000001", setupIdnex);
                    request.RequestId = Guid.NewGuid().ToString();

                    bool enqueueResult = false;
                    if (!expectedEnqueueResult)
                    {
                        Assert.Throws<TrnUnauthorizedResourceException>(() => uow.Telemanagement.EnqueueHesUnplannedWorkOrder(request));
                        enqueueResult = false;
                    }
                    else
                    {
                        enqueueResult = uow.Telemanagement.EnqueueHesUnplannedWorkOrder(request);
                    }

                    AssertTrue(enqueueResult == expectedEnqueueResult);

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { RequestId = new TrnStringArrayFilter(request.RequestId) }, new TrnSearchSettingsV1()).FirstOrDefault();
                    };

                    var wo = loadWorkOrder();

                    if (expectedEnqueueResult)
                    {
                        AssertTrue(wo != null && !wo.Id.IsNullOrEmpty());
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.New);
                        AssertTrue(wo.ErpCode == MdmWorkOrderSoftwareCode.HesGeneric);
                    }
                    else
                    {
                        AssertTrue(wo == null);
                    }

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }
    }
}
