using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static partial class EnelTwoBeatV1XmlMappingHelper
    {
        private static string GetEnterVvro_Request(InternalCommandHesV1 command, VoltageVariationsReadingElectricCommandContentExtendedV1 requestContent)
        {
            var vvroIdentifier = BuildRequestIdentifier(command);
            var requestIdentifier = BuildNumericRequestIdentifier();

            enterVvroRequestList enterVvroReq = new enterVvroRequestList()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterVvroReq.enterVvroRequest = new enterVvroRequestListEnterVvroRequest[1];

            enterVvroReq.enterVvroRequest[0] = new enterVvroRequestListEnterVvroRequest()
            {
                requestId = requestIdentifier,
                vvroId = vvroIdentifier,
                itemId = 0,
                supplyPointId = command.SupplyPointCode,
                period = MapPeriodForVvro(requestContent.Period)
            };

            return enterVvroReq.SerializeAsXml(Encoding.UTF8);
        }

        private static enterVvroRequestListEnterVvroRequestPeriod MapPeriodForVvro(MdmVoltageVariationsReadingPeriod? period)
        {
            if (!period.HasValue)
                return enterVvroRequestListEnterVvroRequestPeriod.C;

            switch (period)
            {
                case MdmVoltageVariationsReadingPeriod.Current:
                    return enterVvroRequestListEnterVvroRequestPeriod.C;
                case MdmVoltageVariationsReadingPeriod.Previous:
                    return enterVvroRequestListEnterVvroRequestPeriod.Item1;
                default:
                    throw new TrnNotSupportedException($"MdmVoltageVariationsReadingPeriod \"{period}\" not mapped yet!");
            }
        }

        private static enterVvroRequestListEnterVvroRequestPeriod1_1 MapPeriodForVvro1_1(MdmVoltageVariationsReadingPeriod? period)
        {
            if (!period.HasValue)
                return enterVvroRequestListEnterVvroRequestPeriod1_1.C;

            switch (period)
            {
                case MdmVoltageVariationsReadingPeriod.Current:
                    return enterVvroRequestListEnterVvroRequestPeriod1_1.C;
                case MdmVoltageVariationsReadingPeriod.Previous:
                    return enterVvroRequestListEnterVvroRequestPeriod1_1.Item1;
                default:
                    throw new TrnNotSupportedException($"MdmVoltageVariationsReadingPeriod \"{period}\" not mapped yet!");
            }
        }

        private static enterVvroRequestListEnterVvroRequestPeriod1_2 MapPeriodForVvro1_2(MdmVoltageVariationsReadingPeriod? period)
        {
            if (!period.HasValue)
                return enterVvroRequestListEnterVvroRequestPeriod1_2.C;

            switch (period)
            {
                case MdmVoltageVariationsReadingPeriod.Current:
                    return enterVvroRequestListEnterVvroRequestPeriod1_2.C;
                case MdmVoltageVariationsReadingPeriod.Previous:
                    return enterVvroRequestListEnterVvroRequestPeriod1_2.Item1;
                default:
                    throw new TrnNotSupportedException($"MdmVoltageVariationsReadingPeriod \"{period}\" not mapped yet!");
            }
        }

        private static string GetEnterVvro_Request1_1(InternalCommandHesV1 command, VoltageVariationsReadingElectricCommandContentExtendedV1 requestContent)
        {
            var vvroIdentifier = BuildRequestIdentifier(command);
            var requestIdentifier = BuildRequestIdentifier(command);

            enterVvroRequestList1_1 enterVvroReq = new enterVvroRequestList1_1()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterVvroReq.enterVvroRequest = new enterVvroRequestListEnterVvroRequest1_1[1];

            enterVvroReq.enterVvroRequest[0] = new enterVvroRequestListEnterVvroRequest1_1()
            {
                requestId = requestIdentifier,
                supplyPointId = command.SupplyPointCode,
                meterSerialNumber = command.DeviceSerialNumber,
                period = MapPeriodForVvro1_1(requestContent.Period)
            };

            return enterVvroReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterVvro_Request1_2(InternalCommandHesV1 command, VoltageVariationsReadingElectricCommandContentExtendedV1 requestContent)
        {
            var vvroIdentifier = BuildRequestIdentifier(command);
            var requestIdentifier = BuildRequestIdentifier(command);

            enterVvroRequestList1_2 enterVvroReq = new enterVvroRequestList1_2()
            {
                company = requestContent.CompanyCode,
                requestListIdentifier = requestIdentifier
            };

            enterVvroReq.enterVvroRequest = new enterVvroRequestListEnterVvroRequest1_2[1];

            enterVvroReq.enterVvroRequest[0] = new enterVvroRequestListEnterVvroRequest1_2()
            {
                requestId = requestIdentifier,
                supplyPointId = command.SupplyPointCode,
                meterSerialNumber = command.DeviceSerialNumber,
                period = MapPeriodForVvro1_2(requestContent.Period)
            };

            return enterVvroReq.SerializeAsXml(Encoding.UTF8);
        }

        public static InternalCommandV1 MapPublishVvroOutcome(publishVvroListPublishVvro publishVvroItem, publishVvroList publishVvroContent)
        {
            Guid tempHesTkt;

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.TryParse(publishVvroItem.replyId, out tempHesTkt) ? Guid.Parse(publishVvroItem.replyId) : (Guid?)null,
                ExecutionDate = publishVvroItem.timestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishVvro,
                    Raw = publishVvroContent.SerializeAsXml(Encoding.UTF8),
                },
                Status = MapMdmCommandStatus(publishVvroItem.result, publishVvroItem.status)
            };

            if (!publishVvroItem.errorCode.IsNullOrWhiteSpace() || !publishVvroItem.errorReason.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { publishVvroItem.errorCode, publishVvroItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            return item;
        }

        private static MdmCommandStatus MapMdmCommandStatus(publishVvroListPublishVvroResult result, publishVvroListPublishVvroStatus status)
        {
            switch (result)
            {
                case publishVvroListPublishVvroResult.OK:
                    switch (status)
                    {
                        case publishVvroListPublishVvroStatus.EXE:
                            return MdmCommandStatus.Completed;
                        case publishVvroListPublishVvroStatus.ERR:
                            return MdmCommandStatus.Failed;
                        default:
                            throw new TrnNotSupportedException($"publishVvroListPublishVvroStatus \"{status}\" not supported");
                    }

                case publishVvroListPublishVvroResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"publishVvroListPublishVvroResult \"{result}\" not supported");
            }
        }

        public static InternalCommandRawDataV1 MapPublishVvroOutcomeForInternalCommandRawData(publishVvroListPublishVvro publishVvroItem, publishVvroList publishVvroContent)
        {
            Guid tempHesTkt;

            InternalCommandRawDataV1 item = new InternalCommandRawDataV1()
            {
                HesTicket = Guid.Parse(publishVvroItem.replyId),
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishVvro,
                    Raw = publishVvroContent.SerializeAsXml(Encoding.UTF8),
                },
                HesTicketForGroup = Guid.TryParse(publishVvroContent.responseListIdentifier, out tempHesTkt) ? Guid.Parse(publishVvroContent.responseListIdentifier) : (Guid?)null,
            };

            return item;
        }

        public static List<ElectricVoltageVariationRawDataV1> MapPublishVvroData(publishVvroListPublishVvro publishVvroItem)
        {
            var items = new List<ElectricVoltageVariationRawDataV1>();

            Action<ElectricVoltageVariationRawDataV1> AddToOutcomeIfNotNullOrEmpty = (data) =>
            {
                if (data != null)
                    items.Add(data);
            };

            if (publishVvroItem != null)
            {
                var phaseRItems = MapPublishVvroListPublishVvroPhaseR(publishVvroItem.phaseR);
                AddToOutcomeIfNotNullOrEmpty(phaseRItems);

                var phaseSItems = MapPublishVvroListPublishVvroPhaseS(publishVvroItem.phaseS);
                AddToOutcomeIfNotNullOrEmpty(phaseSItems);

                var phaseTItems = MapPublishVvroListPublishVvroPhaseT(publishVvroItem.phaseT);
                AddToOutcomeIfNotNullOrEmpty(phaseTItems);
            }

            items.ForEach(x =>
            {
                x.DeviceSerialNumber = publishVvroItem.meterSerialNumber;
                x.RemoteReadingId = publishVvroItem.meterSerialNumber;
                x.SupplyPointCode = publishVvroItem.supplyPointId;
                x.ReferenceDate = publishVvroItem.startPeriodDate;
            });

            return items;
        }

        private static void Fill(this InternalElectricVoltageVariationEventV1 voltageVariationEvent, voltageVariationEvent vEvent)
        {
            voltageVariationEvent.StartDate = vEvent.dateTime;
            var duration = double.Parse(vEvent.duration);
            voltageVariationEvent.EndDate = vEvent.dateTime.AddSeconds(duration);
        }

        private static ElectricVoltageVariationRawDataV1 MapPublishVvroListPublishVvroPhaseR(publishVvroListPublishVvroPhaseR phaseR)
        {
            var voltageVariation = new ElectricVoltageVariationRawDataV1 { Phase = MdmElectricPowerPhase.L1 };

            var voltageVariationEvents = new List<InternalElectricVoltageVariationEventV1>();

            if (phaseR != null)
            {
                if (phaseR.voltageVariationEvent != null)
                {
                    phaseR.voltageVariationEvent.Each(x =>
                    {
                        var item = new InternalElectricVoltageVariationEventV1();
                        item.Fill(x);
                        voltageVariationEvents.Add(item);
                    });
                }

                var tmpInt = 0;
                if (int.TryParse(phaseR.vMax, out tmpInt))
                    voltageVariation.MaxVoltage = int.Parse(phaseR.vMax);
                if (int.TryParse(phaseR.vMin, out tmpInt))
                    voltageVariation.MinVoltage = int.Parse(phaseR.vMin);
                if (int.TryParse(phaseR.vtOk, out tmpInt))
                    voltageVariation.NumberOfVoltageVariationsWithinTheLimit = int.Parse(phaseR.vtOk);
                if (int.TryParse(phaseR.vtKo, out tmpInt))
                    voltageVariation.NumberOfVoltageVariationsOutOfTheLimit = int.Parse(phaseR.vtKo);
                if (int.TryParse(phaseR.vMis, out tmpInt))
                    voltageVariation.CurrentVoltage = int.Parse(phaseR.vMis);
            }

            return voltageVariation;
        }

        private static ElectricVoltageVariationRawDataV1 MapPublishVvroListPublishVvroPhaseS(publishVvroListPublishVvroPhaseS phaseS)
        {
            var voltageVariation = new ElectricVoltageVariationRawDataV1 { Phase = MdmElectricPowerPhase.L2 };

            var voltageVariationEvents = new List<InternalElectricVoltageVariationEventV1>();

            if (phaseS != null)
            {
                if (phaseS.voltageVariationEvent != null)
                {
                    phaseS.voltageVariationEvent.Each(x =>
                    {
                        var item = new InternalElectricVoltageVariationEventV1();
                        item.Fill(x);
                        voltageVariationEvents.Add(item);
                    });
                }

                var tmpInt = 0;
                if (int.TryParse(phaseS.vMax, out tmpInt))
                    voltageVariation.MaxVoltage = int.Parse(phaseS.vMax);
                if (int.TryParse(phaseS.vMin, out tmpInt))
                    voltageVariation.MinVoltage = int.Parse(phaseS.vMin);
                if (int.TryParse(phaseS.vtOk, out tmpInt))
                    voltageVariation.NumberOfVoltageVariationsWithinTheLimit = int.Parse(phaseS.vtOk);
                if (int.TryParse(phaseS.vtKo, out tmpInt))
                    voltageVariation.NumberOfVoltageVariationsOutOfTheLimit = int.Parse(phaseS.vtKo);
                if (int.TryParse(phaseS.vMis, out tmpInt))
                    voltageVariation.CurrentVoltage = int.Parse(phaseS.vMis);
            }

            return voltageVariation;
        }

        private static ElectricVoltageVariationRawDataV1 MapPublishVvroListPublishVvroPhaseT(publishVvroListPublishVvroPhaseT phaseT)
        {
            var voltageVariation = new ElectricVoltageVariationRawDataV1 { Phase = MdmElectricPowerPhase.L3 };

            var voltageVariationEvents = new List<InternalElectricVoltageVariationEventV1>();

            if (phaseT != null)
            {
                if (phaseT.voltageVariationEvent != null)
                {
                    phaseT.voltageVariationEvent.Each(x =>
                    {
                        var item = new InternalElectricVoltageVariationEventV1();
                        item.Fill(x);
                        voltageVariationEvents.Add(item);
                    });
                }

                var tmpInt = 0;
                if (int.TryParse(phaseT.vMax, out tmpInt))
                    voltageVariation.MaxVoltage = int.Parse(phaseT.vMax);
                if (int.TryParse(phaseT.vMin, out tmpInt))
                    voltageVariation.MinVoltage = int.Parse(phaseT.vMin);
                if (int.TryParse(phaseT.vtOk, out tmpInt))
                    voltageVariation.NumberOfVoltageVariationsWithinTheLimit = int.Parse(phaseT.vtOk);
                if (int.TryParse(phaseT.vtKo, out tmpInt))
                    voltageVariation.NumberOfVoltageVariationsOutOfTheLimit = int.Parse(phaseT.vtKo);
                if (int.TryParse(phaseT.vMis, out tmpInt))
                    voltageVariation.CurrentVoltage = int.Parse(phaseT.vMis);
            }

            return voltageVariation;
        }
    }
}
