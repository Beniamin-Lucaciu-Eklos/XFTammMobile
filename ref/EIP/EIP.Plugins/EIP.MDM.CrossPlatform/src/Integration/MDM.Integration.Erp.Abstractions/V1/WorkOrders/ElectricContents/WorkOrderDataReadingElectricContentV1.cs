using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content about Work order request of type "Data reading", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderDataReadingElectricContentV1 : WorkOrderDataReadingContentV1
    {
        /// <summary>
        /// Sign
        /// </summary>
        public MdmElectricReadingSign? Sign { get; set; }

        /// <summary>
        /// Token validity
        /// </summary>
        public uint? NumberOfTokenValidityDays { get; set; }
    }
}
