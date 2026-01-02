using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalCommandHesV1 : InternalCommandV1
    {
        public MdmInternalWorkOrderCode WorkOrderCode { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime DueDate { get; set; }

        public string HesProtocolCode { get; set; }

        public string RemoteReadingId { get; set; }

        public MdmServiceKind Service { get; set; }

        public string HesPluginId { get; set; }

        public MdmWorkOrderExecutionMode? WorkOrderExecutionMode { get; set; }

        public MdmWorkOrderExecutionModeStrategy? WorkOrderExecutionModeStrategy { get; set; }

        public string SupplyPointGroup { get; set; }

        public WorkForceOrderInfoV1 WorkForceInfo { get; set; }

        public bool IsMassiveRemoteWorkOrder
        {
            get
            {
                return IsMassiveWorkOrder && WorkOrderExecutionMode.HasValue && WorkOrderExecutionMode.Value == MdmWorkOrderExecutionMode.Remote;
            }
        }

        public bool IsResponse { get; set; }

        public bool IsRequest { get { return !IsResponse; } }
    }
}