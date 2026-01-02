using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public class InternalCommunicationForAlarmProcessingV1
    {
        /// <summary>
        /// Id from the M_ICOMDA
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Device Id
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// Communication Date
        /// </summary>
        public DateTime CommunicationDate { get; set; }

        /// <summary>
        /// Communication status (O = Success, N = Partial Success, K = Failed-Communication attempt)
        /// </summary>
        public MdmDeviceCommunicationResult CommunicationResult { get; set; }

        /// <summary>
        /// Service Kind
        /// </summary>
        public MdmServiceKind ServiceKind { get; set; }
    }
}
