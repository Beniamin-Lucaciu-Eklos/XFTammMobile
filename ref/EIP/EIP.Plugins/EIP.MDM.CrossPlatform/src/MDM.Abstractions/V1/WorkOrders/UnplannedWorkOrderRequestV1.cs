using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class UnplannedWorkOrderRequestV1
    {
        public string RequestId { get; set; }

        public string ExternalId { get; set; }

        public DateTime? RequestTimestamp { get; set; }

        public DateTime? ReceivedTimestamp { get; set; }

        public string RequestAction { get; set; }

        public string ExternalCompanyCode { get; set; }

        public bool Result { get; set; }

        public WorkOrderFailureInfoV1 FailureInfo { get; set; }

        public string Code { get; set; }

        public string SupplyPointCode { get; set; }

        public string SupplyPointGroup { get; set; }

        public MdmWorkOrderExecutionMode? ExecutionMode { get; set; }

        public MdmServiceKind Service { get; set; }

        public DateTime? ExecutionDate { get; set; }

        public WorkForceExecutionInfoV1 WorkForceExecutionInfo { get; set; }

        public WorkOrderExecutionParametersV1 ExecutionParameters { get; set; }

        public string DeviceSerialNumber { get; set; }

        public string InstalledMeterCode { get; set; }

        public DateTime? DeviceInstallationDate { get; set; }

        public string RemovedDeviceSerialNumber { get; set; }

        public DateTime? DeviceRemovalDate { get; set; }

        public string RemovalCause { get; set; }

        public MdmDeviceStatusKind? RemovedDeviceStatus { get; set; }

        public List<InternalReadingRawDataV1> Readings { get; set; }

        public List<WorkForceAttachmentInfoV1> Attachments { get; set; }

        public CommandRequestContentV1 RequestContent { get; set; }

        public CommandOutcomeContentV1 OutcomeContent { get; set; }

        public MdmHesPluginKind HesPlugin { get; set; }
    }
}
