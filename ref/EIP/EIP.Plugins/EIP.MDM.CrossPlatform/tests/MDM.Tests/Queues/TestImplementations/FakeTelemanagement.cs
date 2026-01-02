using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters.Massive;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues.TestImplementations
{
    public class FakeTelemanagement : IMdmTelemanagementServices
    {
        public readonly string MessagePrefix = "qtmvalue-";
        private int _lastCommandId = 0;
        private long _firstProcactId = 0;
        private ITrnTextEncryptor _encryptor;
        private List<string> _nonFailedMessages = new List<string>();
        private int _nNonGroupedCmds;

        public FakeTelemanagement(ITrnTextEncryptor encryptor, int nNonGroupedCommands = 1)
        {
            _encryptor = encryptor;
            _nNonGroupedCmds = nNonGroupedCommands;
        }

        public void SetFirstProcactId(long id)
        {
            _firstProcactId = id;
        }

        public int GetTotNonFailedMessages()
        {
            return _nonFailedMessages.Count();
        }

        public List<string> GetNonFailedMessages()
        {
            return _nonFailedMessages;
        }

        public IWorkOrderV1Service WorkOrder => throw new NotImplementedException();

        public ICommandV1Service Command => throw new NotImplementedException();

        public List<QueueCommandV1> BuildQueueCommandsForAtlanticaSingleSendStrategy(List<InternalCommandHesV1> commands)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> BuildQueueCommandsForEnelTwoBeatSingleSendStrategy(List<InternalCommandHesV1> commands, CommandTargetTechnology commandTargetTechnology)
        {
            throw new NotImplementedException();
        }

        public int BulkUpdateForUndeliverableCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandInfo, bool cleanMarker = true)
        {
            throw new NotImplementedException();
        }

        public InternalSwMassiveOperationInfoImportItemV1 CheckDeviceSecurityKeys(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData)
        {
            throw new NotImplementedException();
        }

        public TrnDataOutcome<TrnDto> EnqueueDeviceSecurityKeysImportRequest(InternalSwMassiveOperationInfoV1 operation, SecurityKeysImportRequestV1 request)
        {
            throw new NotImplementedException();
        }

        public bool EnqueueHesUnplannedWorkOrder(UnplannedWorkOrderRequestV1 request)
        {
            throw new NotImplementedException();
        }

        public bool EnqueueHesUnplannedWorkOrderResponse(string companyIdOrExternalCode, bool isCompanyExternalCode, MdmHesPluginKind hesPlugin, WorkOrderResponseV1 response)
        {
            throw new NotImplementedException();
        }

        public InternalSwMassiveOperationInfoImportItemV1 ImportDeviceSecurityKeys(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildGroupedSendStrategyWorkOrderCommandsForAtlantica(int maxItemsPerIteration)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat(int maxItemsPerIteration)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyStandAloneCommandsForAtlantica(int maxItemsPerIteration)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyStandAloneCommandsForEnelTwoBeatQueues(int maxItemsPerIteration, TrnStringArrayFilter commandCodesFilter)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkForceOrderCommandsForEnelTwoBeat(int maxItemsPerIteration)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForAtlantica(int maxItemsPerIteration)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatQueues(int maxItemsPerIteration)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null)
        {
            return BuildTestCommands();
        }

        public List<QueueCommandV1> MarkAndBuildWorkOrderResponsesForAtlantica(int maxItemsPerIteration)
        {
            throw new NotImplementedException();
        }

        public Task SendCommandsToTerranovaHesAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public void Setup(IMdmUnitOfWork setup)
        {
            throw new NotImplementedException();
        }

        public Task UnmarkAllCommandsForCleanupAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public bool UpdateForUndeliverableHesUnplannedWorkOrderResponse(InternalUndeliverableCommandInfoV1 commandInfo)
        {
            throw new NotImplementedException();
        }

        private List<QueueCommandV1> BuildTestCommands()
        {
            var cmds = new List<QueueCommandV1>();

            cmds.Add(BuildCommand(failed: true, isResponse: true)); // failedCmdResp
            cmds.Add(BuildCommand(failed: true, isResponse: false)); // failedCmd
            //var nonGroupedCmdResp = BuildCommand(isResponse: true);
            for (int idx = 0; idx < _nNonGroupedCmds; idx++)
                cmds.Add(BuildCommand(isResponse: false)); // nonGroupedCmd
            cmds.Add(BuildCommand(grouped: true, isResponse: true)); // groupedCmd
            cmds.Add(BuildCommand(grouped: true, isResponse: false)); // groupedCmdResp

            _nonFailedMessages = cmds.Where(cmd => cmd.EnqueuingResponse.Status != Abstractions.MdmCommandRequestedStatus.Failed).Select(x => x.EnqueuingResponse.HesQueueMessage.Value).ToList();

            return cmds;
        }

        private QueueCommandV1 BuildCommand(bool failed = false, bool grouped = false, bool isResponse = false)
        {
            var now = DateTime.Now;

            var kproc = "999999";
            var procKey = new M_PROCKEY()
            {
                IDN = SampleStorage.SampleORM.SampleIDN,
                KPROC = kproc
            };

            var cmdKey = new M_PROCDKEY()
            {
                IDN = SampleStorage.SampleORM.SampleIDN,
                KPROC = kproc,
                DKEY = $"{_lastCommandId}"
            };

            var procactKey = new M_PROCACTKEY()
            {
                ID = _firstProcactId
            };

            var cmd = new QueueCommandV1()
            {
                Command = new InternalCommandHesV1()
                {
                    Id = isResponse ? procactKey.GetId(_encryptor) : cmdKey.GetId(_encryptor),
                    WorkOrderCode = Abstractions.MdmInternalWorkOrderCode.DataReading,
                    StartDate = now,
                    DueDate = now.AddDays(10),
                    HesProtocolCode = "hpc",
                    RemoteReadingId = $"rrId-{_lastCommandId}",
                    Service = Abstractions.MdmServiceKind.Electric,
                    HesPluginId = "plgid",
                    WorkOrderExecutionMode = Abstractions.MdmWorkOrderExecutionMode.Remote,
                    WorkOrderExecutionModeStrategy = Abstractions.MdmWorkOrderExecutionModeStrategy.SwitchToWorkForceIfRemoteExecutionFailed,
                    SupplyPointGroup = "spg",
                    WorkForceInfo = new WorkForceOrderInfoV1()
                    {
                        PositionAddress = "addr",
                        PositionMunicipality = "mun",
                        OperatorExternalId = "opextid",
                        OperationalUnitExternalId = "opunitextid",
                        AppointmentDate = now.AddDays(2),
                        CustomerPhoneNumber = "cpn",
                        CustomerDescription = "cdescr",
                        Notes = "notes"
                    },
                    IsResponse = isResponse,
                    LinkedCommandId = "linkedId"
                },
                EnqueuingResponse = new CommandEnqueuingResponseV1()
                {
                    Id = "resp1",
                    Status = failed ? Abstractions.MdmCommandRequestedStatus.Failed : Abstractions.MdmCommandRequestedStatus.Delivered,
                    FailureInfo = new CommandFailureInfoV1()
                    {
                        Code = "failcode",
                        Message = "failmsg"
                    },
                    RequestSentDate = now,
                    RequestContent = new CommandRequestContentV1()
                    {
                        Target = Abstractions.MdmCommandRequestTarget.StandardXmlHesIntegrationMeterRequest,
                        Address = "reqaddr",
                        Raw = "reqRaw"
                    },
                    HesQueueMessage = new Abstractions.V1.Queueing.QueueTextMessageV1()
                    {
                        CompanyInternalId = "cii",
                        QueueName = "qname",
                        Value = $"{MessagePrefix}{_lastCommandId}",
                        Address = "qtmaddr"
                    },
                    RequestAnswerDate = now,
                    RequestAnswerContent = new CommandAnswerContentV1()
                    {
                        Source = Abstractions.MdmCommandAnswerSource.Unknown,
                        Address = "racAddr",
                        Raw = "racRaw"
                    },
                    HesTicket = Guid.NewGuid(),
                    HesTicketForGroup = Guid.NewGuid(),
                    OutcomeContent = new CommandOutcomeContentV1()
                    {
                        Source = Abstractions.MdmCommandOutcomeSource.StandardXmlHesIntegrationOperationalUnitResponse,
                        Address = "ocAddr",
                        Raw = "ocRaw"
                    },
                    OutcomeDate = now,
                    ExecutionDate = now,
                },
                LinkedCommands = !grouped ? null : new List<InternalCommandHesV1>()
                    {
                        new InternalCommandHesV1()
                        {
                            Id = cmdKey.GetId(_encryptor),
                            HesTicket = Guid.NewGuid(),
                            HesTicketForGroup = Guid.NewGuid(),
                            WorkOrderCode = Abstractions.MdmInternalWorkOrderCode.DataReading,
                            StartDate = now.AddMinutes(30),
                            DueDate = now.AddDays(11),
                            HesProtocolCode = "hpc2",
                            RemoteReadingId = "rrId2",
                            Service = Abstractions.MdmServiceKind.Electric,
                            HesPluginId = "plgid2",
                            WorkOrderExecutionMode = Abstractions.MdmWorkOrderExecutionMode.Remote,
                            WorkOrderExecutionModeStrategy = Abstractions.MdmWorkOrderExecutionModeStrategy.SwitchToWorkForceIfRemoteExecutionFailed,
                            SupplyPointGroup = "spg2",
                            WorkForceInfo = new WorkForceOrderInfoV1()
                            {
                                PositionAddress = "addr2",
                                PositionMunicipality = "mun2",
                                OperatorExternalId = "opextid2",
                                OperationalUnitExternalId = "opunitextid2",
                                AppointmentDate = now.AddDays(3),
                                CustomerPhoneNumber = "cpn2",
                                CustomerDescription = "cdescr2",
                                Notes = "notes2"
                            },
                            IsResponse = false,
                            LinkedCommandId = "linkedId2"
                        }
                    }
            };

            _lastCommandId++;

            return cmd;
        }

        public Task UnmarkStandAloneAndGenericCommandsForCleanupAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task UnmarkAllWorkOrderDataForCleanupAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy(MdmHesPluginKind hesPlugin, List<InternalCommandHesV1> commands)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(int maxItemsPerIteration)
        {
            throw new NotImplementedException();
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyStandAloneCommandsForEnelTwoBeat(int maxItemsPerIteration, CommandTargetTechnology commandTargetTechnology)
        {
            throw new NotImplementedException();
        }
    }
}
