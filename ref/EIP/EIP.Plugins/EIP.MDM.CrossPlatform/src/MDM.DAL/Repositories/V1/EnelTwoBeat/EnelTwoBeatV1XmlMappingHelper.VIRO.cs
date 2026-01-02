using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static partial class EnelTwoBeatV1XmlMappingHelper
    {
        private static string GetEnterViro_Request(InternalCommandHesV1 command, InterruptionsReadingElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            enterViroRequestList enterViroReq = new enterViroRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterViroReq.enterViroRequest = new enterViroRequestListEnterViroRequest[1];

            enterViroReq.enterViroRequest[0] = new enterViroRequestListEnterViroRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                supplyPointId = command.SupplyPointCode,
                meterSerialNumber = command.TargetExternalId,
                period = MapPeriodForViro(requestContent.Period)
            };

            return enterViroReq.SerializeAsXml(Encoding.UTF8);
        }

        private static enterViroRequestListEnterViroRequestPeriod MapPeriodForViro(MdmInterruptionsReadingPeriod? period)
        {
            if (!period.HasValue)
                return enterViroRequestListEnterViroRequestPeriod.C;

            switch (period)
            {
                case MdmInterruptionsReadingPeriod.Current:
                    return enterViroRequestListEnterViroRequestPeriod.C;
                case MdmInterruptionsReadingPeriod.Previous:
                    return enterViroRequestListEnterViroRequestPeriod.Item1;
                default:
                    throw new TrnNotSupportedException($"MdmInterruptionsReadingPeriod \"{period}\" not mapped yet!");
            }
        }

        public static InternalCommandV1 MapPublishViroOutcome(publishViroListPublishViro publishViroItem, string rawPublishViroContent)
        {
            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.Parse(publishViroItem.replyId),
                ExecutionDate = publishViroItem.timestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishViro,
                    Raw = rawPublishViroContent,
                },
                Status = MapMdmCommandStatus(publishViroItem.result, publishViroItem.status),
            };

            if (!publishViroItem.errorCode.IsNullOrWhiteSpace() || !publishViroItem.errorReason.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { publishViroItem.errorCode, publishViroItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            return item;
        }

        public static InternalCommandRawDataV1 MapPublishViroOutcomeForInternalCommandRawData(publishViroListPublishViro publishViroItem, publishViroList publishViroContent)
        {
            Guid tempHesTkt;

            InternalCommandRawDataV1 item = new InternalCommandRawDataV1()
            {
                HesTicket = Guid.Parse(publishViroItem.replyId),
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishViro,
                    Raw = publishViroContent.SerializeAsXml(Encoding.UTF8),
                },
                HesTicketForGroup = Guid.TryParse(publishViroContent.responseListIdentifier, out tempHesTkt) ? Guid.Parse(publishViroContent.responseListIdentifier) : (Guid?)null,
            };

            return item;
        }

        private static MdmCommandStatus MapMdmCommandStatus(publishViroListPublishViroResult result, publishViroListPublishViroStatus status)
        {
            switch (result)
            {
                case publishViroListPublishViroResult.OK:
                    switch (status)
                    {
                        case publishViroListPublishViroStatus.EXE:
                            return MdmCommandStatus.Completed;
                        case publishViroListPublishViroStatus.ERR:
                            return MdmCommandStatus.Failed;
                        default:
                            throw new TrnNotSupportedException($"publishViroListPublishViroStatus \"{status}\" not supported");
                    }

                case publishViroListPublishViroResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"publishViroListPublishViroResult \"{result}\" not supported");
            }
        }

        public static List<ElectricInterruptionRawDataV1> MapPublishViroData(publishViroListPublishViro publishViroItem)
        {
            var items = new List<ElectricInterruptionRawDataV1>();

            Action<List<ElectricInterruptionRawDataV1>> AddToOutcomeIfNotNullOrEmpty = (data) =>
            {
                if (!data.IsNullOrEmpty())
                    items.AddRange(data);
            };

            if (publishViroItem != null)
            {
                var phaseRItems = MapPublishViroListPublishViroPhaseR(publishViroItem.phaseR);
                AddToOutcomeIfNotNullOrEmpty(phaseRItems);

                var phaseSItems = MapPublishViroListPublishViroPhaseS(publishViroItem.phaseS);
                AddToOutcomeIfNotNullOrEmpty(phaseSItems);

                var phaseTItems = MapPublishViroListPublishViroPhaseT(publishViroItem.phaseT);
                AddToOutcomeIfNotNullOrEmpty(phaseTItems);

                if (!items.IsNullOrEmpty())
                    items.ForEach(x =>
                    {
                        x.DeviceSerialNumber = publishViroItem.meterSerialNumber;
                        x.RemoteReadingId = publishViroItem.meterSerialNumber;
                        x.SupplyPointCode = publishViroItem.supplyPointId;
                        x.AcquisitionDate = publishViroItem.readingDate;
                    });

            }

            return items;
        }

        private static void Fill(this ElectricInterruptionRawDataV1 interruption, voltageInterruptionEvent vEvent)
        {
            interruption.StartDate = vEvent.dateTime;
            interruption.DurationSecs = vEvent.duration;
            interruption.Kind = MapVoltageInterruptionEventType(vEvent.type);
        }

        private static MdmElectricInterruptionKind MapVoltageInterruptionEventType(voltageInterruptionEventType eType)
        {
            switch (eType)
            {
                case voltageInterruptionEventType.PF:
                    return MdmElectricInterruptionKind.PowerFailure;

                default:
                case voltageInterruptionEventType.VI:
                    return MdmElectricInterruptionKind.VoltageInterruption;
            }
        }

        public static List<ElectricInterruptionRawDataV1> MapPublishViroListPublishViroPhaseR(publishViroListPublishViroPhaseR phaseR)
        {
            var items = new List<ElectricInterruptionRawDataV1>();

            if (phaseR != null && phaseR.voltageInterruptionEvent != null)
            {
                var statistics = new ElectricInterruptionStatisticsV1
                {
                    TransientVoltageInterruptionsSecs = phaseR.tshv,
                    ShortVoltageInterruptionsSecs = phaseR.tavv,
                    LongVoltageInterruptionsSecs = phaseR.tlov,
                    TransientVoltageInterruptionsCount = phaseR.nshv,
                    ShortVoltageInterruptionsCount = phaseR.navv,
                    LongVoltageInterruptionsCount = phaseR.nlov,
                };

                phaseR.voltageInterruptionEvent.Each(x =>
                {
                    var item = new ElectricInterruptionRawDataV1 { Phase = MdmElectricPowerPhase.L1, Statistics = statistics };
                    item.Fill(x);
                    items.Add(item);
                });
            }

            return items;
        }

        public static List<ElectricInterruptionRawDataV1> MapPublishViroListPublishViroPhaseS(publishViroListPublishViroPhaseS phaseS)
        {
            var items = new List<ElectricInterruptionRawDataV1>();

            if (phaseS != null && phaseS.voltageInterruptionEvent != null)
            {
                var statistics = new ElectricInterruptionStatisticsV1
                {
                    TransientVoltageInterruptionsSecs = phaseS.tshv,
                    ShortVoltageInterruptionsSecs = phaseS.tavv,
                    LongVoltageInterruptionsSecs = phaseS.tlov,
                    TransientVoltageInterruptionsCount = phaseS.nshv,
                    ShortVoltageInterruptionsCount = phaseS.navv,
                    LongVoltageInterruptionsCount = phaseS.nlov,
                };

                phaseS.voltageInterruptionEvent.Each(x =>
                {
                    var item = new ElectricInterruptionRawDataV1 { Phase = MdmElectricPowerPhase.L2, Statistics = statistics };
                    item.Fill(x);
                    items.Add(item);
                });
            }

            return items;
        }

        public static List<ElectricInterruptionRawDataV1> MapPublishViroListPublishViroPhaseT(publishViroListPublishViroPhaseT phaseT)
        {
            var items = new List<ElectricInterruptionRawDataV1>();

            if (phaseT != null && phaseT.voltageInterruptionEvent != null)
            {
                var statistics = new ElectricInterruptionStatisticsV1
                {
                    TransientVoltageInterruptionsSecs = phaseT.tshv,
                    ShortVoltageInterruptionsSecs = phaseT.tavv,
                    LongVoltageInterruptionsSecs = phaseT.tlov,
                    TransientVoltageInterruptionsCount = phaseT.nshv,
                    ShortVoltageInterruptionsCount = phaseT.navv,
                    LongVoltageInterruptionsCount = phaseT.nlov,
                };

                phaseT.voltageInterruptionEvent.Each(x =>
                {
                    var item = new ElectricInterruptionRawDataV1 { Phase = MdmElectricPowerPhase.L3, Statistics = statistics };
                    item.Fill(x);
                    items.Add(item);
                });
            }

            return items;
        }
    }
}
