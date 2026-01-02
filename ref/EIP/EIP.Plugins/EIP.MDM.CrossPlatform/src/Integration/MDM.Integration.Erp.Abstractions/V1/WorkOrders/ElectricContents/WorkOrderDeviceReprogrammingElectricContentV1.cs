using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content about Work order request of type "Reprogramming device", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderDeviceReprogrammingElectricContentV1 : WorkOrderDeviceReprogrammingContentV1
    {
        /// <summary>
        /// Token validity
        /// </summary>
        public uint? NumberOfTokenValidityDays { get; set; }
    }
}
