using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.WorkOrders;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.JMS.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Tests.Queues;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalWorkOrderTester0037_CancellationTests : MdmNonParallelTester
    {
        private WorkOrderActionRequestV1 GetCancellationTammRequest(string woId, ITrnContext context)
        {
            var webAction = new WorkOrderActionRequestV1()
            {
                Id = woId,
                Action = MdmWorkOrderActionKind.UpdateStatus,
                ErpCode = MdmErpCode.Tamm,
                Content = new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = new WorkOrderUpdateStatusActionContentV1()
                    {
                        Status = MdmWorkOrderRequestedStatus.Canceled,
                        Note = "Annullamento TAMM",
                        OperatorDescription = "Ope web",
                    }.SerializeAsJson(context),
                }
            };

            return webAction;
        }

        private WorkOrderActionRequestV1 GetCancellationErpRequest(string woId, ITrnContext context)
        {
            var erpAction = new WorkOrderActionRequestV1()
            {
                Id = woId,
                Action = MdmWorkOrderActionKind.UpdateStatus,
                ErpCode = MdmErpCode.TerranovaWorkForce,
                Content = new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = new WorkOrderUpdateStatusActionContentV1()
                    {
                        Status = MdmWorkOrderRequestedStatus.Canceled,
                        Note = "Annullamento MDMW",
                        OperatorDescription = "Ope mdmw",
                    }.SerializeAsJson(context),
                }
            };

            return erpAction;
        }

        private void ValidateForRejectedCancellationRequest(TrnWebApiResult<WebWorkOrderV1> result, HttpResponseMessage response)
        {
            Assert.True(response.StatusCode == System.Net.HttpStatusCode.BadRequest);
            Assert.True(result.ExecutionErrorContent.Info.Status == TrnDataOutcomeStatus.Error);
        }

        private void ValidateForRejectedCancellationRequest(TrnWebApiResult<WorkOrderV1> result, HttpResponseMessage response)
        {
            Assert.True(response.StatusCode == System.Net.HttpStatusCode.BadRequest);
            Assert.True(result.ExecutionErrorContent.Info.Status == TrnDataOutcomeStatus.Error);
        }

        private void ValidateForAcceptedCancellationRequest(TrnWebApiResult<WorkOrderV1> result, HttpResponseMessage response)
        {
            Assert.True(response.StatusCode == System.Net.HttpStatusCode.OK);
            Assert.True(result.Content.Info.Status == TrnDataOutcomeStatus.Success);
        }

        private void ValidateForAcceptedCancellationRequest(TrnWebApiResult<WebWorkOrderV1> result, HttpResponseMessage response)
        {
            Assert.True(response.StatusCode == System.Net.HttpStatusCode.OK);
            Assert.True(result.Content.Info.Status == TrnDataOutcomeStatus.Success);
        }

        private void ValidateCanceledInfoForWorkForceOrder(InternalWorkOrderV1 wo)
        {
            Assert.True(wo.Status == MdmWorkOrderStatus.Canceled);
            Assert.True(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
            Assert.True(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
            Assert.True(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            Assert.True(wo.EndDate.HasValue);
            Assert.True(wo.FailureInfo.Code == MdmWorkOrderErrorCode.Canceled);
        }

        private void ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(InternalWorkOrderV1 wo, bool canceledAfterValidation = true, bool canceledAfterCommandCreation = true)
        {
            Assert.True(wo.Status == MdmWorkOrderStatus.Canceled);
            if (canceledAfterValidation)
                Assert.True(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
            else
                Assert.True(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

            if (canceledAfterCommandCreation)
                Assert.True(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
            else
                Assert.True(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

            if (wo.ErpCode == MdmErpCode.Tamm)
                Assert.True(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            else
                Assert.True(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
            Assert.True(wo.EndDate.HasValue);
            Assert.True(wo.FailureInfo.Code == MdmWorkOrderErrorCode.Canceled);
        }

        private void ValidateCanceledInfoForWorkForceOrder(WorkOrderV1 wo)
        {
            Assert.True(wo.Status.Value == MdmWorkOrderStatus.Canceled);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Request).Status.Value == MdmWorkOrderMacroPhaseStatus.Completed);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Execution).Status.Value == MdmWorkOrderMacroPhaseStatus.Failed);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Communications).Status.Value == MdmWorkOrderMacroPhaseStatus.Disabled);
            Assert.True(wo.EndDate.HasValue);
        }

        private void ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(WorkOrderV1 wo, bool canceledAfterValidation = true, bool canceledAfterCommandCreation = true)
        {
            Assert.True(wo.Status.Value == MdmWorkOrderStatus.Canceled);
            if (canceledAfterValidation)
            {
                Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Request).Status.Value == MdmWorkOrderMacroPhaseStatus.Completed);
            }
            else
            {
                Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Request).Status.Value == MdmWorkOrderMacroPhaseStatus.Disabled);
            }
            if (canceledAfterCommandCreation)
            {
                Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Execution).Status.Value == MdmWorkOrderMacroPhaseStatus.Failed);
            }
            else
            {
                Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Execution).Status.Value == MdmWorkOrderMacroPhaseStatus.Disabled);
            }

            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Communications).Status.Value == MdmWorkOrderMacroPhaseStatus.New);
            Assert.True(wo.EndDate.HasValue);
        }

        private void ValidateCanceledInfoForRemoteWorkOrder(WebWorkOrderV1 wo, bool canceledAfterValidation = true, bool canceledAfterCommandCreation = true)
        {
            Assert.True(wo.Status.Value == MdmWorkOrderStatus.Canceled);
            if (canceledAfterValidation)
            {
                Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Request).Status.Value == MdmWorkOrderMacroPhaseStatus.Completed);
            }
            else
            {
                Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Request).Status.Value == MdmWorkOrderMacroPhaseStatus.Disabled);
            }
            if (canceledAfterCommandCreation)
            {
                Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Execution).Status.Value == MdmWorkOrderMacroPhaseStatus.Failed);
            }
            else
            {
                Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Execution).Status.Value == MdmWorkOrderMacroPhaseStatus.Disabled);
            }

            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Communications).Status.Value == MdmWorkOrderMacroPhaseStatus.Disabled);
            Assert.True(wo.EndDate.HasValue);
        }

        private void ValidateInCancellationInfo(WorkOrderV1 wo)
        {
            Assert.True(wo.Status.Value == MdmWorkOrderStatus.InCancellation);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Request).Status.Value == MdmWorkOrderMacroPhaseStatus.Completed);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Execution).Status.Value == MdmWorkOrderMacroPhaseStatus.InProgress);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Communications).Status.Value == MdmWorkOrderMacroPhaseStatus.Disabled);
            Assert.False(wo.EndDate.HasValue);
        }

        private void ValidateInCancellationInfo(WebWorkOrderV1 wo)
        {
            Assert.True(wo.Status.Value == MdmWorkOrderStatus.InCancellation);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Request).Status.Value == MdmWorkOrderMacroPhaseStatus.Completed);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Execution).Status.Value == MdmWorkOrderMacroPhaseStatus.InProgress);
            Assert.True(wo.MacroPhases.First(x => x.Kind.Value == MdmWorkOrderMacroPhaseKind.Communications).Status.Value == MdmWorkOrderMacroPhaseStatus.Disabled);
            Assert.False(wo.EndDate.HasValue);
        }

        private void ValidateInCancellationInfo(InternalWorkOrderV1 wo)
        {
            Assert.True(wo.Status == MdmWorkOrderStatus.InCancellation);
            Assert.True(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
            Assert.True(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
            Assert.True(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
            Assert.False(wo.EndDate.HasValue);
        }

        private void ValidateCanceledLogs(List<InternalWorkOrderLogV1> woLogs, bool validateRequestLog = true, bool validateOutcomeLog = true)
        {
            if (validateRequestLog)
            {
                var reqLog = woLogs.First(x => x.Phase == MdmWorkOrderPhaseKind.CancellationRequestReceived);
                Assert.True(reqLog.Outcome);
            }

            if (validateOutcomeLog)
            {
                var cancLog = woLogs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderOutcomeComputed);
                Assert.True(!cancLog.Outcome && cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.Canceled);
            }
        }

        private void ValidateCancellationFailedLogs(List<InternalWorkOrderLogV1> woLogs)
        {
            var reqLog = woLogs.First(x => x.Phase == MdmWorkOrderPhaseKind.CancellationRequestReceived);
            Assert.True(reqLog.Outcome);

            var cancLog = woLogs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
            Assert.True(!cancLog.Outcome);
        }

        private void ValidateTerranovaWorkForceCancellationInfo(ExecutedCmdV2 mdmwOutcome)
        {
            AssertTrue(mdmwOutcome.Esito == "A");
            AssertTrue(!mdmwOutcome.CausaleEsitoNegativo.IsNullOrEmpty());
            AssertTrue(mdmwOutcome.Letture.IsNullOrEmpty());
        }

        private WorkOrderEnvironmentSetup CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(IMdmUnitOfWork uow)
        {
            string setupIdn = SampleORM.SampleIDN;
            string setupIdnex = SampleORM.SampleIDN;
            MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
            MdmServiceKind setupService = MdmServiceKind.Electric;
            string supplyPointCode = "IT017E90000001";
            string deviceSerialNumber = "08T9M5A2416604029";

            var woSetup = new WorkOrderEnvironmentSetup();
            woSetup.Create(uow, setupService, setupIdn, setupIdnex, deviceSerialNumber, supplyPointCode, null, null, setupPlugin, null, null, "ENEL_2G_GEMIS");
            return woSetup;
        }

        private WorkOrderEnvironmentSetup CreateSetupForAtlanticaWorkForceOrderWithExternalHesFlowTestCase(string installedDeviceSerialNumber, IMdmUnitOfWork uow)
        {
            string setupIdn = SampleORM.SampleIDN;
            string setupIdnex = SampleORM.SampleIDN;
            MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;
            MdmServiceKind setupService = MdmServiceKind.Electric;
            string supplyPointCode = "IT017E90000001";
            string deviceSerialNumber = "08T9M5A2416604029";

            var woSetup = new WorkOrderEnvironmentSetup();
            woSetup.Create(uow, setupService, setupIdn, setupIdnex, deviceSerialNumber, supplyPointCode, null, null, setupPlugin, null, null, "ENEL_2G_GEMIS");

            var installedMse = SampleORM.BuildSampleMSE(setupService, uow.Context, woSetup.Sinfo.IDN, installedDeviceSerialNumber);
            installedMse = SampleORM.CreateSampleMSE(uow, installedMse);

            return woSetup;
        }

        private WorkOrderRequestV1 BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(WorkOrderEnvironmentSetup woSetup, IMdmUnitOfWork uow)
        {
            DateTime requestDueDate = DateTime.Today.AddDays(3);
            string requestErpCode = MdmErpCode.TerranovaWorkForce;
            MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
            string requestOperatorDescription = "UT";
            DateTime requestStartDate = DateTime.Today;

            WorkOrderRequestV1 request = WorkOrders
                            .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, null, uow.Context.Data.Settings.Dto)
                            .InstallationForSecondGenerationDeviceOfElectricService();

            var content = request.Content.Raw.DeserializeJson<WorkOrderInstallationElectricContentV1>(uow.Context);
            content.NetworkConnectionKind = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged;
            request.Content.Raw = content.SerializeAsJson(uow.Context);

            request.DueDate = requestDueDate;
            request.ErpCode = requestErpCode;
            request.ExecutionMode = requestMode;
            request.ExternalCompanyCode = woSetup.Sinfo.IDNEX;
            request.ExternalId = "EXT";
            request.LinkedId = null;
            request.OperatorDescription = requestOperatorDescription;
            request.StartDate = requestStartDate;

            return request;
        }

        private WorkOrderActionRequestV1 GetFinalizeRequestForEnelWorkForceOrderWithStandardFlowTestCase(IMdmUnitOfWork uow, string woId, string deviceSerialNumber, DateTime installationExecutionTimestamp)
        {
            var tammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto).InstallationForEnelSecondGenerationDevice(deviceSerialNumber).Value;
            tammMobileOutcome.Where(x => x.ActivityCode == MdmCommandCode.Installation).First().ExecutionTimestamp = installationExecutionTimestamp;
            var finalize = new WorkOrderFinalizeActionContentV1()
            {
                InstalledDeviceSerialNumber = deviceSerialNumber,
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
                ErpCode = MdmErpCode.TerranovaWorkForce,
                Id = woId,
                RequestId = "IDFINALIZE",
                Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
            };
            return finalizeRequest;
        }

        private UnplannedOrderRequest BuildRequestForUnplannedWorkOrderWithExternalHesFlowTestCase(WorkOrderEnvironmentSetup woSetup, string installedDeviceSerialNumber, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterType installedMeterType)
        {
            string unplannedOrderRequestId = Guid.NewGuid().ToString();
            string removalCause = "CAUSALERIM";
            string tariffCode = "TARIFFCODE";
            uint primaryElementRatioTransformer = 125;
            uint secondaryElementRatioTransformer = 5;

            var request = SampleStandardHesIntegration.BuildUnplannedOrderRequest(
                unplannedOrderRequestId,
                true,
                MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.WorkOrderCode.EmergencySubstitution,
                woSetup.SupplyPoint.Code,
                installedDeviceSerialNumber,
                woSetup.Device.SerialNumber,
                woSetup.Sinfo.IDNEX,
                removalCause,
                installedMeterType);

            request.Create.EmergencySubstitution.RemovedMeterInventoryStatus = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterInventoryStatusType.Dismissed;
            request.Create.EmergencySubstitution.Parameters.ReductionFactor = "100";
            request.Create.EmergencySubstitution.Parameters.Tariffs = new MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.Tariffs() { TariffCode = tariffCode };
            request.Create.EmergencySubstitution.Parameters.PrimaryElementRatioTransformer = primaryElementRatioTransformer;
            request.Create.EmergencySubstitution.Parameters.PrimaryElementRatioTransformerSpecified = true;
            request.Create.EmergencySubstitution.Parameters.SecondaryElementRatioTransformer = secondaryElementRatioTransformer;
            request.Create.EmergencySubstitution.Parameters.SecondaryElementRatioTransformerSpecified = true;

            return request;
        }

        private void BuildMmuForErpInstallation(IMdmUnitOfWork uow, WorkOrderEnvironmentSetup woSetup)
        {
            DateTime installationExecutionTimestamp = DateTime.Now.AddHours(-2);
            woSetup.CreateMMU(uow, installationExecutionTimestamp);
        }

        protected class M_PROCCCANCINFO
        {
            public string DTCANC { get; set; }
            public string UPSCANC { get; set; }
            public string NTECANC { get; set; }
        }

        private void ValidateCancellationOrmField(string woId, IMdmUnitOfWork uow)
        {
            var key = TrnModelKey.FromId<M_PROCKEY>(woId, uow.Context.Encryptor);

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append(@"select DTCANC, UPSCANC, NTECANC from M_PROC where 1=1");
            qb.AddFilterClause(key, "M_PROC");

            var mproc = qb.Load<M_PROCCCANCINFO>();

            Assert.True(!mproc.DTCANC.IsNullOrEmpty());
            Assert.True(!mproc.UPSCANC.IsNullOrEmpty());
            Assert.True(!mproc.NTECANC.IsNullOrEmpty());
        }

        private void ValidateCancellationOrmFieldForRejectedRequest(string woId, IMdmUnitOfWork uow)
        {
            var key = TrnModelKey.FromId<M_PROCKEY>(woId, uow.Context.Encryptor);

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append(@"select DTCANC, UPSCANC, NTECANC from M_PROC where 1=1");
            qb.AddFilterClause(key, "M_PROC");

            var mproc = qb.Load<M_PROCCCANCINFO>();

            Assert.True(mproc.DTCANC.IsNullOrEmpty());
            Assert.True(mproc.UPSCANC.IsNullOrEmpty());
            Assert.True(mproc.NTECANC.IsNullOrEmpty());
        }

        private WorkOrderEnvironmentSetup CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind hesPlugin, IMdmUnitOfWork uow)
        {
            string setupIdn = SampleORM.SampleIDN;
            string setupIdnex = SampleORM.SampleIDN;
            MdmHesPluginKind setupPlugin = hesPlugin;
            MdmServiceKind setupService = MdmServiceKind.Electric;
            string supplyPointCode = "IT017E90000001";
            string deviceSerialNumber = "08T9M5A2416604029";
            DateTime dmon = DateTime.Now.AddDays(-60);

            var woSetup = new WorkOrderEnvironmentSetup();
            woSetup.Create(uow, setupService, setupIdn, setupIdnex, deviceSerialNumber, supplyPointCode, dmon, null, setupPlugin, null, null, "ENEL_2G_GEMIS");
            return woSetup;
        }

        private WorkOrderRequestV1 BuildErpRequestForRemoteWorkOrderTestCase(WorkOrderEnvironmentSetup woSetup, IMdmUnitOfWork uow)
        {
            DateTime requestDueDate = DateTime.Today.AddDays(3);
            string requestErpCode = MdmErpCode.TerranovaWorkForce;
            MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
            string requestOperatorDescription = "UT";
            DateTime requestStartDate = DateTime.Today;

            WorkOrderRequestV1 request = WorkOrders
                            .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                            .AccountTransferForSecondGenerationDeviceOfElectricService();

            request.SupplyPointGroup = "SPG";
            request.DueDate = requestDueDate;
            request.ErpCode = requestErpCode;
            request.ExecutionMode = requestMode;
            request.ExternalCompanyCode = woSetup.Sinfo.IDNEX;
            request.ExternalId = "EXT";
            request.LinkedId = null;
            request.OperatorDescription = requestOperatorDescription;
            request.StartDate = requestStartDate;

            return request;
        }

        private WebWorkOrderRequestV1 BuildTammRequestForRemoteWorkOrderTestCase(WorkOrderEnvironmentSetup woSetup, IMdmUnitOfWork uow)
        {
            DateTime requestDueDate = DateTime.Today.AddDays(3);
            string requestErpCode = MdmErpCode.Tamm;
            MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
            string requestOperatorDescription = "UT";
            DateTime requestStartDate = DateTime.Today;

            WebWorkOrderRequestV1 request = WorkOrders
                            .WebRequest(MdmServiceKind.Electric, woSetup.SupplyPoint.Id, woSetup.SupplyPoint.Code, woSetup.Device.Id, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                            .AccountTransferForSecondGenerationDeviceOfElectricService();

            request.SupplyPointGroup = "SPG";
            request.DueDate = requestDueDate;
            request.ErpCode = requestErpCode;
            request.ExecutionMode = requestMode;
            request.CompanyId = woSetup.Company.Id;
            request.ExternalCompanyCode = woSetup.Sinfo.IDNEX;
            request.ExternalId = "EXT";
            request.LinkedId = null;
            request.OperatorDescription = requestOperatorDescription;
            request.StartDate = requestStartDate;

            return request;
        }

        private WorkOrderRequestV1 BuildRequestForWorkForceOrderWithHesFlowTestCase(WorkOrderEnvironmentSetup woSetup, IMdmUnitOfWork uow)
        {
            DateTime requestDueDate = DateTime.Today.AddDays(3);
            string requestErpCode = MdmErpCode.TerranovaWorkForce;
            MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
            string requestOperatorDescription = "UT";
            DateTime requestStartDate = DateTime.Today;

            WorkOrderRequestV1 request = WorkOrders
                            .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                            .AccountTransferForSecondGenerationDeviceOfElectricService();

            var content = request.Content.Raw.DeserializeJson<WorkOrderInstallationElectricContentV1>(uow.Context);
            content.NetworkConnectionKind = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged;
            request.Content.Raw = content.SerializeAsJson(uow.Context);

            request.DueDate = requestDueDate;
            request.ErpCode = requestErpCode;
            request.ExecutionMode = requestMode;
            request.ExternalCompanyCode = woSetup.Sinfo.IDNEX;
            request.ExternalId = "EXT";
            request.LinkedId = null;
            request.OperatorDescription = requestOperatorDescription;
            request.StartDate = requestStartDate;
            request.SupplyPointGroup = "GRP";

            return request;
        }


        [Theory(DisplayName = "0037 - Annullamento processo schema locale classico ENEL - Test case 1"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelWorkForceOrderWithStandardFlow_Case1_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());
                    Assert.True(!wo.WorkForceData.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);


                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForWorkForceOrder(woCanceled);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Canceled && x.FailureInfo.Code == MdmCommandErrorCode.Canceled));

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale classico ENEL - Test case 2"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelWorkForceOrderWithStandardFlow_Case2_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());
                    Assert.True(!wo.WorkForceData.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForWorkForceOrder(woCanceled);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Canceled && x.FailureInfo.Code == MdmCommandErrorCode.Canceled));

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale classico ENEL - Test case 3"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelWorkForceOrderWithStandardFlow_Case3_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());
                    Assert.True(!wo.WorkForceData.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    BuildMmuForErpInstallation(uow, woSetup);

                    var finalizeRequest = GetFinalizeRequestForEnelWorkForceOrderWithStandardFlowTestCase(uow, wo.Id, woSetup.Device.SerialNumber, woSetup.Mmu.DMON);
                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Received));

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Received));

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Received));

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Completed));

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale classico ENEL - Test case 4"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelWorkForceOrderWithStandardFlow_Case4_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());
                    Assert.True(!wo.WorkForceData.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    BuildMmuForErpInstallation(uow, woSetup);

                    var finalizeRequest = GetFinalizeRequestForEnelWorkForceOrderWithStandardFlowTestCase(uow, wo.Id, woSetup.Device.SerialNumber, woSetup.Mmu.DMON);
                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Received));

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Completed));

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Completed));

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForWorkForceOrder(woCanceled);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Completed));

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale classico ENEL - Test case 5"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelWorkForceOrderWithStandardFlow_Case5_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());
                    Assert.True(!wo.WorkForceData.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    BuildMmuForErpInstallation(uow, woSetup);

                    var finalizeRequest = GetFinalizeRequestForEnelWorkForceOrderWithStandardFlowTestCase(uow, wo.Id, woSetup.Device.SerialNumber, woSetup.Mmu.DMON);
                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Received));

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes).Status == MdmCommandStatus.New);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes).Status == MdmCommandStatus.New);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForWorkForceOrder(woCanceled);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    var cmdRemote = cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes);
                    Assert.True(cmdRemote.Status == MdmCommandStatus.Canceled);
                    Assert.True(cmdRemote.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForWorkForceOrder(iwo);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale classico ENEL - Test case 6"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelWorkForceOrderWithStandardFlow_Case6_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());
                    Assert.True(!wo.WorkForceData.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    BuildMmuForErpInstallation(uow, woSetup);

                    var finalizeRequest = GetFinalizeRequestForEnelWorkForceOrderWithStandardFlowTestCase(uow, wo.Id, woSetup.Device.SerialNumber, woSetup.Mmu.DMON);
                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Received));

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);

                    var remoteCmd = cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes);
                    Assert.True(remoteCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = remoteCmd.Id, RawContent = "RAWCONTENT", Ticket = remoteCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes).Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes).Status == MdmCommandStatus.Pending);

                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale classico ENEL - Test case 7"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelWorkForceOrderWithStandardFlow_Case7_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());
                    Assert.True(!wo.WorkForceData.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    BuildMmuForErpInstallation(uow, woSetup);

                    var finalizeRequest = GetFinalizeRequestForEnelWorkForceOrderWithStandardFlowTestCase(uow, wo.Id, woSetup.Device.SerialNumber, woSetup.Mmu.DMON);
                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Received));

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);

                    var remoteCmd = cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes);
                    Assert.True(remoteCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = remoteCmd.Id, RawContent = "RAWCONTENT", Ticket = remoteCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    remoteCmd = cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes);
                    Assert.True(remoteCmd.Status == MdmCommandStatus.Pending);

                    remoteCmd.Status = MdmCommandStatus.Received;
                    repoCommands.Update(remoteCmd);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes).Status == MdmCommandStatus.Received);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes).Status == MdmCommandStatus.Received);

                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale classico ENEL - Test case 8"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelWorkForceOrderWithStandardFlow_Case8_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);
                    var serviceCmd = BuildCommandService(uow, repoCommands);

                    var woSetup = CreateSetupForEnelWorkForceOrderWithStandardFlowTestCase(uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildRequestForEnelWorkForceOrderWithStandardFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    var wo = result.Data;

                    Assert.True(result.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());
                    Assert.True(!wo.WorkForceData.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    BuildMmuForErpInstallation(uow, woSetup);

                    var finalizeRequest = GetFinalizeRequestForEnelWorkForceOrderWithStandardFlowTestCase(uow, wo.Id, woSetup.Device.SerialNumber, woSetup.Mmu.DMON);
                    serviceWo.UpdateForExternalApi(finalizeRequest);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Received));

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);

                    var remoteCmd = cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes);
                    Assert.True(remoteCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = remoteCmd.Id, RawContent = "RAWCONTENT", Ticket = remoteCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    remoteCmd = cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes);
                    Assert.True(remoteCmd.Status == MdmCommandStatus.Pending);

                    remoteCmd.Status = MdmCommandStatus.Completed;
                    repoCommands.Update(remoteCmd);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes).Status == MdmCommandStatus.Completed);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.Installation).Status == MdmCommandStatus.Completed);
                    Assert.True(cmds.First(x => x.Code == MdmCommandCode.AddDeviceToHes).Status == MdmCommandStatus.Completed);
                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    var commandsInfo = serviceCmd.SearchForApi(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1()).Data.ConvertTo<List<CommandInfoV1>>();

                    Assert.True(commandsInfo.Where(x => x.Code == MdmCommandCode.Installation).Count() == 1);
                    Assert.True(commandsInfo.Where(x => x.Code == MdmCommandCode.AddDeviceToHes).Count() == 1);
                    Assert.True(commandsInfo.Where(x => x.Code == MdmCommandCode.Cancellation).Count() == 0);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale Odl non pianificato (DWO) da telegestore - Test case 9"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_UnplannedWorkOrderWithHesFlow_Case9_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    string installedDeviceSerialNumber = "000000000232";

                    var woSetup = CreateSetupForAtlanticaWorkForceOrderWithExternalHesFlowTestCase(installedDeviceSerialNumber, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);
                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildRequestForUnplannedWorkOrderWithExternalHesFlowTestCase(woSetup, installedDeviceSerialNumber,MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterType.GEMIS);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var queuetxtMessage = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.UnplannedOrderRequestQueueName,
                        Value = SampleStandardHesIntegration.ConvertToRawValue(request),
                    };
                    var requestInfo = uow.AtlanticaService.ParseRequest(queuetxtMessage);

                    AssertTrue(requestInfo.RequestResult == true);
                    AssertTrue(requestInfo.RequestId == request.RequestId);

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { RequestId = new TrnStringArrayFilter(request.RequestId) }, new TrnSearchSettingsV1()).First();
                    };

                    var iwo = loadWorkOrder();

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(iwo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uowMain).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var erpAction = GetCancellationErpRequest(iwo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uowMain).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = loadWorkOrder();

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale Odl non pianificato (DWO) da telegestore - Test case 10"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_UnplannedWorkOrderWithHesFlow_Case10_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    string installedDeviceSerialNumber = "000000000232";

                    var woSetup = CreateSetupForAtlanticaWorkForceOrderWithExternalHesFlowTestCase(installedDeviceSerialNumber, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);
                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildRequestForUnplannedWorkOrderWithExternalHesFlowTestCase(woSetup, installedDeviceSerialNumber, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterType.GEMIS);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var queuetxtMessage = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.UnplannedOrderRequestQueueName,
                        Value = SampleStandardHesIntegration.ConvertToRawValue(request),
                    };
                    var requestInfo = uow.AtlanticaService.ParseRequest(queuetxtMessage);

                    AssertTrue(requestInfo.RequestResult == true);
                    AssertTrue(requestInfo.RequestId == request.RequestId);

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { RequestId = new TrnStringArrayFilter(request.RequestId) }, new TrnSearchSettingsV1()).First();
                    };

                    var iwo = loadWorkOrder();

                    var companyInternalId = repoWorkOrders.GetInternalCompanyIdOrDefault(iwo.Id);
                    Assert.Equal(woSetup.Sinfo.IDN, companyInternalId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    iwo = loadWorkOrder();

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Completed));

                    var webAction = GetCancellationTammRequest(iwo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uowMain).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var erpAction = GetCancellationErpRequest(iwo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uowMain).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = loadWorkOrder();

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Completed));

                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale Odl non pianificato (DWO) da telegestore - Test case 11"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_UnplannedWorkOrderWithHesFlow_Case11_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    string installedDeviceSerialNumber = "000000000232";

                    var woSetup = CreateSetupForAtlanticaWorkForceOrderWithExternalHesFlowTestCase(installedDeviceSerialNumber, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);
                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildRequestForUnplannedWorkOrderWithExternalHesFlowTestCase(woSetup, installedDeviceSerialNumber, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterType.GEMIS);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var queuetxtMessage = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.UnplannedOrderRequestQueueName,
                        Value = SampleStandardHesIntegration.ConvertToRawValue(request),
                    };
                    var requestInfo = uow.AtlanticaService.ParseRequest(queuetxtMessage);

                    AssertTrue(requestInfo.RequestResult == true);
                    AssertTrue(requestInfo.RequestId == request.RequestId);

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { RequestId = new TrnStringArrayFilter(request.RequestId) }, new TrnSearchSettingsV1()).First();
                    };

                    var iwo = loadWorkOrder();

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    iwo = loadWorkOrder();

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                    {
                        Id = iwo.Id,
                        CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                        Result = true,
                        Status = iwo.Status,
                        EndDate = DateTime.Now,
                        LastEditingDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeRawContent = "ORC",
                        SentDate = DateTime.Now,
                        SentRawContent = "SRC",
                    });

                    iwo = loadWorkOrder();

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Completed));

                    var webAction = GetCancellationTammRequest(iwo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uowMain).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var erpAction = GetCancellationErpRequest(iwo.Id, uow.Context);

                    var erpController = new ErpWorkOrderV1Controller(uowMain).SetupForTest();
                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = loadWorkOrder();

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Completed));

                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }


        public static IEnumerable<object[]> GetMultiSacRemoteWorkOrderTestData()
        {
            yield return new object[] { MdmHesPluginKind.EnelTwoBeat, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Atlantica, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, CancellationToken.None };
        }


        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con ERP - Test case 12"), MemberData(nameof(GetMultiSacRemoteWorkOrderTestData))]
        public async Task FunctionalTest_0037_ErpRemoteWorkOrder_Case12_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                        case MdmHesPluginKind.EnelTwoBeat:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                            break;
                    }

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    string woId = null;
                    InternalWorkOrderV1 iwo = null;

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    woId = wo.Id;

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(woId, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var erpAction = GetCancellationErpRequest(woId, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(woCanceled, false, false);

                    iwo = serviceWo.Load(woId);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, false, false);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con TAMM - Test case 12"), MemberData(nameof(GetMultiSacRemoteWorkOrderTestData))]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case12_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                        case MdmHesPluginKind.EnelTwoBeat:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                            break;
                    }

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    string woId = null;
                    InternalWorkOrderV1 iwo = null;

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);
                    request.ErpCode = MdmErpCode.Tamm;

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    woId = wo.Id;

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var erpAction = GetCancellationErpRequest(woId, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(woId, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrder(woCanceled, true, false);

                    iwo = serviceWo.Load(woId);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, false);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con ERP - Test case 13"), MemberData(nameof(GetMultiSacRemoteWorkOrderTestData))]
        public async Task FunctionalTest_0037_ErpRemoteWorkOrder_Case13_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                        case MdmHesPluginKind.EnelTwoBeat:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                            break;
                    }

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await serviceWo.ApplyStandardWorkOrderValidationStrategyAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(woCanceled, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, false);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con TAMM - Test case 13"), MemberData(nameof(GetMultiSacRemoteWorkOrderTestData))]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case13_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                        case MdmHesPluginKind.EnelTwoBeat:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                            break;
                    }

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrder(woCanceled, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, false);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con ERP - Test case 14"), MemberData(nameof(GetMultiSacRemoteWorkOrderTestData))]
        public async Task FunctionalTest_0037_ErpRemoteWorkOrder_Case14_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                        case MdmHesPluginKind.EnelTwoBeat:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                            break;
                    }

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.New));

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.New));

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(woCanceled, true, true);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Canceled));
                    Assert.True(cmds.All(x => x.FailureInfo.Code == MdmCommandErrorCode.Canceled));

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con TAMM - Test case 14"), MemberData(nameof(GetMultiSacRemoteWorkOrderTestData))]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case14_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                        case MdmHesPluginKind.EnelTwoBeat:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                            break;
                    }

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.New));

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.New));

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrder(woCanceled, true, true);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Canceled));
                    Assert.True(cmds.All(x => x.FailureInfo.Code == MdmCommandErrorCode.Canceled));

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ENEL con ERP - Test case 15.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelErpRemoteWorkOrder_Case15A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var xmlEnelTwoBeatPublishCmo = SampleEnelTwoBeat.CreateXMLPublishCmo(primaryCmd.HesTicket.Value, true, WorkOrderType.VOL.GetDbValue(), primaryCmd.SupplyPointCode, primaryCmd.DeviceSerialNumber, DateTime.Now);
                    uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmo });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);


                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA con ERP - Test case 15.B"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaErpRemoteWorkOrder_Case15B_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                     {
                        sentInfo,
                     };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);


                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con ERP - Test case 15.B.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_ZeccaErpRemoteWorkOrder_Case15B2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                     {
                        sentInfo,
                     };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ENEL con TAMM - Test case 15.C"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelTammRemoteWorkOrder_Case15C_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var xmlEnelTwoBeatPublishCmo = SampleEnelTwoBeat.CreateXMLPublishCmo(primaryCmd.HesTicket.Value, true, WorkOrderType.VOL.GetDbValue(), primaryCmd.SupplyPointCode, primaryCmd.DeviceSerialNumber, DateTime.Now);
                    uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmo });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);


                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA  con TAMM- Test case 15.D"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaTammRemoteWorkOrder_Case15D_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                     {
                        sentInfo,
                     };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);


                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con TAMM- Test case 15.D.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case15D2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                     {
                        sentInfo,
                     };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);


                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ENEL con ERP - Test case 16.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelErpRemoteWorkOrder_Case16A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == JMSEnelTwoBeatContants.EnterCmoRequestQueueName);
                    EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var xmlEnelTwoBeatPublishCmo = SampleEnelTwoBeat.CreateXMLPublishCmo(primaryCmd.HesTicket.Value, true, WorkOrderType.VOL.GetDbValue(), primaryCmd.SupplyPointCode, primaryCmd.DeviceSerialNumber, DateTime.Now);
                    uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmo });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA con ERP - Test case 16.B"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaErpRemoteWorkOrder_Case16B_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con ERP - Test case 16.B.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_ZeccaErpRemoteWorkOrder_Case16B2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Single(sentMessages);
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    sentMessages = uowQueues.GetSentMessages();
                    Assert.Empty(sentMessages);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ENEL con TAMM - Test case 16.C"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelTammRemoteWorkOrder_Case16C_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == JMSEnelTwoBeatContants.EnterCmoRequestQueueName);
                    EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var xmlEnelTwoBeatPublishCmo = SampleEnelTwoBeat.CreateXMLPublishCmo(primaryCmd.HesTicket.Value, true, WorkOrderType.VOL.GetDbValue(), primaryCmd.SupplyPointCode, primaryCmd.DeviceSerialNumber, DateTime.Now);
                    uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmo });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA con TAMM - Test case 16.D"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaTammRemoteWorkOrder_Case16D_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con TAMM - Test case 16.D.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case16D2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Single(sentMessages);
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    //sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    //commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    //{
                    //   sentInfo,
                    //};
                    //updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    //Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ENEL con ERP - Test case 17.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelErpRemoteWorkOrder_Case17A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);
                    var serviceCmd = BuildCommandService(uow, repoCommands);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == JMSEnelTwoBeatContants.EnterCmoRequestQueueName);
                    EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var xmlEnelTwoBeatResponseCancellation = SampleEnelTwoBeat.CreateXMLResponseCmoCancellation(addCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCancellation });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    var commandsInfo = serviceCmd.SearchForApi(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1()).Data.ConvertTo<List<CommandInfoV1>>();

                    Assert.True(commandsInfo.Count() == 2);
                    Assert.True(commandsInfo.Where(x => x.Code == MdmCommandCode.Cancellation).Count() == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA con ERP - Test case 17.B"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaErpRemoteWorkOrder_Case17B_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var responseCanc = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(responseCanc);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con ERP - Test case 17.B.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_ErpRemoteWorkOrder_Case17B2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Single(sentMessages);
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseCanc = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseCanc, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ENEL con TAMM - Test case 17.C"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelTammRemoteWorkOrder_Case17C_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == JMSEnelTwoBeatContants.EnterCmoRequestQueueName);
                    EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var xmlEnelTwoBeatResponseCancellation = SampleEnelTwoBeat.CreateXMLResponseCmoCancellation(addCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCancellation });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA con TAMM - Test case 17.D"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaTammRemoteWorkOrder_Case17D_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var responseCanc = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(responseCanc);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con TAMM - Test case 17.D.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case17D2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Single(sentMessages);
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseCanc = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseCanc, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA con TAMM - Test case 17.D.bis"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaTammRemoteWorkOrder_Case17DBis_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var request2 = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    var resultEnqueueErp = erpController.Enqueue(request2) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo2 = resultEnqueueErp.Content.Data;

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var iwo2 = serviceWo.Load(wo2.Id);

                    Assert.True(iwo2.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    Func<InternalCommandV1> loadPrimaryCommandForRequest2 = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo2.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    iwo2 = serviceWo.Load(wo2.Id);

                    Assert.True(iwo2.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 2);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == primaryCmdRequest2.Code && queueCommand.Command.LinkedCommandId.IsNullOrEmpty() && queueCommand.Command.LinkedCommandCode.IsNullOrEmpty());
                    sendQueue.TryDequeue(out _);

                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmdRequest2.Id, RawContent = "RAWCONTENT", Ticket = primaryCmdRequest2.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Pending);

                    var responseCanc = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(responseCanc);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);                    

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    iwo2 = serviceWo.Load(wo2.Id);

                    Assert.True(iwo2.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Pending);

                    var responseRequest2 = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmdRequest2.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(responseRequest2);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Pending);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmdRequest2.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request2.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Received);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    iwo2 = serviceWo.Load(wo2.Id);

                    Assert.True(iwo2.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Completed);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con TAMM - Test case 17.D.bis.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case17DBis2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var request2 = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    var resultEnqueueErp = erpController.Enqueue(request2) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo2 = resultEnqueueErp.Content.Data;

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var iwo2 = serviceWo.Load(wo2.Id);

                    Assert.True(iwo2.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    Func<InternalCommandV1> loadPrimaryCommandForRequest2 = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo2.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    iwo2 = serviceWo.Load(wo2.Id);

                    Assert.True(iwo2.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Equal(2, sentMessages.Count());
                    var sentCommand1 = sentMessages.ElementAt(0);
                    var sentCommand2 = sentMessages.ElementAt(1);
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand1);
                    var sentOrderRequest1 = sentCommand1.DeserializeXml<CustomerManagementOrderRequest>();
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand2);
                    var sentOrderRequest2 = sentCommand2.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest1.Create.WorkOrderCode);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest2.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest2.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest2.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Pending);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    iwo2 = serviceWo.Load(wo2.Id);

                    Assert.True(iwo2.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Pending);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmdRequest2.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Pending);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmdRequest2.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request2.DeviceSerialNumber);
                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Received);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    iwo2 = serviceWo.Load(wo2.Id);

                    Assert.True(iwo2.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo2.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmdRequest2 = loadPrimaryCommandForRequest2();

                    Assert.True(primaryCmdRequest2.Status == MdmCommandStatus.Completed);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ENEL con ERP - Test case 18.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelErpRemoteWorkOrder_Case18A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == JMSEnelTwoBeatContants.EnterCmoRequestQueueName);
                    EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var xmlEnelTwoBeatResponseCancellation = SampleEnelTwoBeat.CreateXMLResponseCmoCancellation(addCmd.HesTicket.Value, false);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCancellation });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(!addCmd.FailureInfo.Code.IsNullOrEmpty());

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    var xmlEnelTwoBeatPublishCmo = SampleEnelTwoBeat.CreateXMLPublishCmo(primaryCmd.HesTicket.Value, true, WorkOrderType.VOL.GetDbValue(), primaryCmd.SupplyPointCode, primaryCmd.DeviceSerialNumber, DateTime.Now);
                    uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmo });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCancellationFailedLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA con ERP - Test case 18.B"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaErpRemoteWorkOrder_Case18B_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var responseCanc = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), false, new FailureInfoV1() { Code = "EG01", Message = "Error description" }),
                    };
                    uowQueues.AtlanticaService.ParseResponse(responseCanc);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(!addCmd.FailureInfo.Code.IsNullOrEmpty());

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCancellationFailedLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con ERP - Test case 18.B.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_ErpRemoteWorkOrder_Case18B2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Single(sentMessages);
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), false, new FailureInfoV1() { Code = "EG01", Message = "Error description" });
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(!addCmd.FailureInfo.Code.IsNullOrEmpty());

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCancellationFailedLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ENEL con TAMM - Test case 18.C"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_EnelTammRemoteWorkOrder_Case18A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == JMSEnelTwoBeatContants.EnterCmoRequestQueueName);
                    EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var xmlEnelTwoBeatResponseCancellation = SampleEnelTwoBeat.CreateXMLResponseCmoCancellation(addCmd.HesTicket.Value, false);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCancellation });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(!addCmd.FailureInfo.Code.IsNullOrEmpty());

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    var xmlEnelTwoBeatPublishCmo = SampleEnelTwoBeat.CreateXMLPublishCmo(primaryCmd.HesTicket.Value, true, WorkOrderType.VOL.GetDbValue(), primaryCmd.SupplyPointCode, primaryCmd.DeviceSerialNumber, DateTime.Now);
                    uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmo });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCancellationFailedLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto ATLANTICA con TAMM - Test case 18.D"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaTammRemoteWorkOrder_Case18D_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var responseCanc = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), false, new FailureInfoV1() { Code = "EG01", Message = "Error description" }),
                    };
                    uowQueues.AtlanticaService.ParseResponse(responseCanc);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(!addCmd.FailureInfo.Code.IsNullOrEmpty());

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCancellationFailedLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto RabbitMQ con TAMM - Test case 18.D.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem)]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case18D2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueWeb = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueWeb.Content.Data;

                    Assert.True(resultEnqueueWeb.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    var woCanceled = resultCancellationWeb.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), false, new FailureInfoV1() { Code = "EG01", Message = "Error description" });
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(!addCmd.FailureInfo.Code.IsNullOrEmpty());

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCancellationFailedLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con ERP - Test case 19.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_ErpRemoteWorkOrder_Case19A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildErpRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var xmlEnelTwoBeatPublishCmo = SampleEnelTwoBeat.CreateXMLPublishCmo(primaryCmd.HesTicket.Value, true, WorkOrderType.VOL.GetDbValue(), primaryCmd.SupplyPointCode, primaryCmd.DeviceSerialNumber, DateTime.Now);
                    uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmo });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());

                    Assert.True(addCmds.IsNullOrEmpty());

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());

                    Assert.True(addCmds.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    var reqLogs = logs.Where(x => x.Phase == MdmWorkOrderPhaseKind.CancellationRequestReceived);
                    Assert.True(reqLogs.All(x => !x.Outcome));

                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con ERP - Test case 19.B"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_TammRemoteWorkOrder_Case19B_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.EnelTwoBeat, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);

                    var request = BuildTammRequestForRemoteWorkOrderTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueTamm = webController.Enqueue(request) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseEnqueueWeb = await resultEnqueueTamm.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueTamm.Content.Data;

                    Assert.True(resultEnqueueTamm.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var xmlEnelTwoBeatResponseCmo = SampleEnelTwoBeat.CreateXMLResponseCmo(primaryCmd.HesTicket.Value, true);
                    uowQueues.EnelTwoBeatService.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlEnelTwoBeatResponseCmo });

                    var xmlEnelTwoBeatPublishCmo = SampleEnelTwoBeat.CreateXMLPublishCmo(primaryCmd.HesTicket.Value, true, WorkOrderType.VOL.GetDbValue(), primaryCmd.SupplyPointCode, primaryCmd.DeviceSerialNumber, DateTime.Now);
                    uowQueues.EnelTwoBeatService.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCmoQueueName, Value = xmlEnelTwoBeatPublishCmo });

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());

                    Assert.True(addCmds.IsNullOrEmpty());

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());

                    Assert.True(addCmds.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    var reqLogs = logs.Where(x => x.Phase == MdmWorkOrderPhaseKind.CancellationRequestReceived);
                    Assert.True(reqLogs.All(x => !x.Outcome));

                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetMultiSacWorkForceOrderWithHesFlowTestData()
        {
            yield return new object[] { MdmHesPluginKind.Atlantica, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.Zecca, CancellationToken.None };
            yield return new object[] { MdmHesPluginKind.IBM, CancellationToken.None };
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale TELEGESTORE - Test case 20"), MemberData(nameof(GetMultiSacWorkForceOrderWithHesFlowTestData))]
        public async Task FunctionalTest_0037_WorkForceOrderWithHesFlow_Case20_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                       case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem);
                            break;
                    }

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    string woId = null;
                    InternalWorkOrderV1 iwo = null;

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    woId = wo.Id;

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(woId, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var erpAction = GetCancellationErpRequest(woId, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(woCanceled, false, false);

                    iwo = serviceWo.Load(woId);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, false, false);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale TELEGESTORE - Test case 21"), MemberData(nameof(GetMultiSacWorkForceOrderWithHesFlowTestData))]
        public async Task FunctionalTest_0037_WorkForceOrderWithHesFlow_Case21_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                        case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem);
                            break;
                    }

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    string woId = null;
                    InternalWorkOrderV1 iwo = null;

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    woId = wo.Id;

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await serviceWo.ApplyStandardWorkOrderValidationStrategyAsync(1000, 1000, cancellationToken).ConfigureAwait(false);


                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);


                    var webAction = GetCancellationTammRequest(woId, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var erpAction = GetCancellationErpRequest(woId, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(woCanceled, true, false);

                    iwo = serviceWo.Load(woId);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, false);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale TELEGESTORE - Test case 22"), MemberData(nameof(GetMultiSacWorkForceOrderWithHesFlowTestData))]
        public async Task FunctionalTest_0037_WorkForceOrderWithHesFlow_Case22_Async(MdmHesPluginKind hesPlugin, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPlugin, uow);

                    switch (hesPlugin)
                    {
                        case MdmHesPluginKind.Atlantica:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);
                            break;

                        case MdmHesPluginKind.Zecca:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem);
                            break;

                        case MdmHesPluginKind.IBM:
                            ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem);
                            break;
                    }

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();

                    string woId = null;
                    InternalWorkOrderV1 iwo = null;

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    woId = wo.Id;

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.New));

                    var webAction = GetCancellationTammRequest(woId, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(woId);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.New));

                    var erpAction = GetCancellationErpRequest(woId, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(woCanceled, true, true);

                    iwo = serviceWo.Load(woId);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    cmds = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());

                    Assert.True(!cmds.IsNullOrEmpty());
                    Assert.True(cmds.All(x => x.Status == MdmCommandStatus.Canceled));
                    Assert.True(cmds.All(x => x.FailureInfo.Code == MdmCommandErrorCode.Canceled));

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale ATLANTICA - Test case 23.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaWorkForceOrder_Case23A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                     {
                        sentInfo,
                     };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);


                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale RabbitMQ - Test case 23.A.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem)]
        public async Task FunctionalTest_0037_WorkForceOrder_Case23A2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                     {
                        sentInfo,
                     };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);


                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale ATLANTICA - Test case 24.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaWorkForceOrder_Case24A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale RabbitMQ - Test case 24.A.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem)]
        public async Task FunctionalTest_0037_WorkForceOrder_Case24A2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Single(sentMessages);
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(addCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    var cancLog = logs.First(x => x.Phase == MdmWorkOrderPhaseKind.WorkOrderCancellation);
                    Assert.False(cancLog.Outcome);
                    Assert.True(cancLog.FailureInfo.Code == MdmWorkOrderErrorCode.CancellationFailed);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale ATLANTICA - Test case 25.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaWorkForceOrder_Case25A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var responseCanc = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(responseCanc);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale RabbitMQ - Test case 25.A.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem)]
        public async Task FunctionalTest_0037_WorkForceOrder_Case25A2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.New);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Single(sentMessages);
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateCanceledInfoForRemoteWorkOrderOrWorkForceOrderWithHesFlow(iwo, true, true);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Canceled);
                    Assert.True(primaryCmd.FailureInfo.Code == MdmCommandErrorCode.Canceled);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Completed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, true);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    var markedIwos = serviceWo.MarkWorkOrdersToNotify(MdmErpCode.TerranovaWorkForce, null, null, null, 0);
                    var markedIwo = markedIwos.Items.First(x => x.Id == iwo.Id);

                    var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(markedIwo);

                    ValidateTerranovaWorkForceCancellationInfo(mdmwOutcome);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale ATLANTICA - Test case 26.A"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_AtlanticaWorkForceOrder_Case26A_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 1);

                    QueueCommandV1 queueCommand = null;
                    AssertTrue(sendQueue.TryPeek(out queueCommand));
                    AssertTrue(queueCommand != null && queueCommand.Command.Code == MdmCommandCode.Cancellation && queueCommand.Command.LinkedCommandId == primaryCmd.Id && queueCommand.Command.LinkedCommandCode == primaryCmd.Code);
                    sendQueue.TryDequeue(out _);

                    var queueCancContent = queueCommand.Command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);
                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.True(queueCancContent.RequestIdToCancel == primaryCmd.HesTicket.Value.ToString());
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == iwo.Code);
                    Assert.True(queueCancContent.RequestIdToCancel == origCancContent.RequestIdToCancel);
                    Assert.True(queueCancContent.WorkOrderCodeToCancel == origCancContent.WorkOrderCodeToCancel);

                    var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                    AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);
                    AssertTrue(hesQueueMessage.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName);
                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);

                    sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = addCmd.Id, RawContent = "RAWCONTENT", Ticket = addCmd.HesTicket };
                    commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    Assert.True(updatedCmds == 1);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    var responseCanc = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), false, new FailureInfoV1() { Code = "EG01", Message = "Error description" }),
                    };
                    uowQueues.AtlanticaService.ParseResponse(responseCanc);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(!addCmd.FailureInfo.Code.IsNullOrEmpty());

                    enqueueResult = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(uowQueues.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                    Assert.True(sendQueue.Count() == 0);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCancellationFailedLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema locale RabbitMQ - Test case 26.A.2")]
        [InlineData(MdmHesPluginKind.Zecca, MdmCommunicationsTraceExternalSystem.ZeccaHes, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem)]
        [InlineData(MdmHesPluginKind.IBM, MdmCommunicationsTraceExternalSystem.IBMHes, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem)]
        public async Task FunctionalTest_0037_WorkForceOrder_Case26A2_Async(MdmHesPluginKind hesPluginKind, MdmCommunicationsTraceExternalSystem externalSystem, string moduleCode)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            var context = TestContext;

            var nMessages = 0;
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;

            using (var uowQueues = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(hesPluginKind, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, moduleCode);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();
                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForAcceptedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    var woCanceled = resultCancellationErp.Content.Data;

                    ValidateInCancellationInfo(woCanceled);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCanceledLogs(logs, true, false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    Func<InternalCommandV1> loadAdditionalCommand = () =>
                    {
                        var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());
                        AssertTrue(!addCmds.IsNullOrEmpty());
                        AssertTrue(addCmds.Count() == 1);
                        return addCmds.First();
                    };

                    var addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.New);

                    var queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null);
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    var sentMessages = uowQueues.GetSentMessages();
                    Assert.Single(sentMessages);
                    var sentCommand = sentMessages.Single();
                    uowQueues.ClearSentMessages();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentCommand);
                    var sentOrderRequest = sentCommand.DeserializeXml<CustomerManagementOrderRequest>();

                    var origCancContent = addCmd.Content.DeserializeJson<CancellationCommandContentExtendedV1>(uow.Context);

                    Assert.Equal(origCancContent.RequestIdToCancel, sentOrderRequest.Cancel.RequestId);
                    Assert.Equal(CustomerManagementOrderRequestAction.Cancel, sentOrderRequest.Action);
                    Assert.Equal(MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, sentOrderRequest.Cancel.WorkOrderCode);
                    Assert.Equal("AccountTransfer", iwo.Code);
                    Assert.Equal("AccountTransfer", origCancContent.WorkOrderCodeToCancel);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Pending);

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(addCmd.HesTicket.Value.ToString(), false, new FailureInfoV1() { Code = "EG01", Message = "Error description" });
                    uowQueues.StoreTestMessage(responseContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedCancellationCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    ValidateInCancellationInfo(iwo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);
                    Assert.True(!addCmd.FailureInfo.Code.IsNullOrEmpty());

                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    await uowQueues.ProcessQueueAsync(woSetup.Sinfo.IDN, queueInfo, maxItemsPerIteration, maxIterations, 0, 0, cancellationToken);

                    Assert.Empty(uowQueues.GetSentMessages());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    queueInfo = new RabbitMQQueueInfo(woSetup.Sinfo.IDN, StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "amqp://serverFake.com", "vhost", "usr", "pwd");
                    var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);
                    uowQueues.StoreTestMessage(publishContent, queueInfo);

                    await uowQueues.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    await serviceWo.ProcessReceivedStandardCommandsAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    addCmd = loadAdditionalCommand();

                    Assert.True(addCmd.Status == MdmCommandStatus.Failed);

                    logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    ValidateCancellationFailedLogs(logs);

                    ValidateCancellationOrmField(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = "0037 - Annullamento processo schema remoto con ERP - Test case 27"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0037_WorkForceOrderWithHesFlow_Case27_Async(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PROCACT", "M_PROCDADD", "UTE", "MSE", "M_IREA", "M_PLG", "M_PLGMSE");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null, null, repoLogs);

                    var woSetup = CreateSetupForRemoteWorkOrderTestCase(MdmHesPluginKind.Atlantica, uow);

                    ActivateModule(uow, woSetup.Sinfo.IDN, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    var request = BuildRequestForWorkForceOrderWithHesFlowTestCase(woSetup, uow);

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                    var erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    var webController = new WebWorkOrderV1Controller(uow).SetupForTest();

                    var resultEnqueueErp = erpController.Enqueue(request) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseEnqueueErp = await resultEnqueueErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    var wo = resultEnqueueErp.Content.Data;

                    Assert.True(resultEnqueueErp.Content.Info.Status == TrnDataOutcomeStatus.Success);
                    Assert.True(!wo.Id.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    var iwo = serviceWo.Load(wo.Id);

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        var commands = repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1());
                        return !commands.IsNullOrEmpty() ? commands.First() : null;
                    };

                    var primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.New);

                    var sentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = primaryCmd.Id, RawContent = "RAWCONTENT", Ticket = primaryCmd.HesTicket };
                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>
                    {
                       sentInfo,
                    };
                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Pending);

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);


                    var response = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        Value = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(primaryCmd.HesTicket.Value.ToString(), true, null),
                    };
                    uowQueues.AtlanticaService.ParseResponse(response);

                    var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(primaryCmd.HesTicket.Value.ToString(), true, null, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.AccountTransfer, true, request.DeviceSerialNumber);
                    var publish = new QueueTextMessageV1()
                    {
                        QueueName = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                        Value = publishItem.SerializeAsXml(Encoding.UTF8)
                    };
                    uowQueues.AtlanticaService.ParsePublish(publish);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    var webAction = GetCancellationTammRequest(wo.Id, uow.Context);

                    var resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    var addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());

                    Assert.True(addCmds.IsNullOrEmpty());

                    var erpAction = GetCancellationErpRequest(wo.Id, uow.Context);

                    var resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.InProgress);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Received);

                    addCmds = repoCommands.SearchForAdditionalCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1());

                    Assert.True(addCmds.IsNullOrEmpty());

                    await uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(cancellationToken).ConfigureAwait(false);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    primaryCmd = loadPrimaryCommand();

                    Assert.True(primaryCmd.Status == MdmCommandStatus.Completed);

                    resultCancellationWeb = webController.Update(webAction) as TrnWebApiResult<WebWorkOrderV1>;
                    responseCancellationWeb = await resultCancellationWeb.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationWeb, responseCancellationWeb);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    resultCancellationErp = erpController.Update(erpAction) as TrnWebApiResult<WorkOrderV1>;
                    responseCancellationErp = await resultCancellationErp.ExecuteAsync(cancellationToken).ConfigureAwait(false);

                    ValidateForRejectedCancellationRequest(resultCancellationErp, responseCancellationErp);

                    iwo = serviceWo.Load(wo.Id);

                    Assert.True(iwo.Status == MdmWorkOrderStatus.Completed);
                    Assert.True(iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(iwo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);

                    var logs = repoLogs.Search(new WorkOrderLogV1Constraints() { WorkOrderId = iwo.Id }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                    var reqLogs = logs.Where(x => x.Phase == MdmWorkOrderPhaseKind.CancellationRequestReceived);
                    Assert.True(reqLogs.All(x => !x.Outcome));

                    ValidateCancellationOrmFieldForRejectedRequest(iwo.Id, uow);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

    }
}
