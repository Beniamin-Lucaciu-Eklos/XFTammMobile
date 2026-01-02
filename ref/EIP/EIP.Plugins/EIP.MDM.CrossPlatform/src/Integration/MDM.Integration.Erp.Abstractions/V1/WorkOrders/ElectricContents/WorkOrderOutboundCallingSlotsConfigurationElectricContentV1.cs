using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content about Work order request of type "Outbound Calling Slots Configuration", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderOutboundCallingSlotsConfigurationElectricContentV1 : IOutboundCallingSlotsConfigurationElectricCommandContentV1
    {
        /// <summary>
        /// Start time (hour 0-23)
        /// </summary>
        public uint? StartTime { get; set; }

        /// <summary>
        /// End time (hour 0-23)
        /// </summary>
        public uint? EndTime { get; set; }

        /// <summary>
        /// Duration of the window in which to attempt the call
        /// </summary>
        public uint? AttemptCallWindow { get; set; }

        /// <summary>
        /// Duration of the call attempt abort window
        /// </summary>
        public uint? InterruptWindow { get; set; }
    }
}
