using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Data.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private class InternalWarehouseDeviceInfoV1
        {
            public string Id { get; set; }
            public string SerialNumber { get; set; }
        }

        private string GetInstalledDeviceSerialNumber(InternalWorkOrderV1 wo, InternalCommandV1 installationCommand)
        {
            var finalize = wo.ExternalContent?.Finalize;
            string installedDeviceSerialNumber = finalize?.InstalledDeviceSerialNumber;

            if (installedDeviceSerialNumber.IsNullOrWhiteSpace())
            {
                installedDeviceSerialNumber = GetInstalledDeviceSerialNumber(installationCommand);
            }

            return installedDeviceSerialNumber;
        }

        private string GetInstalledDeviceSerialNumber(InternalCommandV1 command)
        {
            string installedDeviceSerialNumber = null;

            if (command != null)
            {
                switch (command.WorkOrderFlow)
                {
                    case MdmWorkOrderFlow.ExternalHes:
                        {
                            if (command.Code == MdmCommandCode.Installation
                                || command.Code == MdmCommandCode.EmergencyInstallation
                                || command.Code == MdmCommandCode.Substitution
                                || command.Code == MdmCommandCode.SubstitutionWithoutReprogramming
                                || command.Code == MdmCommandCode.UnplannedSubstitution
                                || command.Code == MdmCommandCode.EmergencySubstitution)
                            {
                                WorkForceCommandOutcomeContentV1 workForceOutcomeContent = GetWorkForceCommandOutcomeContent(command);
                                if (workForceOutcomeContent != null)
                                    installedDeviceSerialNumber = workForceOutcomeContent.SerialNumber;
                            }
                        }
                        break;

                    case MdmWorkOrderFlow.Standard:
                    default:
                        {
                            if (command.Code == MdmCommandCode.Installation || command.Code == MdmCommandCode.EmergencyInstallation)
                            {
                                WorkForceCommandOutcomeContentV1 workForceOutcomeContent = ParseRawWorkForceOutcomeContent(command.OutcomeContent?.Raw);
                                if (workForceOutcomeContent != null)
                                    installedDeviceSerialNumber = (workForceOutcomeContent.SerialNumber).IfNullOrWhiteSpace(() => GetInstalledDeviceSerialNumber(workForceOutcomeContent.TammMobileOutcome));
                            }
                        }
                        break;
                }
            }

            return installedDeviceSerialNumber;
        }

        private string GetInstalledDeviceSerialNumber(UnplannedWorkOrderRequestV1 request)
        {
            string installedDeviceSerialNumber = null;

            if (request != null && request.Code != null)
            {
                switch (request.Code)
                {
                    case MdmWorkOrderCode.EmergencyInstallation:
                    case MdmWorkOrderCode.EmergencySubstitution:
                        {
                            installedDeviceSerialNumber = request.DeviceSerialNumber;
                        }
                        break;
                }
            }

            return installedDeviceSerialNumber;
        }

        private string GetInstalledDeviceSerialNumber(TammMobileActivityOutcomeV1 installationActivity)
        {
            return installationActivity?.DeviceData?.Parameters?.SerialNumber;
        }

        private string GetRemovedDeviceSerialNumber(InternalWorkOrderV1 wo, InternalCommandV1 removalCommand)
        {
            var finalize = wo.ExternalContent?.Finalize;
            string removedDeviceSerialNumber = finalize?.RemovedDeviceSerialNumber;

            if (removedDeviceSerialNumber.IsNullOrWhiteSpace() && removalCommand != null)
            {
                WorkForceCommandOutcomeContentV1 workForceOutcomeContent = ParseRawWorkForceOutcomeContent(removalCommand.OutcomeContent?.Raw);
                if (workForceOutcomeContent != null)
                    removedDeviceSerialNumber = workForceOutcomeContent.SerialNumber ?? workForceOutcomeContent.TammMobileOutcome?.DeviceData?.Parameters?.SerialNumber;
            }

            if (removedDeviceSerialNumber.IsNullOrWhiteSpace())
            {
                removedDeviceSerialNumber = wo.DeviceSerialNumber;
            }

            return removedDeviceSerialNumber;
        }

        public TammMobileActivityOutcomeV1 GetTammMobileOutcome(CommandOutcomeContentV1 outcomeContent)
        {
            WorkForceCommandOutcomeContentV1 workForceOutcomeContent = ParseRawWorkForceOutcomeContent(outcomeContent?.Raw);
            return workForceOutcomeContent?.TammMobileOutcome;
        }

        public WorkForceCommandOutcomeContentV1 ParseRawWorkForceOutcomeContent(string raw)
        {
            if (raw == null)
                return null;

            WorkForceCommandOutcomeContentV1 outcome = raw.TryDeserializeJson<WorkForceCommandOutcomeContentV1>(UnitOfWork.Context);
            return outcome;
        }

        public InternalCommandV1 BuildCommandFromRawWorkForceOutcomeContent(string raw)
        {
            WorkForceCommandOutcomeContentV1 outcome = ParseRawWorkForceOutcomeContent(raw);

            InternalCommandV1 command = new InternalCommandV1();

            if (outcome != null)
            {
                if (outcome.Result)
                {
                    command.Status = MdmCommandStatus.Completed;
                }
                else
                {
                    command.Status = MdmCommandStatus.Failed;
                    command.FailureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.GenericError, Message = outcome.Note };
                }

                var tammMobileExecutionTimestamp = outcome.TammMobileOutcome?.ExecutionTimestamp;

                command.ExecutionDate = tammMobileExecutionTimestamp ?? outcome.ExecutionDate;
                command.RequestSentDate = tammMobileExecutionTimestamp;
            }

            return command;
        }

        public List<InternalReadingRawDataV1> ParseWorkForceOutcomeContentForReadings(string raw)
        {
            if (raw == null)
                return new List<InternalReadingRawDataV1>();

            WorkForceCommandOutcomeContentV1 outcome = raw.TryDeserializeJson<WorkForceCommandOutcomeContentV1>(UnitOfWork.Context);
            return outcome?.Readings;
        }

        public void FillReadingsWithDefaulDataIfApplicable(List<InternalReadingRawDataV1> readings, string deviceSerialNumber)
        {
            if (readings != null && readings.Count > 0 && !deviceSerialNumber.IsNullOrWhiteSpace())
            {
                readings.ForEach(x =>
                {
                    if (x.DeviceSerialNumber.IsNullOrEmpty())
                    {
                        x.DeviceSerialNumber = deviceSerialNumber;
                    }
                });
            }
        }


        private List<string> GetAllRemoteCommandCodesForWorkForceWorkOrder()
        {
            List<string> remoteCommands = new List<string>();
            remoteCommands.Add(MdmCommandCode.AddDeviceToHes);
            remoteCommands.Add(MdmCommandCode.AddDeviceinHes);
            remoteCommands.Add(MdmCommandCode.RemoveDeviceFromHes);
            remoteCommands.Add(MdmCommandCode.UpdateDeviceToHes);
            remoteCommands.Add(MdmCommandCode.UpdateDeviceinHes);
            remoteCommands.Add(MdmCommandCode.LoadProfileReprogramming);
            remoteCommands.Add(MdmCommandCode.MeasurementReprogramming);

            return remoteCommands;
        }

        private string GetInstalledDeviceId(InternalWorkOrderV1 iwo, InternalCommandV1 installationCommand)
        {
            if (installationCommand != null && !installationCommand.DeviceId.IsNullOrWhiteSpace())
                return installationCommand.DeviceId;

            string installedDeviceSerialNumber = GetInstalledDeviceSerialNumber(iwo, installationCommand);

            var device = SearchWarehouseDeviceInfo(installedDeviceSerialNumber, iwo.Service, iwo.Company.Id);
            return device?.Id;
        }

        private InternalWarehouseDeviceInfoV1 SearchWarehouseDeviceInfo(string serialNumber, MdmServiceKind service, string companyId)
        {
            var serialNumberFilter = new TrnStringFilter(serialNumber);
            var meters = UnitOfWork.Masterfiles.SearchByExternalIdentifier(service, companyId, serialNumberFilter, null, new TrnSearchSettingsV1() { MaxItems = 2 }) ?? new List<WarehouseDeviceV1>();

            if (meters?.Count() == 1)
            {
                var meter = meters.First();
                return new InternalWarehouseDeviceInfoV1() { Id = meter.Id, SerialNumber = meter.SerialNumber };
            }
            else
            {
                return null;
            }

        }

        private void UpdateRemovalCommandDeviceInfoIfNeeded(InternalCommandV1 removalCommand, InternalWorkOrderV1 iwo)
        {
            if (removalCommand.DeviceId.IsNullOrWhiteSpace())
            {
                string removedSerialNumber = GetRemovedDeviceSerialNumber(iwo, removalCommand);

                var removedDevice = SearchWarehouseDeviceInfo(removedSerialNumber, iwo.Service, iwo.Company.Id);

                if (removedDevice != null && !removedDevice.Id.IsNullOrWhiteSpace())
                {
                    removalCommand.DeviceId = removedDevice.Id;
                    _repoCommands.UpdateDeviceInfo(removalCommand.Id, removedDevice.Id);
                }
                else
                    UnitOfWork.Logger.WriteError($"Unable to retrieve uniquely warehouse meter info for removed serial number {removedSerialNumber} of command ( {removalCommand.CleanId} )  of work order ( {iwo.CleanId} ).");
            }
        }

        private void UpdateInstallationCommandDeviceInfoIfNeeded(InternalCommandV1 insCommand, InternalWorkOrderV1 iwo)
        {
            if (insCommand.DeviceId.IsNullOrWhiteSpace())
            {
                string installedSerialNumber = GetInstalledDeviceSerialNumber(iwo, insCommand);

                var installedDevice = !installedSerialNumber.IsNullOrEmpty() ? SearchWarehouseDeviceInfo(installedSerialNumber, iwo.Service, iwo.Company.Id) : null;

                if (installedDevice != null && !installedDevice.Id.IsNullOrWhiteSpace())
                {
                    insCommand.DeviceId = installedDevice.Id;
                    _repoCommands.UpdateDeviceInfo(insCommand.Id, installedDevice.Id);
                }
                else
                    UnitOfWork.Logger.WriteError($"Unable to retrieve uniquely warehouse meter info for installed serial number {installedSerialNumber} of command ( {insCommand.CleanId} ) of work order ( {iwo.CleanId} ).");

            }

        }
    }
}
