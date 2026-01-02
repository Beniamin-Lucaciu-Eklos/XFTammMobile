using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class WorkForceCommandOutcomeContentV1
    {
        public bool Result { get; set; }

        public DateTime? ExecutionDate { get; set; }

        public string SerialNumber { get; set; }

        public List<InternalReadingRawDataV1> Readings { get; set; }

        public List<InternalQuarterHourLoadProfileRawDataV1> QuarterHourLoadProfiles { get; set; }

        public TammMobileActivityOutcomeV1 TammMobileOutcome { get; set; }

        public string Note { get; set; }

        public bool HasTammMobileOutcome => !TammMobileOutcome?.ActivityCode.IsNullOrWhiteSpace() ?? false;
        
        public string RemovedSerialNumber { get; set; }

        public DateTime? DeviceRemovalDate { get; set; }

        public DateTime? DeviceInstallationDate { get; set; }

        public string RemovalCause { get; set; }

        public MdmDeviceStatusKind? RemovedDeviceStatus { get; set; }

        public WorkForceExecutionInfoV1 ExecutionInfo { get; set; }

        public WorkOrderExecutionParametersV1 ExecutionParameters { get; set; }

        public List<WorkForceAttachmentInfoV1> Attachments { get; set; }
    }
}