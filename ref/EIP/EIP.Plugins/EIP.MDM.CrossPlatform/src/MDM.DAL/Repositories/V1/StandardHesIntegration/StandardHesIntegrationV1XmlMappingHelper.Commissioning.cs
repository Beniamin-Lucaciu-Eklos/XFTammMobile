using System;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Commissioning;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        public static DeviceRawDataV1 MapCommissioningForDeviceData(CommissioningPublish publishCommissioningItem)
        {
            if (publishCommissioningItem.Outcome == Queues.StandardIntegration.Electric.Commissioning.OutcomeType.Failed)
                return null;

            var sourceOfComissioning = publishCommissioningItem.SourceSpecified ? publishCommissioningItem.Source.ToString() : string.Empty;

            var rawStatus = MapCommissioningMeterStatusToMdmSupplyPointCommissioningStatus(publishCommissioningItem.MeterStatus).GetDbValue();

            DeviceRawDataV1 item = new DeviceRawDataV1()
            {
                RemoteReadingId = "######",
                DeviceSerialNumber = publishCommissioningItem.MeterSerialNumber,
                SupplyPointCode = publishCommissioningItem.SupplyPointCode,
                DeviceCommunicationDate = publishCommissioningItem.CommissioningTimestamp,
                AcquisitionDate = publishCommissioningItem.MessageTimestamp,
                Kind = MapCommissioningMeterStatusToDeviceRawDataKind(publishCommissioningItem.MeterStatus),
                RawValue = DeviceRawDataV1MappingHelper.BuildRawReachabilityOrInstallationStatusInfoValue(rawStatus, publishCommissioningItem.CommissioningTimestamp, publishCommissioningItem.LinePhase, publishCommissioningItem.InvertedPhase.ToString(), sourceOfComissioning),
            };

            return item;
        }

        private static MdmDeviceRawDataKind MapCommissioningMeterStatusToDeviceRawDataKind(MeterStatusType meterStatus)
        {
            switch (meterStatus)
            {
                case MeterStatusType.Installed:
                case MeterStatusType.Removed:
                    return MdmDeviceRawDataKind.InstallationStatus;
                case MeterStatusType.Reachable:
                case MeterStatusType.Unreachable:
                    return MdmDeviceRawDataKind.ReachabilityStatus;
                default:
                    throw new TrnNotSupportedException($"MeterStatusType {meterStatus} not supported");
            }
        }

        public static InternalCommandV1 MapPublishCommissioningOutcome(CommissioningPublish publishCommissioningItem)
        {
            Guid tempHesTkt;

            // Gabriele: create Work Order Log item only for RAG (feedback for Enter Meter)
            if (MapCommissioningMeterStatusToMdmSupplyPointCommissioningStatus(publishCommissioningItem.MeterStatus) != MdmSupplyPointCommissioningStatus.Reachable)
            {
                return null;
            }

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.TryParse(publishCommissioningItem.MessageId, out tempHesTkt) ? Guid.Parse(publishCommissioningItem.MessageId) : (Guid?)null,
                ExecutionDate = publishCommissioningItem.ExecutionTimestampSpecified ? publishCommissioningItem.ExecutionTimestamp : DateTime.Now,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationPublishCommissioning,
                    Raw = publishCommissioningItem.SerializeAsXml(Encoding.UTF8),
                },
                Status = MapMdmCommandStatus(publishCommissioningItem.Outcome)
            };

            if (!publishCommissioningItem.ErrorCode.IsNullOrWhiteSpace() || !publishCommissioningItem.ErrorMessage.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { publishCommissioningItem.ErrorCode, publishCommissioningItem.ErrorMessage }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            return item;
        }

        private static MdmCommandStatus MapMdmCommandStatus(Queues.StandardIntegration.Electric.Commissioning.OutcomeType outcomeType)
        {
            switch (outcomeType)
            {
                case Queues.StandardIntegration.Electric.Commissioning.OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case Queues.StandardIntegration.Electric.Commissioning.OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcomeType}\" not supported");
            }
        }

        private static MdmSupplyPointCommissioningStatus MapCommissioningMeterStatusToMdmSupplyPointCommissioningStatus(MeterStatusType meterStatus)
        {
            switch (meterStatus)
            {
                case MeterStatusType.Installed:
                    return MdmSupplyPointCommissioningStatus.Installed;
                case MeterStatusType.Removed:
                    return MdmSupplyPointCommissioningStatus.Removed;
                case MeterStatusType.Reachable:
                    return MdmSupplyPointCommissioningStatus.Reachable;
                case MeterStatusType.Unreachable:
                    return MdmSupplyPointCommissioningStatus.Unreachable;
                default:
                    throw new TrnNotSupportedException($"MeterStatusType \"{meterStatus}\" not supported");
            }
        }

    }
}
