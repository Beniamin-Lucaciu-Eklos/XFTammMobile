using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce
{
    public static class TerranovaWorkForceV1MappingHelper
    {
        public static StandAloneResponse MapStandAloneResponse(InternalStandAloneCommandExtendedV1 iscmdEx, ITrnContext context)
        {
            var esitoInfo = MapEsito(iscmdEx.Status, iscmdEx.FailureInfo);

            var sar = new StandAloneResponse()
            {
                RequestId = iscmdEx.RequestId,
                Esito = esitoInfo.Item1,
                CausaleEsitoNegativo = esitoInfo.Item2,
                TipoRisposta = MapTipoRisposta(iscmdEx.Code),
                Raw = MapRaw(iscmdEx, context)
            };

            return sar;
        }

        public static List<AdditionalDataArgs> MapCommissioningNotifications(List<InternalDeviceRawDataToExportV1> items, ITrnContext context)
        {
            var mappedItems = new List<AdditionalDataArgs>();

            items.ForEach(x =>
            {
                try
                {
                    mappedItems.Add(MapCommissioningAdditionalData(x, context));
                }
                catch (Exception ex)
                {
                    context.Logger.WriteError($"Error mapping commissioning additional data notifications: {ex.Message}");
                }
            });

            return mappedItems;
        }

        private static string MapRaw(InternalStandAloneCommandExtendedV1 iscmdEx, ITrnContext context)
        {
            switch (iscmdEx.Code)
            {
                case MdmCommandCode.AddSubstationToHes:
                case MdmCommandCode.UpdateSubstationToHes:
                case MdmCommandCode.RemoveSubstationFromHes:
                case MdmCommandCode.AddTransformerToHes:
                case MdmCommandCode.RemoveTransformerFromHes:
                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                case MdmCommandCode.AddLineToTransformerLinkToHes:
                case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                    return null;

                case MdmCommandCode.InterruptionsReading:
                    {
                        var viroResponse = MapVIROResponse(iscmdEx);
                        return viroResponse.TrySerializeAsJson(context);
                    }

                case MdmCommandCode.VoltageVariationsReading:
                    {
                        var vvroResponse = MapVVROResponse(iscmdEx);
                        return vvroResponse.TrySerializeAsJson(context);
                    }

                default:
                    throw new TrnNotSupportedException($"Not supported {iscmdEx.Code} command code for MDMW Raw parameter");
            }
        }

        private static VIROResponse MapVIROResponse(InternalStandAloneCommandExtendedV1 iscmdEx)
        {
            var periods = new List<VIROPeriod>();

            if (!iscmdEx.OutcomeData?.ElectricInterruptions.IsNullOrEmpty() ?? false)
            {
                iscmdEx.OutcomeData.ElectricInterruptions.ForEach(x =>
                {
                    periods.Add(MapVIROPeriod(x));
                });
            }

            var viro = new VIROResponse
            {
                SupplyPointCode = iscmdEx.SupplyPointCode,
                Periods = periods,
            };

            return viro;
        }

        private static VIROPeriod MapVIROPeriod(ElectricInterruptionRawDataV1 iei)
        {
            var viroPeriod = new VIROPeriod
            {
                Phase = MapVIROPhase(iei.Phase.Value),
                DataInizioInterruzione = iei.StartDate.Value,
                DataFineInterruzione = iei.EndDate.Value,
            };

            return viroPeriod;
        }

        private static VIROPhase MapVIROPhase(MdmElectricPowerPhase phase)
        {
            switch (phase)
            {
                case MdmElectricPowerPhase.L1:
                    return VIROPhase.L1;

                case MdmElectricPowerPhase.L2:
                    return VIROPhase.L2;

                case MdmElectricPowerPhase.L3:
                    return VIROPhase.L3;

                default:
                    throw new TrnNotSupportedException($"Not supported {phase} MdmElectricPowerPhase for MDMW Raw parameter");
            }
        }

        private static VVROResponse MapVVROResponse(InternalStandAloneCommandExtendedV1 iscmdEx)
        {
            var voltageVariations = new List<VVROItem>();

            if (!iscmdEx.OutcomeData?.ElectricVoltageVariations.IsNullOrEmpty() ?? false)
            {
                iscmdEx.OutcomeData.ElectricVoltageVariations.ForEach(x =>
                {
                    voltageVariations.Add(MapVVROItem(x));
                });
            }

            var vvro = new VVROResponse
            {
                SupplyPointCode = iscmdEx.SupplyPointCode,
                Items = voltageVariations,
            };

            return vvro;
        }

        private static VVROItem MapVVROItem(ElectricVoltageVariationRawDataV1 ivv)
        {
            var vvroItem = new VVROItem
            {
                Phase = MapVIROPhase(ivv.Phase),
            };

            vvroItem.DateRef = ivv.ReferenceDate;
            vvroItem.Ok = ivv.NumberOfVoltageVariationsWithinTheLimit;
            vvroItem.Ko = ivv.NumberOfVoltageVariationsOutOfTheLimit;
            vvroItem.VMin = ivv.MinVoltage;
            vvroItem.VMax = ivv.MaxVoltage;

            return vvroItem;
        }

        private static string MapTipoRisposta(string mdmCommandCode)
        {
            switch (mdmCommandCode)
            {
                case MdmCommandCode.AddSubstationToHes:
                case MdmCommandCode.UpdateSubstationToHes:
                case MdmCommandCode.RemoveSubstationFromHes:
                case MdmCommandCode.AddTransformerToHes:
                case MdmCommandCode.RemoveTransformerFromHes:
                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                case MdmCommandCode.AddLineToTransformerLinkToHes:
                case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                    return "LVNFinalization";

                case MdmCommandCode.InterruptionsReading:
                    return "VIROFinalization";

                case MdmCommandCode.VoltageVariationsReading:
                    return "VVROFinalization";

                default:
                    throw new TrnNotSupportedException($"Not supported {mdmCommandCode} command code for MDMW TipoRisposta parameter");
            }
        }

        private static Tuple<string, string> MapEsito(MdmStandAloneCommandStatus cmdStatus, FailureInfoV1 failureInfo)
        {
            string mdmwResult = cmdStatus == MdmStandAloneCommandStatus.Completed ? "P" : "N";
            string mdmwFailureMessage = null;

            if (cmdStatus != MdmStandAloneCommandStatus.Completed)
            {
                switch (cmdStatus)
                {
                    case MdmStandAloneCommandStatus.Canceled:
                        {
                            mdmwFailureMessage = failureInfo?.Message.IfNullOrEmpty(() => "Canceled");
                        }
                        break;

                    case MdmStandAloneCommandStatus.Failed:
                    default:
                        {
                            mdmwFailureMessage = failureInfo?.Message.IfNullOrEmpty(() => "Failed");
                        }
                        break;
                }
            }

            return new Tuple<string, string>(mdmwResult, mdmwFailureMessage);
        }

        private static bool IsSupplyDisconnectionOrder(string workOrderCode)
        {
            switch (workOrderCode)
            {
                case MdmWorkOrderCode.SupplyDisconnection:
                case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                    return true;
                default:
                    return false;
            }
        }

        private static MeterStatus? MapMeterStatusForRemovalContent(MdmDeviceStatusKind? status)
        {
            if (!status.HasValue)
                return null;

            switch (status)
            {
                case MdmDeviceStatusKind.Available: return MeterStatus.Available;
                case MdmDeviceStatusKind.Installed: return MeterStatus.Installed;
                case MdmDeviceStatusKind.Removed: return MeterStatus.Dismissed;
                case MdmDeviceStatusKind.Verify: return MeterStatus.Verify;
                default: return null;
            }
        }

        public static ExecutedCmdV2 MapWorkOrderForExecutedCmdV2(InternalWorkOrderV1 iwo, string primaryCommandRequestId, DateTime? primaryCommandExecutionTimestamp, FailureInfoV1 commandFailureInfo, List<InternalReadingRawDataV1> readings, WorkForceCommandOutcomeContentV1 workForceOutcome, bool isCustomerManagementOrderForBillingReadings, ITrnContext context)
        {
            bool isSupplyDisconnection = IsSupplyDisconnectionOrder(iwo.Code);

            var item = new ExecutedCmdV2()
            {
                Esito = MapEsitoString(iwo.Status),
                RequestId = iwo.RequestId,
                CausaleEsitoNegativo = commandFailureInfo?.Message ?? iwo.FailureInfo?.Message,
                DataEsecuzione = primaryCommandExecutionTimestamp ?? iwo.EndDate,
                StatoMisuratore = ((isSupplyDisconnection && iwo.Status == MdmWorkOrderStatus.Completed) ? StatoMisuratore.Disattivo : StatoMisuratore.Attivo)
                                    .GetDbValue(),
                ExternalId = primaryCommandRequestId,
            };

            if (iwo.Status == MdmWorkOrderStatus.Completed)
            {
                FillWithReadings(item, readings, iwo, isCustomerManagementOrderForBillingReadings);
            }

            if (iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce && workForceOutcome != null)
            {
                item.OperatorExternalId = workForceOutcome.ExecutionInfo?.OperatorExternalId;
                item.OperationalUnitExternalId = workForceOutcome.ExecutionInfo?.OperationalUnitExternalId;
                FillRemovalInfoIfNeeded(item, workForceOutcome, iwo);
                FillInstallationInfoIfNeeded(item, workForceOutcome, iwo);
            }

            return item;
        }

        public static DWOContent MapWorkOrderForDWOContent(InternalWorkOrderV1 iwo, ITrnContext context)
        {
            var unplannedRequest = iwo.ExternalContent.UnplannedRequest;

            string requestId = unplannedRequest.RequestId.IfNullOrEmpty(() => iwo.RequestId);

            var item = new DWOContent()
            {
                RequestId = requestId,
                ExternalId = requestId,
                ExecutionDate = unplannedRequest.ExecutionDate ?? DateTime.Now,
                Note = unplannedRequest.WorkForceExecutionInfo?.OperatorNotes,
                SupplyPointCode = unplannedRequest.SupplyPointCode,
                OperatorExternalId = unplannedRequest.WorkForceExecutionInfo?.OperatorExternalId,
                OperationalUnitExternalId = unplannedRequest.WorkForceExecutionInfo?.OperationalUnitExternalId,
            };

            if (iwo.Status == MdmWorkOrderStatus.Completed)
            {
                FillWithReadings(item, unplannedRequest.Readings, iwo);
            }

            FillRemovalInfoIfNeeded(item, iwo);
            FillInstallationInfoIfNeeded(item, iwo);

            return item;
        }

        private static void FillRemovalInfoIfNeeded(ExecutedCmdV2 item, WorkForceCommandOutcomeContentV1 workForceOutcome, InternalWorkOrderV1 iwo)
        {
            if (workForceOutcome != null)
            {
                switch (iwo.Code)
                {
                    case MdmWorkOrderCode.EmergencySubstitution:
                    case MdmWorkOrderCode.Substitution:
                    case MdmWorkOrderCode.UnplannedSubstitution:
                    case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                    case MdmWorkOrderCode.Shifting:
                    case MdmWorkOrderCode.EmergencyRemoval:
                    case MdmWorkOrderCode.Removal:
                        {
                            InitializeRemovalContentIfNeeded(item);
                            item.Removal.MeterStatusAfterRemoval = MapMeterStatusForRemovalContent(workForceOutcome.RemovedDeviceStatus);
                            item.Removal.RemovalCause = workForceOutcome.RemovalCause;
                        }
                        break;
                }

            }
        }

        private static void FillInstallationInfoIfNeeded(ExecutedCmdV2 item, WorkForceCommandOutcomeContentV1 workForceOutcome, InternalWorkOrderV1 iwo)
        {
            if (workForceOutcome != null)
            {
                switch (iwo.Code)
                {
                    case MdmWorkOrderCode.EmergencyInstallation:
                    case MdmWorkOrderCode.Installation:
                    case MdmWorkOrderCode.EmergencySubstitution:
                    case MdmWorkOrderCode.Substitution:
                    case MdmWorkOrderCode.UnplannedSubstitution:
                    case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                    case MdmWorkOrderCode.Shifting:
                        {
                            InitializeInstallationContentIfNeeded(item);

                            if (workForceOutcome.ExecutionParameters?.ReductionFactor != null)
                                item.Installation.ExecutedActivation = workForceOutcome.ExecutionParameters.ReductionFactor > 0;

                            item.Installation.MeterCode = workForceOutcome.SerialNumber;
                            item.Installation.PrimaryElementRatioTransformer = workForceOutcome.ExecutionParameters?.PrimaryElementRatioTransformer;
                            item.Installation.SecondaryElementRatioTransformer = workForceOutcome.ExecutionParameters?.SecondaryElementRatioTransformer;
                        }
                        break;
                }

            }
        }

        private static void FillRemovalInfoIfNeeded(DWOContent item, InternalWorkOrderV1 iwo)
        {
            var unplannedRequest = iwo.ExternalContent.UnplannedRequest;

            switch (iwo.Code)
            {
                case MdmWorkOrderCode.EmergencySubstitution:
                case MdmWorkOrderCode.Substitution:
                case MdmWorkOrderCode.UnplannedSubstitution:
                case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                case MdmWorkOrderCode.Shifting:
                case MdmWorkOrderCode.EmergencyRemoval:
                case MdmWorkOrderCode.Removal:
                    {
                        InitializeRemovalContentIfNeeded(item);
                        item.Removal.MeterStatusAfterRemoval = MapMeterStatusForRemovalContent(unplannedRequest.RemovedDeviceStatus);
                        item.Removal.RemovalCause = unplannedRequest.RemovalCause;
                    }
                    break;
            }
        }

        private static void FillInstallationInfoIfNeeded(DWOContent item, InternalWorkOrderV1 iwo)
        {
            var unplannedRequest = iwo.ExternalContent.UnplannedRequest;

            switch (iwo.Code)
            {
                case MdmWorkOrderCode.EmergencyInstallation:
                case MdmWorkOrderCode.Installation:
                case MdmWorkOrderCode.EmergencySubstitution:
                case MdmWorkOrderCode.Substitution:
                case MdmWorkOrderCode.UnplannedSubstitution:
                case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                case MdmWorkOrderCode.Shifting:
                    {
                        InitializeInstallationContentIfNeeded(item);

                        if (unplannedRequest.ExecutionParameters?.ReductionFactor != null)
                            item.Installation.ExecutedActivation = unplannedRequest.ExecutionParameters.ReductionFactor > 0;

                        item.Installation.MeterCode = unplannedRequest.DeviceSerialNumber;
                        item.Installation.PrimaryElementRatioTransformer = unplannedRequest.ExecutionParameters?.PrimaryElementRatioTransformer;
                        item.Installation.SecondaryElementRatioTransformer = unplannedRequest.ExecutionParameters?.SecondaryElementRatioTransformer;
                    }
                    break;
            }
        }

        private static void InitializeRemovalContentIfNeeded(this ExecutedCmdV2 cmd)
        {
            if (cmd.Removal == null)
                cmd.Removal = new RemovalContent();
        }

        private static void InitializeInstallationContentIfNeeded(this ExecutedCmdV2 cmd)
        {
            if (cmd.Installation == null)
                cmd.Installation = new InstallationContent();
        }

        private static void InitializeRemovalContentIfNeeded(this DWOContent dwo)
        {
            if (dwo.Removal == null)
                dwo.Removal = new RemovalContent();
        }

        private static void InitializeInstallationContentIfNeeded(this DWOContent cmd)
        {
            if (cmd.Installation == null)
                cmd.Installation = new InstallationContent();
        }

        private class OutcomeReadings
        {
            public ExecutedReadingV1 ExcReading { get; set; }
            public ExecutedReadingV1 WitReading { get; set; }
            public ExecutedReadingV1 ExcReadingRemoval { get; set; }
            public ExecutedReadingV1 WitReadingRemoval { get; set; }
            public ExecutedReadingV1 ExcReadingInstallation { get; set; }
            public ExecutedReadingV1 WitReadingInstallation { get; set; }

            public DateTime? DtTotEnActiveExcReading { get; set; }
            public DateTime? DtTotEnActiveWitReading { get; set; }
            public DateTime? DtTotIndReactiveEnExcReading { get; set; }
            public DateTime? DtTotIndReactiveEnWitReading { get; set; }
            public DateTime? DtTotCapReactiveEnExcReading { get; set; }
            public DateTime? DtTotCapReactiveEnWitReading { get; set; }
            public DateTime? DtPeakPowerActiveExcReading { get; set; }
            public DateTime? DtPeakPowerActiveWitReading { get; set; }
        }

        private static OutcomeReadings BuildOutcomeReadings(List<InternalReadingRawDataV1> readings, InternalWorkOrderV1 iwo)
        {
            ExecutedReadingV1 excReading = null;
            ExecutedReadingV1 witReading = null;
            ExecutedReadingV1 excReadingRemoval = null;
            ExecutedReadingV1 witReadingRemoval = null;
            ExecutedReadingV1 excReadingInstallation = null;
            ExecutedReadingV1 witReadingInstallation = null;

            Func<ExecutedReadingV1> GetNotNullExcReading = () =>
            {
                if (excReading == null)
                    excReading = new ExecutedReadingV1() { TipoLettura = "I" };

                return excReading;
            };

            Func<ExecutedReadingV1> GetNotNullWitReading = () =>
            {
                if (witReading == null)
                    witReading = new ExecutedReadingV1() { TipoLettura = "P" };

                return witReading;
            };

            Func<ExecutedReadingV1> GetNotNullExcReadingRemoval = () =>
            {
                if (excReadingRemoval == null)
                    excReadingRemoval = new ExecutedReadingV1() { TipoLettura = "I" };

                return excReadingRemoval;
            };

            Func<ExecutedReadingV1> GetNotNullWitReadingRemoval = () =>
            {
                if (witReadingRemoval == null)
                    witReadingRemoval = new ExecutedReadingV1() { TipoLettura = "P" };

                return witReadingRemoval;
            };

            Func<ExecutedReadingV1> GetNotNullExcReadingInstallation = () =>
            {
                if (excReadingInstallation == null)
                    excReadingInstallation = new ExecutedReadingV1() { TipoLettura = "I" };

                return excReadingInstallation;
            };

            Func<ExecutedReadingV1> GetNotNullWitReadingInstallation = () =>
            {
                if (witReadingInstallation == null)
                    witReadingInstallation = new ExecutedReadingV1() { TipoLettura = "P" };

                return witReadingInstallation;
            };

            Func<string, bool, ExecutedReadingV1> GetNotNullReading = (meterSerialNumber, isExported) =>
            {
                switch (iwo.Code)
                {
                    case MdmWorkOrderCode.EmergencyInstallation:
                    case MdmWorkOrderCode.Installation:
                        {
                            return isExported ? GetNotNullExcReadingInstallation() : GetNotNullWitReadingInstallation();
                        }

                    case MdmWorkOrderCode.EmergencySubstitution:
                    case MdmWorkOrderCode.Substitution:
                    case MdmWorkOrderCode.UnplannedSubstitution:
                    case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                    case MdmWorkOrderCode.Shifting:
                        {
                            if (meterSerialNumber == iwo.DeviceSerialNumber)
                                return isExported ? GetNotNullExcReadingRemoval() : GetNotNullWitReadingRemoval();
                            else
                                return isExported ? GetNotNullExcReadingInstallation() : GetNotNullWitReadingInstallation();
                        }

                    case MdmWorkOrderCode.EmergencyRemoval:
                    case MdmWorkOrderCode.Removal:
                        {
                            return isExported ? GetNotNullExcReadingRemoval() : GetNotNullWitReadingRemoval();
                        }

                    default:
                        {
                            return isExported ? GetNotNullExcReading() : GetNotNullWitReading();
                        }
                }
            };

            Func<double?, double?> ConvertToKW = (value) =>
            {
                return value / 1000 ?? null;
            };

            DateTime? dtTotEnActiveExcReading = null;
            DateTime? dtTotEnActiveWitReading = null;
            DateTime? dtTotIndReactiveEnExcReading = null;
            DateTime? dtTotIndReactiveEnWitReading = null;
            DateTime? dtTotCapReactiveEnExcReading = null;
            DateTime? dtTotCapReactiveEnWitReading = null;
            DateTime? dtPeakPowerActiveExcReading = null;
            DateTime? dtPeakPowerActiveWitReading = null;

            foreach (var reading in readings)
            {
                if (!reading.Timestamp.HasValue)
                    continue;

                switch (reading.PhysicalQuantity)
                {
                    case MdmReadingMeasureType.Tot_EnActive_Exc:
                        {
                            var mdmwReading = GetNotNullReading(reading.DeviceSerialNumber, true);

                            mdmwReading.ReadingDate = reading.Timestamp.Value;

                            mdmwReading.Fascia1Attiva = ConvertToKW(reading.ValueRate1);
                            mdmwReading.Fascia2Attiva = ConvertToKW(reading.ValueRate2);
                            mdmwReading.Fascia3Attiva = ConvertToKW(reading.ValueRate3);
                            mdmwReading.Fascia4Attiva = ConvertToKW(reading.ValueRate4);
                            mdmwReading.Fascia5Attiva = ConvertToKW(reading.ValueRate5);
                            mdmwReading.Fascia6Attiva = ConvertToKW(reading.ValueRate6);

                            dtTotEnActiveExcReading = reading.Timestamp;
                        }
                        break;

                    case MdmReadingMeasureType.Tot_EnActive_Wit:
                        {
                            var mdmwReading = GetNotNullReading(reading.DeviceSerialNumber, false);

                            mdmwReading.ReadingDate = reading.Timestamp.Value;

                            mdmwReading.Fascia1Attiva = ConvertToKW(reading.ValueRate1);
                            mdmwReading.Fascia2Attiva = ConvertToKW(reading.ValueRate2);
                            mdmwReading.Fascia3Attiva = ConvertToKW(reading.ValueRate3);
                            mdmwReading.Fascia4Attiva = ConvertToKW(reading.ValueRate4);
                            mdmwReading.Fascia5Attiva = ConvertToKW(reading.ValueRate5);
                            mdmwReading.Fascia6Attiva = ConvertToKW(reading.ValueRate6);

                            dtTotEnActiveWitReading = reading.Timestamp;
                        }
                        break;


                    case MdmReadingMeasureType.Tot_IndReactiveEn_Exc:
                        {
                            var mdmwReading = GetNotNullReading(reading.DeviceSerialNumber, true);

                            mdmwReading.ReadingDate = reading.Timestamp.Value;

                            mdmwReading.Fascia1Reattiva = ConvertToKW(reading.ValueRate1);
                            mdmwReading.Fascia2Reattiva = ConvertToKW(reading.ValueRate2);
                            mdmwReading.Fascia3Reattiva = ConvertToKW(reading.ValueRate3);
                            mdmwReading.Fascia4Reattiva = ConvertToKW(reading.ValueRate4);
                            mdmwReading.Fascia5Reattiva = ConvertToKW(reading.ValueRate5);
                            mdmwReading.Fascia6Reattiva = ConvertToKW(reading.ValueRate6);

                            dtTotIndReactiveEnExcReading = reading.Timestamp;
                        }
                        break;

                    case MdmReadingMeasureType.Tot_IndReactiveEn_Wit:
                        {
                            var mdmwReading = GetNotNullReading(reading.DeviceSerialNumber, false);

                            mdmwReading.ReadingDate = reading.Timestamp.Value;

                            mdmwReading.Fascia1Reattiva = ConvertToKW(reading.ValueRate1);
                            mdmwReading.Fascia2Reattiva = ConvertToKW(reading.ValueRate2);
                            mdmwReading.Fascia3Reattiva = ConvertToKW(reading.ValueRate3);
                            mdmwReading.Fascia4Reattiva = ConvertToKW(reading.ValueRate4);
                            mdmwReading.Fascia5Reattiva = ConvertToKW(reading.ValueRate5);
                            mdmwReading.Fascia6Reattiva = ConvertToKW(reading.ValueRate6);

                            dtTotIndReactiveEnWitReading = reading.Timestamp;
                        }
                        break;

                    case MdmReadingMeasureType.Tot_CapReactiveEn_Exc:
                        {
                            var mdmwReading = GetNotNullReading(reading.DeviceSerialNumber, true);

                            mdmwReading.ReadingDate = reading.Timestamp.Value;

                            mdmwReading.Fascia1ReattivaCapacitiva = ConvertToKW(reading.ValueRate1);
                            mdmwReading.Fascia2ReattivaCapacitiva = ConvertToKW(reading.ValueRate2);
                            mdmwReading.Fascia3ReattivaCapacitiva = ConvertToKW(reading.ValueRate3);
                            mdmwReading.Fascia4ReattivaCapacitiva = ConvertToKW(reading.ValueRate4);
                            mdmwReading.Fascia5ReattivaCapacitiva = ConvertToKW(reading.ValueRate5);
                            mdmwReading.Fascia6ReattivaCapacitiva = ConvertToKW(reading.ValueRate6);

                            dtTotCapReactiveEnExcReading = reading.Timestamp;
                        }
                        break;

                    case MdmReadingMeasureType.Tot_CapReactiveEn_Wit:
                        {
                            var mdmwReading = GetNotNullReading(reading.DeviceSerialNumber, false);

                            mdmwReading.ReadingDate = reading.Timestamp.Value;

                            mdmwReading.Fascia1ReattivaCapacitiva = ConvertToKW(reading.ValueRate1);
                            mdmwReading.Fascia2ReattivaCapacitiva = ConvertToKW(reading.ValueRate2);
                            mdmwReading.Fascia3ReattivaCapacitiva = ConvertToKW(reading.ValueRate3);
                            mdmwReading.Fascia4ReattivaCapacitiva = ConvertToKW(reading.ValueRate4);
                            mdmwReading.Fascia5ReattivaCapacitiva = ConvertToKW(reading.ValueRate5);
                            mdmwReading.Fascia6ReattivaCapacitiva = ConvertToKW(reading.ValueRate6);

                            dtTotCapReactiveEnWitReading = reading.Timestamp;
                        }
                        break;


                    case MdmReadingMeasureType.PeakPower_Active_Exc:
                        {
                            var mdmwReading = GetNotNullReading(reading.DeviceSerialNumber, true);

                            mdmwReading.ReadingDate = reading.Timestamp.Value;

                            mdmwReading.Fascia1Picco = ConvertToKW(reading.ValueRate1);
                            mdmwReading.Fascia2Picco = ConvertToKW(reading.ValueRate2);
                            mdmwReading.Fascia3Picco = ConvertToKW(reading.ValueRate3);
                            mdmwReading.Fascia4Picco = ConvertToKW(reading.ValueRate4);
                            mdmwReading.Fascia5Picco = ConvertToKW(reading.ValueRate5);
                            mdmwReading.Fascia6Picco = ConvertToKW(reading.ValueRate6);

                            dtPeakPowerActiveExcReading = reading.Timestamp;
                        }
                        break;

                    case MdmReadingMeasureType.PeakPower_Active_Wit:
                        {
                            var mdmwReading = GetNotNullReading(reading.DeviceSerialNumber, false);

                            mdmwReading.ReadingDate = reading.Timestamp.Value;

                            mdmwReading.Fascia1Picco = ConvertToKW(reading.ValueRate1);
                            mdmwReading.Fascia2Picco = ConvertToKW(reading.ValueRate2);
                            mdmwReading.Fascia3Picco = ConvertToKW(reading.ValueRate3);
                            mdmwReading.Fascia4Picco = ConvertToKW(reading.ValueRate4);
                            mdmwReading.Fascia5Picco = ConvertToKW(reading.ValueRate5);
                            mdmwReading.Fascia6Picco = ConvertToKW(reading.ValueRate6);

                            dtPeakPowerActiveWitReading = reading.Timestamp;
                        }
                        break;
                }
            }

            var outcome = new OutcomeReadings()
            {
                ExcReading = excReading,
                WitReading = witReading,
                ExcReadingRemoval = excReadingRemoval,
                WitReadingRemoval = witReadingRemoval,
                ExcReadingInstallation = excReadingInstallation,
                WitReadingInstallation = witReadingInstallation,

                DtTotEnActiveExcReading = dtTotEnActiveExcReading,
                DtTotEnActiveWitReading = dtTotEnActiveWitReading,
                DtTotIndReactiveEnExcReading = dtTotIndReactiveEnExcReading,
                DtTotIndReactiveEnWitReading = dtTotIndReactiveEnWitReading,
                DtTotCapReactiveEnExcReading = dtTotCapReactiveEnExcReading,
                DtTotCapReactiveEnWitReading = dtTotCapReactiveEnWitReading,
                DtPeakPowerActiveExcReading = dtPeakPowerActiveExcReading,
                DtPeakPowerActiveWitReading = dtPeakPowerActiveWitReading,
            };

            return outcome;
        }

        private static void FillWithReadings(ExecutedCmdV2 item, List<InternalReadingRawDataV1> readings, InternalWorkOrderV1 iwo, bool isCustomerManagementOrderForBillingReadings)
        {
            Action<ExecutedCmdV2> InitializeRemovalReadingsIfNeeded = (cmd) =>
            {
                cmd.InitializeRemovalContentIfNeeded();
                if (cmd.Removal.Readings == null)
                    cmd.Removal.Readings = new List<ExecutedReadingV1>();
            };

            Action<ExecutedCmdV2> InitializeInstallationReadingsIfNeeded = (cmd) =>
            {
                cmd.InitializeInstallationContentIfNeeded();
                if (cmd.Installation.Readings == null)
                    cmd.Installation.Readings = new List<ExecutedReadingV1>();
            };

            if (item != null && iwo != null && !readings.IsNullOrEmpty())
            {
                List<InternalReadingRawDataV1> sendableReadings = null;

                var readingType = isCustomerManagementOrderForBillingReadings ? MdmReadingType.BillingPeriod : MdmReadingType.Instantaneous;

                sendableReadings = readings.Where(x => x.ReadingType == readingType).OrderBy(y => y.Timestamp).ToList();

                if (!sendableReadings.IsNullOrEmpty())
                {
                    item.Letture = new List<ExecutedReadingV1>();

                    var outcome = BuildOutcomeReadings(sendableReadings, iwo);

                    if (outcome.WitReading != null)
                        item.Letture.Add(outcome.WitReading);

                    if (outcome.ExcReading != null)
                        item.Letture.Add(outcome.ExcReading);

                    if (outcome.WitReadingRemoval != null || outcome.ExcReadingRemoval != null)
                    {
                        InitializeRemovalReadingsIfNeeded(item);

                        if (outcome.WitReadingRemoval != null)
                            item.Removal.Readings.Add(outcome.WitReadingRemoval);

                        if (outcome.ExcReadingRemoval != null)
                            item.Removal.Readings.Add(outcome.ExcReadingRemoval);
                    }

                    if (outcome.WitReadingInstallation != null || outcome.ExcReadingInstallation != null)
                    {
                        InitializeInstallationReadingsIfNeeded(item);

                        if (outcome.WitReadingInstallation != null)
                            item.Installation.Readings.Add(outcome.WitReadingInstallation);

                        if (outcome.ExcReadingInstallation != null)
                            item.Installation.Readings.Add(outcome.ExcReadingInstallation);
                    }

                    item.DataLettura = outcome.DtTotEnActiveWitReading ??
                        outcome.DtTotEnActiveExcReading ??
                        outcome.DtTotIndReactiveEnWitReading ??
                        outcome.DtTotIndReactiveEnExcReading ??
                        outcome.DtTotCapReactiveEnWitReading ??
                        outcome.DtTotCapReactiveEnExcReading ??
                        outcome.DtPeakPowerActiveWitReading ??
                        outcome.DtPeakPowerActiveExcReading;
                }
            }
        }

        private static void FillWithReadings(DWOContent item, List<InternalReadingRawDataV1> readings, InternalWorkOrderV1 iwo)
        {
            Action<DWOContent> InitializeRemovalReadingsIfNeeded = (dwo) =>
            {
                dwo.InitializeRemovalContentIfNeeded();
                if (dwo.Removal.Readings == null)
                    dwo.Removal.Readings = new List<ExecutedReadingV1>();
            };

            Action<DWOContent> InitializeInstallationReadingsIfNeeded = (dwo) =>
            {
                dwo.InitializeInstallationContentIfNeeded();
                if (dwo.Installation.Readings == null)
                    dwo.Installation.Readings = new List<ExecutedReadingV1>();
            };

            if (item != null && iwo != null && !readings.IsNullOrEmpty())
            {
                var sendableReadings = readings.Where(x => x.ReadingType == MdmReadingType.Instantaneous).OrderBy(y => y.Timestamp).ToList();

                if (!sendableReadings.IsNullOrEmpty())
                {
                    var outcome = BuildOutcomeReadings(sendableReadings, iwo);

                    if (outcome.WitReadingRemoval != null || outcome.ExcReadingRemoval != null)
                    {
                        InitializeRemovalReadingsIfNeeded(item);

                        if (outcome.WitReadingRemoval != null)
                            item.Removal.Readings.Add(outcome.WitReadingRemoval);

                        if (outcome.ExcReadingRemoval != null)
                            item.Removal.Readings.Add(outcome.ExcReadingRemoval);
                    }

                    if (outcome.WitReadingInstallation != null || outcome.ExcReadingInstallation != null)
                    {
                        InitializeInstallationReadingsIfNeeded(item);

                        if (outcome.WitReadingInstallation != null)
                            item.Installation.Readings.Add(outcome.WitReadingInstallation);

                        if (outcome.ExcReadingInstallation != null)
                            item.Installation.Readings.Add(outcome.ExcReadingInstallation);
                    }
                }
            }
        }

        private static Esito MapEsito(MdmWorkOrderStatus status)
        {
            switch (status)
            {
                case MdmWorkOrderStatus.Canceled:
                    return Esito.Annullato;
                case MdmWorkOrderStatus.Failed:
                    return Esito.Negativo;
                case MdmWorkOrderStatus.Completed:
                    return Esito.Positivo;
                default:
                    throw new TrnNotSupportedException($"Unsupported MdmWorkOrderStatus {status}");
            }
        }

        private static string MapEsitoString(MdmWorkOrderStatus status)
        {
            return MapEsito(status).GetDbValue();
        }

        private static AdditionalDataArgs MapCommissioningAdditionalData(InternalDeviceRawDataToExportV1 item, ITrnContext context)
        {
            var rawStatus = DeviceRawDataV1MappingHelper.ExtractRawReachabilityOrInstallationStatusValueFromRawInfo(item.Raw);
            var rawSource = DeviceRawDataV1MappingHelper.ExtractSourceOfCommissioningFromRawInfo(item.Raw);
            var rawLine = DeviceRawDataV1MappingHelper.ExtractLineOfCommunicationFromRawInfo(item.Raw);

            var commissioning = new Commissioning()
            {
                DetectionDate = item.AcquisitionDate,
                Status = MapCommissioningStatus(rawStatus)
            };

            var lineOfComm = new LineOfCommunication()
            {
                DetectionDate = item.AcquisitionDate,
                Line = rawLine
            };

            return new AdditionalDataArgs
            {
                RequestID = item.Id,
                CodicePOD = item.CodUte,
                ValidityDate = item.AcquisitionDate,
                Commissioning = commissioning,
                SourceOfCommunication = rawSource,
                LineOfCommunication = lineOfComm
            };
        }

        private static CommissioningValueEnum MapCommissioningStatus(string rawStatus)
        {
            if (rawStatus.IsNullOrEmpty())
                throw new TrnNotSupportedException($"Missing Raw Status required by CommissioningValueEnum mapping");

            if (rawStatus == MdmDeviceDataInstallationStatus.Installed.GetDbValue())
            {
                return CommissioningValueEnum.INS;

            }
            else if (rawStatus == MdmDeviceDataInstallationStatus.Removed.GetDbValue())
            {
                return CommissioningValueEnum.RIM;

            }
            else if (rawStatus == MdmDeviceDataReachabilityStatus.Unreacheable.GetDbValue())
            {
                return CommissioningValueEnum.IRR;

            }
            else if (rawStatus == MdmDeviceDataReachabilityStatus.Reacheable.GetDbValue())
            {
                return CommissioningValueEnum.RAG;

            }
            else
            {
                throw new TrnNotSupportedException($"Raw status {rawStatus} not supported by CommissioningValueEnum mapping");
            }
        }
    }
}
