using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// An internal  Work force order
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class InternalWorkForceOrderV1 : InternalWorkForceOrderMainV1
    {
        public string Code { get; set; }

        public string SupplyPointCode { get; set; }

        public string DeviceSerialNumber { get; set; }

        public MdmServiceKind Service { get; set; }

        public OperatorMainInfoV1 WorkForceOperator { get; set; }

        public DateTime CreationDate { get; set; }

        public CompanyMainInfoV1 Company { get; set; }

        public string LinkedExternalId { get; set; }

        public OperatorMainInfoV1 RequestOperator { get; set; }

        public MdmWorkForceOrderStatus Status { get; set; }

        public WorkOrderFailureInfoV1 FailureInfo { get; set; }

        public WorkForceOrderExternalContentV1 ExternalContent { get; set; }

        public MdmWorkForceOrderPhaseResult? WorkForceResult { get; set; }

        public WorkOrderFailureInfoV1 WorkForceFailureInfo { get; set; }

        public MdmWorkForceOrderPhaseResult? HesCommunicationResult { get; set; }

        public DateTime? OperatorAssignmentDate { get; set; }

        public DateTime? HandheldDownloadDate { get; set; }

        public DateTime? WorkForceExecutionDate { get; set; }

        public DateTime? WorkForceOutcomeDate { get; set; }

        public DateTime? HesCommunicationRequestDate { get; set; }

        public DateTime? HesCommunicationOutcomeDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string RequestOperatorNote { get; set; }

        public string WorkForceOperatorNote { get; set; }

        public string LastEditingOperatorDescription { get; set; }

        public DateTime? LastEditingDate { get; set; }

        public bool IsWorkForceRequest { get; set; }

        public string ProcessingMarker { get; set; }

        public static implicit operator InternalWorkOrderBaseInfoV1(InternalWorkForceOrderV1 iwfo)
        {
            if (iwfo == null)
                return null;

            return new InternalWorkOrderBaseInfoV1
            {
                CleanId = iwfo.CleanId,
                Code = iwfo.Code,
                Company = iwfo.Company,
                DeviceSerialNumber = iwfo.DeviceSerialNumber,
                ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                Id = iwfo.Id,
                RequestContent = iwfo.ExternalContent?.Request?.Content,
                Service = iwfo.Service,
                SupplyPointCode = iwfo.SupplyPointCode,
            };
        }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                                        .Add(nameof(Code), Code)
                                        .Add(nameof(SupplyPointCode), SupplyPointCode)
                                        .Add(nameof(DeviceSerialNumber), DeviceSerialNumber);
        }
    }

    public static class InternalWorkForceOrderV1Extensions
    {
        public static IEnumerable<WebWorkForceOrderV1> ToWebWorkForceOrderV1(this IEnumerable<InternalWorkForceOrderV1> iwfoItems, ITrnContext context)
        {
            List<WebWorkForceOrderV1> items = new List<WebWorkForceOrderV1>();

            if (iwfoItems != null)
                iwfoItems.Each(x =>
                {
                    items.Add(x.ToWebWorkForceOrderV1(context));
                });

            return items;
        }

        public static IEnumerable<WorkForceOrderV1> ToWorkForceOrderV1(this IEnumerable<InternalWorkForceOrderV1> iwfoItems, ITrnContext context)
        {
            List<WorkForceOrderV1> items = new List<WorkForceOrderV1>();

            if (iwfoItems != null)
                iwfoItems.Each(x =>
                {
                    items.Add(x.ToWorkForceOrderV1(context));
                });

            return items;
        }

        private static void MapToWorkOrderMainInfoV1(InternalWorkForceOrderV1 iwfo, WorkOrderMainInfoV1 mapTo, ITrnContext context)
        {
            mapTo.ExternalId = iwfo.ExternalId;
            mapTo.Id = iwfo.Id;
        }

        private static void MapToWorkForceOrderReducedV1(InternalWorkForceOrderV1 iwfo, WorkForceOrderReducedV1 mapTo, ITrnContext context)
        {
            MapToWorkOrderMainInfoV1(iwfo, mapTo, context);

            mapTo.Code = iwfo.Code;
            mapTo.SupplyPointCode = iwfo.SupplyPointCode;
            mapTo.DeviceSerialNumber = iwfo.DeviceSerialNumber;
            mapTo.Service = iwfo.Service.Wrap(context);
            mapTo.WorkForceOperator = iwfo.WorkForceOperator;
            mapTo.CreationDate = iwfo.CreationDate;
            mapTo.Description = MdmWorkOrderCodeExtensions.GetWorkOrderCodeResource(iwfo.Code, context.Resources, context.User.GetCultureInfo());
            mapTo.Company = iwfo.Company;
            mapTo.Status = iwfo.Status.Wrap(context);
            mapTo.LinkedExternalId = iwfo.LinkedExternalId;
        }

        private static void MapToWebWorkForceOrderV1(InternalWorkForceOrderV1 iwfo, WebWorkForceOrderV1 mapTo, ITrnContext context)
        {
            MapToWorkForceOrderReducedV1(iwfo, mapTo, context);

            mapTo.RequestOperator = iwfo.RequestOperator;
            mapTo.FailureInfo = iwfo.FailureInfo;
            mapTo.WorkForceResult = iwfo.WorkForceResult.Wrap(context);
            mapTo.HesCommunicationResult = iwfo.HesCommunicationResult.Wrap(context);
            mapTo.OperatorAssignmentDate = iwfo.OperatorAssignmentDate;
            mapTo.HandheldDownloadDate = iwfo.HandheldDownloadDate;
            mapTo.WorkForceExecutionDate = iwfo.WorkForceExecutionDate;
            mapTo.HesCommunicationRequestDate = iwfo.HesCommunicationRequestDate;
            mapTo.EndDate = iwfo.EndDate;
            mapTo.DueDate = iwfo.DueDate;
            mapTo.IsWorkForceRequest = iwfo.IsWorkForceRequest;
            mapTo.WorkForceOperatorNote = iwfo.WorkForceOperatorNote;
            mapTo.RequestOperatorNote = iwfo.RequestOperatorNote;
        }

        public static WorkOrderMainInfoV1 ToWorkOrderMainInfoV1(this InternalWorkForceOrderV1 iwfo, ITrnContext context)
        {
            var wo = new WorkOrderMainInfoV1();

            MapToWorkOrderMainInfoV1(iwfo, wo, context);

            return wo;
        }

        public static WebWorkForceOrderV1 ToWebWorkForceOrderV1(this InternalWorkForceOrderV1 iwfo, ITrnContext context)
        {
            var wo = new WebWorkForceOrderV1();

            MapToWebWorkForceOrderV1(iwfo, wo, context);

            return wo;
        }

        public static WorkForceOrderV1 ToWorkForceOrderV1(this InternalWorkForceOrderV1 iwfo, ITrnContext context)
        {
            var wo = new WorkForceOrderV1();

            MapToWorkForceOrderReducedV1(iwfo, wo, context);

            wo.WorkForceData = iwfo.GetNormalizedWorkForceData(context);
            wo.Note = iwfo.RequestOperatorNote;
            wo.DueDate = iwfo.DueDate;

            return wo;
        }
        public static IEnumerable<WebWorkForceOrderReportV1> ToWebWorkForceOrderReportV1(this IEnumerable<InternalWorkForceOrderExtendedV1> iwfoItems, IEnumerable<string> companiesWithExportMeasurementsModuleEnabled, ITrnContext context)
        {
            var items = new List<WebWorkForceOrderReportV1>();

            if (iwfoItems != null)
                iwfoItems.Each(x =>
                {
                    bool isExportMeasurementsModuleEnabled = companiesWithExportMeasurementsModuleEnabled != null && companiesWithExportMeasurementsModuleEnabled.Contains(x.Company?.Id);
                    items.Add(x.ToWebWorkForceOrderReportV1(isExportMeasurementsModuleEnabled, context));
                });

            return items;
        }

        public static WebWorkForceOrderExtendedV1 ToWebWorkForceOrderExtendedV1(this InternalWorkForceOrderExtendedV1 iwfo, IEnumerable<ReadingBaseInfoV1> readings, bool commandRawContentAllowed, ITrnContext context)
        {
            var wo = new WebWorkForceOrderExtendedV1();

            MapToWebWorkForceOrderV1(iwfo, wo, context);

            var content = iwfo.GetNormalizedWorkOrderContentV1();
            var workForceOrderContent = iwfo.GetNormalizedWorkForceOrderContentV1(commandRawContentAllowed, context);

            wo.Content = content;
            wo.WorkForceOrderContent = workForceOrderContent;
            wo.Readings = readings?.ToList();
            wo.Logs = iwfo.ComputeLogs(context);
            wo.WorkForceCommandInfo = iwfo.GetWorkForceCommandInfoV1(commandRawContentAllowed, context);
            wo.HesCommandInfo = iwfo.GetHesCommandInfoV1(commandRawContentAllowed, context);
            wo.WorkForceCommandInfo = iwfo.GetWorkForceCommandInfoV1(commandRawContentAllowed, context);

            return wo;
        }

        public static WebWorkForceOrderReportV1 ToWebWorkForceOrderReportV1(this InternalWorkForceOrderExtendedV1 iwfo, bool isExportMeasurementsModuleEnabled, ITrnContext context)
        {
            var wo = new WebWorkForceOrderReportV1();

            MapToWebWorkForceOrderV1(iwfo, wo, context);

            if (iwfo.Readings != null && iwfo.Readings.Count() > 0 && isExportMeasurementsModuleEnabled)
            {
                foreach (var reading in iwfo.Readings)
                {
                    if (reading.Origin.Value == MdmReadingOrigin.Removal)
                    {
                        wo.Reading1 ??= new WebWorkForceOrderReadingReportV1();
                        MapToWebWorkForceOrderReadingReportV1(wo.Reading1, reading);
                    }
                    else
                    {
                        wo.Reading2 ??= new WebWorkForceOrderReadingReportV1();
                        MapToWebWorkForceOrderReadingReportV1(wo.Reading2, reading);
                    }
                }
            }

            return wo;
        }

        private static void MapToWebWorkForceOrderReadingReportV1(WebWorkForceOrderReadingReportV1 wor, ReadingBaseInfoV1 reading)
        {
            if (wor != null && reading != null && reading.PhysicalQuantity != null && reading.PhysicalQuantity.Value.HasValue)
            {
                switch (reading.PhysicalQuantity.Value.Value)
                {
                    case MdmReadingMeasureType.Tot_EnActive_Wit:
                        wor.ActiveEnergy = reading.Value;
                        wor.ActiveEnergyTimestamp = reading.Timestamp;
                        wor.ActiveEnergyT1 = reading.ValueRate1;
                        wor.ActiveEnergyT2 = reading.ValueRate2;
                        wor.ActiveEnergyT3 = reading.ValueRate3;
                        wor.ActiveEnergyT4 = reading.ValueRate4;
                        wor.ActiveEnergyT5 = reading.ValueRate5;
                        wor.ActiveEnergyT6 = reading.ValueRate6;
                        break;
                    case MdmReadingMeasureType.Tot_EnActive_Exc:
                        wor.ActiveEnergyOutput = reading.Value;
                        wor.ActiveEnergyOutputTimestamp = reading.Timestamp;
                        wor.ActiveEnergyOutputT1 = reading.ValueRate1;
                        wor.ActiveEnergyOutputT2 = reading.ValueRate2;
                        wor.ActiveEnergyOutputT3 = reading.ValueRate3;
                        wor.ActiveEnergyOutputT4 = reading.ValueRate4;
                        wor.ActiveEnergyOutputT5 = reading.ValueRate5;
                        wor.ActiveEnergyOutputT6 = reading.ValueRate6;
                        break;
                    case MdmReadingMeasureType.Tot_IndReactiveEn_Wit:
                        wor.ReactiveEnergy = reading.Value;
                        wor.ReactiveEnergyTimestamp = reading.Timestamp;
                        wor.ReactiveEnergyT1 = reading.ValueRate1;
                        wor.ReactiveEnergyT2 = reading.ValueRate2;
                        wor.ReactiveEnergyT3 = reading.ValueRate3;
                        wor.ReactiveEnergyT4 = reading.ValueRate4;
                        wor.ReactiveEnergyT5 = reading.ValueRate5;
                        wor.ReactiveEnergyT6 = reading.ValueRate6;
                        break;
                    case MdmReadingMeasureType.Tot_IndReactiveEn_Exc:
                        wor.ReactiveEnergyOutput = reading.Value;
                        wor.ReactiveEnergyOutputTimestamp = reading.Timestamp;
                        wor.ReactiveEnergyOutputT1 = reading.ValueRate1;
                        wor.ReactiveEnergyOutputT2 = reading.ValueRate2;
                        wor.ReactiveEnergyOutputT3 = reading.ValueRate3;
                        wor.ReactiveEnergyOutputT4 = reading.ValueRate4;
                        wor.ReactiveEnergyOutputT5 = reading.ValueRate5;
                        wor.ReactiveEnergyOutputT6 = reading.ValueRate6;
                        break;
                    case MdmReadingMeasureType.PeakPower_Active_Wit:
                        wor.ActivePeakPower = reading.Value;
                        wor.ActivePeakPowerTimestamp = reading.Timestamp;
                        wor.ActivePeakPowerT1 = reading.ValueRate1;
                        wor.ActivePeakPowerT2 = reading.ValueRate2;
                        wor.ActivePeakPowerT3 = reading.ValueRate3;
                        wor.ActivePeakPowerT4 = reading.ValueRate4;
                        wor.ActivePeakPowerT5 = reading.ValueRate5;
                        wor.ActivePeakPowerT6 = reading.ValueRate6;
                        break;
                    case MdmReadingMeasureType.PeakPower_Active_Exc:
                        wor.ActivePeakPowerOutput = reading.Value;
                        wor.ActivePeakPowerOutputTimestamp = reading.Timestamp;
                        wor.ActivePeakPowerOutputT1 = reading.ValueRate1;
                        wor.ActivePeakPowerOutputT2 = reading.ValueRate2;
                        wor.ActivePeakPowerOutputT3 = reading.ValueRate3;
                        wor.ActivePeakPowerOutputT4 = reading.ValueRate4;
                        wor.ActivePeakPowerOutputT5 = reading.ValueRate5;
                        wor.ActivePeakPowerOutputT6 = reading.ValueRate6;
                        break;
                    default:
                        //Nothing to do yet
                        break;
                }
            }
        }


        public static WorkOrderContentV1 GetNormalizedWorkOrderContentV1(this InternalWorkForceOrderV1 iwfo)
        {
            var content = iwfo.ExternalContent?.Request?.Content;
            var normalizedContent = content.Normalize();

            return normalizedContent;
        }

        public static List<WorkForceOrderLogV1> ComputeLogs(this InternalWorkForceOrderExtendedV1 iwfo, ITrnContext context)
        {
            const string Prefix = "MdmWorkForceOrderPhaseDescription";

            Func<string, string> getLocalizedDescription = (resourceKey) =>
            {
                string resource = context.Resources.GetConstantResource(Prefix, resourceKey, context.User.GetCultureInfo());
                return resource;
            };

            var logs = new List<WorkForceOrderLogV1>();

            if (iwfo.Status == MdmWorkForceOrderStatus.Canceled)
            {
                DateTime cancDt = iwfo.WorkForceOutcomeDate ?? iwfo.EndDate ?? DateTime.Now;

                logs.Add(new WorkForceOrderLogV1
                {
                    Timestamp = cancDt,
                    Result = false,
                    PhaseKind = MdmWorkForceOrderPhaseKind.WorkForceExecution.Wrap(context),
                    Description = getLocalizedDescription("WorkForceExecution"),
                    FailureInfo = iwfo.FailureInfo,
                });
            }

            if (iwfo.Status >= MdmWorkForceOrderStatus.HesCommandSent && iwfo.HesCommand != null && iwfo.HesCommand.Status != MdmCommandStatus.New && iwfo.HesCommand.RequestSentDate.HasValue)
            {
                string mask = getLocalizedDescription("HesCommunicationSentMask");
                string commandDescription = MdmCommandCodeExtensions.GetCommandCodeResource(iwfo.HesCommand.Code, context.Resources, context.User.GetCultureInfo());
                string description = !mask.IsNullOrEmpty() ? string.Format(mask, commandDescription) : commandDescription;

                logs.Add(new WorkForceOrderLogV1
                {
                    Timestamp = iwfo.HesCommand.RequestSentDate.Value,
                    Result = true,
                    PhaseKind = MdmWorkForceOrderPhaseKind.HesCommunicationSent.Wrap(context),
                    Description = description,
                });

                if (iwfo.HesCommunicationResult.HasValue && (iwfo.HesCommunicationResult.Value == MdmWorkForceOrderPhaseResult.Completed || iwfo.HesCommunicationResult.Value == MdmWorkForceOrderPhaseResult.Failed))
                {
                    logs.Add(new WorkForceOrderLogV1
                    {
                        Timestamp = iwfo.HesCommunicationOutcomeDate ?? iwfo.HesCommand.OutcomeDate ?? iwfo.HesCommand.ExecutionDate ?? iwfo.EndDate ?? DateTime.Now,
                        Result = iwfo.HesCommunicationResult.Value == MdmWorkForceOrderPhaseResult.Completed,
                        PhaseKind = MdmWorkForceOrderPhaseKind.HesOutcomeReceived.Wrap(context),
                        Description = getLocalizedDescription("HesOutcomeReceived"),
                        FailureInfo = iwfo.HesCommand.FailureInfo,
                    });
                }
            }

            if (iwfo.Status > MdmWorkForceOrderStatus.OutcomeReceived && iwfo.WorkForceResult.HasValue && iwfo.WorkForceResult.Value != MdmWorkForceOrderPhaseResult.Received)
            {
                DateTime? execDt = iwfo.WorkForceExecutionDate ?? iwfo.WorkForceCommand.ExecutionDate;

                if (execDt.HasValue)
                {
                    logs.Add(new WorkForceOrderLogV1
                    {
                        Timestamp = execDt.Value,
                        Result = iwfo.WorkForceResult.Value == MdmWorkForceOrderPhaseResult.Completed,
                        PhaseKind = MdmWorkForceOrderPhaseKind.WorkForceExecution.Wrap(context),
                        Description = getLocalizedDescription("WorkForceExecution"),
                        FailureInfo = iwfo.WorkForceFailureInfo,
                    });
                }
            }

            if (!iwfo.IsWorkForceRequest)
            {
                if (iwfo.Status >= MdmWorkForceOrderStatus.DownloadedOnHandheld && iwfo.HandheldDownloadDate.HasValue)
                {
                    logs.Add(new WorkForceOrderLogV1
                    {
                        Timestamp = iwfo.HandheldDownloadDate.Value,
                        Result = true,
                        PhaseKind = MdmWorkForceOrderPhaseKind.HandheldDownload.Wrap(context),
                        Description = getLocalizedDescription("HandheldDownload"),
                    });
                }

                if (iwfo.Status >= MdmWorkForceOrderStatus.Assigned)
                {
                    logs.Add(new WorkForceOrderLogV1
                    {
                        Timestamp = iwfo.CreationDate,
                        Result = true,
                        PhaseKind = MdmWorkForceOrderPhaseKind.Assignment.Wrap(context),
                        Description = getLocalizedDescription("Assignment"),
                    });
                }

                logs.Add(new WorkForceOrderLogV1
                {
                    Timestamp = iwfo.CreationDate,
                    Result = true,
                    PhaseKind = MdmWorkForceOrderPhaseKind.Configuration.Wrap(context),
                    Description = getLocalizedDescription("Configuration"),
                });
            }

            return logs;
        }

        public static CommandInfoV1 GetWorkForceCommandInfoV1(this InternalWorkForceOrderExtendedV1 iwfo, bool rawContentAllowed, ITrnContext context)
        {
            var commandInfo = iwfo.WorkForceCommand?.ToCommandInfoV1(null, rawContentAllowed, context);
            return commandInfo;
        }

        public static CommandInfoV1 GetHesCommandInfoV1(this InternalWorkForceOrderExtendedV1 iwfo, bool rawContentAllowed, ITrnContext context)
        {
            var commandInfo = iwfo.HesCommand?.ToCommandInfoV1(null, rawContentAllowed, context);
            return commandInfo;
        }

        public static WorkOrderContentV1 GetNormalizedWorkForceOrderContentV1(this InternalWorkForceOrderV1 iwfo, bool rawContentAllowed, ITrnContext context)
        {
            var workForceOrderContent = new WorkOrderContentV1()
            {
                Raw = rawContentAllowed ? iwfo.ExternalContent?.WorkForceOrder?.TrySerializeAsJson(context) : null,
                Format = TrnStringRawContentFormat.Json,
            };

            return workForceOrderContent;
        }

        public static void SetExternalContent(this InternalWorkForceOrderV1 iwfo, WorkForceOrderFinalizeActionContentV1 finalize)
        {
            if (iwfo.ExternalContent == null)
                iwfo.ExternalContent = new WorkForceOrderExternalContentV1();

            iwfo.ExternalContent.Finalize = finalize;
        }

        public static void SetExternalContent(this InternalWorkForceOrderV1 iwfo, TammMobileWorkOrderV1 workForceOrder, bool? workForceDataHasKeys)
        {
            if (iwfo.ExternalContent == null)
                iwfo.ExternalContent = new WorkForceOrderExternalContentV1();

            iwfo.ExternalContent.WorkForceOrder = workForceOrder;
            iwfo.ExternalContent.WorkForceDataHasKeys = workForceDataHasKeys;
        }

        public static byte[] GetNormalizedWorkForceData(this InternalWorkForceOrderV1 iwfo, ITrnContext context)
        {
            return iwfo.ExternalContent?.WorkForceOrder.SafeEncode(context.Data.Settings.Dto);
        }

        public static void SetStatus(this InternalWorkForceOrderV1 wfo, MdmWorkForceOrderStatus status)
        {
            wfo.Status = status;
            wfo.LastEditingDate = DateTime.Now;
        }

        public static void SetFinalStatus(this InternalWorkForceOrderV1 wfo, MdmWorkForceOrderStatus status)
        {
            wfo.SetStatus(status);
            wfo.EndDate = DateTime.Now;
        }

        public static void SetWorkForceResult(this InternalWorkForceOrderV1 wfo, MdmWorkForceOrderPhaseResult? result, WorkOrderFailureInfoV1 failureInfo = null)
        {
            wfo.WorkForceResult = result;
            wfo.WorkForceFailureInfo = failureInfo;
            wfo.LastEditingDate = DateTime.Now;
        }

        public static void SetHesCommunicationResult(this InternalWorkForceOrderV1 wfo, MdmWorkForceOrderPhaseResult? result, DateTime? requestDate = null, DateTime? outcomeDate = null)
        {
            wfo.HesCommunicationResult = result;
            wfo.HesCommunicationRequestDate = requestDate;
            wfo.HesCommunicationOutcomeDate = outcomeDate;
            wfo.LastEditingDate = DateTime.Now;
        }
    }
}
